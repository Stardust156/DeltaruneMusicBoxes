
using DeltaruneMusicBoxes.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DeltaruneMusicBoxes.Content.Items.Placeable
{
	// Add the music box items here. I added two constructors: one that just takes the "additional" items (it already adds diamond and black dye by default)
	// For the outliers (light world??) just use the main constructor with a list of Ingredients.
	public class AnotherDayInHometown() : MusicBoxItemBase<AnotherDayInHometown, AnotherDayInHometownTile>([
		new Ingredient(ItemID.Glass),
		new Ingredient(ItemID.BlackDye),
	]);
	public class ATownCalledHometown() : MusicBoxItemBase<ATownCalledHometown, ATownCalledHometownTile>([
		new Ingredient(ItemID.Glass),
		new Ingredient(ItemID.WoodWall),
	]);
	public class GirlNextDoor() : MusicBoxItemBase<GirlNextDoor, GirlNextDoorTile>([
		new Ingredient(ItemID.Glass),
		new Ingredient(ItemID.DeerThing)
	]);
	public class YouCanAlwaysComeHome() : MusicBoxItemBase<YouCanAlwaysComeHome, YouCanAlwaysComeHomeTile>([
		new Ingredient(ItemID.Glass),
		new Ingredient(ItemID.Sofa)
	]);

	public class BeforeTheStory() : MusicBoxItemBase<BeforeTheStory, BeforeTheStoryTile>(ItemID.IronShortsword);
	public class BigShot() : MusicBoxItemBase<BigShot, BigShotTile>(ItemID.Topaz);
	public class CastleFunk() : MusicBoxItemBase<CastleFunk, CastleFunkTile>(ItemID.Teacup);
	public class DarkSanctuary() : MusicBoxItemBase<DarkSanctuary, DarkSanctuaryTile>(ItemID.MulticoloredStainedGlass);
	public class Dialtone() : MusicBoxItemBase<Dialtone, DialtoneTile>(ItemID.Wire);
	public class FieldOfHopesAndDreams() : MusicBoxItemBase<FieldOfHopesAndDreams, FieldOfHopesAndDreamsTile>(ItemID.Acorn);
	public class HammerOfJustice() : MusicBoxItemBase<HammerOfJustice, HammerOfJusticeTile>(ItemID.Emerald);
	public class Lantern() : MusicBoxItemBase<Lantern, LanternTile>(ItemID.Silk);
	public class MyCastleTown() : MusicBoxItemBase<MyCastleTown, MyCastleTownTile>(ItemID.GrayBrick);
	public class TheWorldRevolving() : MusicBoxItemBase<TheWorldRevolving, TheWorldRevolvingTile>(ItemID.Sapphire);
	public class GardenOfHopesAndDreams() : MusicBoxItemBase<GardenOfHopesAndDreams, GardenOfHopesAndDreamsTile>(ItemID.PinkDye, ItemID.Acorn);
	public class GlowingSnow() : MusicBoxItemBase<GlowingSnow, GlowingSnowTile>(ItemID.Wire, ItemID.SnowBlock);
	public class QuietAutumn() : MusicBoxItemBase<QuietAutumn, QuietAutumnTile>(ItemID.MonsterLasagna, ItemID.Acorn);
	public class TVWorld() : MusicBoxItemBase<TVWorld, TVWorldTile>(ItemID.Wire, ItemID.GoldOre);
	
	

	public class BlackKnife() : MusicBoxItemBase<BlackKnife, BlackKnifeTile>([]) {

		/// <summary>
		/// Black knife uses a conditional recipe based on whether or not MagicStorage is active
		/// </summary>
		public override void AddRecipes() {
			Recipe recipe = CreateRecipe();

			if (ModLoader.TryGetMod("MagicStorage", out Mod magicStorage)
				&& magicStorage.TryFind("ShadowDiamond", out ModItem shadowDiamond))
			{
				recipe.AddIngredient(shadowDiamond);
				recipe.AddIngredient(ItemID.Diamond);
			}
			else
			{
				recipe.AddIngredient(ItemID.Diamond, 2);
			}

			recipe.AddIngredient(ItemID.BlackDye);
			recipe.AddTile(CraftingItemID);
			recipe.Register();
		}
	}
		public class TGD() : MusicBoxItemBase<TGD, TGDTile>([]) {

		/// <summary>
		/// TGD uses a conditional recipe based on whether or not Thorium and Calamity are active
		/// </summary>
		public override void AddRecipes() {
			Recipe recipe = CreateRecipe();

			if (ModLoader.TryGetMod("Calamity", out Mod calamity)
				&& calamity.TryFind("SomaPrime", out ModItem somaPrime))
			{
				recipe.AddIngredient(somaPrime);
			}
			if (ModLoader.TryGetMod("Thorium", out Mod thorium)
				&& thorium.TryFind("DivineLotus", out ModItem divineLotus))
			{
				recipe.AddIngredient(divineLotus);
			}

			recipe.AddIngredient(ItemID.MusicBox);
			recipe.AddTile(CraftingItemID);
			recipe.Register();
		}
	}
}
