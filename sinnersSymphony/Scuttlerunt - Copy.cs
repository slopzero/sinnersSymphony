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
    class Scuttlerunt
    {
		public static void Add()
		{
			Enemy scuttlerunt = new Enemy();
			scuttlerunt.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/scuttlerunt/scuttlerunt.prefab").AddComponent<EnemyInFieldLayout>();
			scuttlerunt.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/scuttleruntgibs.prefab").GetComponent<ParticleSystem>();
			scuttlerunt.prefab.SetDefaultParams();
			scuttlerunt.combatSprite = ResourceLoader.LoadSprite("ScuttleruntOverworld", 32, null);
			scuttlerunt.overworldAliveSprite = ResourceLoader.LoadSprite("ScuttleruntOverworld", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			scuttlerunt.overworldDeadSprite = ResourceLoader.LoadSprite("ScuttleruntOverworldDead", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			scuttlerunt.hurtSound = LoadedAssetsHandler.GetEnemy("Keko_EN").damageSound;
			scuttlerunt.deathSound = LoadedAssetsHandler.GetEnemy("Keko_EN").deathSound;
			scuttlerunt.name = "Scuttlerunt";
			scuttlerunt.healthColor = Pigments.Red;
			scuttlerunt.size = 1;
			scuttlerunt.entityID = (EntityIDs)648729;
			scuttlerunt.health = 25;
			scuttlerunt.passives = new BasePassiveAbilitySO[]
			{
				LoadedAssetsHandler.GetCharcater("MiniMordrake_CH").passiveAbilities[0],
				Passives.Skittish,
			};
			scuttlerunt.exitEffects = new Effect[]
			{
			};
			scuttlerunt.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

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


			CustomOpponentTargetting_BySlot_Index directop = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			directop._frontOffsets = new int[]
			{
				1
			};
			directop._slotPointerDirections = new int[1];

			Targetting_BySlot_Index targetting_BySlot_Index = ScriptableObject.CreateInstance<Targetting_BySlot_Index>();
			targetting_BySlot_Index.getAllies = true;
			targetting_BySlot_Index.allSelfSlots = true;
			targetting_BySlot_Index.slotPointerDirections = new int[1];

			Targetting_ByUnit_Side allenemies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
			allenemies.getAllies = false;

			Targetting_ByUnit_Side allallies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
			allallies.getAllies = true;

			GenerateColorManaEffect blueprod = (ScriptableObject.CreateInstance<GenerateColorManaEffect>());
			blueprod.mana = Pigments.Blue;

			ApplyShieldSlotEffect shieldbeprev = (ScriptableObject.CreateInstance<ApplyShieldSlotEffect>());
			shieldbeprev._usePreviousExitValue = true;

			DamageEffect shielddam = (ScriptableObject.CreateInstance<DamageEffect>());
			shielddam._ignoreShield = true;

			PreviousEffectCondition prevfailed = (ScriptableObject.CreateInstance<PreviousEffectCondition>());
			prevfailed.wasSuccessful = false;

			PreviousEffectCondition prevsuccess = (ScriptableObject.CreateInstance<PreviousEffectCondition>());
			prevsuccess.wasSuccessful = true;

			Ability birth = new Ability();
			birth.name = "Birth Cycle";
			birth.description = "Deal a painful amount of shield-piercing damage to the opposing party member. If this attack succeeds, spawn a Scuttlerunt.";
			birth.effects = new Effect[2];
			birth.effects[0] = new Effect(shielddam, 4, IntentType.Damage_3_6, Slots.Front, null);
			birth.effects[1] = new Effect(ScriptableObject.CreateInstance<SpawnScuttleruntEffect>(), 1, IntentType.Other_Spawn, Slots.Self, prevsuccess);
			birth.animationTarget = Slots.Front;
			birth.visuals = LoadedAssetsHandler.GetEnemy("Zeitgeist_EN").abilities[1].ability.visuals;
			birth.rarity = 15;

			SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapRight._swapRight = true;

			HealEffect healbyprev = ScriptableObject.CreateInstance<HealEffect>();
			healbyprev.usePreviousExitValue = true;

			Ability ferment = new Ability();
			ferment.name = "Fermentation";
			ferment.description = "Instantly kill this enemy. Increase infestation of all allies by 1.";
			ferment.effects = new Effect[2];
			ferment.effects[0] = new Effect(ScriptableObject.CreateInstance<DirectDeathEffect>(), 1, IntentType.Damage_Death, Slots.Self, null);
			ferment.effects[1] = new Effect(ScriptableObject.CreateInstance<IncreaseInfestation>(), 1, IntentType.Misc, allallies, null);
			ferment.animationTarget = Slots.Self;
			ferment.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[1].ability.visuals;
			ferment.rarity = 5;

			Ability mandibles = new Ability();
			mandibles.name = "Mandibles";
			mandibles.description = "Deal a painful amount of shield-piercing damage to the left and right party members.";
			mandibles.effects = new Effect[1];
			mandibles.effects[0] = new Effect(shielddam, 4, IntentType.Damage_3_6, Slots.LeftRight, null);
			mandibles.animationTarget = Slots.LeftRight;
			mandibles.visuals = LoadedAssetsHandler.GetEnemy("Keko_EN").abilities[1].ability.visuals;
			mandibles.rarity = 25;

			scuttlerunt.abilities = new Ability[]
			{
				birth,
				ferment,
				mandibles
			};
			scuttlerunt.AddEnemy();
		}
	}
}
