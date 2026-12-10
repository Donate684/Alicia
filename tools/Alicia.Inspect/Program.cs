using System.Globalization;

namespace Alicia.Inspect;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        if (args.Length == 0)
        {
            PrintUsage();
            return 1;
        }

        string cmd = args[0].ToLowerInvariant();
        if (cmd == "pack-assets")
        {
            if (args.Length < 3)
            {
                Console.WriteLine("Usage: pack-assets <assets_dir> <output_file>");
                return 1;
            }
            int count = Alicia.Core.Server.AssetArchive.PackDirectory(args[1], args[2]);
            Console.WriteLine($"Packed {count} assets -> {Path.GetFullPath(args[2])}");
            return 0;
        }
        if (cmd == "pack-client")
        {
            if (args.Length < 4)
            {
                Console.WriteLine("Usage: pack-client <clientpatch_dist_dir> <alicia_ru_json> <output_file>");
                return 1;
            }
            int count = Alicia.Core.Server.ClientArchive.PackFiles(args[1], args[2], args[3]);
            Console.WriteLine($"Packed {count} client files -> {Path.GetFullPath(args[3])}");
            return 0;
        }
        if (cmd == "story-verify")
            return StoryAuditAndVerifyCommand.RunVerify(args);

        if (args.Length < 2)
        {
            PrintUsage();
            return 1;
        }

        string target = args[1];
        if (cmd == "npc-lifecycle" && target == "live")
            return await NpcLifecycleQuery.PrintLiveAsync(args);
        if (new[] { "replay", "recording", "index", "explain", "reference", "scenario", "resources" }.Contains(cmd, StringComparer.Ordinal))
            return await DiagnosticQueries.RunAsync(args);

        return cmd switch
        {
            "npc-audit" => NpcVisibilityQuery.Run(args),
            "npc-lifecycle" => NpcLifecycleQuery.Run(args),
            "script-audit" => ScriptAuditQuery.Run(target),
            "content-audit" => ContentAuditCommand.RunAudit(args),
            "story-audit" => StoryAuditAndVerifyCommand.RunAudit(args),
            "discover" => ContentAuditCommand.RunDiscover(args),
            "quest" => InspectQueries.QueryQuest(target),
            "scene" => RunSceneQuery(target, args.Skip(2).ToArray()),
            "proto" => InspectQueries.QueryProto(target),
            "lua" => InspectQueries.QueryLua(target),
            _ => PrintUsage()
        };
    }

    private static int RunSceneQuery(string sceneName, string[] opts)
    {
        ulong? objId = null;
        int? scriptId = null;
        (float X, float Y, float Z, float Radius)? near = null;

        for (int i = 0; i < opts.Length; i++)
        {
            if (opts[i] == "--id" && i + 1 < opts.Length && ulong.TryParse(opts[i + 1], out ulong id))
            {
                objId = id;
                i++;
            }
            else if (opts[i] == "--script" && i + 1 < opts.Length && int.TryParse(opts[i + 1], out int sid))
            {
                scriptId = sid;
                i++;
            }
            else if (opts[i] == "--near" && i + 3 < opts.Length &&
                     float.TryParse(opts[i + 1], CultureInfo.InvariantCulture, out float x) &&
                     float.TryParse(opts[i + 2], CultureInfo.InvariantCulture, out float y) &&
                     float.TryParse(opts[i + 3], CultureInfo.InvariantCulture, out float z))
            {
                float r = 30.0f;
                if (i + 4 < opts.Length && float.TryParse(opts[i + 4], CultureInfo.InvariantCulture, out float customR))
                {
                    r = customR;
                    i += 4;
                }
                else
                {
                    i += 3;
                }
                near = (x, y, z, r);
            }
        }

        return InspectQueries.QueryScene(sceneName, objId, scriptId, near);
    }

    private static int PrintUsage()
    {
        Console.WriteLine("Alicia.Inspect — Fast CLI query tool for Endfield Alpha assets & protocol");
        Console.WriteLine("Usage:");
        Console.WriteLine("  npc-audit <scene|all> [--recording zip] [--output dir]  NPC script paths and recorded wire transitions");
        Console.WriteLine("  npc-lifecycle <scene|all> [--output dir]                  Full NPC visibility & lifecycle dossier across scenes");
        Console.WriteLine("  npc-lifecycle <scene> --near x,y,z [--radius meters]      Audit NPC placements around a point");
        Console.WriteLine("  npc-lifecycle live [--snapshot file] [--uid id] [--radius meters]  Compare source placements with server streaming");
        Console.WriteLine("  replay <bundle.zip> [--output dir]          Isolated deterministic replay");
        Console.WriteLine("  recording inspect|report <bundle.zip>      Validate/export an episode report");
        Console.WriteLine("  index <output_dir>                         Resource links and capability registry");
        Console.WriteLine("  explain quest <id> [--recording bundle]    Dependencies and recorded evidence");
        Console.WriteLine("  reference import|compare|from-recording    Reference traces with provenance");
        Console.WriteLine("  scenario create|run|suite                  Replay regression scenarios");
        Console.WriteLine("  script-audit <output_directory>             Audit all level graphs and write English Markdown + JSON");
        Console.WriteLine("  content-audit <output_dir> [--kind ...] [--filter ...]  Audit cut/side/orphaned content & trigger graphs");
        Console.WriteLine("  story-audit <output_dir> [--from <missionId>]            Audit main story integrity, skip & softlock risks");
        Console.WriteLine("  story-verify [--from <missionId>] [--json <p>] [--strict] Headless in-memory walkthrough verification");
        Console.WriteLine("  discover <query> [--depth <1..4>]           Trace incoming/outgoing triggers & server support for any ID");
        Console.WriteLine("  quest <mission_or_quest_id>                 Inspect mission/quest chain & conditions");
        Console.WriteLine("  scene <scene> --id <objId>                  Inspect interactive/enemy/NPC entity");
        Console.WriteLine("  scene <scene> --script <scriptId>           Inspect LevelScript triggers & actions");
        Console.WriteLine("  scene <scene> --near <x> <y> <z> [radius]   List entities within radius (default 30)");
        Console.WriteLine("  proto <struct_or_CmdId>                     Inspect CmdId & proto_reference.rs struct");
        Console.WriteLine("  lua <keyword>                               Search extracted/luascripts");
        return 1;
    }
}
