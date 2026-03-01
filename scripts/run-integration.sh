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

build_app() {
  local source="$1"
  mise run app-build -- "${source}" >/dev/null
}

extract_framebuffer() {
  awk '
    /^Framebuffer:$/ {capture=1; next}
    capture {print}
  '
}

extract_state() {
  awk '
    /^State:$/ {capture=1; next}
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

assert_state() {
  local rom="$1"
  local cycles="$2"
  local expected_file="$3"

  require_file "roms/${rom}"
  require_file "${expected_file}"

  local output
  output="$(mise run run -- --rom "${rom}" --headless --cycles "${cycles}" --dump-state)"

  local actual
  actual="$(printf '%s\n' "${output}" | extract_state)"

  if ! diff -u "${expected_file}" <(printf '%s\n' "${actual}"); then
    echo "State assertion failed for ${rom}" >&2
    exit 1
  fi

  echo "PASS state ${rom}"
}

assert_framebuffer_with_script() {
  local rom="$1"
  local frames="$2"
  local script="$3"
  local expected_file="$4"

  require_file "roms/${rom}"
  require_file "${script}"
  require_file "${expected_file}"

  local output
  output="$(mise run run -- --rom "${rom}" --headless --frames "${frames}" --script "${script}" --dump-framebuffer)"

  local actual
  actual="$(printf '%s\n' "${output}" | extract_framebuffer)"

  if ! diff -u "${expected_file}" <(printf '%s\n' "${actual}"); then
    echo "Scripted framebuffer assertion failed for ${rom}" >&2
    exit 1
  fi

  echo "PASS scripted framebuffer ${rom}"
}

assert_framebuffer "1-chip8-logo.ch8" 80 "fixtures/1-chip8-logo.framebuffer.txt"
assert_framebuffer "2-ibm-logo.ch8" 80 "fixtures/2-ibm-logo.framebuffer.txt"
assert_framebuffer_with_script "6-keypad.ch8" 120 "scripts/keypad-tap-5.json" "fixtures/6-keypad.tap-5.framebuffer.txt"
build_app "movable_sprite"
assert_framebuffer_with_script "movable_sprite.ch8" 30 "scripts/movable-sprite-right.json" "fixtures/movable_sprite.right.framebuffer.txt"
build_app "menu_wait_key"
assert_framebuffer_with_script "menu_wait_key.ch8" 20 "scripts/menu-wait-key-1.json" "fixtures/menu_wait_key.1.framebuffer.txt"
assert_state "3-corax+.ch8" 1200 "fixtures/3-corax+.state.txt"
assert_state "4-flags.ch8" 800 "fixtures/4-flags.state.txt"
assert_runs "5-quirks.ch8" 500
assert_runs "7-beep.ch8" 500

echo "Integration checks passed"
