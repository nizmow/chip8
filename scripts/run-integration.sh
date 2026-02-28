#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "${ROOT_DIR}"

require_file() {
  local path="$1"
  if [[ ! -f "${path}" ]]; then
    echo "Missing required file: ${path}" >&2
    exit 1
  fi
}

extract_framebuffer() {
  awk '
    /^Framebuffer:$/ {capture=1; next}
    capture {print}
  '
}

assert_framebuffer() {
  local rom="$1"
  local cycles="$2"
  local expected_file="$3"

  require_file "roms/${rom}"
  require_file "${expected_file}"

  local output
  output="$(mise run run -- --rom "${rom}" --headless --cycles "${cycles}" --dump-framebuffer)"

  local actual
  actual="$(printf '%s\n' "${output}" | extract_framebuffer)"

  if ! diff -u "${expected_file}" <(printf '%s\n' "${actual}"); then
    echo "Framebuffer assertion failed for ${rom}" >&2
    exit 1
  fi

  echo "PASS framebuffer ${rom}"
}

assert_runs() {
  local rom="$1"
  local cycles="$2"

  require_file "roms/${rom}"
  mise run run -- --rom "${rom}" --headless --cycles "${cycles}" >/dev/null
  echo "PASS run ${rom}"
}

assert_framebuffer "1-chip8-logo.ch8" 80 "fixtures/1-chip8-logo.framebuffer.txt"
assert_framebuffer "2-ibm-logo.ch8" 80 "fixtures/2-ibm-logo.framebuffer.txt"
assert_runs "3-corax+.ch8" 1200
assert_runs "4-flags.ch8" 800
assert_runs "5-quirks.ch8" 500
assert_runs "6-keypad.ch8" 500
assert_runs "7-beep.ch8" 500

echo "Integration checks passed"
