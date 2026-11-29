# Narrative interaction completion — 2026-11-29

## Failure and evidence

Fresh session21e03efcd871421e97e6e428b0f6f8f1, map01_lv002, quest
mission_mai_e1m6_q#dd7dhj Processing. Condition6e36e532 requires
interactive20030.is_collected=true. Entity20030 is int_trigger_narrative_uber,
visible/alive, reading_pop_id=text_env_nar_e1m6_1, max_count=1.

At18:58:43,18:58:56 and18:59:37 Kyiv the real client sends84
CsSceneInteractiveEventTrigger(default_empty). Alicia only responds56; no28
property transition, no saved is_collected and no quest completion. The popup
works locally, so opening/reading it does not prove server-side completion.

User Copy Bug Report18:59:43 retained outside Git:
episode-20261129-165943-131-21e03efcd871421e97e6e428b0f6f8f1.zip,
SHA2560A448A915C49951F399C70F5ED1045BFF197FA5E2DD05478ED840E5BFCE21503.
248 retained logical inputs; do not confuse with the previous barrier session.

Original installed asset main/2c661526d5.ab, main.json InteractiveData entry
data_int_trigger_narrative_uber recovered read-only. Typed JSON, original managed
reference tail, decoded template settings and graph retained under
investigation-e1m5/narrative-source/.

Original template facts:

- is_collectable defaults true; is_collected defaults false and is an important
  saved key; max_count defaults -1. Placements override defaults.
- OnUIInteract branches: optional dialog/radio/reading popup, plus local count++.
  IntCountCompare gates the server event. Empty key chooses default_empty;
  keyed reward chooses default_key. This is not a generic panel-close event.
- The client sends the threshold event, not one server request per local read.
  Server must not maintain a second counter and require several more requests.
- OnPropertyChanged(is_collected) runs feedback and NarrativeTriggerInitializer.
  The quest's explicit property condition ties the missing server event to the
  completion state. Original server code itself is not available.

Inventory:114 placements across7 exported scene keys;61 declare max_count1,
39 declare-1,14 use the template default. This does not mean114 completed quests
or114 independently verified client cases.

## Common fix and limits

GameServer.Narrative handles default_empty for the exact narrative template
on any map/ID. Requires a live streamed, collectable target, finite positive
max_count, and no reward key. Already-collected requests remain idempotent.
No actor/map/quest ID exceptions. Ordinary default/unknown events are unaffected.

It publishes is_collected=true through the existing interactive-property path:
update/save world,28 with ClientOperate=false for server-authored state,56 with
the request UpSeq, then normal property/script/objective evaluation and mission
save. The native template callback gets the authoritative property notification.
No forced objective completion, synthetic read-panel callback or retroactive
completion from old logs. After reload the user should interact normally again.

default_key/reward handling, unlock_prts, unlimited-repeat completion and the
entire client template action scheduler are not claimed implemented by this fix.
No guessed reward is granted. Do not turn every default event or popup opening
into is_collected=true; preserve the explicit template/event contract.

## Verification and deployment

The two positive production-handler regressions failed on old code; four guard
cases already passed. After fix all9 NarrativeInteractionTests pass: serialized
real20030 interaction/properties/RPC/save/quest progression, repeat idempotence,
arbitrary ID on a second map with an unrelated quest, wrong events, dead/disabled,
repeatable and keyed targets.190 total tests pass. Inspect build0warnings/errors,
both external smokes and3pinned scenarios pass. Audit/index regenerated.

Original248-input ZIP replay changes event369:28 is_collected first, then the
correlated56 before quest effects.0handler errors. Final quest3578f0 Processing,
next destination conditionc0bb71a9 still incomplete;20030 collected. Local
narrative.scenario.json pins the original ZIP/hash and these desired assertions,
not the old stalled trace. No exact-match claim after intentional behavior change.

Core/App/client DLL and collector unchanged. No gameplay, Hot Reload, GM action
or live save editing by the assistant. Server built; user Hot Reload/reconnect,
then Check again. Physical client progression remains to be confirmed.
