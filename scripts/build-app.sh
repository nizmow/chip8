#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "${ROOT_DIR}"

if [[ $# -lt 1 ]]; then
  echo "Usage: bash scripts/build-app.sh <source.8o|name>" >&2
  exit 1
fi

input="$1"
if [[ -f "${input}" ]]; then
  source_path="${input}"
elif [[ -f "apps/${input}.8o" ]]; then
  source_path="apps/${input}.8o"
elif [[ -f "apps/${input}" ]]; then
  source_path="apps/${input}"
else
  echo "Source file not found: ${input}" >&2
  echo "Looked for:" >&2
  echo "  ${input}" >&2
  echo "  apps/${input}.8o" >&2
  echo "  apps/${input}" >&2
  exit 1
fi

mkdir -p roms

base_name="$(basename "${source_path}")"
rom_name="${base_name%.8o}.ch8"
output_path="roms/${rom_name}"

octo "${source_path}" "${output_path}"
echo "Assembled ${source_path} -> ${output_path}"
