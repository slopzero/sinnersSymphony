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
	class Billion
	{
		public static void Add()
		{
			AttackVisualsSO genanim = ScriptableObject.CreateInstance<AttackVisualsSO>();
			genanim.audioReference = "event:/GenerationSound";
			genanim.isAnimationFullScreen = true;
			genanim.animation = sinnersSymphony.assetBundle.LoadAsset<AnimationClip>("Assets/Billion/BillionGenerationAnim.anim");

			SpawnEnemyAnywhereEffect calllion = ScriptableObject.CreateInstance<SpawnEnemyAnywhereEffect>();
			calllion.enemy = LoadedAssetsHandler.GetEnemy("Billionth_EN");

			PerformEffectPassiveAbility pride = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();

			pride._passiveName = "Pride";
			pride.passiveIcon = ResourceLoader.LoadSprite("PrideIcon");
			pride.type = (PassiveAbilityTypes)874665;
			pride._enemyDescription = "Upon receiving any kind of damage, Billion will bring forth a billionth.";
			pride._characterDescription = "This shouldn't have happened.";
			pride.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
			{
				new Effect(calllion, 1, null, Slots.Self, null)
			});
			pride._triggerOn = new TriggerCalls[1] { TriggerCalls.OnDamaged };

			Enemy billion = new Enemy();
			billion.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/billion/billion.prefab").AddComponent<EnemyInFieldLayout>();
			billion.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/billiongibs.prefab").GetComponent<ParticleSystem>();
			billion.prefab.SetDefaultParams();
			billion.combatSprite = ResourceLoader.LoadSprite("BillionIcon", 32, null);
			billion.overworldAliveSprite = ResourceLoader.LoadSprite("BillionIcon", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			billion.overworldDeadSprite = ResourceLoader.LoadSprite("BillionIcon", 32, new Vector2?(new Vector2(0.5f, 0.5f)));
			billion.hurtSound = LoadedAssetsHandler.GetEnemy("Bronzo_Bananas_Mean_EN").damageSound;
			billion.deathSound = LoadedAssetsHandler.GetEnemy("Bronzo_Bananas_Mean_EN").deathSound;
			billion.name = "Billion";
			billion.healthColor = Pigments.Red;
			billion.size = 2;
			billion.entityID = (EntityIDs)744588;
			billion.health = 100;
			billion.passives = new BasePassiveAbilitySO[]
			{
				pride,
				Passives.Dying
			};
			billion.exitEffects = new Effect[]
			{
			};
			billion.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

			CustomOpponentTargetting_BySlot_Index leftop = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			leftop._frontOffsets = new int[]
			{
				0
			};
			leftop._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index rightop = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			rightop._frontOffsets = new int[]
			{
				1
			};
			rightop._slotPointerDirections = new int[1];

			Targetting_BySlot_Index targetting_BySlot_Index = ScriptableObject.CreateInstance<Targetting_BySlot_Index>();
			targetting_BySlot_Index.getAllies = true;
			targetting_BySlot_Index.allSelfSlots = true;
			targetting_BySlot_Index.slotPointerDirections = new int[1];

			Targetting_ByUnit_Side allallies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
			allallies.getAllies = true;

			GenerateColorManaEffect blueprod = (ScriptableObject.CreateInstance<GenerateColorManaEffect>());
			blueprod.mana = Pigments.Blue;

			Ability roar = new Ability();
			roar.name = "Roar";
			roar.description = "Apply 3 frail to the opposing party members.";
			roar.effects = new Effect[1];
			roar.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(), 3, IntentType.Status_Frail, Slots.Front, null);
			roar.animationTarget = Slots.Front;
			roar.visuals = LoadedAssetsHandler.GetEnemyAbility("InhumanRoar_A").visuals;
            roar.rarity = 15;

			Ability sprawl = new Ability();
			sprawl.name = "Sprawl";
			sprawl.description = "Deal an agonizing amount of damage and apply 1 infection to the opposing party members.";
			sprawl.effects = new Effect[2];
			sprawl.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 8, IntentType.Damage_7_10, Slots.Front, null);
			sprawl.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(), 1, (IntentType)82364, Slots.Front, null);
			sprawl.animationTarget = Slots.Front;
			sprawl.visuals = LoadedAssetsHandler.GetCharacterAbility("OfDeath_1_A").visuals;
			sprawl.rarity = 15;

			ApplyShieldSlotEffect prevshield = ScriptableObject.CreateInstance<ApplyShieldSlotEffect>();
			prevshield._usePreviousExitValue = true;

			Ability growth = new Ability();
			growth.name = "Growth";
			growth.description = "Consume 5 random pigment from the pigment tray. Apply an equal amount of shields to all of this enemies positions.";
			growth.effects = new Effect[2];
			growth.effects[0] = new Effect(ScriptableObject.CreateInstance<ConsumeRandomManaEffect>(), 5, IntentType.Mana_Consume, Slots.Front, null);
			growth.effects[1] = new Effect(prevshield, 1, IntentType.Field_Shield, targetting_BySlot_Index, null);
			growth.animationTarget = targetting_BySlot_Index;
			growth.visuals = null;
			growth.rarity = 15;

			Ability generation = new Ability();
			generation.name = "Next Generation";
			generation.description = "Deal almost no damage to this enemy three times. Miraculously heals all allies. Apply 1 scar to this enemy. \"Enough to kill the sun.\"";
			generation.effects = new Effect[5];
			generation.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 1, IntentType.Damage_1_2, Slots.Self, null);
			generation.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 1, IntentType.Damage_1_2, Slots.Self, null);
			generation.effects[2] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 1, IntentType.Damage_1_2, Slots.Self, null);
			generation.effects[3] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 50, IntentType.Heal_11_20, allallies, null);
			generation.effects[4] = new Effect(ScriptableObject.CreateInstance<ApplyScarsEffect>(), 1, IntentType.Status_Scars, Slots.Self, null);
			generation.animationTarget = Slots.Self;
			generation.visuals = genanim;
			generation.rarity = 15;

			billion.abilities = new Ability[]
			{
				roar,
				growth,
				sprawl,
				generation,
			};
			billion.AddEnemy();
		}

	}
}
