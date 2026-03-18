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
    class Scrundreigon
    {
		public static void Add()
		{
			Enemy scrundreigon = new Enemy();
			scrundreigon.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/scrundreigon/scrundreigon.prefab").AddComponent<EnemyInFieldLayout>();
			scrundreigon.prefab.SetDefaultParams();
			scrundreigon.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("assets/singibs/scrundreigongibs.prefab").GetComponent<ParticleSystem>();
			scrundreigon.combatSprite = ResourceLoader.LoadSprite("ScrundreigonIcon", 32, null);
			scrundreigon.overworldAliveSprite = ResourceLoader.LoadSprite("LostChildOverworld", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			scrundreigon.overworldDeadSprite = ResourceLoader.LoadSprite("LostChildOverworldDead", 32, new Vector2?(new Vector2(0.5f, 0.5f)));
			scrundreigon.hurtSound = LoadedAssetsHandler.GetEnemy("Scrungie_EN").damageSound;
			scrundreigon.deathSound = LoadedAssetsHandler.GetEnemy("Scrungie_EN").deathSound;
			scrundreigon.name = "Scrundreigon";
			scrundreigon.healthColor = Pigments.Red;
			scrundreigon.size = 3;
			scrundreigon.entityID = (EntityIDs)287346;
			scrundreigon.health = 140;
			Debug.Log("YOU JUST GOT DEBUGGED");
			scrundreigon.passives = new BasePassiveAbilitySO[]
			{
				Passives.Multiattack,
				Passives.Overexert,
				Passives.Slippery
			};
			ExtraLootEffect extraLootEffect = ScriptableObject.CreateInstance<ExtraLootEffect>();
			extraLootEffect._getLocked = true;
            extraLootEffect._isTreasure = true;
			ChangeMusicParameterEffect changeMusicParameterEffect = ScriptableObject.CreateInstance<ChangeMusicParameterEffect>();
			changeMusicParameterEffect._parameter = MusicParameter.OsmanSplit;
            changeMusicParameterEffect._addition = true;
            scrundreigon.enterEffects = new Effect[]
			{
				new Effect(changeMusicParameterEffect, 1, null, Slots.Self, null),
			};
			ExtraLootOptionsEffect extraLootOptionsEffect = ScriptableObject.CreateInstance<ExtraLootOptionsEffect>();
			extraLootOptionsEffect._itemName = "SavedChild_EW";
			scrundreigon.exitEffects = new Effect[]
			{
				new Effect(extraLootEffect, 1, null, Slots.Self, null),
				new Effect(extraLootOptionsEffect, 0, null, Slots.Self, null)
			};
			Debug.Log("YOU JUST GOT DEBUGGED");
			IntegerReferenceOverEqualValueEffectorCondition integerReferenceOverEqualValueEffectorCondition = ScriptableObject.CreateInstance<IntegerReferenceOverEqualValueEffectorCondition>();
			integerReferenceOverEqualValueEffectorCondition.compareValue = 6;
			scrundreigon.passives[0] = UnityEngine.Object.Instantiate<BasePassiveAbilitySO>(scrundreigon.passives[0]);
			scrundreigon.passives[0]._passiveName = "Multiattack(6)";
			scrundreigon.passives[0]._enemyDescription = "This enemy will perform 6 actions each turn.";
			scrundreigon.passives[1] = UnityEngine.Object.Instantiate<BasePassiveAbilitySO>(scrundreigon.passives[1]);
			scrundreigon.passives[1]._passiveName = "Overexert(6)";
			scrundreigon.passives[1]._enemyDescription = "Upon receiving 6 or more direct damage, cancel 1 of this enemy's actions.";
			Debug.Log("YOU JUST GOT DEBUGGED");
			((IntegerSetterPassiveAbility)scrundreigon.passives[0]).integerValue = 5;
			((OverexertPassiveAbility)scrundreigon.passives[1]).conditions[1] = integerReferenceOverEqualValueEffectorCondition;
			Debug.Log("YOU JUST GOT DEBUGGED");
			scrundreigon.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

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

			SpawnEnemyAnywhereEffect callScrungie = ScriptableObject.CreateInstance<SpawnEnemyAnywhereEffect>();
			callScrungie.enemy = LoadedAssetsHandler.GetEnemy("Scrungie_EN");

			Targetting_ByUnit_Side allenemies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
			allenemies.getAllies = false;

			Ability regurgibirth = new Ability();
			regurgibirth.name = "Regurgibirth";
			regurgibirth.description = "This enemy attempts to birth one of its young. Apply 3 Oil-Slicked to all party members.  \"The miracle of life.\"";
			regurgibirth.effects = new Effect[2];
			regurgibirth.effects[0] = new Effect(callScrungie, 1, IntentType.Other_Spawn, targetting_BySlot_Index, null);
			regurgibirth.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(), 3, IntentType.Status_OilSlicked, allenemies, null);
			regurgibirth.animationTarget = targetting_BySlot_Index;
			regurgibirth.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[3].ability.visuals;
			regurgibirth.rarity = 10;



            DamageTargetRandomEffect damagerand = ScriptableObject.CreateInstance<DamageTargetRandomEffect>();
            SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapRight._swapRight = true;
			Ability claws = new Ability();
			claws.name = "Claws and Talons";
			claws.description = "50% Chance to deal a painful amount of damage to a random party member. This is repeated four times.";
			claws.effects = new Effect[4];
			claws.effects[0] = new Effect(damagerand, 4, IntentType.Damage_3_6, allenemies, Conditions.Chance(50));
			claws.effects[1] = new Effect(damagerand, 4, IntentType.Damage_3_6, allenemies, Conditions.Chance(50));
			claws.effects[2] = new Effect(damagerand, 4, IntentType.Damage_3_6, allenemies, Conditions.Chance(50));
			claws.effects[3] = new Effect(damagerand, 4, IntentType.Damage_3_6, allenemies, Conditions.Chance(50));
			claws.animationTarget = allenemies;
			claws.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[0].ability.visuals;
			claws.rarity = 5;

			DamageTargetRandomHighestEffect damageTargetRandomHighestEffect = ScriptableObject.CreateInstance<DamageTargetRandomHighestEffect>();
			damageTargetRandomHighestEffect._ruptured = 1;

			DamageTargetRandomLowestEffect damageTargetRandomLowestEffect = ScriptableObject.CreateInstance<DamageTargetRandomLowestEffect>();
			damageTargetRandomLowestEffect._frail = 1;

			Ability roaringskies = new Ability();
			roaringskies.name = "Roaring Skies";
			roaringskies.description = "Deal a Painful amount of damage and apply 1 Scar to the party member with the lowest health.";
			roaringskies.effects = new Effect[2];
			roaringskies.effects[0] = new Effect(damageTargetRandomLowestEffect, 4, IntentType.Damage_3_6, allenemies, null);
			roaringskies.effects[1] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 0, IntentType.Status_Scars, allenemies, null);
			roaringskies.animationTarget = allenemies;
			roaringskies.visuals = LoadedAssetsHandler.GetEnemy("Revola_EN").abilities[1].ability.visuals;
			roaringskies.rarity = 25;

			Ability aerial = new Ability();
			aerial.name = "Aerial Assault";
			aerial.description = "Deal an Agonizing amount of damage and apply 1 Scar to the party member with the highest health.";
			aerial.effects = new Effect[2];
			aerial.effects[0] = new Effect(damageTargetRandomHighestEffect, 7, IntentType.Damage_7_10, allenemies, null);
			aerial.effects[1] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 0, IntentType.Status_Scars, allenemies, null);
			aerial.animationTarget = allenemies;
			aerial.visuals = LoadedAssetsHandler.GetEnemy("Scrungie_EN").abilities[2].ability.visuals;
			aerial.rarity = 25;
			scrundreigon.abilities = new Ability[]
			{
				regurgibirth,
				claws,
				aerial,
				roaringskies
			};
			scrundreigon.AddEnemy();
		}
	}
}
