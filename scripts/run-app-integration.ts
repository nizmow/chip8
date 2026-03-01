type AppManifest = {
  apps: AppDefinition[];
};

type AppDefinition = {
  name: string;
  source: string;
  scenarios: ScenarioDefinition[];
};

type ScenarioDefinition = {
  name: string;
  frames: number;
  script: string;
  framebuffer: string;
};

const rootDir = new URL("..", import.meta.url);

async function main() {
  const manifest = await loadManifest(new URL("../apps/apps.json", import.meta.url));

  for (const app of manifest.apps) {
    await buildApp(app.source);

    for (const scenario of app.scenarios) {
      await assertFramebufferWithScript(app.name, scenario);
    }
  }

  console.log("App integration checks passed");
}

async function loadManifest(path: URL): Promise<AppManifest> {
  const manifest = JSON.parse(await Deno.readTextFile(path)) as AppManifest;
  if (!Array.isArray(manifest.apps) || manifest.apps.length === 0) {
    throw new Error("apps/apps.json does not contain any app definitions.");
  }

  return manifest;
}

async function buildApp(source: string) {
  const result = await run(["mise", "run", "app-build", "--", source]);
  if (!result.success) {
    throw new Error(`Failed to build app '${source}'.`);
  }
}

async function assertFramebufferWithScript(appName: string, scenario: ScenarioDefinition) {
  requireFile(relativePath(`roms/${appName}.ch8`));
  requireFile(relativePath(scenario.script));
  requireFile(relativePath(scenario.framebuffer));

  const result = await run([
    "mise",
    "run",
    "run",
    "--",
    "--rom",
    `${appName}.ch8`,
    "--headless",
    "--frames",
    String(scenario.frames),
    "--script",
    scenario.script,
    "--dump-framebuffer"
  ]);

  if (!result.success) {
    throw new Error(`Failed to run scenario '${scenario.name}' for app '${appName}'.`);
  }

  const actual = extractSection(result.stdout, "Framebuffer:");
  const expected = await Deno.readTextFile(relativePath(scenario.framebuffer));

  if (normalize(actual) !== normalize(expected)) {
    console.error(`Scripted framebuffer assertion failed for ${appName}.ch8 (${scenario.name})`);
    console.error(diffPreview(expected, actual));
    Deno.exit(1);
  }

  console.log(`PASS scripted framebuffer ${appName}.ch8 (${scenario.name})`);
}

function extractSection(output: string, header: string): string {
  const lines = output.split(/\r?\n/);
  const index = lines.findIndex(line => line.trim() === header);
  if (index === -1) {
    throw new Error(`Could not find section '${header}' in command output.`);
  }

  return lines.slice(index + 1).join("\n").trimEnd();
}

function normalize(text: string): string {
  return text.replace(/\r\n/g, "\n").trimEnd();
}

function diffPreview(expected: string, actual: string): string {
  const expectedLines = normalize(expected).split("\n");
  const actualLines = normalize(actual).split("\n");
  const limit = Math.max(expectedLines.length, actualLines.length);

  for (let i = 0; i < limit; i++) {
    if (expectedLines[i] !== actualLines[i]) {
      return [
        `First mismatch at line ${i + 1}:`,
        `expected: ${expectedLines[i] ?? "<missing>"}`,
        `actual:   ${actualLines[i] ?? "<missing>"}`
      ].join("\n");
    }
  }

  return "Outputs differed, but no first mismatch could be identified.";
}

async function run(command: string[]) {
  const process = new Deno.Command(command[0], {
    args: command.slice(1),
    cwd: fileSystemPath(rootDir),
    stdout: "piped",
    stderr: "piped"
  });
  const output = await process.output();
  const stdout = new TextDecoder().decode(output.stdout);
  const stderr = new TextDecoder().decode(output.stderr);

  if (!output.success) {
    if (stdout.length > 0) {
      console.error(stdout.trimEnd());
    }
    if (stderr.length > 0) {
      console.error(stderr.trimEnd());
    }
  }

  return {
    success: output.success,
    stdout,
    stderr
  };
}

function requireFile(path: string) {
  try {
    const stat = Deno.statSync(path);
    if (!stat.isFile) {
      throw new Error();
    }
  }
  catch {
    throw new Error(`Missing required file: ${path}`);
  }
}

function relativePath(path: string): string {
  return fileSystemPath(new URL(`../${path}`, import.meta.url));
}

function fileSystemPath(url: URL): string {
  return Deno.build.os === "windows"
    ? url.pathname.slice(1).replaceAll("/", "\\")
    : url.pathname;
}

await main();
