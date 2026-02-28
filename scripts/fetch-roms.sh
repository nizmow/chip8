#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
ROMS_DIR="${ROOT_DIR}/roms"
BASE_URL="https://raw.githubusercontent.com/Timendus/chip8-test-suite/main/bin"

mkdir -p "${ROMS_DIR}"

roms=(
  "1-chip8-logo.ch8"
  "2-ibm-logo.ch8"
  "3-corax+.ch8"
  "4-flags.ch8"
  "5-quirks.ch8"
  "6-keypad.ch8"
  "7-beep.ch8"
  "8-scrolling.ch8"
)

for rom in "${roms[@]}"; do
  echo "Fetching ${rom}"
  curl --fail --location --silent --show-error \
    "${BASE_URL}/${rom}" \
    --output "${ROMS_DIR}/${rom}"
done

echo "Fetched ${#roms[@]} ROM(s) into ${ROMS_DIR}"
