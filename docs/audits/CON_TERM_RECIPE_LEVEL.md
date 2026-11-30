# CON-Term blank recipe panel — 2026-11-30

User confirms beacon placement and workshop panel opening; screenshot shows empty
categories and prefab ore99 placeholders, reference Alpha video shows Refining/
Shredding recipes. Report005122/sessione5a75d8b88264a28a0ec092605da9d2a SHA256
DC84EC9DF2A6ABF55AF31CD3B586163B4D1D8DAEB25623CC57B78D820A6EB314.
Original log02:50:57.351 outgoing210 identifies test01/node13/sp_workshop_1 but
omits BuildingLevel (protobuf default0). Inventory already has furnance_1 and
grinder_1 unlocked. No missing-blueprint/ingredient grant is established.

Original FacWorkshopCtrl._InitCraftsData filters IsCraftUnlocked, usableLevel<=
workshop.level and allowed recipe groups. All exported workshop recipes have
usableLevel1. With level0 every group is empty; FacCraftList initialization raises
nil access at line141, exactly as captured in Player.log. Remaining ore99 widgets
are uninitialized prefab content, not actual recipe data sent by Alicia.

Retained original factory-repair-source/placement-evidence.json shows bundled
factory_state_3/sp_workshop_1.upgradeState.currentLevel1. Shared FactoryWorkshop
projection now supplies level1 for login snapshot, placement add and removal.
No persisted node moves, item grants, tech unlocks or quest completion. No Core
change; installed workshop updates on reconnect. Upgrade systems remain separate.

FactoryProvisionsTests placement regression now asserts actual210 level1, same
login value, first two recipes default-unlocked/admitted by level, and another
locked recipe still absent. An initial extra assertion incorrectly assumed later
recipes have higher usableLevel; table inspection showed all1, so it was replaced
with a real locked-recipe exclusion check. Full final verification is recorded in
VALIDATION.md/CONTINUE_STORY.md. User HotReload/reconnect/open same terminal;
actual recipe UI/crafting tutorial confirmation remains pending.
