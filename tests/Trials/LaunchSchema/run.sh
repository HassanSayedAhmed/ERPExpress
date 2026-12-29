#!/usr/bin/env bash
# Usage: run.sh <server> . Needs a server of its own, such as a LocalDB instance made for the trial.
# It drops and makes the database ErpTrial_Launch only.
set -e
cd "$(dirname "$0")"
sql() { env -u SQLCMDUSER -u SQLCMDPASSWORD "${SQLCMD:-sqlcmd}" -C -I -b -W -h -1 -f 65001 -S "$1" -E "${@:2}"; }
S="${1:?server}"
# The tables of 013 first, in a database of this trial, then the new ones on top.
base="$(mktemp -d)"; sed 's/ErpTrial_Slice/ErpTrial_Launch/g' ../SliceSchema/schema.sql > "$base/schema.sql"
sql "$S" -i "$(cygpath -w "$base/schema.sql" 2>/dev/null || echo "$base/schema.sql")"
sql "$S" -d ErpTrial_Launch -i schema.sql
sql "$S" -d ErpTrial_Launch -i rules.sql
# At once: 100 shoppers for a code with 50 uses, 20 stores for one link, and 8 writers while the company moves.
sql "$S" -d ErpTrial_Launch -i race-setup.sql
for i in $(seq 1 20); do sql "$S" -d ErpTrial_Launch -v n=$i -i race.sql & done; wait
for i in 1 2 3 4 5 6 7 8; do sql "$S" -d ErpTrial_Launch -v n=$i -i move-writer.sql & done
sql "$S" -d ErpTrial_Launch -i move.sql; wait
sql "$S" -d ErpTrial_Launch -i race-check.sql
