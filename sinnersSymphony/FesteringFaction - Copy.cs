using UnityEngine;
using BepInEx.Bootstrap;
using MonoMod.RuntimeDetour;
using System.Reflection;
using Album;
using BrutalAPI;

namespace sinnersSymphony
{
	class FesteringFaction
	{
		public static void Add()
		{

			Enemy faction = new Enemy();
			faction.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/festeringfaction/festeringfaction.prefab").AddComponent<EnemyInFieldLayout>();
			faction.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/factiongibs.prefab").GetComponent<ParticleSystem>();
			faction.prefab.SetDefaultParams();
			faction.combatSprite = ResourceLoader.LoadSprite("FactionOverworld", 32, null);
			faction.overworldAliveSprite = ResourceLoader.LoadSprite("FactionOverworld", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			faction.overworldDeadSprite = ResourceLoader.LoadSprite("FactionOverworldDead", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			faction.hurtSound = LoadedAssetsHandler.GetEnemy("Keko_EN").damageSound;
			faction.deathSound = LoadedAssetsHandler.GetEnemy("Keko_EN").deathSound;
			faction.name = "Festering Faction";
			faction.healthColor = Pigments.Red;
			faction.size = 1;
			faction.entityID = (EntityIDs)67374;
			faction.health = 16;
			faction.passives = new BasePassiveAbilitySO[]
			{
				Passives.Multiattack,
			};
			faction.passives[0] = UnityEngine.Object.Instantiate<BasePassiveAbilitySO>(faction.passives[0]);
			faction.passives[0]._passiveName = "Multiattack(2)";
			faction.passives[0]._enemyDescription = "This enemy will perform 2 actions each turn.";
			((IntegerSetterPassiveAbility)faction.passives[0]).integerValue = 1;
			faction.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();
			faction.exitEffects = new Effect[]
			{
			};
			faction.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

			Ability embed = new Ability();
			embed.name = "Embed";
			embed.description = "Deal a painful amount of damage and apply 1 infection to the opposing party member.";
			embed.effects = new Effect[2];
			embed.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 4, IntentType.Damage_3_6, Slots.Front, null);
			embed.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(), 1, (IntentType)82364, Slots.Front, null);
			embed.visuals = LoadedAssetsHandler.GetEnemyAbility("Siphon_A").visuals;
			embed.animationTarget = Slots.Front;
			embed.rarity = 15;

			SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapRight._swapRight = true;

			Ability inject = new Ability();
			inject.name = "Inject";
			inject.description = "Deal a little damage and apply 1 infection to the left and right party members.";
			inject.effects = new Effect[2];
			inject.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 4, IntentType.Damage_3_6, Slots.LeftRight, null);
			inject.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(), 1, (IntentType)82364, Slots.LeftRight, null);
			inject.animationTarget = Slots.LeftRight;
			inject.visuals = LoadedAssetsHandler.GetEnemyAbility("Siphon_A").visuals;
			inject.rarity = 15;

			Ability ameliorate = new Ability();
			ameliorate.name = "Ameliorate";
			ameliorate.description = "Slightly heal and apply 3 infection to this enemy.";
			ameliorate.effects = new Effect[2];
			ameliorate.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 2, IntentType.Heal_1_4, Slots.Self, null);
			ameliorate.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(), 3, (IntentType)82364, Slots.Self, null);
			ameliorate.animationTarget = Slots.LeftRight;
			ameliorate.visuals = LoadedAssetsHandler.GetEnemyAbility("PressureGuts_A").visuals;
			ameliorate.rarity = 20;

			faction.abilities = new Ability[]
			{
				embed,
				inject,
				ameliorate
			};
			faction.AddEnemy();
		}
	}
}
