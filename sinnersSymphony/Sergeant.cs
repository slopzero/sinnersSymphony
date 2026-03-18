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
	class Sergeant
	{
		public static void Add()
		{

			AttackVisualsSO snipeanim = ScriptableObject.CreateInstance<AttackVisualsSO>();
			snipeanim.audioReference = "event:/SnipeSound";
			snipeanim.isAnimationFullScreen = true;
			snipeanim.animation = sinnersSymphony.assetBundle.LoadAsset<AnimationClip>("Assets/Sergeant/SergeantSnipeAnimation.anim");
			Debug.Log("Debug Check");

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
			animifunit._visuals = snipeanim;


			Enemy Sergeant = new Enemy();
			Sergeant.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/sergeant/sergeant.prefab").AddComponent<EnemyInFieldLayout>();
			Sergeant.prefab._gibs = null;
			Sergeant.prefab.SetDefaultParams();
			Sergeant.priority = 1;
			Sergeant.combatSprite = ResourceLoader.LoadSprite("SergeantIcon", 32, null);
			Sergeant.overworldAliveSprite = ResourceLoader.LoadSprite("SergeantIcon", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			Sergeant.overworldDeadSprite = ResourceLoader.LoadSprite("SergeantIcon", 32, new Vector2?(new Vector2(0.5f, 0.5f)));
			Sergeant.hurtSound = LoadedAssetsHandler.GetCharcater("Boyle_CH").damageSound;
			Sergeant.deathSound = LoadedAssetsHandler.GetCharcater("Boyle_CH").deathSound;
			Debug.Log("Debug Check");
			Sergeant.name = "Sergeant";
			Sergeant.healthColor = Pigments.Red;
			Sergeant.size = 3;
			Sergeant.entityID = (EntityIDs)13524626;
			Sergeant.health = 90;
			Sergeant.passives = new BasePassiveAbilitySO[]
			{
				Passives.Forgetful,
				Passives.Anchored,
			};
			Sergeant.enterEffects = new Effect[]
			{
			};
			Sergeant.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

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

			CustomOpponentTargetting_BySlot_Index farleftright = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			farleftright._frontOffsets = new int[]
			{
				-1,
				3
			};
			farleftright._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index allop = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			allop._frontOffsets = new int[]
			{
				0,
				1,
				2
			};
			allop._slotPointerDirections = new int[1];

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

			DamageToHighestEffect snipedam = ScriptableObject.CreateInstance<DamageToHighestEffect>();
			snipedam._ignoreShield = true;
			snipedam._usesInfect = false;
			snipedam._infection = 0;

			Ability Snipe = new Ability();
			Snipe.name = "Snipe";
			Snipe.description = "Deal a lethal amount of shield piercing damage to one of the party members with the highest health. \"You're not going anywhere.\"";
			Snipe.effects = new Effect[1];
			Snipe.effects[0] = new Effect(snipedam, 20, IntentType.Damage_16_20, allenemies, null);
			Snipe.animationTarget = Slots.Self;
			Snipe.visuals = snipeanim;
			Snipe.rarity = 1;
			Debug.Log("Debug Check");

			SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapRight._swapRight = true;

			Ability Frags = new Ability();
			Frags.name = "Frags";
			Frags.description = "Deal a painful amount of damage to the far left and far right party members. 50% chance to stun far left and far right party members.";
			Frags.effects = new Effect[3];
			Frags.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 4, IntentType.Damage_3_6, Slots.LeftRight, null);
			Frags.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyStunnedEffect>(), 1, (IntentType)570434, Slots.Left, Conditions.Chance(50));
			Frags.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyStunnedEffect>(), 1, (IntentType)570434, Slots.Right, Conditions.Chance(50));
			Frags.animationTarget = Slots.LeftRight;
			Frags.visuals = LoadedAssetsHandler.GetCharacterAbility("WholeAgain_1_A").visuals;
			Frags.rarity = 20;

			PreviousEffectCondition prevfailed = (ScriptableObject.CreateInstance<PreviousEffectCondition>());
			prevfailed.wasSuccessful = false;

			Ability treads = new Ability();
			treads.name = "Treads";
			treads.description = "Deal a painful amount of damage to the opposing party members and move them each left or right.";
			treads.effects = new Effect[2];
			treads.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 6, IntentType.Damage_3_6, allop);
			treads.effects[1] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, IntentType.Swap_Sides, allop, null);
			treads.animationTarget = allop;
			treads.visuals = LoadedAssetsHandler.GetEnemyAbility("Crush_A").visuals;
			treads.rarity = 20;

			Ability defensive = new Ability();
			defensive.name = "Defensive Maneuver";
			defensive.description = "Applies 7 shield to all enemy positions. \"The best offense is a good defense.\"";
			defensive.effects = new Effect[2];
			defensive.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 7, IntentType.Field_Shield, allself);
			defensive.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 7, IntentType.Field_Shield, Slots.Sides);
			defensive.animationTarget = allallies;
			defensive.visuals = LoadedAssetsHandler.GetCharacterAbility("Entrenched_1_A").visuals;
			defensive.rarity = 20;
			Debug.Log("Debug Check");

			Sergeant.abilities = new Ability[]
			{
				Snipe,
				Frags,
				treads,
				defensive
			};
			Sergeant.AddEnemy();

			PerformEffectPassiveAbility harzard = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
			harzard._passiveName = "Hazardous";
			harzard.passiveIcon = ResourceLoader.LoadSprite("AmmoIcon", 1, null);
			harzard.type = (PassiveAbilityTypes)664424233;
			harzard._enemyDescription = "Upon death, stun all enemies";
			harzard._characterDescription = "This party member's countdown increases by 1 at the start of each turn. If this party member's Countdown reaches 10, they will instantly die.";
			harzard.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
			{
				new Effect(ScriptableObject.CreateInstance<ApplyStunnedEffect>(), 1, null, allallies, null),
			});
			harzard._triggerOn = new TriggerCalls[]
			{
				TriggerCalls.OnDeath
			};

			Enemy AmmoCrate = new Enemy();
			AmmoCrate.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/sergeant/crate.prefab").AddComponent<EnemyInFieldLayout>();
			AmmoCrate.prefab._gibs = null;
			AmmoCrate.prefab.SetDefaultParams();
			AmmoCrate.priority = 1;
			AmmoCrate.combatSprite = ResourceLoader.LoadSprite("AmmoIcon", 32, null);
			AmmoCrate.overworldAliveSprite = ResourceLoader.LoadSprite("AmmoIcon", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			AmmoCrate.overworldDeadSprite = ResourceLoader.LoadSprite("AmmoIcon", 32, new Vector2?(new Vector2(0.5f, 0.5f)));
			AmmoCrate.hurtSound = LoadedAssetsHandler.GetCharcater("Gospel_CH").damageSound;
			AmmoCrate.deathSound = LoadedAssetsHandler.GetCharcater("Gospel_CH").deathSound;
			AmmoCrate.name = "Ammunitions Crate";
			AmmoCrate.healthColor = Pigments.Gray;
			AmmoCrate.size = 1;
			AmmoCrate.entityID = (EntityIDs)873577472;
			AmmoCrate.health = 15;
			AmmoCrate.passives = new BasePassiveAbilitySO[]
			{
				harzard,
				Passives.Withering
			};
			AmmoCrate.enterEffects = new Effect[]
			{
			};
			AmmoCrate.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();
			AmmoCrate.abilities = new Ability[]
			{
			};
			AmmoCrate.AddEnemy();
			Debug.Log("Debug Check");
		}
	}
}

