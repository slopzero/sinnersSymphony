using UnityEngine;
using BepInEx.Bootstrap;
using MonoMod.RuntimeDetour;
using System.Reflection;
using Album;
using BrutalAPI;

namespace sinnersSymphony
{
    class Goliath
    {
		public static void Add()
		{
			///(IntentType)36748727 is MaxHealthUp

			Enemy goliath = new Enemy();
			goliath.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/goliath/goliath.prefab").AddComponent<EnemyInFieldLayout>();
			goliath.prefab._gibs = null;
			goliath.prefab.SetDefaultParams();
			goliath.combatSprite = ResourceLoader.LoadSprite("GoliathIcon", 32, null);
			goliath.overworldAliveSprite = ResourceLoader.LoadSprite("GoliathIcon", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			goliath.overworldDeadSprite = ResourceLoader.LoadSprite("GoliathIconDead", 32, new Vector2?(new Vector2(0.5f, 0.5f)));
			goliath.hurtSound = LoadedAssetsHandler.GetEnemy("Ungod_EN").damageSound;
			goliath.deathSound = LoadedAssetsHandler.GetEnemy("Ungod_EN").deathSound;
			goliath.name = "Goliath";
			goliath.healthColor = Pigments.Red;
			goliath.size = 2;
			goliath.entityID = (EntityIDs)358646773;
			goliath.health = 300;
			goliath.enterEffects = new Effect[]
			{
			};
			goliath.passives = new BasePassiveAbilitySO[]
			{
				Passives.Fleeting
			};
			goliath.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();
			goliath.exitEffects = new Effect[]
			{
			};
			goliath.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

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

			SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapRight._swapRight = true;

			Ability leftstomp = new Ability();
			leftstomp.name = "Trudge Left";
			leftstomp.description = "Deal a deadly amount of damage to the left opposing party member. Move this enemy left.";
			leftstomp.effects = new Effect[2];
			leftstomp.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 15, IntentType.Damage_11_15, leftop, null);
			leftstomp.effects[1] = new Effect(SwapLeft, 1, IntentType.Swap_Left, Slots.Self, null);
			leftstomp.visuals = LoadedAssetsHandler.GetEnemyAbility("FallingSkies_A").visuals; ;
			leftstomp.animationTarget = leftop;
			leftstomp.rarity = 20;

			GenerateColorManaEffect prodpurp = ScriptableObject.CreateInstance<GenerateColorManaEffect>();
			prodpurp.mana = Pigments.Purple;

			Ability rightstomp = new Ability();
			rightstomp.name = "Trudge Right";
			rightstomp.description = "Deal a deadly amount of damage to the right opposing party member. Move this enemy right.";
			rightstomp.effects = new Effect[2];
			rightstomp.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 15, IntentType.Damage_11_15, rightop, null);
			rightstomp.effects[1] = new Effect(SwapRight, 1, IntentType.Swap_Right, Slots.Self, null);
			rightstomp.visuals = LoadedAssetsHandler.GetEnemyAbility("FallingSkies_A").visuals; ;
			rightstomp.animationTarget = rightop;
			rightstomp.rarity = 20;

			goliath.abilities = new Ability[]
			{
				leftstomp,
				rightstomp
			};
			goliath.AddEnemy();
		}
	}
}
