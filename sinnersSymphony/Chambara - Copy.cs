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
    class Chambara
    {
        public static void Add()
        {
            StatusEffectAplicationDetectionEffectorCondition noScar = ScriptableObject.CreateInstance<StatusEffectAplicationDetectionEffectorCondition>();
            noScar._statusEffectChecks = new StatusEffectType[]
            {
                StatusEffectType.Scars,
                StatusEffectType.Ruptured,
                StatusEffectType.Cursed,
                StatusEffectType.Frail,
                StatusEffectType.OilSlicked
            };

            StatusEffectApplicationFalseSetterPassive pristinePassive = ScriptableObject.CreateInstance<StatusEffectApplicationFalseSetterPassive>();
            pristinePassive._passiveName = "Pristine";
            Debug.Log("YOU JUST GOT DEBUGGED");
            pristinePassive.passiveIcon = ResourceLoader.LoadSprite("PristineIcon", 1, null);
            pristinePassive.type = (PassiveAbilityTypes)18735;
            pristinePassive._enemyDescription = "This enemy is immune to Scars, Ruptured, Curse, Frail and Oil-Slicked";
            pristinePassive._characterDescription = "This party member is immune to Scars, Ruptured, Curse, Frail and Oil-Slicked";
            pristinePassive.conditions = new EffectorConditionSO[]
            {
                noScar,
            };
            pristinePassive._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.CanApplyStatusEffect
            };

            FullHealEffect indheal = ScriptableObject.CreateInstance<FullHealEffect>();
            indheal._directHeal = false;

            DamageEffect indirect = ScriptableObject.CreateInstance<DamageEffect>();
            indirect._indirect = true;

   

            PerformDoubleEffectPassiveAbility Endless = ScriptableObject.CreateInstance<PerformDoubleEffectPassiveAbility>();
            Endless._passiveName = "Endless";
            Endless.passiveIcon = ResourceLoader.LoadSprite("EndlessIcon", 1, null);
            Endless.type = (PassiveAbilityTypes)736548;
            Endless._enemyDescription = "This Shouldn't Have Happened";
            Endless._characterDescription = "This party member will recieve 1 indirect damage at the end of each turn. Upon killing an enemy, fully and indirectly heal this party member.";
            Endless.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(indheal, 1, null, Slots.Self, null),
            });
            Endless._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnKill
            };
            Endless._secondEffects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(indirect, 1, null, Slots.Self, null),
            });
            Endless._secondTriggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnTurnFinished
            };
            Endless._secondDoesPerformPopUp = true;

            AscendantPassiveAbility Ascendant = ScriptableObject.CreateInstance<AscendantPassiveAbility>();
            Ascendant._passiveName = "Ascendant";
            Ascendant.passiveIcon = ResourceLoader.LoadSprite("AscendantIcon", 1, null);
            Ascendant.type = (PassiveAbilityTypes)73848;
            Ascendant._enemyDescription = "no";
            Ascendant._characterDescription = "This party member can only be healed indirectly.";
            Ascendant.doesPassiveTriggerInformationPanel = false;
            Ascendant._triggerOn = new TriggerCalls[] { TriggerCalls.CanHeal };

            Character chambara = new Character();
			chambara.name = "Chambara";
			chambara.healthColor = Pigments.Purple;
			chambara.entityID = (EntityIDs)943692;
			chambara.passives = new BasePassiveAbilitySO[]
			{
                pristinePassive, Endless, Ascendant
            };
            Debug.Log("YOU JUST GOT DEBUGGED");
            chambara.frontSprite = ResourceLoader.LoadSprite("ChambaraFront", 1, null);
			chambara.backSprite = ResourceLoader.LoadSprite("ChambaraBack", 1, null);
			chambara.overworldSprite = ResourceLoader.LoadSprite("ChambaraOverworld", 32, new Vector2?(new Vector2(0.5f, 0f)));
			chambara.lockedSprite = ResourceLoader.LoadSprite("ChambaraLocked", 1, null);
			chambara.unlockedSprite = ResourceLoader.LoadSprite("ChambaraUnlocked", 1, null);
            Debug.Log("YOU JUST GOT DEBUGGED");
            chambara.levels = new CharacterRankedData[4];
			chambara.walksInOverworld = true;
			chambara.usesBaseAbility = true;
			chambara.usesAllAbilities = false;
			chambara.isSupport = false;
            Debug.Log("YOU JUST GOT DEBUGGED");
            chambara.hurtSound = LoadedAssetsHandler.GetEnemy("HeavensGateBlue_BOSS").damageSound;
			chambara.deathSound = LoadedAssetsHandler.GetEnemy("HeavensGateBlue_BOSS").deathSound;
            Debug.Log("YOU JUST GOT DEBUGGED");

            SwapToOneSideEffect swapleft = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
            swapleft._swapRight = false;

            SwapToOneSideEffect swapright = ScriptableObject.CreateInstance<SwapToOneSideEffect>();
            swapright._swapRight = true;

            Ability lacerate = new Ability();
            lacerate.name = "Merciful Laceration";
            lacerate.sprite = ResourceLoader.LoadSprite("LacerateIcon");
            lacerate.description = "Move the left and right enemies towards this party member and deal 8 Damage and apply 2 ruptured to the opposing enemy.";
            lacerate.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Red, Pigments.Yellow };
            lacerate.effects = new Effect[4];
            lacerate.effects[0] = new Effect(swapright,
                1, IntentType.Swap_Right, Slots.Left);
            lacerate.effects[1] = new Effect(swapleft,
                1, IntentType.Swap_Left, Slots.Right);
            lacerate.effects[2] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                8, IntentType.Damage_7_10, Slots.Front);
            lacerate.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                2, IntentType.Status_Ruptured, Slots.Front);
            lacerate.visuals = LoadedAssetsHandler.GetCharacterAbility("Skewer_1_A").visuals;
            lacerate.animationTarget = Slots.Front;

            Debug.Log("YOU JUST GOT DEBUGGED");

            Ability lacerate1 = new Ability();
            lacerate1.name = "Powerful Laceration";
            lacerate1.sprite = ResourceLoader.LoadSprite("LacerateIcon");
            lacerate1.description = "Move the left and right enemies towards this party member and deal 10 Damage and apply 2 ruptured to the opposing enemy.";
            lacerate1.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Red, Pigments.Yellow };
            lacerate1.effects = new Effect[4];
            lacerate1.effects[0] = new Effect(swapright,
                1, IntentType.Swap_Right, Slots.Left);
            lacerate1.effects[1] = new Effect(swapleft,
                1, IntentType.Swap_Left, Slots.Right);
            lacerate1.effects[2] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                10, IntentType.Damage_11_15, Slots.Front);
            lacerate1.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                2, IntentType.Status_Ruptured, Slots.Front);
            lacerate1.visuals = LoadedAssetsHandler.GetCharacterAbility("Skewer_1_A").visuals;
            lacerate1.animationTarget = Slots.Front;

            Ability lacerate2 = new Ability();
            lacerate2.name = "Extreme Laceration";
            lacerate2.sprite = ResourceLoader.LoadSprite("LacerateIcon");
            lacerate2.description = "Move the left and right enemies towards this party member and deal 12 Damage and apply 3 ruptured to the opposing enemy.";
            lacerate2.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Red, Pigments.Yellow };
            lacerate2.effects = new Effect[4];
            lacerate2.effects[0] = new Effect(swapright,
                1, IntentType.Swap_Right, Slots.Left);
            lacerate2.effects[1] = new Effect(swapleft,
                1, IntentType.Swap_Left, Slots.Right);
            lacerate2.effects[2] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                12, IntentType.Damage_11_15, Slots.Front);
            lacerate2.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                3, IntentType.Status_Ruptured, Slots.Front);
            lacerate2.visuals = LoadedAssetsHandler.GetCharacterAbility("Skewer_1_A").visuals;
            lacerate2.animationTarget = Slots.Front;

            Ability lacerate3 = new Ability();
            lacerate3.name = "Exquisite Laceration";
            lacerate3.sprite = ResourceLoader.LoadSprite("LacerateIcon");
            lacerate3.description = "Move the left and right enemies towards this party member and deal 14 Damage and apply 3 ruptured to the opposing enemy.";
            lacerate3.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Red, Pigments.Yellow };
            lacerate3.effects = new Effect[4];
            lacerate3.effects[0] = new Effect(swapright,
                1, IntentType.Swap_Right, Slots.Left);
            lacerate3.effects[1] = new Effect(swapleft,
                1, IntentType.Swap_Left, Slots.Right);
            lacerate3.effects[2] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                14, IntentType.Damage_11_15, Slots.Front);
            lacerate3.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                3, IntentType.Status_Ruptured, Slots.Front);
            lacerate3.visuals = LoadedAssetsHandler.GetCharacterAbility("Skewer_1_A").visuals;
            lacerate3.animationTarget = Slots.Front;

            DamageWithNoPigEffect onslaughtdam = ScriptableObject.CreateInstance<DamageWithNoPigEffect>();
            onslaughtdam._usePreviousExitValue = true; 

            Ability onslaught = new Ability();
            onslaught.name = "Halfhearted Onslaught";
            onslaught.sprite = ResourceLoader.LoadSprite("OnslaughtIcon");
            onslaught.description = "Deal 3 Damage to the opposing enemy. Deal an equal amount of dry damage to the previous attack twice.";
            onslaught.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Red };
            onslaught.effects = new Effect[3];
            onslaught.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                3, IntentType.Damage_3_6, Slots.Front);
            onslaught.effects[1] = new Effect(onslaughtdam,
                1, IntentType.Damage_3_6, Slots.Front);
            onslaught.effects[2] = new Effect(onslaughtdam,
                1, IntentType.Damage_3_6, Slots.Front);
            onslaught.visuals = LoadedAssetsHandler.GetCharacterAbility("Clobber_1_A").visuals;
            onslaught.animationTarget = Slots.Front;

            Debug.Log("YOU JUST GOT DEBUGGED");

            Ability onslaught1 = new Ability();
            onslaught1.name = "Focused Onslaught";
            onslaught1.sprite = ResourceLoader.LoadSprite("OnslaughtIcon");
            onslaught1.description = "Deal 4 Damage to the opposing enemy. Deal an equal amount of dry damage to the previous attack twice.";
            onslaught1.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Red };
            onslaught1.effects = new Effect[3];
            onslaught1.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                4, IntentType.Damage_3_6, Slots.Front);
            onslaught1.effects[1] = new Effect(onslaughtdam,
                1, IntentType.Damage_3_6, Slots.Front);
            onslaught1.effects[2] = new Effect(onslaughtdam,
                1, IntentType.Damage_3_6, Slots.Front);
            onslaught1.visuals = LoadedAssetsHandler.GetCharacterAbility("Clobber_1_A").visuals;
            onslaught1.animationTarget = Slots.Front;

            Ability onslaught2 = new Ability();
            onslaught2.name = "Ruthless Onslaught";
            onslaught2.sprite = ResourceLoader.LoadSprite("OnslaughtIcon");
            onslaught2.description = "Deal 5 Damage to the opposing enemy. Deal an equal amount of dry damage to the previous attack twice.";
            onslaught2.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Red };
            onslaught2.effects = new Effect[3];
            onslaught2.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                5, IntentType.Damage_3_6, Slots.Front);
            onslaught2.effects[1] = new Effect(onslaughtdam,
                1, IntentType.Damage_3_6, Slots.Front);
            onslaught2.effects[2] = new Effect(onslaughtdam,
                1, IntentType.Damage_3_6, Slots.Front);
            onslaught2.visuals = LoadedAssetsHandler.GetCharacterAbility("Clobber_1_A").visuals;
            onslaught2.animationTarget = Slots.Front;

            Ability onslaught3 = new Ability();
            onslaught3.name = "Indomitable Onslaught";
            onslaught3.sprite = ResourceLoader.LoadSprite("OnslaughtIcon");
            onslaught3.description = "Deal 6 Damage to the opposing enemy. Deal an equal amount of dry damage to the previous attack twice.";
            onslaught3.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Red };
            onslaught3.effects = new Effect[3];
            onslaught3.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                6, IntentType.Damage_3_6, Slots.Front);
            onslaught3.effects[1] = new Effect(onslaughtdam,
                1, IntentType.Damage_3_6, Slots.Front);
            onslaught3.effects[2] = new Effect(onslaughtdam,
                1, IntentType.Damage_3_6, Slots.Front);
            onslaught3.visuals = LoadedAssetsHandler.GetCharacterAbility("Clobber_1_A").visuals;
            onslaught3.animationTarget = Slots.Front;

            Ability excommunicate = new Ability();
            excommunicate.name = "Softly Excommunicate";
            excommunicate.sprite = ResourceLoader.LoadSprite("ExcommunicateIcon");
            excommunicate.description = "Deal 6 Damage to the left and right enemies.";
            excommunicate.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Blue, Pigments.Yellow };
            excommunicate.effects = new Effect[1];
            excommunicate.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                6, IntentType.Damage_3_6, Slots.LeftRight);
            excommunicate.visuals = LoadedAssetsHandler.GetEnemyAbility("RapturousReverberation_A").visuals;
            excommunicate.animationTarget = Slots.LeftRight;

            Debug.Log("YOU JUST GOT DEBUGGED");

            Ability excommunicate1 = new Ability();
            excommunicate1.name = "Precisely Excommunicate";
            excommunicate1.sprite = ResourceLoader.LoadSprite("ExcommunicateIcon");
            excommunicate1.description = "Deal 8 Damage to the left and right enemies.";
            excommunicate1.cost = new ManaColorSO[3] { Pigments.Red, Pigments.SplitPigment( Pigments.Blue, Pigments.Yellow), Pigments.Yellow };
            excommunicate1.effects = new Effect[1];
            excommunicate1.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                8, IntentType.Damage_7_10, Slots.LeftRight);
            excommunicate1.visuals = LoadedAssetsHandler.GetEnemyAbility("RapturousReverberation_A").visuals;
            excommunicate1.animationTarget = Slots.LeftRight;

            Ability excommunicate2 = new Ability();
            excommunicate2.name = "Incredibly Excommunicate";
            excommunicate2.sprite = ResourceLoader.LoadSprite("ExcommunicateIcon");
            excommunicate2.description = "Deal 8 Damage to the left, right and opposing enemies.";
            excommunicate2.cost = new ManaColorSO[3] { Pigments.Red, Pigments.SplitPigment(Pigments.Blue, Pigments.Yellow), Pigments.Yellow };
            excommunicate2.effects = new Effect[1];
            excommunicate2.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                8, IntentType.Damage_7_10, Slots.FrontLeftRight);
            excommunicate2.visuals = LoadedAssetsHandler.GetEnemyAbility("RapturousReverberation_A").visuals;
            excommunicate2.animationTarget = Slots.FrontLeftRight;

            Ability excommunicate3 = new Ability();
            excommunicate3.name = "Impossibly Excommunicate";
            excommunicate3.sprite = ResourceLoader.LoadSprite("ExcommunicateIcon");
            excommunicate3.description = "Deal 10 Damage to the left, right and opposing enemies.";
            excommunicate3.cost = new ManaColorSO[3] { Pigments.Red, Pigments.SplitPigment(Pigments.Blue, Pigments.Yellow), Pigments.Yellow };
            excommunicate3.effects = new Effect[1];
            excommunicate3.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                10, IntentType.Damage_7_10, Slots.FrontLeftRight);
            excommunicate3.visuals = LoadedAssetsHandler.GetEnemyAbility("RapturousReverberation_A").visuals;
            excommunicate3.animationTarget = Slots.FrontLeftRight;


            chambara.levels = new CharacterRankedData[4];
            chambara.AddLevel(8, new Ability[3] { lacerate, onslaught, excommunicate }, 0);
            chambara.AddLevel(10, new Ability[3] { lacerate1, onslaught1, excommunicate1 }, 1);
            chambara.AddLevel(12, new Ability[3] { lacerate2, onslaught2, excommunicate2 }, 2);
            chambara.AddLevel(14, new Ability[3] { lacerate3, onslaught3, excommunicate3 }, 3);
            chambara.AddCharacter();
        }
    }
}
