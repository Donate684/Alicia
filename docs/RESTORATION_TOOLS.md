# Restoration diagnostics and regression workflow

Use this runbook to capture a client repro, replay the server inputs, and turn verified behavior into a regression. See [validation and deployment](audits/VALIDATION.md) for the checks that apply to each change.

## Record a failure

After the user enters the game, use Alicia's **Diagnostics** menu or session GM commands:

```text
diag status
diag start
diag stop
diag export
diag export-current
```

Start immediately before reproducing a problem; Stop freezes that episode. Export exports the frozen episode if present, otherwise the active window. Repeated Stop preserves the frozen episode. Background recording continues after Stop; export-current always exports that rolling window. Start replaces the previous episode. Re-authentication and external save restoration invalidate the previous window explicitly. Capture is memory-only until export; stopping the server or Hot Reload loses unexported events.

Automatic capture keeps up to eight 32-command checkpoint segments / 16 MiB. Explicit recording keeps up to 64 segments / 64 MiB. Old whole segments are evicted, preserving the starting checkpoint of the retained events. A stopped episode is retained separately while the smaller rolling window continues. Oversized segments are discarded and truncation is reported; this is bounded capture, not an unlimited history. No periodic timer events are synthesized.

Archives are saved under `%APPDATA%/Alicia/diagnostics/`. Copy Bug Report exports the current window and includes its path, plus a fresh state dump when available. The clipboard text is not the ZIP itself. Bundle contents:

- Versioned manifest, logical session ID / UID, assembly MVID fingerprint, exported-asset SHA256 values and attachment integrity hashes.
- Initial checkpoints per segment, authenticated logical inputs including movement, ordered output frames, command time/random seed, script traces, handler outcomes and before/after state changes.
- Final checkpoint, state dump, English episode report and bounded server/client log tails. Login inputs are excluded; attached logs can contain other sessions and should be reviewed before sharing.

For a frozen episode, final-state.json is its frozen endpoint; state-dump.json and attached log tails describe export time and may be later. The episode report uses the checkpoint endpoint. Capture faults are reported and disable capture without preventing the underlying game handler.

## Offline CLI

Run from the repository root. Build `tools/Alicia.Inspect/Alicia.Inspect.csproj` first with `dotnet build tools/Alicia.Inspect -c Debug`. The examples below abbreviate the command prefix as `inspect`:

```powershell
dotnet run --project tools/Alicia.Inspect -c Debug --no-build -- <arguments>
```

```text
recording inspect <episode.zip>
recording report <episode.zip> --output <directory>
replay <episode.zip> --output <directory>
index <directory>
explain quest mission_mai_e1m4_q#15 --recording <episode.zip> --output <directory>
explain entity map01_lv001 70576 --output <directory>
explain script map01_lv001 5 --output <directory>
```

Replay uses the same production command handlers, an offline server instance, in-memory output transport and a unique temporary save directory. It does not connect to the live server or restore the player's saves. Checkpoints include private mission/script runtime, AOI, character state, guides, interactive properties and pending teleports. Login/merge envelopes are not replay inputs: authenticated merge children are captured once in order. Safe session GM mutations are supported; external backup operations are rejected.

Each command uses its captured time and seeded random scope. Output frames and complete server-state hashes are compared; the first differing packets and available field paths are reported in replay-result.json and EPISODE_REPORT.md. Assets must match unless the explicit `--allow-assets` experiment option is supplied. Engine changes are reported and allowed so a fix can be compared. Session-local capture cannot promise exact reproduction of concurrent sessions interleaving global counters. Client physics, rendering, UI and callback generation are outside replay. It is possible to reproduce a bug exactly.

The dependency index contains original payloads, source hashes and bidirectional links across quests, conditions, scripts, entities, dialog actor candidates, guides, items, rewards and formulas. Explicit cross-map teleport targets are linked. Scene-local inferred references are labelled; unresolved references are investigation candidates, not proof of corrupt extraction. Explain separates exported facts, recorded facts, approximations and unknowns. Static indexes alone do not establish live visibility or quest completion.

## Partial recompilation for unresolved client behavior

Start by reading the original client graph or native code. Identify the triggering event, branch conditions, state reads and writes, and awaited callback or server response. Correlate those with the live trace to establish the branch and values observed in the failing session. Stop at that evidence when it explains the failure.

Use partial recompilation for a narrow question that still needs an execution test. Record the exact client build, routine, inputs, and dependencies. Translate the smallest relevant routine and compare it offline against the original instructions on the same inputs. Cover branches and boundary values relevant to the failure. Report the tested scope and any unverified runtime paths.

Use the recovered behavior to fix Alicia when the server diverges from the client contract. Verify the fix with a recorded scenario or a focused regression. A client change is appropriate when evidence places the defect in the client and the server cannot correct it through the normal contract. Keep temporary client probes out of the shipped patch after the experiment.

Client code can establish how the client interprets a response. Rules that only ran on the original server need separate evidence and remain unknown until it is available.

The camp gates are the reference example. The original `OnElectricSignal` graph already animated the gate. Alicia was writing `is_opened` early enough to skip that animation. The fix leaves the animation to the original graph and synchronizes server state separately. The temporary live comparison hook was removed after verification. The [offline IntCompare experiment](../subprojects/Alicia.ClientPatch/experiments/intcompare/README.md) remains reproducible from the captured routine.

## Scenarios and reference traces

```text
scenario create <episode.zip> <name.scenario.json> --label <description>
scenario run <name.scenario.json>
scenario suite tests/Scenarios
reference from-recording <episode.zip> <trace.json> --provenance <description>
reference import <external-trace.json> <validated-trace.json>
reference compare <reference.json> <episode.zip-or-trace.json> --semantic --output <result.json>
resources from-index <inventory.json>
resources verify <inventory.json> --root <export-directory> --output <result.json>
```

Scenarios pin a bundle hash and final scene, quest states, minimum bag contents and required outgoing commands. ExpectedStatePointers adds arbitrary JSON Pointer assertions against the final checkpoint; values are JSON encoded strings (for example `"/World/SceneName": "\"map01_lv002\""`). RequireExactReplay defaults to true. For intentional fixes set it false and specify desired postconditions; do not regenerate a failing baseline just to make a test green. Empty scenario suites fail. CLI exit codes are 0 success, 1 mismatch/assertion failure, 2 invalid input.

ExpectedFirstOutgoingCommands maps an input command ID to its required first output for every matching event, and fails when the input is absent. Example: `"ExpectedFirstOutgoingCommands": { "341": 131 }` requires ScFinishDialog before effects of each recorded CsFinishDialog. This checks server lifecycle ordering; it does not emulate the client's UI.

Neutral reference format v1 requires Provenance, Scope and Packets of Direction (`IN`/`OUT`) plus FrameBase64 containing complete framed bytes. Alicia-derived traces are explicitly labelled reconstructed evidence. Exact comparison preserves all bytes. Limited semantic comparison ignores only header sequence and ServerTime/Tms/ServerTs; entity IDs, transforms, item counts, packet order and other fields remain significant. A trace from Alicia is not an original-server reference.

Resource inventory v1 requires Provenance, BuildId and Resources containing Id, ExportPath, Sha256 and Dependencies. Verification checks declared files/hashes/dependency IDs/duplicates and prevents paths outside the chosen root. From-index inventories the exports available here; it cannot prove that the original client extraction is complete. Importing a trustworthy original inventory or reference capture remains external work.

## Source audits

- Run `node tools/Alicia.Inspect/Audit-EntityOwnership.cjs assets docs/audits/entity-ownership` to rebuild the all-map ownership audit. Review [barrier ownership](audits/BARRIER_OWNERSHIP.md) before changing visibility.
- The [mission entry](audits/MISSION_ENTRY_OWNERSHIP.md) and [automatic acceptance](audits/SIDE_MISSION_ACCEPTANCE.md) audits document regeneration and evidence requirements for restoring quest routes.
- Run `inspect npc-audit <scene|all> [--recording episode.zip] [--output directory]` to compare NPC graph ownership, recorded visits and outgoing packets. See [NPC script analysis](audits/NPC_SCRIPT_ANALYSIS.md) and [population fallback rules](audits/RECONSTRUCTED_POPULATION.md).
- Run `inspect index docs/audits/restoration` to regenerate the restoration inventory, capability data and Markdown report. The inventory includes payloads, dependency links and source hashes.

## Проверка населения в точке карты

Команда `npc-lifecycle` с `--near` печатает исходные размещения по дистанции.
Для каждой записи показывает ID, шаблон, файл сцены, владельца видимости и
доступные признаки диалога. Радиус по умолчанию 40 м. Координаты берутся из
`sessions[].position` в `/debug/state` или из записи эпизода.

```powershell
dotnet run --project tools/Alicia.Inspect -- npc-lifecycle map01_lv005 --near 440.771,86.905,347.169 --radius 30
```

Для жалобы на пропавшего NPC команда `live` сравнивает исходный список со
всеми размещениями в загруженной сцене, включая скрытые и дальние. В отчёте
видны активные квесты, причина решения сервера и последние запросы на показ
или скрытие. Необязательный `--radius` считает расстояние до текущего
положения NPC, учитывая сюжетное перемещение. Команда читает данные и не
меняет состояние игры.

```powershell
dotnet tools/Alicia.Inspect/bin/Debug/net11.0/Alicia.Inspect.dll npc-lifecycle live
dotnet tools/Alicia.Inspect/bin/Debug/net11.0/Alicia.Inspect.dll npc-lifecycle live --snapshot "$env:APPDATA/Alicia/logs/state_dump.json" --radius 40
```

- `missing-from-runtime-data` — исходное размещение отсутствует в загруженных данных.
- `eligible-not-streamed` — сервер разрешает показ, NPC попадает в зону
  загрузки, но на момент снимка отсутствует в списке видимых объектов сервера.
- `show-rule-unresolved` — размещение скрыто по умолчанию, достаточного
  подтверждения момента показа пока нет.
- `withheld` — сервер удерживает NPC скрытым. Точную причину показывает
  следующая строка, в том числе для явно скрытых и завершивших сюжетную фазу.
- `streamed` — NPC числится в списке видимых объектов сервера. Для жалобы
  на невидимую модель проверяй исходящий пакет и показ в клиенте.

Оба режима требуют свежего снимка от обновлённого сервера. При нескольких
игровых сеансах укажи `--uid`.

Подтверждённые размещения можно добавить в
[`reviewed_npc_population.json`](../assets/config/reviewed_npc_population.json).
Указываются сцена, исходный файл, ID и шаблон. Поле `Mission` ограничивает
появление временем активной миссии. Строки без этого поля доступны при обычной
загрузке сцены и дальности видимости. Существующие условия явного скрытия и
смерти действуют и для этих NPC.

Ранее как жители Узловой базы добавлены шесть размещений
(`map01_lv001`, 80050–80053, 80057–80058). У них один
исходный файл окружения, нет одноимённых размещений и привязок к сюжетным
графам или задачам. У 80053 нет собственной реплики, он стоит в двух метрах
от 80052. Постоянная доступность этой группы восстановлена по данным карты
и остаётся рабочей гипотезой для клиентского прогона.

В остальных размещениях есть, например, четыре копии Бледного фантома
в прологе, Перлика и Чэнь из разных эпизодов, и варианты ящика в Институте,
один из которых скрывает сюжетный скрипт 100017. Их правила появления
проверяются по конкретным эпизодам.

Сверка с сырыми `npcs` из всех экспортированных файлов уровня дала 155 из
155 размещений по исходному файлу, ID и шаблону. Для активной цели ReachDestination сервер ищет единственное размещение NPC
из того же файла сюжетной миссии внутри исходной зоны и в пределах метра
от её центра. Порог в метр — эвристика реконструкции. Сервер добавляет
временное требование показа для скрытого NPC без владельца-скрипта.
Аудит всех карт использует то же правило. В текущем экспорте оно связывает
30034 с e1m7_q4 и 30035 с e1m7_q8. У 36 других размещений момент показа
ещё требует подтверждения. Полный список даёт команда
`npc-lifecycle all --output <каталог>`.
