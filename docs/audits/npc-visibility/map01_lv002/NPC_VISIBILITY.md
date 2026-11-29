# NPC show/hide audit

Static paths are possible authored paths, not proof that a branch ran. Missing paths are findings, not authority to spawn an NPC.

Scope: map01_lv002; NPCs: 34; unresolved dynamic actions: 0.
Recording session 0d9ba79d66f04c25b54af3c3b7f634db, inputs 118, truncated=False. Observed original Alicia outputs; no live replay.

| Scene / NPC | Template | Default hidden | Show / hide paths | Recorded final state |
|---|---|---|---|---|
| map01_lv002/10004 | npc_0016_earthshatter_g01_i001 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/10006 | npc_0029_zoids_g01_i001 | True | 0 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/10008 | npc_0033_aji_g01_i001 | False | 0 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/10010 | npc_0030_refugee_male_g01_i002 | True | 0 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/10034 | npc_0029_zoids_g01_i004 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/10035 | npc_0029_zoids_g01_i002 | True | 0 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/10038 | npc_2009lb1_g01_i001 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/10046 | npc_0041_refugee_g01_i001 | False | 0 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/10047 | npc_0039_refugee_g01_i001 | False | 0 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/10048 | npc_0040_refugee_g01_i001 | False | 0 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/10049 | npc_0038_refugee_g01_i001 | False | 0 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/10050 | npc_0042_refugee_g01_i001 | False | 0 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/10068 | npc_0014_wolfgd_g01_i002 | True | 0 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/10069 | npc_0030_refugee_male_g01_i001 | False | 0 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/20008 | npc_0034_katia_g01_i001 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/30034 | npc_0002_lbmelee_g01_i001 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/30035 | npc_0002_lbmelee_g01_i002 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/40010 | npc_9006_shawna_g01_i001 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/40011 | npc_2012_petrov_g01_i001 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/40012 | npc_2013_hawthrone_g01_i001 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/40014 | npc_9006_shawna_g01_i002 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/40020 | npc_2012_petrov_g01_i002 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/40042 | npc_2002_david_g01_i002 | False | 0 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/40046 | npc_2002_crestfallen_g01_i001 | False | 1 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/40047 | npc_2002_sister_g01_i001 | False | 1 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/40048 | npc_2002_brother_g01_i001 | False | 1 / 0 | eligible-by-exported-state; streamed=False |
| map01_lv002/40049 | npc_9006_shawna_g01_i003 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/40050 | npc_2012_petrov_g01_i003 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/40052 | npc_2001_arknight_g01_i001 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/40054 | npc_2013_hawthrone_g01_i002 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/50042 | npc_0043_scout_g01_i007 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/50043 | npc_0038_male_g01_i004 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/50048 | npc_0014_wolfgd_g01_i003 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |
| map01_lv002/70040 | npc_0029_zoids_g01_i005 | True | 0 / 0 | default-hidden-awaiting-show; streamed=False |

## map01_lv002/10004: npc_0016_earthshatter_g01_i001

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m5q1
- User-authorized reconstruction candidate (only while its mission is active): reconstructed:mission=mission_mai_e1m5;dialog=dlg_e1m5q1;replacement=npc_0016_earthshatter_g01_i001

## map01_lv002/10006: npc_0029_zoids_g01_i001

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m5q1, dlg_e1m5q3
- User-authorized reconstruction candidate (only while its mission is active): reconstructed:mission=mission_mai_e1m5;dialog=dlg_e1m5q1;replacement=npc_0029_zoids_g01_i001
- User-authorized reconstruction candidate (only while its mission is active): reconstructed:mission=mission_mai_e1m5;dialog=dlg_e1m5q3;replacement=npc_0029_zoids_g01_i001

## map01_lv002/10008: npc_0033_aji_g01_i001

- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m5q3, dlg_e1m5q7

## map01_lv002/10010: npc_0030_refugee_male_g01_i002

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m5q8
- User-authorized reconstruction candidate (only while its mission is active): reconstructed:mission=mission_mai_e1m5;dialog=dlg_e1m5q8;replacement=npc_0030_refugee_male_g01_i002

## map01_lv002/10034: npc_0029_zoids_g01_i004

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m5q1, dlg_e1m5q3
- User-authorized reconstruction candidate (only while its mission is active): reconstructed:mission=mission_mai_e1m5;dialog=dlg_e1m5q1;replacement=npc_0029_zoids_g01_i004
- User-authorized reconstruction candidate (only while its mission is active): reconstructed:mission=mission_mai_e1m5;dialog=dlg_e1m5q3;replacement=npc_0029_zoids_g01_i004

## map01_lv002/10035: npc_0029_zoids_g01_i002

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m5q1, dlg_e1m5q3, dlg_e1m5q7

## map01_lv002/10038: npc_2009lb1_g01_i001

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m5q1
- User-authorized reconstruction candidate (only while its mission is active): reconstructed:mission=mission_mai_e1m5;dialog=dlg_e1m5q1;replacement=npc_2009lb1_g01_i001

## map01_lv002/10046: npc_0041_refugee_g01_i001


## map01_lv002/10047: npc_0039_refugee_g01_i001


## map01_lv002/10048: npc_0040_refugee_g01_i001


## map01_lv002/10049: npc_0038_refugee_g01_i001


## map01_lv002/10050: npc_0042_refugee_g01_i001


## map01_lv002/10068: npc_0014_wolfgd_g01_i002

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Non-script public participant demand: dlg_e1m5q7_2

## map01_lv002/10069: npc_0030_refugee_male_g01_i001


## map01_lv002/20008: npc_0034_katia_g01_i001

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m6q1
- User-authorized reconstruction candidate (only while its mission is active): reconstructed:mission=mission_mai_e1m6;dialog=dlg_e1m6q1;replacement=npc_0034_katia_g01_i001

## map01_lv002/30034: npc_0002_lbmelee_g01_i001

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m7q4

## map01_lv002/30035: npc_0002_lbmelee_g01_i002

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.

## map01_lv002/40010: npc_9006_shawna_g01_i001

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m8q1_talk2xiaona

## map01_lv002/40011: npc_2012_petrov_g01_i001

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m8q1_talk2xiaona

## map01_lv002/40012: npc_2013_hawthrone_g01_i001

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m8q2_talk2pilot
- User-authorized reconstruction candidate (only while its mission is active): reconstructed:mission=mission_mai_e1m8;dialog=dlg_e1m8q2_talk2pilot;replacement=npc_2013_hawthrone_g01_i001

## map01_lv002/40014: npc_9006_shawna_g01_i002

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m8q4_talk2xiaona

## map01_lv002/40020: npc_2012_petrov_g01_i002

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Dialog hides a public scene actor but registry has no public participant demand. Private actor replacement is separate; original lifetime rule is not established by hideActors alone.
- Client dialog hideActors: dlg_e1m8q4_talk2xiaona

## map01_lv002/40042: npc_2002_david_g01_i002


## map01_lv002/40046: npc_2002_crestfallen_g01_i001

- Non-script public participant demand: dlg_crestfallen1
- config/level_data/map01_lv002_lv_data_sub_mission_ll.json, script 40003, action 1 ShowEntityList (constant-list).
  - OnScriptStart#0 [server-lifecycle-gated] → 1; edges=; boundaries=.

## map01_lv002/40047: npc_2002_sister_g01_i001

- config/level_data/map01_lv002_lv_data_sub_mission_ll.json, script 40003, action 1 ShowEntityList (constant-list).
  - OnScriptStart#0 [server-lifecycle-gated] → 1; edges=; boundaries=.

## map01_lv002/40048: npc_2002_brother_g01_i001

- config/level_data/map01_lv002_lv_data_sub_mission_ll.json, script 40003, action 1 ShowEntityList (constant-list).
  - OnScriptStart#0 [server-lifecycle-gated] → 1; edges=; boundaries=.

## map01_lv002/40049: npc_9006_shawna_g01_i003

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.

## map01_lv002/40050: npc_2012_petrov_g01_i003

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.

## map01_lv002/40052: npc_2001_arknight_g01_i001

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Non-script public participant demand: dlg_e1m8q11

## map01_lv002/40054: npc_2013_hawthrone_g01_i002

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.

## map01_lv002/50042: npc_0043_scout_g01_i007

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.

## map01_lv002/50043: npc_0038_male_g01_i004

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.

## map01_lv002/50048: npc_0014_wolfgd_g01_i003

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.

## map01_lv002/70040: npc_0029_zoids_g01_i005

- No explicit exported LevelScript Show path. Other producers/unknown dynamic lists may own this NPC; do not infer permanent absence.
- Non-script public participant demand: dlg_sid_e1m4q1, dlg_sid_e1m4q2

## Limits / unresolved paths

- config/level_data/map01_lv002_lv_data_sub_mission_sl.json/10011: duplicate action ID 1; runtime uses the last definition.
- config/level_data/map01_lv002_lv_data_sub_mission_sl.json/10012: duplicate action ID 1; runtime uses the last definition.
- config/level_data/map01_lv002_lv_data_sub_mission_sl.json/10014: duplicate action ID 1; runtime uses the last definition.
- Graph visited is not proof of an applied visibility effect. wire-enter proves a server packet, not a rendered actor. No wire-enter may mean already visible, dead, outside retained capture, or no executed Show. Private dialog actors have no server NPC enter requirement.
- JSON includes exact header/action/getter parameters and bounded branch paths; runtime conditions must be checked against the recorded step, never inferred merely from static reachability.
