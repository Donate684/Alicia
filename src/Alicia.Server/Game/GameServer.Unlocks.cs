using Alicia.Core.Network;
using Alicia.Core.Network.Packets;

namespace Alicia.Server.Game;

public sealed partial class GameServer
{
    // FacQuickBarCtrl still queries legacy GEnums.SystemType.FacQuickBar (121).
    // The value was read from the running TAlpha Common.Beyond.dll enum metadata.
    private const int LegacyFactoryQuickbarUnlock = 121;

    private static ScSyncAllUnlock BuildClientUnlocks() => new()
    {
        UnlockSystems = [.. Enum.GetValues<UnlockSystemType>().Select(value => (int)value), LegacyFactoryQuickbarUnlock]
    };
}
