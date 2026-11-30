# Factory pickup and item quests — 2026-11-30

Report `episode-20261130-083801-112-59b041f1e345426ba28927cdddaac87f.zip`, SHA256
`5ABF7E115B203B480F42E55C98B4815A22A7FDD84B99FCF34ED63D37F53FF235`.
Dump 10:38:01 +02:00, session127.0.0.1:56712, map01_lv001.
Active quest d0d81i/22d9bc2f requires PlayerHasItemInItemBag/item_crystal_shell,
target5, CompareOp3. Final checkpoint BagGrids[0] already contains6. Actual packet
101 at10:37:37.735 confirms6 in the physical bag; quest remains0. This is not a
depot count or a request to credit output remaining inside a machine.

HandleFactoryMachineTransferAsync and HandleFactoryBeltPickupAsync persisted and
published bag changes but omitted item-quest evaluation. Both now call the existing
EvaluateAndNotifyItemConditionsAsync after the successful operation reply. This
also preserves the shared blueprint synchronization and mission save lifecycle.
Rejected/failed-save transfers and receipt retries do not regrant items or advance
from a nonexistent transfer. Mere production still does not count as bag possession.
Scene load already invokes the same evaluator, so a reconnect sees the six existing
items without rebuilding machines or producing more material. No save edits or
quest skips, Core changes, or source-table changes.

FactoryItemQuestTests uses real dispatch and the unchanged authored quest for both
machine extraction (4+2) and belt pickup (4+1). It asserts rejection leaves count/
quest intact, actual pickup advances only after reply, mission successor d0d82g
persists, inventory count persists, and retry does not duplicate. Initial fixture
mistakes used an incorrect belt enum and expected completed quests retained in the
current-quest save; corrected to the protocol enum and real successor assertion.
Final checks and client confirmation status: VALIDATION.md/CONTINUE_STORY.md.
