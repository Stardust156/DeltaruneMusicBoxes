using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DeltaruneMusicBoxes
{
	public class Ingredient(int itemID, int amount = 1)
	{
		public int ItemID = itemID;
		public int Amount = amount;
	}
	public abstract class MusicBoxItemBase<Item, Tile> : ModItem where Item : ModItem where Tile : ModTile
	{
		public readonly string MusicPath;
		public readonly int CraftingItemID;
		public readonly IEnumerable<Ingredient> CraftingIngredients;

		/// <summary>
		/// Since most of the recipes look the same (diamond + black dye + ___), this constructor simplifies that. The other
		/// one can still be used for abnormalities
		/// </summary>
		/// <param name="uniqueItemIDs"><see cref="ItemID"/> for what the required item is</param>
		public MusicBoxItemBase(params IEnumerable<int> uniqueItemIDs) : this(uniqueItemIDs.Select(i => new Ingredient(i)).Union([new(ItemID.Diamond), new(ItemID.BlackDye)])) { }

		public MusicBoxItemBase(IEnumerable<Ingredient> craftingIngredients, string musicPath = null, int craftingItemID = TileID.Anvils) {
			MusicPath = musicPath ?? $"Assets/Music/{Name}";
			CraftingItemID = craftingItemID;
			CraftingIngredients = craftingIngredients;
		}

		/// <summary>
		/// Override the location TMod looks for the texture
		/// </summary>
		public override string Texture => $"{Mod.Name}/Assets/Items/{Name}";

		protected virtual Color tooltipColor => Color.DarkGray;
		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			base.ModifyTooltips(tooltips);

			foreach(TooltipLine tooltip in tooltips) 
				if(tooltip.Name.StartsWith("Tooltip")) tooltip.OverrideColor = tooltipColor;
		}

		public override void SetStaticDefaults() {
			ItemID.Sets.CanGetPrefixes[Type] = false; // music boxes can't get prefixes in vanilla
			ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox; // recorded music boxes transform into the basic form in shimmer

			// The following code links the music box's item and tile with a music track:
			//   When music with the given ID is playing, equipped music boxes have a chance to change their id to the given item type.
			//   When an item with the given item type is equipped, it will play the music that has musicSlot as its ID.
			//   When a tile with the given type and Y-frame is nearby, if its X-frame is >= 36, it will play the music that has musicSlot as its ID.
			// When getting the music slot, you should not add the file extensions!
			MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, MusicPath), ModContent.ItemType<Item>(), ModContent.TileType<Tile>());
		}

		public override void SetDefaults() {
			this.Item.DefaultToMusicBox(ModContent.TileType<Tile>(), 0);
		}
		public override void AddRecipes() {
			Recipe recipe = CreateRecipe();
			foreach (Ingredient ingredient in CraftingIngredients)
				recipe.AddIngredient(ingredient.ItemID, ingredient.Amount);
			recipe.AddTile(CraftingItemID);
			recipe.Register();
		}
	}
}
