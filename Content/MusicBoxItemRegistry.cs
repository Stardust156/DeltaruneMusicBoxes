
using DeltaruneMusicBoxes.Content.Tiles;
using Microsoft.Xna.Framework;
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
	public class Guardian() : MusicBoxItemBase<Guardian, GuardianTile>([
		new Ingredient(ItemID.Diamond,2),
		new Ingredient(ItemID.BlackDye,2),
		new Ingredient(ItemID.LightsBane)
	]){
		protected override Color tooltipColor => Color.Black;
	}
	public class NeverendingNight() : MusicBoxItemBase<NeverendingNight, NeverendingNightTile>([
		new Ingredient(ItemID.Diamond),
		new Ingredient(ItemID.BlackDye,2),
		new Ingredient(ItemID.Glass),
		new Ingredient(ItemID.BlueStainedGlass)
	]);

	public class BeforeTheStory() : MusicBoxItemBase<BeforeTheStory, BeforeTheStoryTile>(ItemID.IronShortsword);
	public class Man() : MusicBoxItemBase<Man, ManTile>([
		ItemID.Mannequin, 
		ItemID.Acorn
		]){
		protected override Color tooltipColor => Color.DimGray;
	};
	public class EggRoom5() : MusicBoxItemBase<EggRoom5, EggRoom5Tile>([
		ItemID.Mannequin, 
	ItemID.Daybloom
	]){
		protected override Color tooltipColor => Color.DimGray;
	};
		public class AnotherHim() : MusicBoxItemBase<AnotherHim, AnotherHimTile>([
		ItemID.Mannequin, 
	ItemID.LifeCrystal
	]){
		protected override Color tooltipColor => Color.DimGray;
	};
	public class BigShot() : MusicBoxItemBase<BigShot, BigShotTile>(ItemID.Topaz){
		protected override Color tooltipColor => Color.Yellow;
	}
	public class CastleFunk() : MusicBoxItemBase<CastleFunk, CastleFunkTile>(ItemID.Teacup);
	public class ACybersWorld() : MusicBoxItemBase<ACybersWorld, ACybersWorldTile>(ItemID.Wire,ItemID.Mouse);
	public class TVTime() : MusicBoxItemBase<TVTime, TVTimeTile>(ItemID.TVHeadPants,ItemID.TVHeadSuit,ItemID.TVHeadMask);
	public class RunningSky() : MusicBoxItemBase<RunningSky, RunningSkyTile>(ItemID.Sunflower,ItemID.Moonglow,ItemID.Waterleaf,ItemID.Deathweed,ItemID.Fireblossom,ItemID.Daybloom,ItemID.Shiverthorn);
	public class SunsetOfSevenSuns() : MusicBoxItemBase<SunsetOfSevenSuns, SunsetOfSevenSunsTile>(ItemID.Sunflower);
	public class DarkSanctuary() : MusicBoxItemBase<DarkSanctuary, DarkSanctuaryTile>(ItemID.MulticoloredStainedGlass);
	public class Dialtone() : MusicBoxItemBase<Dialtone, DialtoneTile>(ItemID.Wire);
	public class FieldOfHopesAndDreams() : MusicBoxItemBase<FieldOfHopesAndDreams, FieldOfHopesAndDreamsTile>(ItemID.Acorn);
	public class HammerOfJustice() : MusicBoxItemBase<HammerOfJustice, HammerOfJusticeTile>(ItemID.Emerald){
		protected override Color tooltipColor => Color.DarkSeaGreen;
	}
	public class Lantern() : MusicBoxItemBase<Lantern, LanternTile>(ItemID.Silk);
	public class MyCastleTown() : MusicBoxItemBase<MyCastleTown, MyCastleTownTile>(ItemID.GrayBrick);
	public class TheWorldRevolving() : MusicBoxItemBase<TheWorldRevolving, TheWorldRevolvingTile>(ItemID.Sapphire){
		protected override Color tooltipColor => Color.RoyalBlue;
	}
	public class GardenOfHopesAndDreams() : MusicBoxItemBase<GardenOfHopesAndDreams, GardenOfHopesAndDreamsTile>(ItemID.PinkDye, ItemID.Acorn);
	public class GlowingSnow() : MusicBoxItemBase<GlowingSnow, GlowingSnowTile>(ItemID.Wire, ItemID.SnowBlock);
	public class QuietAutumn() : MusicBoxItemBase<QuietAutumn, QuietAutumnTile>(ItemID.MonsterLasagna, ItemID.Acorn);
	public class TVWorld() : MusicBoxItemBase<TVWorld, TVWorldTile>(ItemID.Wire, ItemID.GoldOre);
	public class FlowerMan() : MusicBoxItemBase<FlowerMan, FlowerManTile>(ItemID.Daybloom);
	public class TheThirdSanctuary() : MusicBoxItemBase<TheThirdSanctuary, TheThirdSanctuaryTile>(ItemID.BlueStainedGlass);
	public class TheSecondSanctuary() : MusicBoxItemBase<TheSecondSanctuary, TheSecondSanctuaryTile>(ItemID.PurpleStainedGlass);
	public class QuietGlade() : MusicBoxItemBase<QuietGlade, QuietGladeTile>(ItemID.Blinkroot);
	public class ScarletForest() : MusicBoxItemBase<ScarletForest, ScarletForestTile>(ItemID.RedDye, ItemID.Acorn);
	public class WelcomeToTheGreenRoom() : MusicBoxItemBase<WelcomeToTheGreenRoom, WelcomeToTheGreenRoomTile>(ItemID.GreenDye, ItemID.TVHeadMask);
	public class CutieMewMewMagic() : MusicBoxItemBase<CutieMewMewMagic, CutieMewMewMagicTile>(ItemID.PinkDye, ItemID.LicenseCat, ItemID.TargetDummy) {
		protected override Color tooltipColor => Color.Pink;
	}
	public class Fireplace() : MusicBoxItemBase<Fireplace, FireplaceTile>(ItemID.Campfire, ItemID.Book);

	public class BlackKnife() : MusicBoxItemBase<BlackKnife, BlackKnifeTile>([])
	{
		protected override Color tooltipColor => Color.Black;

		/// <summary>
		/// Black knife uses a conditional recipe based on whether or not MagicStorage is active
		/// </summary>
		public override void AddRecipes() {
			Recipe recipe = CreateRecipe();

			if (ModLoader.TryGetMod("MagicStorage", out Mod magicStorage)
				&& magicStorage.TryFind("ShadowDiamond", out ModItem shadowDiamond)) {
				recipe.AddIngredient(shadowDiamond);
				recipe.AddIngredient(ItemID.Diamond);
			}
			else {
				recipe.AddIngredient(ItemID.Diamond, 2);
			}

			recipe.AddIngredient(ItemID.BlackDye);
			recipe.AddTile(CraftingItemID);
			recipe.Register();
		}
	}
	public class TGD() : MusicBoxItemBase<TGD, TGDTile>([])
	{

		/// <summary>
		/// TGD uses a conditional recipe based on whether or not Thorium and Calamity are active
		/// </summary>
		public override void AddRecipes() {
			if (ModLoader.TryGetMod("CalamityMod", out Mod calamity) && ModLoader.TryGetMod("ThoriumMod", out Mod thorium)
				&& calamity.TryFind("SomaPrime", out ModItem somaPrime) && thorium.TryFind("DivineLotus", out ModItem divineLotus)) {
				Recipe recipe = CreateRecipe();
				recipe.AddIngredient(somaPrime);
				recipe.AddIngredient(divineLotus);
				recipe.AddIngredient(ItemID.MusicBox);
				recipe.AddTile(CraftingItemID);
				recipe.Register();
			}
		}
	}
	public class TFlowerMan() : MusicBoxItemBase<TFlowerMan, TFlowerManTile>([])
	{

		/// <summary>
		/// TGD uses a conditional recipe based on whether or not Thorium and Calamity are active
		/// </summary>
		public override void AddRecipes() {
			if (ModLoader.TryGetMod("CalamityMod", out Mod calamity)
				&& calamity.TryFind("AuricBar", out ModItem auricbar)) {
				Recipe recipe = CreateRecipe();
				recipe.AddIngredient(auricbar);
				recipe.AddIngredient<FlowerMan>();
				recipe.AddTile(CraftingItemID);
				recipe.Register();
			}
		}
	}

}
