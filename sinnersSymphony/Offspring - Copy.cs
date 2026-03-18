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
	class Offspring
	{
		public static void Add()
		{

			IsAliveEffectorCondition isAliveEffectorCondition = ScriptableObject.CreateInstance<IsAliveEffectorCondition>();
			isAliveEffectorCondition.checkByCurrentHealth = true;

			PerformEffectPassiveAbility twofaced = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
			twofaced._passiveName = "Two-Faced";
			twofaced.passiveIcon = ResourceLoader.LoadSprite("TwoFacedGreyRed", 1, null);
			twofaced.type = PassiveAbilityTypes.TwoFaced;
			twofaced._enemyDescription = "When this enemy receives direct damage, its health color changes between Red and Gray.";
			twofaced._characterDescription = "Upon receiving direct damage this party member will change its health colour from red to blue or vice versa.";
			twofaced.conditions = new EffectorConditionSO[]
			{
				isAliveEffectorCondition
			};
			ChangeCasterHealthColorBetweenColorsEffect changeCasterHealthColorBetweenColorsEffect = ScriptableObject.CreateInstance<ChangeCasterHealthColorBetweenColorsEffect>();
			changeCasterHealthColorBetweenColorsEffect._color1 = Pigments.Red;
			changeCasterHealthColorBetweenColorsEffect._color2 = Pigments.Gray;
			twofaced.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
			{
				new Effect(changeCasterHealthColorBetweenColorsEffect, 1, null, Slots.Self, null),
			});
			twofaced._triggerOn = new TriggerCalls[]
			{
				TriggerCalls.OnDirectDamaged
			};

			Enemy offspring = new Enemy();
			offspring.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/saturn/offspring.prefab").AddComponent<EnemyInFieldLayout>();
			offspring.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/offspringgibs.prefab").GetComponent<ParticleSystem>();
			offspring.prefab.SetDefaultParams();
			offspring.priority = 0;
			offspring.combatSprite = ResourceLoader.LoadSprite("OffspringIcon", 32, null);
			offspring.overworldAliveSprite = ResourceLoader.LoadSprite("OffspringIcon", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			offspring.overworldDeadSprite = ResourceLoader.LoadSprite("OffspringIcon", 32, new Vector2?(new Vector2(0.5f, 0.5f)));
			offspring.hurtSound = LoadedAssetsHandler.GetCharcater("Agon_CH").damageSound;
			offspring.deathSound = LoadedAssetsHandler.GetCharcater("Agon_CH").deathSound;
			offspring.name = "Offspring";
			offspring.healthColor = Pigments.Red;
			offspring.size = 1;
			offspring.entityID = (EntityIDs)97649;
			offspring.health = 100;
			offspring.passives = new BasePassiveAbilitySO[]
			{
				twofaced,
				Passives.Dying,
				Passives.Withering
			};
			Debug.Log("YOU JUST GOT DEBUGGED");
			offspring.exitEffects = new Effect[]
			{
			};
			offspring.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

			Ability Decompose = new Ability();
			Decompose.name = "Decompose";
			Decompose.description = "Apply 2 scars to this enemy.";
			Decompose.effects = new Effect[1];
			Decompose.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyScarsEffect>(), 2, IntentType.Status_Scars, Slots.Self, null);
			Decompose.animationTarget = Slots.Self;
			Decompose.visuals = LoadedAssetsHandler.GetCharacterAbility("OfDeath_1_A").visuals;
			Decompose.rarity = 10;

			offspring.abilities = new Ability[]
			{
				Decompose,
			};
			offspring.AddEnemy();
		}
	}
}
