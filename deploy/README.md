# Put the platform on a server

One Linux server with SQL Server, the API, the worker and Caddy (T-26). The same scripts run on Windows. The size and the place of the server are the owner's choice (S-02), so nothing here names a company or a price.

The scripts were run on a developer's machine (Windows, SQL Server 2025 Express). **The Linux parts, `Caddyfile` and `services/`, were never run.** Try them on the first server before a real company is on it.

## 1. The server

1. Encrypt the disk when you make the server. SQL Server Express cannot encrypt a database itself (T-03).
2. Set the time zone to UTC. Open ports 80, 443 and SSH only. SQL Server listens on `127.0.0.1`.
3. Install SQL Server 2025 Express, the .NET 10 ASP.NET runtime, PowerShell 7, `sqlcmd`, `age` and Caddy.
4. Run trial 1 (`tests/Trials/ExpressLimit/`) and send the result to the owner (S-02).
5. Make a user `erp`, and the folders `/var/lib/erp/keys` and `/var/lib/erp/seals` for it, with the mode `0700`. Make `/var/lib/erp-backup` for the user `mssql`, with the mode `0700`: for a moment it holds the open backup, before it is encrypted.

## 2. The databases

```powershell
$env:SQLCMDUSER = 'sa'; $env:SQLCMDPASSWORD = Read-Host 'Password'
./deploy/database/create-databases.ps1 -Server 127.0.0.1 -Out ./out
```

It makes the databases and two logins with new passwords. It stops if one of them is there already.

- Move `out/app.env` to `/etc/erp/app.env`: owner `root`, mode `0600`. The API and the worker use it.
- Add the mail server to `app.env`: `Email__Host`, `Email__Port` (587), `Email__Security` (`StartTls`, or `Tls` for port 465), `Email__User`, `Email__Password`, `Email__From` and `Email__FromName`. Without them each email is tried 8 times in about two hours, and then given up. The worker's log says why, without the address.
- Keep `out/migrator.env` off the server between updates. It holds the admin login.

## 3. The programs

```powershell
dotnet publish src/Hosts/Api -c Release -o publish/api
dotnet publish src/Hosts/Worker -c Release -o publish/worker
dotnet publish src/Hosts/Migrator -c Release -o publish/migrator
npm --prefix web ci
npm --prefix web run build
```

1. Copy `api`, `worker` and `deploy` to `/opt/erp`, and `web/dist` to the folder of `ERP_WEB`.
2. Run the Migrator with the values of `migrator.env`. It updates every database, and stops at the first fault.
3. On a new server, run it once more with `--first-admin` ([quickstart](../specs/002-erp-foundation/quickstart.md)). It prints a link. The admin opens it, sets a password, and then a second factor.
4. Copy the files of `services/` to `/etc/systemd/system`, then start `erp-api`, `erp-worker` and the two timers.
5. Give Caddy the values `ERP_DOMAIN` and `ERP_WEB`, and start it with `Caddyfile`. The sites are `admin.<domain>` and `app.<domain>`.

For an update: back up, stop the worker, run the Migrator, then change the programs and start them.

## 4. Backups

1. On another machine, run `age-keygen`. The private key stays there. **Without it no backup can be opened, so keep two copies.**
2. Write `/etc/erp/backup.env` with the names in the head of `backup/backup.ps1`. `ERP_BACKUP_KEY` is the public key. `ERP_BACKUP_COPY` must be a folder on another machine. `ERP_BACKUP_FILES` is `/var/lib/erp/keys,/var/lib/erp/seals`, and `ERP_BACKUP_FOLDER` is `/var/lib/erp-backup`.
3. Start the first one by hand after the API and the worker have run: `systemctl start erp-backup@full`. Then `journalctl -u erp-backup@full` must show a line `files.… saved`. The backup reads the keys and the seals with the right `CAP_DAC_READ_SEARCH`, which only this service has.
4. Each week, on a machine that is not the live server, run `backup/test-restore.ps1`. It restores every database, checks it, and deletes the test copy.

To restore, use `backup/restore.ps1`. It always makes a new database, so the old one stays until you are sure. On **another** server, connect the users to its logins after the restore:

```sql
alter user erp_app with login = Erp_app;
alter user erp_reader with login = Erp_reader;
```

Then point `app.env` to the new database, run the Migrator, and put the files of `files.*.age` back in `/var/lib/erp`, and give them to their user again: `chown -R erp:erp /var/lib/erp`. Without the keys, every person must set the second factor again.
