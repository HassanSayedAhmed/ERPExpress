# Contract: what every module registers

**Used by**: every module, 001 to 009. **Owner**: 010. A module that does not register this does not pass the build (FR-090, C-16).

## 1. Declared data

| Part | For each item | Read by |
|---|---|---|
| Module | code, names, one-line purpose, modules it needs, default roles, setup checklist | module catalogue (002 FR-010) |
| Features | key, parent, switch key, needs, level (module, feature, screen, step, field) | access check |
| Settings | the fields of `SettingDefinition` in [data-model.md](../data-model.md) | catalogue |
| Option lists | key, item fields, needed fields, must have an active item, starting items | lists |
| Permissions | code, action, feature | roles (002 FR-024) |
| Menu items and actions | names and search words in AR and EN, route, feature, permission | menus, Ctrl+K |
| Record kinds | code, names, search fields, personal fields, custom fields allowed | search, custom fields, audit, import |
| Notification events | code, names, default receivers and channels, message fields | notification matrix (002 FR-025) |
| Reports and data sources | code, feature | 004 |
| Business events | name, version, fields, money or not | event store (002) |
| API routes | feature and permission on each | access check |
| Jobs | name, feature or «always» | scheduler |

An item with no feature is refused. A few items are marked «always on»: the settings screens of the platform admin, sign-in, the audit log, and the settings that every screen asks for when it opens (`/api/app/config`).

The exact shape is `src/Modules/Configuration/Configuration.Contracts/Manifest/manifest.schema.json`. The build makes it from the code and fails when the two differ.

## 2. Questions a module must answer

| Question | Asked when | Answer |
|---|---|---|
| Impact | before any change that touches its keys (FR-050) | counts: companies, orders in progress, users; names of what stops |
| Open work | before a feature closes (FR-014) | list: kind, count, link, **money or not**. Money items block the closing until they are settled |
| Rules | on every change, on the result (C-11) | broken rule, reason in AR and EN, how to fix it |
| Option use | before an item is archived | how many records use it |
| Config items | when a package is built or applied | see [config-package.md](../../002-erp-foundation/contracts/config-package.md) |

Limits: an answer comes within 2 seconds. A slow module shows «بنحسب…» and saving waits. A module that fails to answer blocks the save. It is never read as "no effect".

## 3. Example: a part of the delivery module (009)

It is cut short to read easily. The names in English, the switches and the starting items are also needed. A complete one is `tests/Kits/ModuleTestKit/SampleModule/settings.json`.

```json
{
  "module": { "code": "delivery", "nameAr": "التوصيل ومناديبي", "needs": ["inventory"] },
  "features": [
    { "key": "delivery", "level": "module", "switch": "module.delivery.enabled" },
    { "key": "delivery.courier_rating", "parent": "delivery", "level": "feature",
      "switch": "delivery.courier_rating" }
  ],
  "settings": [
    { "key": "delivery.max_attempts", "catalogueId": "ST-063", "kind": "limit",
      "default": 3, "range": { "min": 1, "allowUnlimited": true },
      "levels": ["market", "company"], "changeableBy": "admin_account",
      "effectAr": "بعد آخر محاولة، الشحنة ترجع للمتجر.",
      "effectEn": "After the last attempt, the shipment goes back to the store." }
  ],
  "lists": [
    { "key": "delivery.failure_reasons", "catalogueId": "ST-064", "mustHaveActive": true,
      "itemFields": [ { "name": "canRetry", "type": "switch", "needed": true } ] }
  ]
}
```

## 4. Tests every module gets for free

The test kit reads the manifest and runs, for each feature (FR-091):

1. **On**: the menu, search, report, notification and API items work.
2. **Off**: none of them shows. An old link gives «الخدمة دي مش متاحة في حسابك». Another company still has them.
3. **On again**: the data is the same as before.
4. **Shown locked**: the lock and «اطلبها» show, and the data does not.

Until menus, search, reports and notifications are built, the kit checks their items through the answer of the access check, which each of them must ask. The API routes are really called.

For each setting: the default loads, a value outside the range is refused, a person who may not change it is refused, and the value changes the behaviour at the company level.
