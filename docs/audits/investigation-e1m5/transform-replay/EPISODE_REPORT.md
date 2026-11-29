# Server restoration episode report

## Recording identity

Session: a59ba85b6543443c84438253a419ae8b; UID: 000000001; format: 1.
Server fingerprint: 4DC3494808A6FDC2859C86C4579D24E801C24300E819599A02A937E52FD08617; assets: 700; segments: 8; truncated: False.
Recorded logical commands: 232; first event: 1; last event: 232.

## Final recorded state and recent changes

Scene=map01_lv002 (ID=2), position=(288.66016,26.71904,15.352325), pending teleport=False.
Processing quests: mission_mai_e1m5_q#1-2, mission_mai_e1m5_q#2-1, mission_mai_e1m5_q#3
- Event 215: /World/PosY -> 26.448568
- Event 215: /World/PosZ -> 14.054952
- Event 216: /LastSweep/X -> 289.1464
- Event 216: /LastSweep/Y -> 26.692917
- Event 216: /LastSweep/Z -> 14.544825
- Event 216: /World/PosX -> 289.1464
- Event 216: /World/PosY -> 26.692917
- Event 216: /World/PosZ -> 14.544825
- Event 216: /World/RotY -> 52.081635
- Event 218: /World/PosX -> 289.83585
- Event 218: /World/PosY -> 26.758583
- Event 218: /World/PosZ -> 15.210564
- Event 218: /World/RotY -> 357.66336
- Event 219: /World/PosX -> 289.06174
- Event 219: /World/PosY -> 26.746311
- Event 219: /World/PosZ -> 15.554783
- Event 219: /World/RotY -> 243.17805
- Event 221: /World/PosX -> 288.66016
- Event 221: /World/PosY -> 26.71904
- Event 221: /World/PosZ -> 15.352325

## Recorded failures and boundaries

- map01_lv002/40001: action [blocked], 4 retained observations.
- map01_lv002/10011: SetNpcTransform [unsupported-continued], 4 retained observations.
- map01_lv002/10012: SetNpcTransform [unsupported-continued], 4 retained observations.
- map01_lv002/10014: OnScriptActive [blocked], 1 retained observations.
- map01_lv002/40004: action [blocked], 1 retained observations.
- map01_lv002/40007: action [blocked], 1 retained observations.
- map01_lv002/10014: OnServerDialogExit [blocked], 1 retained observations.

## Replay comparison

Assets compatible: True; recorded behavior matches: False; executed steps: 232.
- Note: Server build differs from the recorded build; this may be an intentional fix comparison.
- Event 6: First packet divergence at ordinal 0: expected OUT ScObjectEnterView, actual OUT ScObjectEnterView.
- Event 6:   /Body/Detail/NpcList/7/CommonInfo/Rotation/Y: expected 341.61584, actual -18.38416
- Event 6: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 7: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 8: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 9: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 10: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 11: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 12: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 13: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 14: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 15: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 16: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 17: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 18: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 19: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 20: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 21: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 22: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 23: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 24: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 25: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 26: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 27: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 28: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 29: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 30: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 31: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 32: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 33: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 34: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 35: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 36: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 37: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 38: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 39: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 40: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 41: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 42: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 43: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 44: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 45: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 46: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 47: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 48: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 49: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 50: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 51: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 52: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 53: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 54: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 55: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 56: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 57: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 58: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 59: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 60: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 61: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 62: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 63: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 64: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 65: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 66: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 67: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 68: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 69: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 70: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 71: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 72: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 73: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 74: server state differs.
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 269.529,
            "Y": 26.34536,
            "Z": 7.528818
          },
          "Rotation": {
            "X": 0,
            "Y": -18.5336,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 75: First packet divergence at ordinal 11: expected OUT ScObjectEnterView, actual OUT ScObjectEnterView.
- Event 75:   /Body/Detail/NpcList/0/CommonInfo/Position/X: expected 269.785, actual 267.21
- Event 75:   /Body/Detail/NpcList/0/CommonInfo/Position/Y: expected 26.345358, actual 26.34723
- Event 75:   /Body/Detail/NpcList/0/CommonInfo/Position/Z: expected 7.528818, actual 0.18
- Event 75:   /Body/Detail/NpcList/0/CommonInfo/Rotation/Y: expected 341.4664, actual 37.19384
- Event 75: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 76: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 77: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 78: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 79: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 80: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 81: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 82: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 83: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 84: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 85: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 86: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 87: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 88: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 89: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 90: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 91: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 92: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 93: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 94: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 95: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 96: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 97: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 98: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 99: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 100: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 101: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 102: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 103: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 104: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 105: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 106: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 107: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 108: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 109: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 110: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 111: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 112: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 113: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 114: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 115: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 116: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 117: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 118: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 119: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 120: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 121: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 122: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 123: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 124: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 125: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 126: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 127: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 128: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 129: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 130: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 131: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 132: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 133: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 134: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 135: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 136: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 137: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 138: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 139: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 140: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 141: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 142: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 143: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 144: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 145: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 146: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 147: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 148: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 149: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 150: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 151: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 152: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 153: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 154: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 155: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 156: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 157: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 158: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 159: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 160: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 161: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 162: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 163: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 164: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 165: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 166: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 167: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 168: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 169: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 170: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 171: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 172: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 173: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 174: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 175: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 176: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 177: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 178: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 179: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 180: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 181: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 182: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 183: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 184: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 185: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 186: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 187: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 188: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 189: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 190: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 191: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 192: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 193: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 194: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 195: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 196: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 197: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 198: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 199: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 200: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 201: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 202: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 203: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 204: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 205: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 206: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 207: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 208: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 209: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 210: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 211: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 212: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 213: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 214: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 215: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 216: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 217: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 218: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 219: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 220: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 221: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 222: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 223: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 224: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 225: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 226: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 227: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 228: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 229: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 230: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 231: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }
- Event 232: server state differs.
-   /Visible/10035/Position/x: expected 269.785, actual 267.21
-   /Visible/10035/Position/y: expected 26.345358, actual 26.34723
-   /Visible/10035/Position/z: expected 7.528818, actual 0.18
-   /World/NpcTransformsByScene: expected absent, actual {
      "map01_lv002": {
        "10035": {
          "Position": {
            "X": 267.21,
            "Y": 26.34723,
            "Z": 0.18
          },
          "Rotation": {
            "X": 0,
            "Y": 37.19384,
            "Z": 0
          }
        },
        "10069": {
          "Position": {
            "X": 275.74,
            "Y": 26.416,
            "Z": 17.22
          },
          "Rotation": {
            "X": 0,
            "Y": -18.38416,
            "Z": 0
          }
        }
      }
    }

## Limits and next investigation

- Server fingerprint is SHA256 of the assembly MVID.
- Captured commands cover server behavior only; client physics/UI cannot be emulated.
- Unsupported script actions and client callbacks remain visible in graph traces.
- Capture is session-local; concurrent cross-session global counter interleavings can appear as explicit replay divergences.
- Attached wall-clock log tails may contain other sessions; replay checkpoints/events are identified by this manifest session ID.
- A matching replay proves reproduction of recorded server behavior, including bugs; it does not prove original-client correctness.
- Events outside the retained window, client physics/UI state and unimplemented callbacks cannot be invented. Compare reference traces with provenance when available.

# Explanation: quest:mission_mai_e1m5_q#1-2

Evidence labels are intentional: exported-fact, recorded-fact, unknown and limitation. This report does not automatically complete quests or repair saves.

- **exported-fact** [quest:mission_mai_e1m5_q#1-2]: config/missions_catalog.json / mission_mai_e1m5_q#1-2
- **recorded-fact** [quest:mission_mai_e1m5_q#1-2]: Quest state=2
- **recorded-fact** [map01_lv002/10011/0]: OnScriptActive: OnScriptActive, matched: 
- **recorded-fact** [map01_lv002/10011/1]: OnScriptActive: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10011/3]: OnScriptActive: SetNpcTransform, unsupported-continued: Legacy pass-through; no server effect was applied.
- **recorded-fact** [map01_lv002/10012/0]: OnScriptActive: OnScriptActive, matched: 
- **recorded-fact** [map01_lv002/10012/1]: OnScriptActive: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10012/3]: OnScriptActive: SetNpcTransform, unsupported-continued: Legacy pass-through; no server effect was applied.
- **recorded-fact** [map01_lv002/10011/18]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m5_q#2 newState=3 succeedId=0
- **recorded-fact** [map01_lv002/10011/2]: OnQuestStateChanged: SetNpcTransform, unsupported-continued: Legacy pass-through; no server effect was applied.
- **recorded-fact** [map01_lv002/10012/12]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m5_q#2 newState=3 succeedId=0

## Related dependencies

- mission:mission_e1m5 --grants--> reward:reward_mission_main_e1m5 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#0 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-4 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#11 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#11-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#12 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#2-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#4 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#5 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#5-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#6 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#7 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#7-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#9 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#default (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --grants--> reward:reward_mission_main_e1m5 (config/missions_catalog.json; exported-reference)
- mission:mission_msc_e1m1 --contains--> quest:mission_msc_e1m1_q#5 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#1 --requires-dialog--> dialog:dlg_e1m5q1 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#1 --tracks-npc--> entity:map01_lv002/10006 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#10 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#10-2 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#11 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#2 --requires-dialog--> dialog:dlg_e1m5q3 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --requires-dialog--> dialog:dlg_e1m5q6 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --tracks-npc--> entity:map01_lv002/10035 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --grants--> reward:reward_quest_e1m5_storager (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#5 --requires-item--> item:item_quest_e1m5_inhibit (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#6 --tracks-npc--> entity:map01_lv002/10008 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#6 --checks-script--> script:map01_lv002/10016 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#7 --requires-dialog--> dialog:dlg_e1m5q7_2 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#7 --tracks-npc--> entity:map01_lv002/10068 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#8 --requires-dialog--> dialog:dlg_e1m5q8 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#8 --tracks-npc--> entity:map01_lv002/10010 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#9 --requires-dialog--> dialog:dlg_e1m5q9 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#9 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_msc_e1m1_q#5 --requires-mission--> mission:mission_mai_e1m5 (config/missions_catalog.json; exported-reference)
- quest:mission_msc_e1m9_q#4 --requires-quest--> quest:mission_mai_e1m5_q#4 (config/missions_catalog.json; exported-reference)
- reward:reward_mission_main_e1m5 --grants--> item:item_expcard_1 (tables/RewardTable.json; count=28)
- reward:reward_mission_main_e1m5 --grants--> item:item_gold (tables/RewardTable.json; count=395)
- reward:reward_mission_main_e1m5 --grants--> item:item_mtl_skillup_normal_02 (tables/RewardTable.json; count=19)
- reward:reward_mission_main_e1m5 --grants--> item:item_weapon_upgrade_low (tables/RewardTable.json; count=24)
- reward:reward_mission_main_e1m5 --grants--> item:wpn_0019 (tables/RewardTable.json; count=1)
- script:map01_lv002/10011/getterList/10 --references--> quest:mission_mai_e1m5_q#4 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/5 --references--> quest:mission_mai_e1m5_q#6 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/8 --references--> quest:mission_mai_e1m5_q#5 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/9 --references--> quest:mission_mai_e1m5_q#3 (config/level_data; exported-reference)
- script:map01_lv002/10012/getterList/3 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
- script:map01_lv002/10012/getterList/4 --references--> quest:mission_mai_e1m5_q#8 (config/level_data; exported-reference)
- script:map01_lv002/10016/getterList/0 --references--> quest:mission_mai_e1m5_q#5 (config/level_data; exported-reference)
- script:map01_lv002/3/getterList/1 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
- script:map01_lv002/3/headerList/0 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)

# Explanation: quest:mission_mai_e1m5_q#2-1

Evidence labels are intentional: exported-fact, recorded-fact, unknown and limitation. This report does not automatically complete quests or repair saves.

- **exported-fact** [quest:mission_mai_e1m5_q#2-1]: config/missions_catalog.json / mission_mai_e1m5_q#2-1
- **recorded-fact** [quest:mission_mai_e1m5_q#2-1]: Quest state=2
- **recorded-fact** [map01_lv002/10011/0]: OnScriptActive: OnScriptActive, matched: 
- **recorded-fact** [map01_lv002/10011/1]: OnScriptActive: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10011/3]: OnScriptActive: SetNpcTransform, unsupported-continued: Legacy pass-through; no server effect was applied.
- **recorded-fact** [map01_lv002/10012/0]: OnScriptActive: OnScriptActive, matched: 
- **recorded-fact** [map01_lv002/10012/1]: OnScriptActive: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10012/3]: OnScriptActive: SetNpcTransform, unsupported-continued: Legacy pass-through; no server effect was applied.
- **recorded-fact** [map01_lv002/10011/18]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m5_q#2 newState=3 succeedId=0
- **recorded-fact** [map01_lv002/10011/2]: OnQuestStateChanged: SetNpcTransform, unsupported-continued: Legacy pass-through; no server effect was applied.
- **recorded-fact** [map01_lv002/10012/12]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m5_q#2 newState=3 succeedId=0

## Related dependencies

- mission:mission_e1m5 --grants--> reward:reward_mission_main_e1m5 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#0 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-4 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#11 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#11-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#12 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#2-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#4 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#5 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#5-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#6 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#7 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#7-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#9 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#default (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --grants--> reward:reward_mission_main_e1m5 (config/missions_catalog.json; exported-reference)
- mission:mission_msc_e1m1 --contains--> quest:mission_msc_e1m1_q#5 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#1 --requires-dialog--> dialog:dlg_e1m5q1 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#1 --tracks-npc--> entity:map01_lv002/10006 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#10 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#10-2 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#11 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#2 --requires-dialog--> dialog:dlg_e1m5q3 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --requires-dialog--> dialog:dlg_e1m5q6 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --tracks-npc--> entity:map01_lv002/10035 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --grants--> reward:reward_quest_e1m5_storager (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#5 --requires-item--> item:item_quest_e1m5_inhibit (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#6 --tracks-npc--> entity:map01_lv002/10008 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#6 --checks-script--> script:map01_lv002/10016 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#7 --requires-dialog--> dialog:dlg_e1m5q7_2 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#7 --tracks-npc--> entity:map01_lv002/10068 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#8 --requires-dialog--> dialog:dlg_e1m5q8 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#8 --tracks-npc--> entity:map01_lv002/10010 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#9 --requires-dialog--> dialog:dlg_e1m5q9 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#9 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_msc_e1m1_q#5 --requires-mission--> mission:mission_mai_e1m5 (config/missions_catalog.json; exported-reference)
- quest:mission_msc_e1m9_q#4 --requires-quest--> quest:mission_mai_e1m5_q#4 (config/missions_catalog.json; exported-reference)
- reward:reward_mission_main_e1m5 --grants--> item:item_expcard_1 (tables/RewardTable.json; count=28)
- reward:reward_mission_main_e1m5 --grants--> item:item_gold (tables/RewardTable.json; count=395)
- reward:reward_mission_main_e1m5 --grants--> item:item_mtl_skillup_normal_02 (tables/RewardTable.json; count=19)
- reward:reward_mission_main_e1m5 --grants--> item:item_weapon_upgrade_low (tables/RewardTable.json; count=24)
- reward:reward_mission_main_e1m5 --grants--> item:wpn_0019 (tables/RewardTable.json; count=1)
- script:map01_lv002/10011/getterList/10 --references--> quest:mission_mai_e1m5_q#4 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/5 --references--> quest:mission_mai_e1m5_q#6 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/8 --references--> quest:mission_mai_e1m5_q#5 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/9 --references--> quest:mission_mai_e1m5_q#3 (config/level_data; exported-reference)
- script:map01_lv002/10012/getterList/3 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
- script:map01_lv002/10012/getterList/4 --references--> quest:mission_mai_e1m5_q#8 (config/level_data; exported-reference)
- script:map01_lv002/10016/getterList/0 --references--> quest:mission_mai_e1m5_q#5 (config/level_data; exported-reference)
- script:map01_lv002/3/getterList/1 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
- script:map01_lv002/3/headerList/0 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)

# Explanation: quest:mission_mai_e1m5_q#3

Evidence labels are intentional: exported-fact, recorded-fact, unknown and limitation. This report does not automatically complete quests or repair saves.

- **exported-fact** [quest:mission_mai_e1m5_q#3]: config/missions_catalog.json / mission_mai_e1m5_q#3
- **recorded-fact** [quest:mission_mai_e1m5_q#3]: Quest state=2
- **exported-fact** [3b2bf040 CheckTalkFinish]: {"Type":"CheckTalkFinish","ConditionId":"3b2bf040","SceneId":null,"ScriptId":null,"PropertyKey":null,"TargetBool":null,"TargetInt":null,"BuildingState":null,"CompareOp":null,"AreaId":null,"DialogId":"dlg_e1m5q6","GuideGroupId":null,"TargetMissionId":null,"TargetQuestId":null,"ItemId":null,"SubmitId":null,"TargetId":null,"TargetIds":[],"SubConditions":[]}
- **recorded-fact** [3b2bf040 CheckTalkFinish]: Persisted objective state={
  "ConditionId": "3b2bf040",
  "IsComplete": false,
  "Values": {
    "3b2bf040": 0
  }
}
- **limitation** [3b2bf040 CheckTalkFinish]: Dialog requirement=dlg_e1m5q6; inspect retained incoming events and persisted objective state. Missing events before the recording window cannot be inferred.
- **recorded-fact** [map01_lv002/10011/0]: OnScriptActive: OnScriptActive, matched: 
- **recorded-fact** [map01_lv002/10011/1]: OnScriptActive: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10011/3]: OnScriptActive: SetNpcTransform, unsupported-continued: Legacy pass-through; no server effect was applied.
- **recorded-fact** [map01_lv002/10012/0]: OnScriptActive: OnScriptActive, matched: 
- **recorded-fact** [map01_lv002/10012/1]: OnScriptActive: IfElseAction, condition: False
- **recorded-fact** [map01_lv002/10012/3]: OnScriptActive: SetNpcTransform, unsupported-continued: Legacy pass-through; no server effect was applied.
- **recorded-fact** [map01_lv002/10011/18]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m5_q#2 newState=3 succeedId=0
- **recorded-fact** [map01_lv002/10011/2]: OnQuestStateChanged: SetNpcTransform, unsupported-continued: Legacy pass-through; no server effect was applied.
- **recorded-fact** [map01_lv002/10012/12]: OnQuestStateChanged: OnQuestStateChanged, matched: id=mission_mai_e1m5_q#2 newState=3 succeedId=0

## Related dependencies

- entity:map01_lv002/10035 --owned-by--> script:map01_lv002/10011 (config/level_data; exported-reference)
- mission:mission_e1m5 --grants--> reward:reward_mission_main_e1m5 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#0 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#1-3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#10-4 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#11 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#11-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#12 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#2-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#3 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#4 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#5 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#5-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#6 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#7 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#7-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8-1 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#8-2 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#9 (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --contains--> quest:mission_mai_e1m5_q#default (config/missions_catalog.json; exported-reference)
- mission:mission_mai_e1m5 --grants--> reward:reward_mission_main_e1m5 (config/missions_catalog.json; exported-reference)
- mission:mission_msc_e1m1 --contains--> quest:mission_msc_e1m1_q#5 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#1 --requires-dialog--> dialog:dlg_e1m5q1 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#1 --tracks-npc--> entity:map01_lv002/10006 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#10 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#10-2 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#11 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#2 --requires-dialog--> dialog:dlg_e1m5q3 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --requires-dialog--> dialog:dlg_e1m5q6 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --tracks-npc--> entity:map01_lv002/10035 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#3 --grants--> reward:reward_quest_e1m5_storager (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#5 --requires-item--> item:item_quest_e1m5_inhibit (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#6 --tracks-npc--> entity:map01_lv002/10008 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#6 --checks-script--> script:map01_lv002/10016 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#7 --requires-dialog--> dialog:dlg_e1m5q7_2 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#7 --tracks-npc--> entity:map01_lv002/10068 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#8 --requires-dialog--> dialog:dlg_e1m5q8 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#8 --tracks-npc--> entity:map01_lv002/10010 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#9 --requires-dialog--> dialog:dlg_e1m5q9 (config/missions_catalog.json; exported-reference)
- quest:mission_mai_e1m5_q#9 --checks-entity--> entity:map01_lv002/1065 (config/missions_catalog.json; exported-reference)
- quest:mission_msc_e1m1_q#5 --requires-mission--> mission:mission_mai_e1m5 (config/missions_catalog.json; exported-reference)
- quest:mission_msc_e1m9_q#4 --requires-quest--> quest:mission_mai_e1m5_q#4 (config/missions_catalog.json; exported-reference)
- reward:reward_mission_main_e1m5 --grants--> item:item_expcard_1 (tables/RewardTable.json; count=28)
- reward:reward_mission_main_e1m5 --grants--> item:item_gold (tables/RewardTable.json; count=395)
- reward:reward_mission_main_e1m5 --grants--> item:item_mtl_skillup_normal_02 (tables/RewardTable.json; count=19)
- reward:reward_mission_main_e1m5 --grants--> item:item_weapon_upgrade_low (tables/RewardTable.json; count=24)
- reward:reward_mission_main_e1m5 --grants--> item:wpn_0019 (tables/RewardTable.json; count=1)
- reward:reward_quest_e1m5_storager --grants--> item:item_port_storager_1 (tables/RewardTable.json; count=1)
- reward:reward_side_e1m1_1 --grants--> item:item_port_storager_1 (tables/RewardTable.json; count=2)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/actionList/0 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/actionList/1 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/actionList/2 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/actionList/3 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/0 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/1 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/10 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/2 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/3 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/4 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/5 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/6 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/7 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/8 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/getterList/9 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/headerList/0 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/headerList/1 (config/level_data; exported-reference)
- script:map01_lv002/10011 --contains-node--> script:map01_lv002/10011/headerList/2 (config/level_data; exported-reference)
- script:map01_lv002/10011/actionList/1 --references-entity--> entity:map01_lv002/10035 (config/level_data; scene-local-assumption; verify cross-scene parameters)
- script:map01_lv002/10011/actionList/2 --references-entity--> entity:map01_lv002/10035 (config/level_data; scene-local-assumption; verify cross-scene parameters)
- script:map01_lv002/10011/getterList/10 --references--> quest:mission_mai_e1m5_q#4 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/5 --references--> quest:mission_mai_e1m5_q#6 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/8 --references--> quest:mission_mai_e1m5_q#5 (config/level_data; exported-reference)
- script:map01_lv002/10011/getterList/9 --references--> quest:mission_mai_e1m5_q#3 (config/level_data; exported-reference)
- script:map01_lv002/10012/getterList/3 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
- script:map01_lv002/10012/getterList/4 --references--> quest:mission_mai_e1m5_q#8 (config/level_data; exported-reference)
- script:map01_lv002/10016/getterList/0 --references--> quest:mission_mai_e1m5_q#5 (config/level_data; exported-reference)
- script:map01_lv002/3/getterList/1 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
- script:map01_lv002/3/headerList/0 --references--> quest:mission_mai_e1m5_q#7 (config/level_data; exported-reference)
