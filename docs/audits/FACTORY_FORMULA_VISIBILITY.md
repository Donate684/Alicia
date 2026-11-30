# RESTORED: factory recipe reference visibility — 2026-11-30

Scope: global reference-list synchronization for all known recipe-bearing building
families used by original FactoryUtils.getBuildingCrafts and getItemCrafts.
This restores formula display, not all AIC production systems.

Report `episode-20261130-090107-474-4450bb985dda42e9b2da104407feacdf.zip`, SHA256
`7671797F3F0ED78F83AE5D9B37D446FA8823E0F9C418846BB0D23C03D473556B`.
Actual200 at11:00:30.198 supplies only manual/workshop Visible IDs; machine recipe
IDs are absent. Screenshot shows empty Shredding Unit Formulas during guide.
FormulaCtrl._ShowFormula calls FactoryUtils.getBuildingCrafts; its MachineCrafter
branch iterates the authored craftList and filters IsFormulaVisible(craftId).
Thus functioning server production does not imply a populated client reference list.

Common BuildFactorySyncPacket now includes all original IDs from manualCraftData
(16), workshopCraftData (22), machineCraftData (60), manufactCraftData (4), distinct
and deterministically sorted. Manufacture IDs are read directly from the original
table for reference display only. Every machine uses its own original craftList;
there is no building-name allowlist. Inventory item recipe references share this
visibility predicate too. All original assets remain unchanged.

Unlocked formulas, blueprint ownership and building/technology access are unchanged.
Visible is a recipe-reference projection, not proof that every recipe may execute.
Manufacture queues remain unimplemented; full technology restrictions remain a
separate restoration task. Power-station fuel and miner reference rows use original
inventory discovery predicates, not FormulaMan.Visible; this change does not fake
discovery or add recipes to buildings that do not have them. Processor-specific
recipe/upgrade UI remains separate from getBuildingCrafts.

FactoryFormulaVisibilityTests checks serialized200 visibility of every authored
machine craft and every member of all four recipe collections, no duplicate IDs,
unchanged Unlocked (including locked component building/manufacture), save/reload.
Final tests/checks and actual client confirmation are recorded in VALIDATION.md
and CONTINUE_STORY.md. Server-only: user Hot Reload/reconnect/open Formulas.
