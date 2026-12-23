# Quickstart: proving that everything is configured

**Setup**: follow "Prepare" in the [002 quickstart](../002-erp-foundation/quickstart.md). It starts the databases, the API, the worker and the web apps, and loads the test data.

**Test data used here**

| Company | Profile | Notes |
|---|---|---|
| فولت | توزيع وجملة | «المبيعات والمناديب» open, 2 sales agents |
| لمسة للتجارة | المتجر الأساسي | new company, data mode «مخفي» |
| ستايل كورنر | المتجر الأساسي | has its own value for ST-063 |

Modules that are not built yet are replaced by a **sample module** in the test kit. It has a feature, a list, a limit, a record and open work, both money and not money.

## Automatic checks

```powershell
dotnet test tests/Configuration.UnitTests
dotnet test tests/Configuration.IntegrationTests
dotnet test tests/ArchitectureTests
npx playwright test --project=settings
```

Expected: all pass. The build also fails on the five cases in C-16.

## Scenarios

| # | Do | Expect | Proves |
|---|---|---|---|
| 1 | Close the sample feature for فولت, with a reason | A list of what stops comes first. After saving, the menu, search, report list, notifications and API of فولت do not have it. لمسة still has it | US1, SC-004 |
| 2 | Open an old link to it as a فولت user | «الخدمة دي مش متاحة في حسابك» and a way back | US1.3 |
| 3 | Open it again | All records are the same as before | US1.4, SC-005 |
| 4 | Close it while a money item is open | Saving is blocked, with a link to the item | FR-014 |
| 5 | Create a profile, preview, put a new company on it, then compare | Zero differences | US2, SC-001 |
| 6 | Edit that profile and choose «الشركات الجديدة بس» | Old companies stay on version 1. A new company gets version 2 | US2.3 |
| 7 | Run E1 to E10 of [settings-resolution.md](contracts/settings-resolution.md) from the screen | The value and «جاية من» match the table | US3 |
| 8 | Two admins open the same setting. The first saves, then the second saves | The second sees who changed it and when, and must look again | Edge Cases |
| 9 | Plan a change for two minutes from now, and stop the worker | The value still changes on time | US7.1, C-04 |
| 10 | Keep a company screen open while an admin changes a value | The screen follows within one minute | FR-056 |
| 11 | Turn ST-016 off for a company in «مخفي» | Blocked, with what to do first. The same from a profile, and with a date | R-01 |
| 12 | Set «ظاهر» in a market with ST-011 off | Blocked: the legal review is missing | FR-078 |
| 13 | Add an item with an empty needed field, then turn it on | Blocked, and the message names the field | FR-062 |
| 14 | Turn off the last active item of a needed list | Blocked with the reason | FR-063 |
| 15 | As the owner of فولت, open the settings | Admin settings show a lock and «بيتحكم فيها مدير المنصة». «اطلب تغيير» reaches the admin | US6 |
| 16 | Change the data mode or a fee | It waits for another admin. The same admin cannot approve it | FR-054 |
| 17 | Restore a company's setup to yesterday | The effect shows first, then the values return, and the log has a new line | FR-053 |
| 18 | Open «اتفرّج كأنك الشركة» | The product shows as the company sees it. No customer data, no saving | FR-057 |
| 19 | Send a test order through the gate in the three modes, for every purpose | The table in settings-resolution §5, with 0 hidden fields shown | SC-008 |

Settings of modules that are not built yet (ST-016, ST-022, ST-063, ST-092) load only in the test data, from the sample module. A live server does not have them until their module ships.

Rows 11 and 19 use a stand-in order here. They run again on real orders in the first slice.

## Measure

| Measure | Pass |
|---|---|
| Read 1 million values in memory | under 0.05 ms each |
| Preview for 1,400 test companies | under 3 s |
| Find and change a setting, 5 people | 60 s or less each (SC-002) |
| Put a new company on a profile | 5 min or less (SC-001) |
