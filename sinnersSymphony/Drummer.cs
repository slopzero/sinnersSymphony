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
    class Drummer
    {
		public static void Add()
		{
			Enemy drummer = new Enemy();
			drummer.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/drummer/drummer.prefab").AddComponent<EnemyInFieldLayout>();
			drummer.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/drummergibs.prefab").GetComponent<ParticleSystem>();
			drummer.prefab.SetDefaultParams();
			drummer.combatSprite = ResourceLoader.LoadSprite("DrummerOverworld", 32, null);
			drummer.overworldAliveSprite = ResourceLoader.LoadSprite("DrummerOverworld", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			drummer.overworldDeadSprite = ResourceLoader.LoadSprite("DrummerOverworldDead", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			drummer.hurtSound = LoadedAssetsHandler.GetEnemy("MusicMan_EN").damageSound;
			drummer.deathSound = LoadedAssetsHandler.GetEnemy("MusicMan_EN").deathSound;
			drummer.name = "Infernal Drummer";
			drummer.healthColor = Pigments.Red;
			drummer.size = 1;
			drummer.entityID = (EntityIDs)386589;
			drummer.health = 35;
			drummer.passives = new BasePassiveAbilitySO[]
			{
				Passives.Withering,
				Passives.Dying
			};
			drummer.exitEffects = new Effect[]
			{
			};
			drummer.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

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

			Ability Fortify = new Ability();
			Fortify.name = "Fortify";
			Fortify.description = "Consume up to 3 random pigment and apply double the amount of pigment consumed as shield to all allies.";
			Fortify.effects = new Effect[2];
			Fortify.effects[0] = new Effect(ScriptableObject.CreateInstance<ConsumeRandomManaEffect>(), 3, IntentType.Mana_Consume, Slots.Front, null);
			Fortify.effects[1] = new Effect(shieldbeprev, 2, IntentType.Field_Shield, allallies, null);
			Fortify.animationTarget = Slots.Self;
			Fortify.visuals = LoadedAssetsHandler.GetCharcater("Fennec_CH").rankedData[0].rankAbilities[1].ability.visuals;
			Fortify.rarity = 15;

			SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapRight._swapRight = true;

			HealEffect healbyprev = ScriptableObject.CreateInstance<HealEffect>();
			healbyprev.usePreviousExitValue = true;

            Ability tempo = new Ability();
			tempo.name = "Tempo";
			tempo.description = "Deal a random painful amount of damage to this enemy. Heal all allies equal to the amount of damage dealt.";
			tempo.effects = new Effect[3];
			tempo.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 3, null, Slots.Self, null);
			tempo.effects[1] = new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(), 6, IntentType.Damage_3_6, Slots.Self, null);
			tempo.effects[2] = new Effect(healbyprev, 1, IntentType.Heal_5_10, allallies, null);
			tempo.animationTarget = Slots.Self;
			tempo.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[1].ability.visuals;
			tempo.rarity = 15;

			PreviousEffectCondition prevfailed = (ScriptableObject.CreateInstance<PreviousEffectCondition>());
			prevfailed.wasSuccessful = false;

			Ability finale = new Ability();
			finale.name = "Drumroll";
			finale.description = "Small chance to instantly kill the opposing party member. If this fails, apply focused to all allies.";
			finale.effects = new Effect[2];
			finale.effects[0] = new Effect(ScriptableObject.CreateInstance<DirectDeathEffect>(), 1, IntentType.Damage_Death, Slots.Front, Conditions.Chance(10));
			finale.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFocusedEffect>(), 1, IntentType.Status_Focused, allallies, null);
			finale.animationTarget = Slots.Front;
			finale.visuals = LoadedAssetsHandler.GetEnemy("Conductor_EN").abilities[1].ability.visuals;
			finale.rarity = 5;

			drummer.abilities = new Ability[]
			{
				Fortify,
				tempo,
				finale
			};
			drummer.AddEnemy();
		}
	}
}
