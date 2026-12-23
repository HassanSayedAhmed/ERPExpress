# Quickstart: proving that the foundation works

A guide to check 002 and 010 after the build. **There is no code yet**: the commands and project names below are the target the build must reach.

## Prepare

Needs: .NET 10 SDK, Node.js LTS, SQL Server 2025 (Express or Developer), PowerShell. Docker is not needed.

```powershell
dotnet tool restore
```
```powershell
dotnet run --project src/Hosts/Migrator -- --reset --seed test
```
```powershell
dotnet run --project src/Hosts/Api
```
```powershell
dotnet run --project src/Hosts/Worker
```
```powershell
npm --prefix web run start:all
```

- `Migrator` makes **three** databases on the local server: platform store, shared company store, and one dedicated. They are separate on purpose (T-04).
- `--seed test` loads the shared sample data: فولت (shared), ستايل كورنر (dedicated), and the platform's own company. It writes test users and their passwords to a local file that is not in git.
- Emails go to a local folder.
- A new live server uses `--first-admin` in place of `--reset --seed test`.

## Automatic checks

```powershell
dotnet test
```
```powershell
npm --prefix web run e2e
```

Expected: all pass, also in English and left to right.

## Scenarios

| # | Do | Expect | Proves |
|---|---|---|---|
| 1 | Create «لمسة للتجارة» in مصر, EGP, with «المتجر الإلكتروني» and «الحسابات» | «لسه بيجهّز», a sandbox, an invitation. The owner sees those two services and the free ones | US1.1 |
| 2 | Stop the server in the middle of step 1, start it, send the same request | One company, complete | T-04 |
| 3 | As فولت, ask for a ستايل كورنر record by id, in the API and in the database with the app's user | Not found, and no rows | T-05 |
| 4 | Search «أمر شراء» in a company without purchasing, then set it to «تبان ومقفولة» | First the empty result, then the lock with «اطلبها» | US1.2 |
| 5 | Add «فرع المعادي» and «مخزن المعادي», then mark the branch as a sales point | Both show in every picker and filter. There is still one branch and one warehouse | US3.1, 008 FR-030 |
| 6 | Sign in as «محاسب الفرع» of that branch | Only that branch's records. Saving to another branch is refused | US3.2 |
| 7 | Hide a field from a role | It is gone from form, list, export and API | US3.3 |
| 8 | Add a second storefront linked to «فرع الإسكندرية» | Its own link, status and order numbers. Same wallet. The picker appears | US3.4 |
| 9 | Give «تامر» the delivery role as well | Same record, same sign-in, same custody key | US3.5 |
| 10 | In the sandbox: a field on the branch and a workflow over 50,000 ج.م. Compare, send, approve as the owner | Production has both, in one step, and the audit log shows it | US2 |
| 11 | The same, with one item made to fail | Nothing changed. The report names the item | SC-005 |
| 12 | Change the same item in production and in the sandbox | A conflict that a person must choose | config-package §4 |
| 13 | Put an admin-only setting in the package | Left out: «محتاجة الأدمن» | FR-033 |
| 13a | As the implementer, change a role in the sandbox, then try the same directly in production with production access | The sandbox saves it, and it moves with the owner's approval. Production refuses it | S-03 |
| 14 | Send a stand-in document of 72,000 for approval, then publish a new workflow | The document waits, is locked, and keeps the old workflow | US5.1, US2.4 |
| 15 | Reject without a reason, then with one | Refused, then the requester sees the reason and can send again | US5.2 |
| 16 | Set a delegation for 5 days | The request goes to the other person: «بالنيابة عن» | US5.3 |
| 17 | Change a customer's phone on a stand-in record, then read the audit line and the raw table | «بيانات عميل · اتغيّرت» and a reference. No name, phone or address anywhere in the log | FR-027, SC-006 |
| 18 | Write a reason with a phone number in it | Refused, with why | T-14 |
| 19 | Try to change or delete an audit line with the app's database user | Refused by the database | T-13 |
| 20 | End an implementer's access while their console is open | The session closes. The audit log stays | Edge Cases |
| 21 | Two people save the same record | The second sees «اتعدّل من … · اعرض الفرق» | Edge Cases |
| 22 | Two saves take a number at the same moment; one fails | No repeat, and no number lost | FR-022 |
| 23 | Import 1,000 agents with 12 wrong rows, dry run first | 12 clear errors, nothing saved, then 988 saved | FR-034 |
| 24 | Enable a service on the 16th of a 30-day month. On the 1st, run the monthly charge twice | One line for each service, for the month that ended. The new one has 15 days, as its estimate said | FR-011, FR-011a |
| 25 | Run it with a balance that covers one service of two | One paid, the other «موقوف لعدم الرصيد» and read only. A top-up opens it | FR-011b |
| 25a | Leave a service unpaid for a whole month, then run the next charge (ST-176 at its default) | No line for the stopped month. The old line stays unpaid. A top-up pays it and opens the service | FR-011b, ST-176 |
| 25b | The same with ST-176 = «تتحسب», then top up for one month only, then for the rest | Two unpaid lines, the second for the full month. The first top-up pays the oldest and the service stays read only. The second opens it | FR-011b, ST-176 |
| 26 | Restore last night's backup on another machine | It opens, and the last log copy is 15 minutes old or less | T-26 |

| 27 | On an empty server, run the Migrator with `--first-admin`, then open the admin app | The platform's own company, the market مصر and its default profile are there. The admin sets a password and a second factor first | FR-004 |
| 28 | Forget the password: ask for a code, use it, then use it again | A new password, the second use refused, and the old sessions closed. An unknown account gets the same answer | FR-008 |
| 29 | As the owner, export all the data. Then the same in a closed company, and as an implementer | One file for each kind, with no hidden customer data. It also works in the closed company. The implementer is refused | FR-007, FR-003 |

Settings scenarios are in the [010 quickstart](../010-configuration-engine/quickstart.md).

## Checks with people

| Measure | Pass |
|---|---|
| First-time user finishes the main task of the role | 3 minutes or less, 5 users for each role (SC-003) |
| Frequent actions from the home or Ctrl+K | 95% in 2 clicks or less (SC-004) |
| An implementer takes a company from a template to ready | 2 working days or less (SC-001). Full check after 005 and 006 |
