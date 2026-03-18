using UnityEngine;
using BepInEx.Bootstrap;
using MonoMod.RuntimeDetour;
using System.Reflection;
using Album;
using BrutalAPI;

namespace sinnersSymphony
{
	class Lion
	{
		public static void Add()
		{

			Enemy lion = new Enemy();
			lion.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/billion/lion.prefab").AddComponent<EnemyInFieldLayout>();
			lion.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/liongibs.prefab").GetComponent<ParticleSystem>();
			lion.prefab.SetDefaultParams();
			lion.combatSprite = ResourceLoader.LoadSprite("LionOverworld", 32, null);
			lion.overworldAliveSprite = ResourceLoader.LoadSprite("LionOverworld", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			lion.overworldDeadSprite = ResourceLoader.LoadSprite("LionOverworld", 32, new Vector2?(new Vector2(0.5f, 0.5f)));
			lion.hurtSound = LoadedAssetsHandler.GetEnemy("Flarb_EN").damageSound;
			lion.deathSound = LoadedAssetsHandler.GetEnemy("Flarb_EN").deathSound;
			lion.name = "Billionth";
			lion.healthColor = Pigments.Red;
			lion.size = 1;
			lion.entityID = (EntityIDs)248764;
			lion.health = 20;
			lion.enterEffects = new Effect[]
			{
				///new Effect(ScriptableObject.CreateInstance<AddTurnCasterToTimelineEffect>(), 1, new IntentType?(IntentType.Status_Scars), Slots.Self, null)
			};
			lion.passives = new BasePassiveAbilitySO[]
			{
				Passives.Skittish,
				Passives.Withering
			};
			lion.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();
			lion.exitEffects = new Effect[]
			{
			};
			lion.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

			Ability chomp = new Ability();
			chomp.name = "Bite";
			chomp.description = "Deal a painful amount of damage to the opposing party member.";
			chomp.effects = new Effect[1];
			chomp.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 6, IntentType.Damage_3_6, Slots.Front, null);
			chomp.visuals = LoadedAssetsHandler.GetEnemyAbility("Chomp_A").visuals;
			chomp.animationTarget = Slots.Front;
			chomp.rarity = 20;

			PreviousEffectCondition prevsucceeded = ScriptableObject.CreateInstance<PreviousEffectCondition>();
			prevsucceeded.wasSuccessful = true;

			Ability cascadeheal = new Ability();
			cascadeheal.name = "Cascade";
			cascadeheal.description = "blah blah blah.";
			cascadeheal.effects = new Effect[8];
			cascadeheal.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 10, IntentType.Heal_5_10, Slots.SlotTarget(new int[1] { -1 }, false), null);
			cascadeheal.effects[1] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 8, IntentType.Heal_5_10, Slots.SlotTarget(new int[1] { -2 }, false), prevsucceeded);
			cascadeheal.effects[2] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 6, IntentType.Heal_5_10, Slots.SlotTarget(new int[1] { -3 }, false), prevsucceeded);
			cascadeheal.effects[3] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 4, IntentType.Heal_1_4, Slots.SlotTarget(new int[1] { -4 }, false), prevsucceeded);
			cascadeheal.effects[4] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 10, IntentType.Heal_5_10, Slots.SlotTarget(new int[1] { 1 }, false), null);
			cascadeheal.effects[5] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 8, IntentType.Heal_5_10, Slots.SlotTarget(new int[1] { 2 }, false), prevsucceeded);
			cascadeheal.effects[6] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 6, IntentType.Heal_5_10, Slots.SlotTarget(new int[1] { 3 }, false), prevsucceeded);
			cascadeheal.effects[7] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 4, IntentType.Heal_1_4, Slots.SlotTarget(new int[1] { 4 }, false), prevsucceeded);
			cascadeheal.visuals = LoadedAssetsHandler.GetEnemyAbility("Chomp_A").visuals;
			cascadeheal.animationTarget = Slots.Front;

			SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapRight._swapRight = true;

			Ability den = new Ability();
			den.name = "Lion's Den";
			den.description = "Apply 3 shield to the left and right positions.";
			den.effects = new Effect[1];
			den.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 3, IntentType.Field_Shield, Slots.Sides, null);
			den.animationTarget = Slots.Sides;
			den.visuals = LoadedAssetsHandler.GetCharacterAbility("Resolve_1_A").visuals;
			den.rarity = 10;

			Ability growl = new Ability();
			growl.name = "Growl";
			growl.description = "Deal a painful amount of damage and apply 2 frail to the opposing party member and this enemy.";
			growl.effects = new Effect[3];
			growl.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 4, IntentType.Damage_3_6, Slots.Front, null);
			growl.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(), 2, IntentType.Status_Frail, Slots.Front, null);
			growl.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(), 2, IntentType.Status_Frail, Slots.Self, null);
			growl.animationTarget = Slots.Front;
			growl.visuals = LoadedAssetsHandler.GetEnemyAbility("InhumanRoar_A").visuals;
			growl.rarity = 10;

			lion.abilities = new Ability[]
			{
				chomp,
				den,
				growl
			};
			lion.AddEnemy();
		}
	}
}
