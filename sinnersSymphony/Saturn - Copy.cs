using System;
using BepInEx;
using BrutalAPI;
using UnityEngine;
using BepInEx.Bootstrap;
using MonoMod.RuntimeDetour;
using System.Reflection;
using Album;

namespace sinnersSymphony
{
	class Saturn
	{
		public static void Add()
		{

			AttackVisualsSO devouranim = ScriptableObject.CreateInstance<AttackVisualsSO>();
			devouranim.audioReference = "event:/DevourSound";
			devouranim.isAnimationFullScreen = true;
			devouranim.animation = sinnersSymphony.assetBundle.LoadAsset<AnimationClip>("Assets/Saturn/SaturnDevourAnimation.anim");

			HealEffect healbyprev = (ScriptableObject.CreateInstance<HealEffect>());
			healbyprev.usePreviousExitValue = true;

			ConsumeAllColorManaEffect conred = ScriptableObject.CreateInstance<ConsumeAllColorManaEffect>();
			conred._consumeMana = Pigments.Red;

			PreviousEffectCondition prevfail = ScriptableObject.CreateInstance<PreviousEffectCondition>();
			prevfail.wasSuccessful = false;

			Targetting_BySlot_Index allself = ScriptableObject.CreateInstance<Targetting_BySlot_Index>();
			allself.getAllies = true;
			allself.allSelfSlots = true;
			allself.slotPointerDirections = new int[1];

			AnimationVisualsIfUnitEffect animifunit = ScriptableObject.CreateInstance<AnimationVisualsIfUnitEffect>();
			animifunit._noUnitVisuals = null;
			animifunit._visuals = devouranim;

			Ability bloodbath = new Ability();
			bloodbath.name = "Blood Bath";
			bloodbath.description = "Consume all red pigment in the pigment tray. Heal Saturn a little health for every pigment consumed. If no pigment is consumed, apply 2 Frail to Saturn.";
			bloodbath.effects = new Effect[3];
			bloodbath.effects[0] = new Effect(conred, 10, IntentType.Mana_Consume, Slots.Front);
			bloodbath.effects[1] = new Effect(healbyprev, 2, IntentType.Heal_1_4, Slots.Self, null);
			bloodbath.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(), 2, IntentType.Status_Frail, Slots.Self, prevfail);
			bloodbath.animationTarget = allself;
			bloodbath.visuals = LoadedAssetsHandler.GetCharacterAbility("WasteAway_1_A").visuals;
			bloodbath.rarity = 0;

			Enemy Saturn = new Enemy();
			Saturn.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/saturn/saturn.prefab").AddComponent<EnemyInFieldLayout>();
			Saturn.prefab._gibs = null;
			Saturn.prefab.SetDefaultParams();
			Saturn.priority = 1;
			Saturn.combatSprite = ResourceLoader.LoadSprite("SaturnIcon", 32, null);
			Saturn.overworldAliveSprite = ResourceLoader.LoadSprite("SaturnIcon", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			Saturn.overworldDeadSprite = ResourceLoader.LoadSprite("SaturnIcon", 32, new Vector2?(new Vector2(0.5f, 0.5f)));
			Saturn.hurtSound = LoadedAssetsHandler.GetCharcater("Agon_CH").damageSound;
			Saturn.deathSound = LoadedAssetsHandler.GetCharcater("Agon_CH").deathSound;
			Saturn.name = "Saturn";
			Saturn.healthColor = Pigments.Red;
			Saturn.size = 3;
			Saturn.entityID = (EntityIDs)746379;
			Saturn.health = 200;
			Saturn.passives = new BasePassiveAbilitySO[]
			{
				Passives.Multiattack,
				Passives.Anchored,
				LoadedAssetsHandler.GetEnemy("Xiphactinus_EN").passiveAbilities[1]
			};
			Saturn.passives[2] = UnityEngine.Object.Instantiate<BasePassiveAbilitySO>(Saturn.passives[2]);
			Saturn.passives[2]._passiveName = "Blood Bath";
			Saturn.passives[2]._enemyDescription = "This enemy performs 'Blood Bath' as an additional attack at the end of each turn.";
			((ExtraAttackPassiveAbility)Saturn.passives[2])._extraAbility.ability = bloodbath.EnemyAbility().ability;
			Saturn.passives[0] = UnityEngine.Object.Instantiate<BasePassiveAbilitySO>(Saturn.passives[0]);
			Saturn.passives[0]._passiveName = "Multiattack(3)";
			Saturn.passives[0]._enemyDescription = "This enemy will perform 3 actions each turn.";
			Debug.Log("YOU JUST GOT DEBUGGED");
			((IntegerSetterPassiveAbility)Saturn.passives[0]).integerValue = 2;
			SpecialSceneEndingSetUpEffect endgame = ScriptableObject.CreateInstance<SpecialSceneEndingSetUpEffect>();
			endgame._shouldCombatEnd = false;
			endgame._specialScene = SpecialSceneType.HardEnding;
			Saturn.enterEffects = new Effect[]
			{
				new Effect(endgame, 1, null, Slots.Self, null)
			};
			Saturn.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

			CustomOpponentTargetting_BySlot_Index leftop = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			leftop._frontOffsets = new int[]
			{
				0
			};
			leftop._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index rightop = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			rightop._frontOffsets = new int[]
			{
				2
			};
			rightop._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index leftrightop = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			leftrightop._frontOffsets = new int[]
			{
				0,
				2
			};
			leftrightop._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index directop = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			directop._frontOffsets = new int[]
			{
				1
			};
			directop._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index farleft = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			farleft._frontOffsets = new int[]
			{
				-1
			};
			farleft._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index farright = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			farright._frontOffsets = new int[]
			{
				3
			};
			farright._slotPointerDirections = new int[1];

			Targetting_BySlot_Index targetting_BySlot_Index = ScriptableObject.CreateInstance<Targetting_BySlot_Index>();
			allself.getAllies = true;
			allself.allSelfSlots = true;
			allself.slotPointerDirections = new int[1];

			Targetting_ByUnit_Side allenemies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
			allenemies.getAllies = false;

			Targetting_ByUnit_Side allallies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
			allallies.getAllies = true;

			GenerateColorManaEffect blueprod = (ScriptableObject.CreateInstance<GenerateColorManaEffect>());
			blueprod.mana = Pigments.Blue;

			ApplyShieldSlotEffect shieldbeprev = (ScriptableObject.CreateInstance<ApplyShieldSlotEffect>());
			shieldbeprev._usePreviousExitValue = true;

			PreviousEffectCondition success = (ScriptableObject.CreateInstance<PreviousEffectCondition>());
			success.wasSuccessful = true;



			Ability Feast = new Ability();
			Feast.name = "Feast of Flesh";
			Feast.description = "Devour the directly opposing party member. Miraculously heal Saturn if the enemy if a party member is consumed. \"The strong devour the weak...\"";
			Feast.effects = new Effect[3];
			Feast.effects[0] = new Effect(animifunit, 1, null, directop, null);
			Feast.effects[1] = new Effect(ScriptableObject.CreateInstance<DirectDeathEffect>(), 1, (IntentType)33034, directop, null);
			Feast.effects[2] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 40, IntentType.Heal_21, Slots.Self, success);
			Feast.animationTarget = Slots.Self;
			Feast.visuals = null;
			Feast.rarity = 10;

			SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapRight._swapRight = true;

			Ability flatten = new Ability();
			flatten.name = "Flatten";
			flatten.description = "Deal a painful amount of damage and apply 2 frail to the left and right opposing party members.";
			flatten.effects = new Effect[2];
			flatten.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 5, IntentType.Damage_3_6, leftrightop, null);
			flatten.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(), 2, IntentType.Status_Frail, leftrightop, null);
			flatten.animationTarget = leftrightop;
			flatten.visuals = LoadedAssetsHandler.GetEnemyAbility("FallingSkies_A").visuals;
			flatten.rarity = 10;

			PreviousEffectCondition prevfailed = (ScriptableObject.CreateInstance<PreviousEffectCondition>());
			prevfailed.wasSuccessful = false;

			Ability sustenance = new Ability();
			sustenance.name = "Sustenance";
			sustenance.description = "Deal an Agonizing amount of damage to the left and right allies. Heal Saturn equal to the damage dealt.";
			sustenance.effects = new Effect[2];
			sustenance.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 10, IntentType.Damage_7_10, Slots.Sides);
			sustenance.effects[1] = new Effect(healbyprev, 1, IntentType.Heal_5_10, Slots.Self, null); 
			sustenance.animationTarget = Slots.Sides;
			sustenance.visuals = LoadedAssetsHandler.GetCharacterAbility("Absolve_1_A").visuals;
			sustenance.rarity = 5;

			Ability drag = new Ability();
			drag.name = "Drag the Scraps";
			drag.description = "Deal a little damage and apply 2 ruptured to the left party member. Move them towards Saturn.";
			drag.effects = new Effect[3];
			drag.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 2, IntentType.Damage_1_2, Slots.Left);
			drag.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(), 2, IntentType.Status_Ruptured, Slots.Left, null);
			drag.effects[2] = new Effect(SwapRight, 1, IntentType.Swap_Right, Slots.Left, null);
			drag.animationTarget = Slots.Left;
			drag.visuals = LoadedAssetsHandler.GetEnemyAbility("Talons_A").visuals;
			drag.rarity = 10;

			Ability scrape = new Ability();
			scrape.name = "Scrounge the Scraps";
			scrape.description = "Deal a little damage and apply 2 ruptured to the right party member. Move them towards Saturn.";
			scrape.effects = new Effect[3];
			scrape.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 2, IntentType.Damage_1_2, Slots.Right);
			scrape.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(), 2, IntentType.Status_Ruptured, Slots.Right, null);
			scrape.effects[2] = new Effect(SwapLeft, 1, IntentType.Swap_Left, Slots.Right, null);
			scrape.animationTarget = Slots.Right;
			scrape.visuals = LoadedAssetsHandler.GetEnemyAbility("Talons_A").visuals;
			scrape.rarity = 10;

			

			Saturn.abilities = new Ability[]
			{
				Feast,
				flatten,
				sustenance,
				drag,
				scrape,
				bloodbath
			};
			Saturn.AddEnemy();
		}
	}
}
