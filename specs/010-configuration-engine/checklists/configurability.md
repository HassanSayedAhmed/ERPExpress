# Configurability Checklist: Everything Is Configured

**Purpose**: Release gate for every new spec, design round and feature. It tests that the requirements leave nothing fixed that a client could want differently (constitution XVI).
**Created**: 2026-12-22
**Feature**: [spec.md](../spec.md)

**Note**: The reviewer copies this list for each new spec or round and ticks the items. `[x]` means the requirement is written well, not that it is built. `/speckit-implement` reads the state and does not change it.

## Requirement Completeness

- [ ] CHK001 - Is every new feature, screen, step and optional field listed as something that can be opened and closed? [Completeness, Spec §FR-001, §FR-010]
- [ ] CHK002 - Does every new number, limit and list have a row in the settings catalogue? [Completeness, Spec §FR-003]
- [ ] CHK003 - Is a default written for every new setting? [Completeness, Spec §FR-002]
- [ ] CHK004 - Is it written which levels each setting can be set at? [Completeness, Spec §FR-020]
- [ ] CHK005 - Is it written who may change each setting? [Completeness, Spec §FR-040]
- [ ] CHK006 - Can the admin add an item to every new list, and are the item's required parts defined? [Completeness, Spec §FR-060, §FR-062]
- [ ] CHK007 - Is «من غير حد» defined for every new limit? [Completeness, Spec §US3]

## Requirement Clarity

- [ ] CHK008 - Does each setting have a one-sentence effect that a non-technical person understands? [Clarity, Spec §FR-002]
- [ ] CHK009 - Are sample numbers marked as examples or defaults? [Clarity, Spec §FR-003]
- [ ] CHK010 - Is it clear where the value in force comes from when several levels have one? [Clarity, Spec §FR-022]

## Requirement Consistency

- [ ] CHK011 - Are the only rules without a switch the four in the constitution? [Consistency, Spec §FR-080]
- [ ] CHK012 - Do the requirements avoid any rule written for one named client? [Consistency, Spec §FR-093]
- [ ] CHK013 - Do screens that show customer data describe all three modes in the same way? [Consistency, Spec §FR-071]
- [ ] CHK014 - Do the fee rules hold in every mode, contract and channel? [Consistency, Spec §FR-034, §FR-072]

## Scenario and Edge Case Coverage

- [ ] CHK015 - Is it defined what users see when the feature is closed, on every screen and app? [Coverage, Spec §FR-011, §FR-013]
- [ ] CHK016 - Is it defined what happens to open work and data when the feature is closed, and when it is opened again? [Coverage, Spec §FR-012, §FR-014, §FR-015]
- [ ] CHK017 - Are the features that depend on this one, and the ones it depends on, listed? [Coverage, Spec §FR-014]
- [ ] CHK018 - Is the behaviour for offline apps defined when a setting changes? [Edge Case, Spec §FR-056]
- [ ] CHK019 - Is it defined what happens to a used item that is removed, and to the last active item? [Edge Case, Spec §FR-063]

## Acceptance Criteria Quality

- [ ] CHK020 - Are there acceptance criteria for the feature opened, closed, and opened again? [Measurability, Spec §FR-091]
- [ ] CHK021 - Is a history record required for every change, with reason, old value and new value? [Measurability, Spec §FR-052]

## Dependencies & Assumptions

- [ ] CHK022 - Are market laws that limit a setting written down, with who confirmed them? [Assumption, Spec §FR-078]

## Notes

- A failed item goes back to the author before the design round or the plan starts.
