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
    class Harbinger
    {
		public static void Add()
		{
			Enemy harbinger = new Enemy();
			harbinger.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/harbinger/harbinger.prefab").AddComponent<EnemyInFieldLayout>();
			harbinger.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/harbingergibs.prefab").GetComponent<ParticleSystem>();
			harbinger.prefab.SetDefaultParams();
			harbinger.combatSprite = ResourceLoader.LoadSprite("HarbingerOverworld", 32, null);
			harbinger.overworldAliveSprite = ResourceLoader.LoadSprite("HarbingerOverworld", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			harbinger.overworldDeadSprite = ResourceLoader.LoadSprite("HarbingerOverworldDead", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			harbinger.hurtSound = LoadedAssetsHandler.GetEnemy("Revola_EN").damageSound;
			harbinger.deathSound = LoadedAssetsHandler.GetEnemy("Revola_EN").deathSound;
			harbinger.name = "Harbinger";
			harbinger.healthColor = Pigments.Red;
			harbinger.size = 1;
			harbinger.entityID = (EntityIDs)37649;
			harbinger.health = 25;
			harbinger.passives = new BasePassiveAbilitySO[]
			{
				Passives.Slippery,
			};
			harbinger.exitEffects = new Effect[]
			{
			};
			harbinger.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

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

			GenerateColorManaEffect blueprod = (ScriptableObject.CreateInstance<GenerateColorManaEffect>());
			blueprod.mana = Pigments.Blue;

			Ability shred = new Ability();
			shred.name = "Shred";
			shred.description = "Deal a painful amount of damage and apply 3 ruptured to the opposing party member. Move the opposing party member left or right.";
			shred.effects = new Effect[3];
			shred.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 5, IntentType.Damage_3_6, Slots.Front, null);
			shred.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(), 3, IntentType.Status_Ruptured, Slots.Front, null);
			shred.effects[2] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, IntentType.Swap_Sides, Slots.Front, null);
			shred.animationTarget = Slots.Front;
			shred.visuals = LoadedAssetsHandler.GetCharcater("Bimini_CH").rankedData[0].rankAbilities[0].ability.visuals;
			shred.rarity = 15;

			SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
            SwapRight._swapRight = true;

            Ability shaver = new Ability();
			shaver.name = "Skin Shaver";
			shaver.description = "Apply 2 Ruptured to the left, right and opposing party members. Move the opposing party member left or right.";
			shaver.effects = new Effect[2];
			shaver.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(), 2, IntentType.Status_Ruptured, Slots.FrontLeftRight, null);
			shaver.effects[1] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, IntentType.Swap_Sides, Slots.Front, null);
			shaver.animationTarget = Slots.FrontLeftRight;
			shaver.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[1].ability.visuals;
			shaver.rarity = 10;

			PreviousEffectCondition prevfailed = (ScriptableObject.CreateInstance<PreviousEffectCondition>());
			prevfailed.wasSuccessful = false;

			Ability dissect = new Ability();
			dissect.name = "Dissect";
			dissect.description = "Deal an Agonizing amount of damage to the opposing party member. If this attack fails, apply 1 ruptured to all party members.";
			dissect.effects = new Effect[2];
			dissect.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 8, IntentType.Damage_7_10, Slots.Front, null);
			dissect.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(), 1, IntentType.Status_Ruptured, allenemies, prevfailed);
			dissect.animationTarget = Slots.Front;
			dissect.visuals = LoadedAssetsHandler.GetCharcater("Bimini_CH").rankedData[0].rankAbilities[1].ability.visuals;
			dissect.rarity = 5;

			harbinger.abilities = new Ability[]
			{
				shred,
				shaver,
				dissect
			};
			harbinger.AddEnemy();
		}
	}
}
