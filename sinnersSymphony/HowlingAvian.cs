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
    class HowlingAvian
    {
		public static void Add()
		{
			Enemy avian = new Enemy();
			avian.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/howlingavian/howlingavian.prefab").AddComponent<EnemyInFieldLayout>();
			avian.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/howlingaviangibs.prefab").GetComponent<ParticleSystem>();
			avian.prefab.SetDefaultParams();
			avian.combatSprite = ResourceLoader.LoadSprite("HowlingAvianOverworld", 32, null);
			avian.overworldAliveSprite = ResourceLoader.LoadSprite("HowlingAvianOverworld", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			avian.overworldDeadSprite = ResourceLoader.LoadSprite("HowlingAvianOverworldDead", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			avian.hurtSound = LoadedAssetsHandler.GetEnemy("Scrungie_EN").damageSound;
			avian.deathSound = LoadedAssetsHandler.GetEnemy("Scrungie_EN").deathSound;
			avian.name = "Howling Avian";
			avian.healthColor = Pigments.Red;
			avian.size = 1;
			avian.entityID = (EntityIDs)52649;
			avian.health = 25;
			avian.passives = new BasePassiveAbilitySO[]
			{
			};
			avian.exitEffects = new Effect[]
			{
			};
			avian.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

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

			SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapRight._swapRight = true;

			Ability lure = new Ability();
			lure.name = "Lure";
			lure.description = "Deal a painful amount of damage to the far left and far right party members. Move them both towards this enemy.";
			lure.effects = new Effect[3];
			lure.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 6, IntentType.Damage_3_6, Slots.SlotTarget(new int[2] { -2, 2 }, false), null);
			lure.effects[1] = new Effect(SwapRight, 1, IntentType.Swap_Right, Slots.SlotTarget(new int[1] { -2 }, false), null);
			lure.effects[2] = new Effect(SwapLeft, 1, IntentType.Swap_Left, Slots.SlotTarget(new int[1] { 2 }, false), null);
			lure.animationTarget = Slots.SlotTarget(new int[2] { -2, 2 });
			lure.visuals = LoadedAssetsHandler.GetEnemy("Chordophone_EN").abilities[1].ability.visuals;
			lure.rarity = 15;

			Ability peck = new Ability();
			peck.name = "Peck";
			peck.description = "Move this enemy Left or Right Twice and apply 2 ruptured to the opposing party member.";
			peck.effects = new Effect[3];
			peck.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, IntentType.Swap_Sides, Slots.Self, null);
			peck.effects[1] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, IntentType.Swap_Sides, Slots.Self, null);
			peck.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(), 2, IntentType.Status_Ruptured, Slots.Front, null);
			peck.animationTarget = Slots.Front;
			peck.visuals = LoadedAssetsHandler.GetCharcater("Thype_CH").rankedData[0].rankAbilities[1].ability.visuals;
			peck.rarity = 8;

			PreviousEffectCondition prevfailed = (ScriptableObject.CreateInstance<PreviousEffectCondition>());
			prevfailed.wasSuccessful = false;

			Ability screech = new Ability();
			screech.name = "Screech";
			screech.description = "Deal a painful amount of damage to the left and right party members and move them away from this enemy.";
			screech.effects = new Effect[3];
			screech.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 4, IntentType.Damage_3_6, Slots.LeftRight, null);
			screech.effects[1] = new Effect(SwapLeft, 1, IntentType.Swap_Left, Slots.SlotTarget(new int[1] { -1 }, false), null);
			screech.effects[2] = new Effect(SwapRight, 1, IntentType.Swap_Right, Slots.SlotTarget(new int[1] { 1 }, false), null);
			screech.animationTarget = Slots.Self;
			screech.visuals = LoadedAssetsHandler.GetEnemy("Woodwind_EN").abilities[1].ability.visuals;
			screech.rarity = 15;

			avian.abilities = new Ability[]
			{
				lure,
				peck,
				screech
			};
			avian.AddEnemy();
		}
	}
}
