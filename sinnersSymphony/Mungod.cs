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
    class Mungod
    {
        public static void Add()
        {
			Enemy mungod = new Enemy();
			mungod.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/mungodassets/mungod.prefab").AddComponent<EnemyInFieldLayout>();
			mungod.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/mungodgibs.prefab").GetComponent<ParticleSystem>();
			mungod.prefab.SetDefaultParams();
			mungod.combatSprite = ResourceLoader.LoadSprite("MungodIcon", 32, null);
			mungod.overworldAliveSprite = ResourceLoader.LoadSprite("MungodOverworld", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			mungod.overworldDeadSprite = ResourceLoader.LoadSprite("MungodOverworldDead", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			mungod.hurtSound = LoadedAssetsHandler.GetEnemy("MunglingMudLung_EN").damageSound;
			mungod.deathSound = LoadedAssetsHandler.GetEnemy("MunglingMudLung_EN").deathSound;
			mungod.name = "Mungod";
			mungod.healthColor = Pigments.Red;
			mungod.size = 3;
			mungod.entityID = (EntityIDs)91491;
			mungod.health = 80;
            mungod.passives = new BasePassiveAbilitySO[]
            {
                Passives.Multiattack,
            };
			ExtraLootEffect extraLootEffect = ScriptableObject.CreateInstance<ExtraLootEffect>();
			extraLootEffect._getLocked = true;
			extraLootEffect._isTreasure = true;
			ExtraLootOptionsEffect extraLootOptionsEffect = ScriptableObject.CreateInstance<ExtraLootOptionsEffect>();
			extraLootOptionsEffect._itemName = "FishingSpear_EW";
			mungod.exitEffects = new Effect[]
			{
				new Effect(extraLootEffect, 1, null, Slots.Self, null),
				new Effect(extraLootOptionsEffect, 0, null, Slots.Self, null)
			};
			mungod.passives[0] = UnityEngine.Object.Instantiate<BasePassiveAbilitySO>(mungod.passives[0]);
			mungod.passives[0]._passiveName = "Multiattack(3)";
            mungod.passives[0]._enemyDescription = "This enemy will perform 3 actions each turn.";
			((IntegerSetterPassiveAbility)mungod.passives[0]).integerValue = 2;
            mungod.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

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

			GenerateColorManaEffect blueprod = (ScriptableObject.CreateInstance<GenerateColorManaEffect>());
            blueprod.mana = Pigments.Blue;

            Ability waterfall = new Ability();
			waterfall.name = "Waterfall";
			waterfall.description = "This enemy bawls and produces 5 blue pigment. Apply 2 Oil Slicked to the opposing enemies.";
			waterfall.effects = new Effect[2];
            waterfall.effects[0] = new Effect(blueprod, 5, IntentType.Mana_Generate, targetting_BySlot_Index, null);
			waterfall.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(), 2, IntentType.Status_OilSlicked, Slots.Front, null);
			waterfall.animationTarget = targetting_BySlot_Index;
			waterfall.visuals = LoadedAssetsHandler.GetCharcater("Mung_CH").rankedData[0].rankAbilities[0].ability.visuals;
            waterfall.rarity = 6;

			SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
            SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapRight._swapRight = true;
			Ability feast = new Ability();
			feast.name = "Feast";
			feast.description = "Move the left and right opposing party members towards this enemy. Deal an agonizing amount of damage and apply 2 ruptured to the opposing party member.";
			feast.effects = new Effect[4];
			feast.effects[0] = new Effect(SwapRight, 8, IntentType.Swap_Right, leftop, null);
			feast.effects[1] = new Effect(SwapLeft, 8, IntentType.Swap_Left, rightop, null);
            feast.effects[2] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 8, IntentType.Damage_7_10, directop, null);
			feast.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(), 2, IntentType.Status_Ruptured, directop, null);
			feast.animationTarget = targetting_BySlot_Index;
			feast.visuals = LoadedAssetsHandler.GetEnemy("Flarb_EN").abilities[1].ability.visuals;
            feast.rarity = 10;

			Ability flop = new Ability();
			flop.name = "Flop";
			flop.description = "Deal a painful amount of damage to the left opposing party member. 30% chance to stun the left opposing party member. Move this enemy to the left.";
			flop.effects = new Effect[3];
			flop.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 5, IntentType.Damage_3_6, leftop, null);
			flop.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyStunnedEffect>(), 1, (IntentType)570434, leftop, Conditions.Chance(30));
			flop.effects[2] = new Effect(SwapLeft, 1, IntentType.Swap_Left, targetting_BySlot_Index, null);
			flop.animationTarget = leftop;
			flop.visuals = LoadedAssetsHandler.GetEnemy("Flarb_EN").abilities[0].ability.visuals;
            flop.rarity = 25;

			Ability flip = new Ability();
			flip.name = "Flip";
			flip.description = "Deal a painful amount of damage to the right opposing party member. 30% chance to stun the right opposing party member. Move this enemy to the right.";
			flip.effects = new Effect[3];
			flip.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 5, IntentType.Damage_3_6, rightop, null);
			flip.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyStunnedEffect>(), 1, (IntentType)570434, rightop, Conditions.Chance(30));
			flip.effects[2] = new Effect(SwapRight, 1, IntentType.Swap_Right, targetting_BySlot_Index, null);
			flip.animationTarget = rightop;
			flip.visuals = LoadedAssetsHandler.GetEnemy("Flarb_EN").abilities[0].ability.visuals;
			flip.rarity = 25;
			mungod.abilities = new Ability[]
			{
				waterfall,
				feast,
				flip,
				flop
			};
			mungod.AddEnemy();
		}

    }
}
