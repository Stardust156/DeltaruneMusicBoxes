using DeltaruneMusicBoxes.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DeltaruneMusicBoxes.Content.Items.Placeable
{
	public class BlackKnife : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.CanGetPrefixes[Type] = false; // music boxes can't get prefixes in vanilla
			ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox; // recorded music boxes transform into the basic form in shimmer

			// The following code links the music box's item and tile with a music track:
			//   When music with the given ID is playing, equipped music boxes have a chance to change their id to the given item type.
			//   When an item with the given item type is equipped, it will play the music that has musicSlot as its ID.
			//   When a tile with the given type and Y-frame is nearby, if its X-frame is >= 36, it will play the music that has musicSlot as its ID.
			// When getting the music slot, you should not add the file extensions!
			MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Assets/Music/BlackKnife"), ModContent.ItemType<BlackKnife>(), ModContent.TileType<BlackKnifeTile>());
		}

		public override void SetDefaults() {
			Item.DefaultToMusicBox(ModContent.TileType<BlackKnifeTile>(), 0);
		}
				public override void AddRecipes() 
		{
			Recipe recipe = CreateRecipe();
			
			recipe.AddIngredient(ItemID.BlackDye);
			if (ModLoader.TryGetMod("MagicStorage", out Mod magicStorage) && magicStorage.TryFind("ShadowDiamond", out ModItem shadowDiamond)) { 
				recipe.AddIngredient(shadowDiamond);
				recipe.AddIngredient(ItemID.Diamond);
			} else {
				recipe.AddIngredient(ItemID.Diamond, 2);
			}
			recipe.AddTile(TileID.Anvils);
			recipe.Register();
		}
	}
}
