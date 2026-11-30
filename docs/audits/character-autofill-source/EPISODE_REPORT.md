# Server restoration episode report

## Recording identity

Session: 9e03abcf32474d1c846808f116293ba3; UID: 000000001; format: 1.
Server fingerprint: 1C14A147F7256E688F1E2E431453C01DFBC2489F1941A4B2F6DA223B4F2AAF17; assets: 700; segments: 4; truncated: False.
Recorded logical commands: 109; first event: 1; last event: 109.

## Final recorded state and recent changes

Scene=map01_lv003 (ID=3), position=(422.27307,120.46118,415.74698), pending teleport=False.
Processing quests: mission_gpl_e1m4_q#1, mission_mai_e2m1_q#1-2, mission_mai_e2m1_q#11-1, mission_mai_e2m1_q#16, mission_mai_e2m1_q#3-1, mission_mai_e2m1_q#6-1
- Event 88: /FactoryFrame -> 107763314712
- Event 89: /FactoryFrame -> 107763314775
- Event 91: /FactoryFrame -> 107763314838
- Event 92: /FactoryFrame -> 107763314901
- Event 93: /FactoryFrame -> 107763314964
- Event 95: /FactoryFrame -> 107763315027
- Event 96: /FactoryFrame -> 107763315090
- Event 97: /FactoryFrame -> 107763315154
- Event 98: /FactoryFrame -> 107763315216
- Event 99: /FactoryFrame -> 107763315281
- Event 100: /FactoryFrame -> 107763315344
- Event 101: /FactoryFrame -> 107763315407
- Event 102: /FactoryFrame -> 107763315470
- Event 103: /FactoryFrame -> 107763315533
- Event 104: /FactoryFrame -> 107763315596
- Event 105: /FactoryFrame -> 107763315659
- Event 106: /FactoryFrame -> 107763315722
- Event 107: /FactoryFrame -> 107763315785
- Event 108: /FactoryFrame -> 107763315848
- Event 109: /FactoryFrame -> 107763315911

## Recorded failures and boundaries

- map01_lv003/10011: spatial-start [deferred], 1 retained observations.
- map01_lv003/30000: spatial-start [deferred], 1 retained observations.

## Limits and next investigation

- Server fingerprint is SHA256 of the assembly MVID.
- Captured commands cover server behavior only; client physics/UI cannot be emulated.
- Unsupported script actions and client callbacks remain visible in graph traces.
- Capture is session-local; concurrent cross-session global counter interleavings can appear as explicit replay divergences.
- Attached wall-clock log tails may contain other sessions; replay checkpoints/events are identified by this manifest session ID.
- A matching replay proves reproduction of recorded server behavior, including bugs; it does not prove original-client correctness.
- Events outside the retained window, client physics/UI state and unimplemented callbacks cannot be invented. Compare reference traces with provenance when available.
