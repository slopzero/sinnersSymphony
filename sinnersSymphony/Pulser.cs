using UnityEngine;
using BepInEx.Bootstrap;
using MonoMod.RuntimeDetour;
using System.Reflection;
using Album;
using BrutalAPI;

namespace sinnersSymphony
{
    class Pulser
    {
		public static void Add()
		{
			///(IntentType)36748727 is MaxHealthUp

			Enemy pulser = new Enemy();
			pulser.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/pulser/pulser.prefab").AddComponent<EnemyInFieldLayout>();
			pulser.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/pulsergibs.prefab").GetComponent<ParticleSystem>();
			pulser.prefab.SetDefaultParams();
			pulser.combatSprite = ResourceLoader.LoadSprite("PulserIcon", 32, null);
			pulser.overworldAliveSprite = ResourceLoader.LoadSprite("PulserIcon", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			pulser.overworldDeadSprite = ResourceLoader.LoadSprite("PulserIconDead", 32, new Vector2?(new Vector2(0.5f, 0.5f)));
			pulser.hurtSound = LoadedAssetsHandler.GetEnemy("SilverSuckle_EN").damageSound;
			pulser.deathSound = LoadedAssetsHandler.GetEnemy("SilverSuckle_EN").deathSound;
			pulser.name = "Pacemaker";
			pulser.healthColor = Pigments.Red;
			pulser.size = 1;
			pulser.entityID = (EntityIDs)529765929;
			pulser.health = 20;
			pulser.enterEffects = new Effect[]
			{
			};
			pulser.passives = new BasePassiveAbilitySO[]
			{
				Passives.Withering
			};
			pulser.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();
			pulser.exitEffects = new Effect[]
			{
			};
			pulser.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

			ChangeMaxHealthEffect healthup = ScriptableObject.CreateInstance<ChangeMaxHealthEffect>();
			healthup._increase = true;

			Targetting_ByUnit_Side allallies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
			allallies.getAllies = true;
			allallies.ignoreCastSlot = true;

			Ability pump = new Ability();
			pump.name = "Bloodpumper";
			pump.description = "Slightly increases the maximum health of all allies and slightly heals all allies.";
			pump.effects = new Effect[2];
			pump.effects[0] = new Effect(healthup, 4, (IntentType)36748727, allallies, null);
			pump.effects[1] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 4, IntentType.Heal_1_4, allallies, null);
			pump.visuals = LoadedAssetsHandler.GetEnemyAbility("DrippingsOfTheGarden_A").visuals;
			pump.animationTarget = allallies;
			pump.rarity = 20;

			GenerateColorManaEffect prodred = ScriptableObject.CreateInstance<GenerateColorManaEffect>();
			prodred.mana = Pigments.Red;

			DamageEffect ind = ScriptableObject.CreateInstance<DamageEffect>();
			ind._indirect = true;

			Ability vein = new Ability();
			vein.name = "Burst vein";
			vein.description = "Deals a little damage to this enemy and produces 3 red pigment. ";
			vein.effects = new Effect[2];
			vein.effects[0] = new Effect(ind, 2, IntentType.Damage_1_2, Slots.Self, null);
			vein.effects[1] = new Effect(prodred, 3, IntentType.Mana_Generate, Slots.Self, null);
			vein.animationTarget = Slots.Self;
			vein.visuals = LoadedAssetsHandler.GetEnemyAbility("Wriggle_A").visuals;
			vein.rarity = 5;

			pulser.abilities = new Ability[]
			{
				pump,
				vein
			};
			pulser.AddEnemy();
		}
	}
}
