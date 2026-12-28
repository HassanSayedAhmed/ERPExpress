#!/usr/bin/env bash
# Usage: run.sh <server> . Needs a server of its own, such as a LocalDB instance made for the trial.
set -e
cd "$(dirname "$0")"
sql() { env -u SQLCMDUSER -u SQLCMDPASSWORD "${SQLCMD:-sqlcmd}" -C -I -b -W -h -1 -f 65001 -S "$1" -E "${@:2}"; }
S="${1:?server}"
sql "$S" -i schema.sql
sql "$S" -i rules.sql
# Two orders at once: 8 sessions fight for 100 pieces, and for one charge key.
sql "$S" -d ErpTrial_Slice -i race-setup.sql
for i in 1 2 3 4 5 6 7 8; do sql "$S" -d ErpTrial_Slice -i race.sql >/dev/null & done; wait
sql "$S" -d ErpTrial_Slice -i race-check.sql
sql "$S" -d ErpTrial_Slice -i volume.sql
