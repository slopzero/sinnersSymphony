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
	class Mauler
	{
		public static void Add()
		{
			PercentageEffectorCondition coinflip = ScriptableObject.CreateInstance<PercentageEffectorCondition>();
			coinflip.triggerPercentage = 50;

			MultiplyPercentDamageItem cursedcoin = new MultiplyPercentDamageItem();
			cursedcoin.name = "Cursed Coin";
			Debug.Log("cursedcoin Initialised.");
			cursedcoin.flavorText = "\"Rher's Favour.\"";
			cursedcoin.description = "Whenever this party member deals damage, there is a 50% chance that they will deal triple damage.";
			cursedcoin.sprite = ResourceLoader.LoadSprite("CursedCoin", 1, null);
			cursedcoin.secondEffects = new Effect[0];
			cursedcoin.trigger = TriggerCalls.OnWillApplyDamage;
			cursedcoin.useDealt = true;
			cursedcoin.triggerConditions = new EffectorConditionSO[1] { coinflip };
			cursedcoin._percentageToModify = 200;
			cursedcoin.itemPools = ItemPools.Extra;
			cursedcoin.shopPrice = 0;
			cursedcoin.secondPopUp = true;
			cursedcoin.unlockableID = (UnlockableID)835547648;
			cursedcoin.consumeTrigger = TriggerCalls.Count;
			cursedcoin.AddItem();

			Enemy mauler = new Enemy();
			mauler.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/mauler/mauler.prefab").AddComponent<EnemyInFieldLayout>();
			Debug.Log("YOU JUST GOT DEBUGGED!!!");
			mauler.prefab.SetDefaultParams();
			Debug.Log("YOU JUST GOT DEBUGGED!!!");
			mauler.combatSprite = ResourceLoader.LoadSprite("ScrundreigonIcon", 32, null);
			mauler.overworldAliveSprite = ResourceLoader.LoadSprite("MungodOverworld", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			mauler.overworldDeadSprite = ResourceLoader.LoadSprite("MungodOverworldDead", 32, new Vector2?(new Vector2(0.5f, 0.5f)));
			Debug.Log("YOU JUST GOT DEBUGGED!!!");
			mauler.hurtSound = LoadedAssetsHandler.GetEnemy("Scrungie_EN").damageSound;
			mauler.deathSound = LoadedAssetsHandler.GetEnemy("Scrungie_EN").deathSound;
			Debug.Log("YOU JUST GOT DEBUGGED!!!");
			mauler.name = "Scrungie Mauler";
			mauler.healthColor = Pigments.Red;
			mauler.size = 1;
			mauler.entityID = (EntityIDs)47834749;
			mauler.health = 100;
			mauler.passives = new BasePassiveAbilitySO[]
			{
				Passives.Multiattack,
				Passives.Skittish
			};
			ExtraLootEffect extraLootEffect = ScriptableObject.CreateInstance<ExtraLootEffect>();
			extraLootEffect._getLocked = true;
			extraLootEffect._isTreasure = true;
			ExtraLootOptionsEffect extraLootOptionsEffect = ScriptableObject.CreateInstance<ExtraLootOptionsEffect>();
			extraLootOptionsEffect._itemName = "CursedCoin_EW";
			mauler.exitEffects = new Effect[]
			{
				new Effect(extraLootEffect, 1, null, Slots.Self, null),
				new Effect(extraLootOptionsEffect, 0, null, Slots.Self, null)
			};
			mauler.passives[0] = UnityEngine.Object.Instantiate<BasePassiveAbilitySO>(mauler.passives[0]);
			mauler.passives[0]._passiveName = "Multiattack(3)";
			mauler.passives[0]._enemyDescription = "This enemy will perform 3 actions each turn.";
			((IntegerSetterPassiveAbility)mauler.passives[0]).integerValue = 2;
			mauler.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

			Targetting_BySlot_Index targetting_BySlot_Index = ScriptableObject.CreateInstance<Targetting_BySlot_Index>();
			targetting_BySlot_Index.getAllies = true;
			targetting_BySlot_Index.allSelfSlots = true;
			targetting_BySlot_Index.slotPointerDirections = new int[1];

			GenerateColorManaEffect blueprod = (ScriptableObject.CreateInstance<GenerateColorManaEffect>());
			blueprod.mana = Pigments.Blue;

			Ability peck = new Ability();
			peck.name = "Peck";
			peck.description = "Instantly kill the opposing party member.";
			peck.effects = new Effect[1];
			peck.effects[0] = new Effect(ScriptableObject.CreateInstance<DirectDeathEffect>(), 1, IntentType.Damage_Death, Slots.Front, null);
			peck.animationTarget = targetting_BySlot_Index;
			peck.visuals = LoadedAssetsHandler.GetEnemyAbility("Crush_A").visuals;
			peck.rarity = 10;

			Ability maul = new Ability();
			maul.name = "Maul";
			maul.description = "Deal a Deal a deadly amount of damage to the opposing party member. Small chance to apply 3 frail and/or 3 infection to the opposing party member.";
			maul.effects = new Effect[3];
			maul.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 12, IntentType.Damage_11_15, Slots.Front, null);
			maul.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(), 3, IntentType.Status_Frail, Slots.Front, Conditions.Chance(30));
			maul.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(), 3, (IntentType)82364, Slots.Front, Conditions.Chance(30));
			maul.animationTarget = Slots.Front;
			maul.visuals = LoadedAssetsHandler.GetEnemyAbility("Extrusion_A").visuals;
			maul.rarity = 20;

			Ability flock = new Ability();
			flock.name = "Flock of Crows";
			flock.description = "Deal a painful amount of damage to the left and right party members. Fair chance to apply 1 Scar to each party member hit.";
			flock.effects = new Effect[3];
			flock.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 5, IntentType.Damage_3_6, Slots.LeftRight, null);
			flock.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyScarsEffect>(), 1, IntentType.Status_Scars, Slots.Left, Conditions.Chance(70));
			flock.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyScarsEffect>(), 1, IntentType.Status_Scars, Slots.Right, Conditions.Chance(70));
			flock.animationTarget = Slots.LeftRight;
			flock.visuals = LoadedAssetsHandler.GetEnemyAbility("Talons_A").visuals;
			flock.rarity = 25;
			mauler.abilities = new Ability[]
			{
				peck,
				flock,
				maul
			};
			mauler.AddEnemy();
			Debug.Log("YOU JUST GOT DEBUGGED!!!");
			


		}
		public static Item item;
		public static void create() {
			SpawnEnemyAnywhereEffect callMauler = ScriptableObject.CreateInstance<SpawnEnemyAnywhereEffect>();
			callMauler.enemy = LoadedAssetsHandler.GetEnemy("ScrungieMauler_EN");
			EffectItem beheadedwizard = new EffectItem();
			beheadedwizard.name = "Beheaded Wizard";
			Debug.Log("beheadedwizard Initialised.");
			beheadedwizard.flavorText = "\"Fearful and Hungry\"";
			beheadedwizard.description = "Upon combat start, a terrifying presence will enter the field.";
			beheadedwizard.sprite = ResourceLoader.LoadSprite("BeheadedWizard", 1, null);
			beheadedwizard.effects = new Effect[1];
			beheadedwizard.effects[0] = new Effect(callMauler, 1, null, Slots.Front);
			beheadedwizard.trigger = TriggerCalls.OnCombatStart;
			beheadedwizard.consumedOnUse = true; ;
			beheadedwizard.itemPools = ItemPools.Shop;
			beheadedwizard.shopPrice = 0;
			beheadedwizard.namePopup = true;
			beheadedwizard.unlockableID = (UnlockableID)48350000;
			beheadedwizard.consumeTrigger = TriggerCalls.Count;
			item = beheadedwizard;
			
		}
	}
}
