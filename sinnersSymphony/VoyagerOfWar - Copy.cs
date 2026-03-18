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
    class VoyagerOfWar
    {

		public static void Add()
		{
			const BindingFlags AllFlags = (BindingFlags)(-1);
			IDetour AddCBurnoutStoredValueNameHook = new Hook(
							typeof(TooltipTextHandlerSO).GetMethod("ProcessStoredValue", AllFlags),
							typeof(VoyagerOfWar).GetMethod("AddOtherStoredValue", AllFlags),
							typeof(VoyagerOfWar).GetMethod("AddStoredValue", AllFlags));

			CasterStoredValueChangeEffect retalup = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
			retalup._minimumValue = 0;
			retalup._valueName = (UnitStoredValueNames)29864;
			retalup._increase = true;

			CasterStoredValueChangeEffect retaldown = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
			retaldown._minimumValue = 0;
			retaldown._valueName = (UnitStoredValueNames)29864;
			retaldown._increase = false;

			CasterStoreValueCheckEffect retalcheck = ScriptableObject.CreateInstance<CasterStoreValueCheckEffect>();
			retalcheck._valueName = (UnitStoredValueNames)29864;

			PerformEffectPassiveAbility Retaliation = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
			Retaliation._passiveName = "Retaliation";
			Retaliation.passiveIcon = ResourceLoader.LoadSprite("RetaliationIcon", 1, null);
			Retaliation.type = (PassiveAbilityTypes)274490;
			Retaliation._enemyDescription = "Whenever this enemy is hit, increase retaliation by 1. Increase all damage dealt by this enemy by its current retaliation.";
			Retaliation._characterDescription = "Whenever this party member is hit, increase retaliation by 1. Increase all damage dealt by this party member by its current retaliation.";
			Retaliation.specialStoredValue = (UnitStoredValueNames)29864;
			Retaliation.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
			{
				new Effect(retalup, 1, null, Slots.Self, null),
			});
            Retaliation._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnDirectDamaged
            };

			Targetting_ByUnit_Side allenemies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
			allenemies.getAllies = false;

			CustomOpponentTargetting_BySlot_Index farleft = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			farleft._frontOffsets = new int[]
			{
				-2
			};
			farleft._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index left = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			left._frontOffsets = new int[]
			{
				-1
			};
			left._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index leftop = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			leftop._frontOffsets = new int[]
			{
				0
			};
			leftop._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index directop = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			directop._frontOffsets = new int[]
			{
				1
			};
			directop._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index rightop = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			rightop._frontOffsets = new int[]
			{
				2
			};
			rightop._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index right = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			right._frontOffsets = new int[]
			{
				3
			};
			right._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index farright = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			farright._frontOffsets = new int[]
			{
				4
			};
			farright._slotPointerDirections = new int[1];

			Ability fanflames = new Ability();
			fanflames.name = "Fan the Flames";
			fanflames.description = "Apply 0-1 fire to all positions on the party members' side.  \"War is Hell.\"";
			fanflames.effects = new Effect[7];
			fanflames.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { -2 }, false), Conditions.Chance(50));
			fanflames.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { -1 }, false), Conditions.Chance(50));
			fanflames.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, leftop, Conditions.Chance(50));
			fanflames.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, directop, Conditions.Chance(50));
			fanflames.effects[4] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, rightop, Conditions.Chance(50));
			fanflames.effects[5] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { 1 }, false), Conditions.Chance(50));
			fanflames.effects[6] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { 2 }, false), Conditions.Chance(50));
			fanflames.animationTarget = Slots.Front;
			fanflames.visuals = LoadedAssetsHandler.GetEnemy("JumbleGuts_Waning_EN").abilities[0].ability.visuals;
			fanflames.rarity = 1;

			Enemy voyager = new Enemy();
			voyager.prefab = sinnersSymphony.assetBundle.LoadAsset<GameObject>("assets/voyagerofwar/voyagerofwar.prefab").AddComponent<EnemyInFieldLayout>();
			voyager.prefab.SetDefaultParams();
			voyager.prefab._gibs = sinnersSymphony.assetBundle2.LoadAsset<GameObject>("Assets/singibs/voyagergibs.prefab").GetComponent<ParticleSystem>();
			voyager.combatSprite = ResourceLoader.LoadSprite("VoyagerIcon", 32, null);
			voyager.overworldAliveSprite = ResourceLoader.LoadSprite("VoyagerOverworld", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			voyager.overworldDeadSprite = ResourceLoader.LoadSprite("VoyagerOverworldDead", 32, new Vector2?(new Vector2(0.5f, 0.05f)));
			voyager.hurtSound = LoadedAssetsHandler.GetEnemy("Xiphactinus_EN").damageSound;
			voyager.deathSound = LoadedAssetsHandler.GetEnemy("Voboola_EN").deathSound;
			voyager.name = "Voyager of War";
			voyager.healthColor = Pigments.Red;
			voyager.size = 3;
			voyager.entityID = (EntityIDs)87319;
			voyager.health = 150;
			voyager.passives = new BasePassiveAbilitySO[]
			{
				Passives.Multiattack,
				Retaliation,
				LoadedAssetsHandler.GetEnemy("Xiphactinus_EN").passiveAbilities[1]
			};
			voyager.passives[2] = UnityEngine.Object.Instantiate<BasePassiveAbilitySO>(voyager.passives[2]);
			voyager.passives[2]._passiveName = "Fan the Flames";
			voyager.passives[2]._enemyDescription = "This enemy performs 'Fan the Flames' as an additional attack at the end of each turn.";
			((ExtraAttackPassiveAbility)voyager.passives[2])._extraAbility.ability = fanflames.EnemyAbility().ability;
			ExtraLootEffect extraLootEffect = ScriptableObject.CreateInstance<ExtraLootEffect>();
			extraLootEffect._getLocked = true;
			extraLootEffect._isTreasure = true;
			ExtraLootOptionsEffect extraLootOptionsEffect = ScriptableObject.CreateInstance<ExtraLootOptionsEffect>();
			extraLootOptionsEffect._itemName = "WarMachine_EW";
			voyager.exitEffects = new Effect[]
			{
				new Effect(extraLootEffect, 1, null, Slots.Self, null),
				new Effect(extraLootOptionsEffect, 0, null, Slots.Self, null)
			};
			voyager.passives[0] = UnityEngine.Object.Instantiate<BasePassiveAbilitySO>(voyager.passives[0]);
			voyager.passives[0]._passiveName = "Multiattack(3)";
			voyager.passives[0]._enemyDescription = "This enemy will perform 3 actions each turn.";
			((IntegerSetterPassiveAbility)voyager.passives[0]).integerValue = 2;
			voyager.abilitySelector = ScriptableObject.CreateInstance<AbilitySelector_ByRarity>();

			Targetting_BySlot_Index targetting_BySlot_Index = ScriptableObject.CreateInstance<Targetting_BySlot_Index>();
			targetting_BySlot_Index.getAllies = true;
			targetting_BySlot_Index.allSelfSlots = true;
			targetting_BySlot_Index.slotPointerDirections = new int[1];

			GenerateColorManaEffect blueprod = (ScriptableObject.CreateInstance<GenerateColorManaEffect>());
			blueprod.mana = Pigments.Blue;

			SwapToOneSideEffect SwapLeft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapLeft._swapRight = false;
			SwapToOneSideEffect SwapRight = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
			SwapRight._swapRight = true;

			CustomOpponentTargetting_BySlot_Index dirleft = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			dirleft._frontOffsets = new int[]
			{
				0,
				1
			};
			dirleft._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index dirright= ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			dirright._frontOffsets = new int[]
			{
				1,
				2
			};
			dirright._slotPointerDirections = new int[1];

			CustomOpponentTargetting_BySlot_Index dirleftright = ScriptableObject.CreateInstance<CustomOpponentTargetting_BySlot_Index>();
			dirleftright._frontOffsets = new int[]
			{
				0,
				2
			};
			dirleftright._slotPointerDirections = new int[1];

			SpecialDamageEffect retaldam = ScriptableObject.CreateInstance<SpecialDamageEffect>();
			retaldam._addPreviousExitValue = true;

			Ability leftcharge = new Ability();
			leftcharge.name = "Leftward Charge";
			leftcharge.description = "This enemy moves to the left and deals almost no damage to the left opposing and directly opposing party members.";
			leftcharge.effects = new Effect[3];
			leftcharge.effects[0] = new Effect(SwapLeft, 1, IntentType.Swap_Left, targetting_BySlot_Index, null);
			leftcharge.effects[1] = new Effect(retalcheck, 1, null, Slots.Self, null);
			leftcharge.effects[2] = new Effect(retaldam, 2, IntentType.Damage_1_2, dirleft, null);
			leftcharge.animationTarget = dirleft;
			leftcharge.visuals = LoadedAssetsHandler.GetEnemy("Flarb_EN").abilities[0].ability.visuals;
			leftcharge.rarity = 20;

			Ability rightmarch = new Ability();
			rightmarch.name = "Rightwards March";
			rightmarch.description = "This enemy moves to the right and deals almost no damage to the right opposing and directly opposing party members.";
			rightmarch.effects = new Effect[3];
			rightmarch.effects[0] = new Effect(SwapRight, 1, IntentType.Swap_Right, targetting_BySlot_Index, null);
			rightmarch.effects[1] = new Effect(retalcheck, 1, null, Slots.Self, null);
			rightmarch.effects[2] = new Effect(retaldam, 2, IntentType.Damage_1_2, dirright, null);
			rightmarch.animationTarget = dirright;
			rightmarch.visuals = LoadedAssetsHandler.GetEnemy("Flarb_EN").abilities[0].ability.visuals;
			rightmarch.rarity = 20;

			Ability collision = new Ability();
			collision.name = "Collision Course";
			collision.description = "Deal a Painful amount of damage to the directly opposing party member. Apply 2 Frail to the left and right opposing party members.";
			collision.effects = new Effect[3];
            collision.effects[0] = new Effect(retalcheck, 1, null, Slots.Self, null);
			collision.effects[1] = new Effect(retaldam, 5, IntentType.Damage_3_6, directop, null);
			collision.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(), 2, IntentType.Status_Frail, dirleftright, null);
			collision.animationTarget = directop;
			collision.visuals = LoadedAssetsHandler.GetEnemy("Flarb_EN").abilities[0].ability.visuals;
			collision.rarity = 10;

			Ability adjust = new Ability();
			adjust.name = "Rock the Boat";
			adjust.description = "Move this enemy to the left or right.";
			adjust.effects = new Effect[1];
			adjust.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, IntentType.Swap_Sides, targetting_BySlot_Index, null);
			adjust.animationTarget = targetting_BySlot_Index;
			adjust.visuals = LoadedAssetsHandler.GetEnemy("Voboola_EN").abilities[2].ability.visuals;
			adjust.rarity = 5;

			voyager.abilities = new Ability[]
			{
				leftcharge,
				collision,
				rightmarch,
				adjust
			};
			voyager.AddEnemy();
		}
		public static string AddOtherStoredValue(Func<TooltipTextHandlerSO, UnitStoredValueNames, int, string> orig, TooltipTextHandlerSO self, UnitStoredValueNames storedValue, int value)
		{
			string text = "";
			Color color = Color.blue;
			if (storedValue == ((UnitStoredValueNames)29864))
			{
				if (value <= 0)
				{
					return "";
				}
				text = "Retaliation" + string.Format(" +{0}", value); //Change the "+" to a "-" for negative effects
				color = self._negativeSTColor; //You can change this to make the value red or blue
			}
			else
			{
				return (orig(self, storedValue, value));
			}
			string str = ColorUtility.ToHtmlStringRGB(color);
			string str2 = "<color=#" + str + ">";
			string str3 = "</color>";
			return str2 + text + str3;

		}
	}
}
