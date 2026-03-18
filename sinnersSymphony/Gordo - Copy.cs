using UnityEngine;
using BepInEx.Bootstrap;
using MonoMod.RuntimeDetour;
using System.Reflection;
using Album;
using BrutalAPI;

namespace sinnersSymphony
{
    class Gordo
    {
		public static void Add()
		{
			///(IntentType)36748727 is MaxHealthUp

			Enemy gordo = new Enemy();
			gordo.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/gordo/gordo.prefab").AddComponent<EnemyInFieldLayout>();
			gordo.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/gordogibs.prefab").GetComponent<ParticleSystem>();
			gordo.prefab.SetDefaultParams();
			gordo.combatSprite = ResourceLoader.LoadSprite("GordoIcon", 32, null);
			gordo.overworldAliveSprite = ResourceLoader.LoadSprite("GordoIcon", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			gordo.overworldDeadSprite = ResourceLoader.LoadSprite("GordoIconDead", 32, new Vector2?(new Vector2(0.5f, 0.5f)));
			gordo.hurtSound = LoadedAssetsHandler.GetEnemy("Flarb_EN").damageSound;
			gordo.deathSound = LoadedAssetsHandler.GetEnemy("Flarb_EN").deathSound;
			gordo.name = "Gordo";
			gordo.healthColor = Pigments.Red;
			gordo.size = 2;
			gordo.entityID = (EntityIDs)93579199;
			gordo.health = 40;
			gordo.enterEffects = new Effect[]
			{
			};
			gordo.passives = new BasePassiveAbilitySO[]
			{
				Passives.Leaky
			};
			gordo.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();
			gordo.exitEffects = new Effect[]
			{
			};
			gordo.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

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

			CustomOpponentTargetting_BySlot_Index bothop = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			bothop._frontOffsets = new int[]
			{
				0,
				1
			};
			bothop._slotPointerDirections = new int[1];

			ChangeMaxHealthEffect healthup = ScriptableObject.CreateInstance<ChangeMaxHealthEffect>();
			healthup._increase = true;

			Targetting_ByUnit_Side allallies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
			allallies.getAllies = true;
			allallies.ignoreCastSlot = true;

			DamageEffect damagebyprev = ScriptableObject.CreateInstance<DamageEffect>();
			damagebyprev._usePreviousExitValue = true;

			AnimationVisualsEffect vomitvis = ScriptableObject.CreateInstance<AnimationVisualsEffect>();
			vomitvis._animationTarget = bothop;
			vomitvis._visuals = LoadedAssetsHandler.GetEnemyAbility("Regurgitate_A").visuals;


			Ability vomit = new Ability();
			vomit.name = "Vomit";
			vomit.description = "Consumes all pigment and deals an equivalent amount of damage to the opposing party members.";
			vomit.effects = new Effect[2];
			vomit.effects[0] = new Effect(ScriptableObject.CreateInstance<ConsumeAllManaEffect>(), 10, IntentType.Mana_Consume, bothop, null);
			vomit.effects[1] = new Effect(damagebyprev, 1, IntentType.Damage_7_10, bothop, null);
			vomit.visuals = LoadedAssetsHandler.GetEnemyAbility("Regurgitate_A").visuals; ;
			vomit.animationTarget = bothop;
			vomit.rarity = 20;

			GenerateColorManaEffect prodpurp = ScriptableObject.CreateInstance<GenerateColorManaEffect>();
			prodpurp.mana = Pigments.Purple;

			Ability troubles = new Ability();
			troubles.name = "Digestion Troubles";
			troubles.description = "Pukes and produces 3 purple pigment. \"Tummy Ache\".";
			troubles.effects = new Effect[1];
			troubles.effects[0] = new Effect(prodpurp, 3, IntentType.Mana_Generate, Slots.Self, null);
			troubles.animationTarget = Slots.Self;
			troubles.visuals = LoadedAssetsHandler.GetEnemyAbility("FetalFroth_A").visuals;
			troubles.rarity = 5;

			gordo.abilities = new Ability[]
			{
				vomit,
				troubles
			};
			gordo.AddEnemy();
		}
	}
}
