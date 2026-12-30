#!/usr/bin/env bash
# Prove that text moved out of one Markdown file lost nothing on the way, and write the ledger of where it went:
# each sentence and table cell of the old file found in none of the new is named, and each moved sentence that
# points at a neighbour it no longer has is listed.
# Thin wrapper: the work is done by the portable .NET file-based app beside this script.
set -eu
cd "$(dirname "$0")/.."
exec dotnet run scripts/moved-text.cs -- "$@"
