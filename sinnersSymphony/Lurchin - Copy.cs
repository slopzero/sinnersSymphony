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
	class Lurchin
	{
		public static void Add()
		{
			CasterStoredValueChangeEffect spikesup = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
			spikesup._minimumValue = 0;
			spikesup._valueName = (UnitStoredValueNames)92847;
			spikesup._increase = true;

			CasterStoredValueChangeEffect spikesdown = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
			spikesdown._minimumValue = 0;
			spikesdown._valueName = (UnitStoredValueNames)92847;
			spikesdown._increase = false;

			CasterStoreValueCheckEffect spikescheck = ScriptableObject.CreateInstance<CasterStoreValueCheckEffect>();
			spikescheck._valueName = (UnitStoredValueNames)92847;

			RupturedDamageEffect spikesDam = ScriptableObject.CreateInstance<RupturedDamageEffect>();
			spikesDam._addPreviousExitValue = true;

			IsAliveEffectorCondition isalive = ScriptableObject.CreateInstance<IsAliveEffectorCondition>();
			isalive.checkByCurrentHealth = true;

			PerformEffectPassiveAbility Spikes = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
			Spikes._passiveName = "Spikes (4)";
			Spikes.passiveIcon = ResourceLoader.LoadSprite("SpikesIcon", 1, null);
			Spikes.type = (PassiveAbilityTypes)764655;
			Spikes._enemyDescription = "Upon this enemy taking direct damage, Deal ruptured damage to the opposing party member equal to this enemy's spikes.";
			Spikes._characterDescription = "Upon this party member taking direct damage, Deal ruptured damage to the opposing enemy equal to this party member's spikes.";
			Spikes.specialStoredValue = (UnitStoredValueNames)92847;
			Spikes.conditions = new EffectorConditionSO[1] { isalive } ;
			Spikes.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
			{
				new Effect(spikescheck, 1, null, Slots.Self, null),
				new Effect(spikesDam, 4, null, Slots.Front),
			});
			Spikes._triggerOn = new TriggerCalls[]
			{
				TriggerCalls.OnDirectDamaged
			};

			Enemy Lurchin = new Enemy();
			Lurchin.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/lurchin/lurchin.prefab").AddComponent<EnemyInFieldLayout>();
			Debug.Log("YOU JUST GOT DEBUGGED!");
			Lurchin.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/lurchingibs.prefab").GetComponent<ParticleSystem>();
			Lurchin.prefab.SetDefaultParams();
			Lurchin.combatSprite = ResourceLoader.LoadSprite("LurchinOveworld", 32, null);
			Lurchin.overworldAliveSprite = ResourceLoader.LoadSprite("LurchinOveworld", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			Lurchin.overworldDeadSprite = ResourceLoader.LoadSprite("LurchinOveworldDead", 32, new Vector2?(new Vector2(0.5f, 0f)));
			Debug.Log("YOU JUST GOT DEBUGGED!");
			Lurchin.hurtSound = LoadedAssetsHandler.GetEnemy("Mungie_EN").damageSound;
			Lurchin.deathSound = LoadedAssetsHandler.GetEnemy("Mungie_EN").deathSound;
			Lurchin.name = "Lurchin";
			Lurchin.healthColor = Pigments.Red;
			Lurchin.size = 1;
			Lurchin.entityID = (EntityIDs)82647;
			Lurchin.health = 20;
			Lurchin.passives = new BasePassiveAbilitySO[]
			{
				Passives.Slippery,
				Spikes
			};
			Lurchin.exitEffects = new Effect[]
			{
			};
			Lurchin.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

			Ability harden = new Ability();
			harden.name = "Harden";
			harden.description = "Increase this enemy's spikes by 1.";
			harden.effects = new Effect[1];
			harden.effects[0] = new Effect(spikesup, 1, IntentType.Misc, Slots.Self, null);
			harden.visuals = LoadedAssetsHandler.GetCharacterAbility("Thorns_1_A").visuals;
			harden.animationTarget = Slots.Self;
			harden.rarity = 30;

			SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapRight._swapRight = true;

			Ability burst = new Ability();
			burst.name = "Burst";
			burst.description = "Deal an amount of damage equal to this enemy's spikes to the left right and opposing party members. Instantly kill this enemy.";
			burst.effects = new Effect[3];
			burst.effects[0] = new Effect(spikescheck, 1, null, Slots.Self, null);
			burst.effects[1] = new Effect(spikesDam, 4, IntentType.Damage_3_6, Slots.FrontLeftRight, null);
			burst.effects[2] = new Effect(ScriptableObject.CreateInstance<DirectDeathEffect>(), 1, IntentType.Damage_Death, Slots.Self, null);
			burst.animationTarget = Slots.FrontLeftRight;
			burst.visuals = LoadedAssetsHandler.GetCharacterAbility("Thorns_1_A").visuals;
			burst.rarity = 5;

			Lurchin.abilities = new Ability[]
			{
				harden,
				burst
			};
			Lurchin.AddEnemy();
		}
	}
}
