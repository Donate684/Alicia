using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Xunit;

namespace Alicia.Tests;

public sealed partial class ProcessorCraftTests
{
    [Fact]
    public async Task NativePackedFormulaRead_ClearsOnlyUnreadFormulaBits_PersistsAndIsIdempotent()
    {
        using var f = new Fixture();
        const int type = (int)BitsetType.UnreadFormula;
        f.Interest.Bitsets.Set(type, [357, 110, 373, 399, 122, 119, 402, 120, 777]);
        f.Interest.Bitsets.Set((int)BitsetType.FoundItem, [357]);
        // Exact packed request seq304 from the supplied report.
        byte[] raw = Convert.FromHexString("0A0CE5026EF5028F037A77920378");
        var frames = await f.Send(raw, 432, 304);
        var removed = Read<ScBitsetRemove>(Assert.Single(frames).Body);
        Assert.Equal(167, frames[0].Head.MsgId);
        Assert.Equal(type, removed.Type);
        Assert.Equal(new uint[] { 357, 110, 373, 399, 122, 119, 402, 120 }, removed.Value);
        Assert.True(f.Interest.Bitsets.Contains(type, 777));
        Assert.False(f.Interest.Bitsets.Contains(type, 357));
        Assert.True(f.Interest.Bitsets.Contains((int)BitsetType.FoundItem, 357));
        Assert.Equal(new uint[] { 777 }, PlayerSaveManager.LoadBitsets(f.Interest.Uid).Bits[type]);
        Assert.Empty(await f.Send(raw, 432, 305));
        // Unpacked original schema is accepted too; no recipe unlock or quest mutation occurs.
        Assert.Single(await f.Send(new CsRedDotReadFormula { FormulaIds = [777, 777, uint.MaxValue] }, 432, 306));
        Assert.Empty(PlayerSaveManager.LoadBitsets(f.Interest.Uid).Bits[type]);
    }

    [Fact]
    public async Task FormulaRead_SaveFailure_RestoresUnreadBits_WithoutSendingSuccess()
    {
        using var f = new Fixture();
        const int type = (int)BitsetType.UnreadFormula;
        f.Interest.Bitsets.Set(type, [373]);
        string blocked = Path.Combine(f.Root, "blocked"); File.WriteAllText(blocked, "occupied");
        using (PlayerSaveManager.UseIsolatedRoot(blocked))
            Assert.Empty(await f.Send(Convert.FromHexString("0A02F502"), 432, 290));
        Assert.True(f.Interest.Bitsets.Contains(type, 373));
        Assert.Single(await f.Send(Convert.FromHexString("0A02F502"), 432, 291));
        Assert.False(f.Interest.Bitsets.Contains(type, 373));
    }
}
