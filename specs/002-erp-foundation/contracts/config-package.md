# Contract: configuration package

**Used by**: sandbox to production, import and export of a setup, industry templates. **Choices**: T-15, T-21 in [research.md](../research.md).

## 1. File

A JSON file. The same shape is stored in `ConfigPackage.Content`.

```json
{
  "format": 1,
  "name": "إعداد المشتريات",
  "source": { "kind": "sandbox", "company": "lamsa", "takenAt": "2027-01-10T09:00:00Z" },
  "productVersion": "1.4.0",
  "items": [
    {
      "type": "custom_field",
      "key": "vendor.commercial_registry",
      "change": "added",
      "body": { "recordKind": "vendor", "fieldType": "text",
                "names": { "ar": "رقم السجل التجاري", "en": "Commercial registry" } },
      "baseHash": null,
      "bodyHash": "sha256:…",
      "author": "سارة", "at": "2027-01-10T08:41:00Z"
    },
    {
      "type": "setting",
      "key": "delivery.max_attempts",
      "scope": { "level": "company" },
      "change": "changed",
      "body": { "value": 5 },
      "baseHash": "sha256:…", "bodyHash": "sha256:…",
      "author": "سارة", "at": "2027-01-10T08:50:00Z"
    }
  ],
  "leftOut": [ { "type": "setting", "key": "wallet.grace_limit", "reason": "admin_only" } ],
  "contentHash": "sha256:…"
}
```

- `key` is stable and readable. Ids are never used, because they differ between companies.
- A link to a branch, warehouse or role uses its code or key.
- A package never holds: customer data, users, passwords, connection secrets, document counters, or opening balances.

## 2. What can be in it

Every type registers five operations. Without them the type cannot ship.

| Operation | Does |
|---|---|
| List | all items of this type in a company, with key, body and hash |
| Check | the body is valid here: links exist, needed services are on, the author may change it |
| Compare | a readable difference for a person, not raw JSON |
| Apply | writes a new version inside the given transaction |
| Used by | records that use the item, to choose archive instead of remove |

Types in this build: `legal_entity`, `branch`, `warehouse`, `setting`, `option`, `label`, `custom_field`, `form_layout`, `number_series`, `workflow`, `role`, `notification_rule`, `notification_template`, `role_home`. Each later feature adds its own.

Apply order: structure → lists and settings → fields → layouts → roles → workflows → numbering → notifications → homes. A removed item is archived.

## 3. Who may put what in

| Setting owner | In the package | |
|---|---|---|
| «الأدمن بس» | left out | listed as «محتاجة الأدمن»; the admin changes it by the rules of 010 |
| «الأدمن والمنفّذ» | yes | the implementer's grant must be valid |
| «الأدمن والحساب» | yes | this is the implementer's **only** way to change it: prepared in the sandbox, and moved with the owner's approval (S-03, founder decision) |

The check runs twice: when the package is sent, and again when it is applied.

## 4. Conflicts

For each item, three states: **base** (production when the sandbox was last refreshed), **production now**, **sandbox**.

| Production changed? | Sandbox changed? | Result |
|---|---|---|
| no | yes | goes in |
| yes | no | nothing to do; the sandbox is behind |
| yes, the same way | yes | nothing to do |
| yes, differently | yes | **conflict**: a person chooses. The package cannot be sent before that |

## 5. Applying

1. Take a lock on the company's setup. A second promotion waits, then checks again.
2. Compare `contentHash` with the approved one. Different → stop, «محتاج موافقة جديدة».
3. Check every item again, and run the 010 rules (R-01 to R-06 and the modules' rules) on the result.
4. Apply all items, write the audit lines, and raise the company's settings version. **One transaction.**
5. If anything fails, nothing is changed. The package becomes `failed` and names the item and the reason.

Orders and documents already made keep their versions.

## 6. Sandbox rules

- It has the same profile and business type as the company. When the platform admin changes a value of the company, the sandbox gets it in the same transaction, so both follow one contract.
- «حدّث بيئة التجربة» copies production's setup again and sets a new base. Changes not sent yet are listed first.
- It holds masked sample data. A full copy of the company's data is made only on request, and is masked before it is written (FR-033).
- Nothing leaves it: no message, no connection call, no real wallet line.

## 7. Industry templates

A template is a package from the platform, tied to a business type version (C-05). It is applied to the sandbox, after a list «هيتضاف إيه». Items that already exist show as conflicts. A template that needs a service that is not built yet (for example a chart of accounts before 005) keeps those items as "waiting", and they are offered when the service ships.
