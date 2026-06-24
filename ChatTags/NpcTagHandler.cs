using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace EnvironmentIcons.ChatTags;

public class NpcTagHandler : ITagHandler
{
    /// <summary>
    /// Valid [npc:{npcId}]
    /// </summary>
    /// <param name="text"></param>
    /// <param name="baseColor"></param>
    /// <param name="options"></param>
    /// <returns></returns>
    TextSnippet ITagHandler.Parse(string text, Color baseColor = default, string? options = null)
    {
        var npc = new NPC();
        if (int.TryParse(text, out var npcId) && npcId < NPCLoader.NPCCount)
            npc.SetDefaults(npcId);

        if (npc.type <= NPCID.None)
            return new TextSnippet(text);

        if (options is not null)
        {
            // TODO: add options?
        }

        return new NpcSnippet(npc.type)
        {
            Text = $"[{npc.TypeName}]",
            CheckForHover = true,
            DeleteWhole = true,
        };
    }

    public static string GenerateTag(int npc)
    {
        return $"[npctag:{npc}]";
    }
}

public class NpcSnippet : TextSnippet
{
	private int _npcId;
	private BestiaryEntry _entry;

	public NpcSnippet(int npcId)
	{
		_npcId = npcId;
		_entry = Main.BestiaryDB.FindEntryByNPCID(npcId);
	}

	public override void Update()
	{
		var collectionInfo = new BestiaryUICollectionInfo()
		{
			OwnerEntry = _entry,
			UnlockState = BestiaryEntryUnlockState.CanShowPortraitOnly_1
		};
		var bounds = new Rectangle(0, 0, 30, 30);

		if (TextureAssets.Npc[_npcId].IsLoaded)
		{
			_entry.Icon.Update(collectionInfo, bounds,
			new EntryIconDrawSettings()
			{
				iconbox = bounds,
				IsHovered = CheckForHover,
				IsPortrait = false,
			});
		}
	}


	public override bool UniqueDraw(bool justCheckingString, out Vector2 size, SpriteBatch spriteBatch, Vector2 position = default, Color color = default, float scale = 1)
	{
		size = new(30, 30);

		// spritebatch is seemingly null in this case
		// TODO: what is the purpose of justCheckingString
		if (justCheckingString)
			return true;

		if (Main.netMode != NetmodeID.Server && !Main.dedServ)
		{
			if (TextureAssets.Npc[_npcId].State == ReLogic.Content.AssetState.NotLoaded)
				Main.Assets.Request<Texture2D>(TextureAssets.Npc[_npcId].Name);
		}
		var collectionInfo = new BestiaryUICollectionInfo()
		{
			OwnerEntry = _entry,
			UnlockState = BestiaryEntryUnlockState.CanShowPortraitOnly_1
		};

		if (TextureAssets.Npc[_npcId].IsLoaded)
		{
			_entry.Icon.Draw(
			collectionInfo,
			spriteBatch,
			new EntryIconDrawSettings
			{
				iconbox = new((int)position.X, (int)position.Y, (int)size.X, (int)size.Y),
				IsHovered = CheckForHover,
				IsPortrait = false,
			});
		}

		return true;
	}
}
