using System.Reflection;
using Alicia.Core.Network;
using Alicia.Core.Network.Packets;
using Alicia.Server.Data;
using Alicia.Server.Game;
using ProtoBuf;
using Xunit;

namespace Alicia.Tests;

public sealed class ExchangeWelcomeMailTests
{
    [Theory]
    [InlineData(61, false)]
    [InlineData(246, true)]
    public async Task FirstHubCampSendsOneMailAndClaimsCurrencyAtomically(ulong campId, bool claimAll)
    {
        using var server = new GameServer();
        var transport = (IServerTransport)server;
        transport.Tables.LoadFromAssets();
        transport.LevelData.LoadFromAssets();
        var scene = transport.LevelData.GetScene("map01_lv001")!;
        var position = scene.InteractivesById[campId].Position;
        var player = new SceneInterestManager { Uid = "exchange-welcome", IsAuthenticated = true };
        player.InitializeScene(scene, scene.SceneId, 21, new(position.X, position.Y, position.Z), new());
        player.Wallet.Diamond = 106;

        var root = Directory.CreateTempSubdirectory("alicia-exchange-welcome-");
        using var saves = PlayerSaveManager.UseIsolatedRoot(root.FullName);
        try
        {
            MailManager.RecoverExchangeWelcome(player);
            Assert.Empty(player.Mail.ExportSave().Mails);
            string blocked = Path.Combine(root.FullName, "blocked");
            File.WriteAllText(blocked, "");
            using (PlayerSaveManager.UseIsolatedRoot(blocked))
                Assert.DoesNotContain(await Activate(), frame => frame.Cmd == CmdId.ScNewMailNotify);
            Assert.Empty(player.Mail.ExportSave().Mails);
            Assert.False(player.TryGetInteractiveBool(campId, "is_enabled", out var active) && active);

            var mail = Assert.Single(await Activate(), frame => frame.Cmd == CmdId.ScNewMailNotify);
            ulong id = Assert.Single(Serializer.Deserialize<ScNewMailNotify>(mail.Body.AsSpan()).MailIdList);
            var saved = Assert.Single(PlayerSaveManager.LoadMail(player.Uid).Mails);
            Assert.Equal(id, saved.MailId);
            Assert.Contains("ESC", saved.Content);
            var item = Assert.Single(saved.Items);
            Assert.Equal("item_diamond", item.Id);
            Assert.Equal(300, item.Count);
            if (claimAll)
            {
                // Profiles created by the first build stored the sender's display name.
                var existing = PlayerSaveManager.LoadMail(player.Uid);
                Assert.Single(existing.Mails).SenderName = "Endfield";
                player.Mail.LoadFromSave(existing);
            }
            var response = Assert.Single(await Dispatch(CmdId.CsGetMail, new CsGetMail { MailIdList = [id] }));
            Assert.Equal(CmdId.ScGetMail, response.Cmd);
            var delivered = Assert.Single(Serializer.Deserialize<ScGetMail>(response.Body.AsSpan()).MailList);
            Assert.Equal("system", delivered.MailContent!.SenderName);
            Assert.Equal(saved.Content, delivered.MailContent.Content);
            Assert.Equal(item.Id, Assert.Single(delivered.ItemList).Id);
            Assert.Equal(300, Assert.Single(delivered.ItemList).Count);
            Assert.Equal(106, player.Wallet.Diamond);
            Assert.DoesNotContain(await Activate(), frame => frame.Cmd == CmdId.ScNewMailNotify);

            using (PlayerSaveManager.UseIsolatedRoot(blocked))
                Assert.DoesNotContain(await Claim(id), frame => frame.Cmd == CmdId.ScSyncWallet);
            Assert.False(Assert.Single(player.Mail.ExportSave().Mails).IsAttachmentGot);
            Assert.Equal(106, player.Wallet.Diamond);
            var claimed = await Claim(id);
            Assert.Equal(new[] { CmdId.ScSyncWallet, CmdId.ScGetMailAttachment }, claimed.Select(frame => frame.Cmd));
            Assert.Equal(new[] { id }, Serializer.Deserialize<ScGetMailAttachment>(claimed[1].Body.AsSpan()).SuccessMailIdList);
            Assert.Equal(406, PlayerSaveManager.LoadWallet(player.Uid).Diamond);
            Assert.True(Assert.Single(PlayerSaveManager.LoadMail(player.Uid).Mails).IsAttachmentGot);
            Assert.DoesNotContain(await Claim(id), frame => frame.Cmd == CmdId.ScSyncWallet);

            await Dispatch(CmdId.CsDeleteMail, new CsDeleteMail { MailId = id });
            player.Mail.LoadFromSave(PlayerSaveManager.LoadMail(player.Uid));
            MailManager.RecoverExchangeWelcome(player);
            Assert.DoesNotContain(await Activate(), frame => frame.Cmd == CmdId.ScNewMailNotify);
            Assert.Empty(player.Mail.ExportSave().Mails);

            // Existing profiles carry activation in world state and have no mail receipt.
            player.Mail.LoadFromSave(new());
            MailManager.RecoverExchangeWelcome(player);
            MailManager.RecoverExchangeWelcome(player);
            Assert.Equal(300, Assert.Single(Assert.Single(player.Mail.ExportSave().Mails).Items).Count);
        }
        finally { root.Delete(true); }

        Task<List<(CmdId Cmd, byte[] Body)>> Activate() =>
            Dispatch(CmdId.CsSceneInteractiveEventTrigger,
                new CsSceneInteractiveEventTrigger { Id = campId, SceneName = scene.SceneId, EventName = "activate" });

        Task<List<(CmdId Cmd, byte[] Body)>> Claim(ulong id) => claimAll
            ? Dispatch(CmdId.CsGetAllMailAttachment, new CsGetAllMailAttachment { MailTypeList = [0] })
            : Dispatch(CmdId.CsGetMailAttachment, new CsGetMailAttachment { MailId = id });

        async Task<List<(CmdId Cmd, byte[] Body)>> Dispatch<T>(CmdId command, T request)
        {
            using var input = new MemoryStream();
            using var output = new MemoryStream();
            Serializer.Serialize(input, request);
            await (Task)typeof(GameServer).GetMethod("DispatchCommandCoreAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(server, [output, (int)command, input.ToArray(), new CsHead { UpSeqId = 1 },
                    player.Uid, player, CancellationToken.None])!;
            var frames = new List<(CmdId Cmd, byte[] Body)>();
            byte[] raw = output.ToArray();
            for (int at = 0; at < raw.Length;)
            {
                int header = raw[at], size = raw[at + 1] | raw[at + 2] << 8;
                var head = Serializer.Deserialize<CsHead>(raw.AsSpan(at + 3, header));
                at += 3 + header;
                frames.Add(((CmdId)head.MsgId, raw[at..(at + size)]));
                at += size;
            }
            return frames;
        }
    }
}
