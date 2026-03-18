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
    class Flesh
    {
        public static void Add()
        {
            Character flesh = new Character();
            flesh.name = "Maug";
            flesh.healthColor = Pigments.Red;
            flesh.entityID = (EntityIDs)264855;
            flesh.passives = new BasePassiveAbilitySO[]
            {
                Passives.Leaky
            };
            flesh.frontSprite = ResourceLoader.LoadSprite("FleshFront", 1, null);
            flesh.backSprite = ResourceLoader.LoadSprite("FleshBack", 1, null);
            flesh.overworldSprite = ResourceLoader.LoadSprite("FleshOverworld", 32, new Vector2?(new Vector2(0.5f, 0f)));
            flesh.lockedSprite = ResourceLoader.LoadSprite("FleshLocked", 1, null);
            flesh.unlockedSprite = ResourceLoader.LoadSprite("FleshUnlocked", 1, null);
            flesh.levels = new CharacterRankedData[4];
            flesh.walksInOverworld = true;
            flesh.usesBaseAbility = true;
            flesh.usesAllAbilities = false;
            flesh.isSupport = false;
            flesh.hurtSound = LoadedAssetsHandler.GetEnemy("Flarb_EN").damageSound;
            flesh.deathSound = LoadedAssetsHandler.GetEnemy("Flarb_EN").deathSound;

            Ability dismember = new Ability();
            dismember.name = "Blindly Dismember";
            dismember.sprite = ResourceLoader.LoadSprite("DismemberIcon");
            dismember.description = "Deal 8 Damage and apply 1 infection to the opposing enemy.";
            dismember.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Red, Pigments.Red };
            dismember.effects = new Effect[2];
            dismember.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                8, IntentType.Damage_7_10, Slots.Front);
            dismember.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(),
                1, (IntentType)82364, Slots.Front);
            dismember.visuals = LoadedAssetsHandler.GetCharacterAbility("OfDeath_1_A").visuals;
            dismember.animationTarget = Slots.Front;

            Ability dismember1 = new Ability();
            dismember1.name = "Rabidly Dismember";
            dismember1.sprite = ResourceLoader.LoadSprite("DismemberIcon");
            dismember1.description = "Deal 10 Damage and apply 2 infection to the opposing enemy.";
            dismember1.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Red, Pigments.Red };
            dismember1.effects = new Effect[2];
            dismember1.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                10, IntentType.Damage_7_10, Slots.Front);
            dismember1.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(),
                2, (IntentType)82364, Slots.Front);
            dismember1.visuals = LoadedAssetsHandler.GetCharacterAbility("OfDeath_1_A").visuals;
            dismember1.animationTarget = Slots.Front;

            Ability dismember2 = new Ability();
            dismember2.name = "Savagely Dismember";
            dismember2.sprite = ResourceLoader.LoadSprite("DismemberIcon");
            dismember2.description = "Deal 12 Damage and apply 2 infection to the opposing enemy.";
            dismember2.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Red, Pigments.Red };
            dismember2.effects = new Effect[2];
            dismember2.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                12, IntentType.Damage_11_15, Slots.Front);
            dismember2.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(),
                2, (IntentType)82364, Slots.Front);
            dismember2.visuals = LoadedAssetsHandler.GetCharacterAbility("OfDeath_1_A").visuals;
            dismember2.animationTarget = Slots.Front;

            Ability dismember3 = new Ability();
            dismember3.name = "Viciously Dismember";
            dismember3.sprite = ResourceLoader.LoadSprite("DismemberIcon");
            dismember3.description = "Deal 14 Damage and apply 3 infection to the opposing enemy.";
            dismember3.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Red, Pigments.Red };
            dismember3.effects = new Effect[2];
            dismember3.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                14, IntentType.Damage_11_15, Slots.Front);
            dismember3.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(),
                3, (IntentType)82364, Slots.Front);
            dismember3.visuals = LoadedAssetsHandler.GetCharacterAbility("OfDeath_1_A").visuals;
            dismember3.animationTarget = Slots.Front;

            Ability barrage = new Ability();
            barrage.name = "Minor Barrage";
            barrage.sprite = ResourceLoader.LoadSprite("BarrageIcon");
            barrage.description = "Deal 7 Damage to left and right enemies.";
            barrage.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.Red, Pigments.Red };
            barrage.effects = new Effect[1];
            barrage.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                7, IntentType.Damage_7_10, Slots.SlotTarget(new int[2] { -1, 1 }, false));
            barrage.visuals = LoadedAssetsHandler.GetCharacterAbility("Takedown_1_A").visuals;
            barrage.animationTarget = Slots.SlotTarget(new int[2] { -1, 1 }, false);

            Ability barrage1 = new Ability();
            barrage1.name = "Moderate Barrage";
            barrage1.sprite = ResourceLoader.LoadSprite("BarrageIcon");
            barrage1.description = "Deal 8 Damage to left and right enemies.";
            barrage1.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.Red, Pigments.Red };
            barrage1.effects = new Effect[1];
            barrage1.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                8, IntentType.Damage_7_10, Slots.SlotTarget(new int[2] { -1, 1 }, false));
            barrage1.visuals = LoadedAssetsHandler.GetCharacterAbility("Takedown_1_A").visuals;
            barrage1.animationTarget = Slots.SlotTarget(new int[2] { -1, 1 }, false);

            Ability barrage2 = new Ability();
            barrage2.name = "Major Barrage";
            barrage2.sprite = ResourceLoader.LoadSprite("BarrageIcon");
            barrage2.description = "Deal 9 Damage to left, right and far right enemies.";
            barrage2.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.Red, Pigments.Red };
            barrage2.effects = new Effect[1];
            barrage2.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                9, IntentType.Damage_7_10, Slots.SlotTarget(new int[3] { -1, 1, 2 }, false));
            barrage2.visuals = LoadedAssetsHandler.GetCharacterAbility("Takedown_1_A").visuals;
            barrage2.animationTarget = Slots.SlotTarget(new int[3] { -1, 1, 2 }, false);

            Ability barrage3 = new Ability();
            barrage3.name = "Monstrous Barrage";
            barrage3.sprite = ResourceLoader.LoadSprite("BarrageIcon");
            barrage3.description = "Deal 10 Damage to far left, left, right and far right enemies.";
            barrage3.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.Red, Pigments.Red };
            barrage3.effects = new Effect[1];
            barrage3.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                10, IntentType.Damage_7_10, Slots.SlotTarget(new int[4] { -2, -1, 1, 2 }, false));
            barrage3.visuals = LoadedAssetsHandler.GetCharacterAbility("Takedown_1_A").visuals;
            barrage3.animationTarget = Slots.SlotTarget(new int[4] { -2, -1, 1, 2 }, false);

            DamageToLowestEffect blightdam1 = ScriptableObject.CreateInstance<DamageToLowestEffect>();
            blightdam1._infection = 2;

            Targetting_ByUnit_Side allenemies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
            allenemies.getAllies = false;

            Ability blight = new Ability();
            blight.name = "Inept Blight";
            blight.sprite = ResourceLoader.LoadSprite("BlightIcon");
            blight.description = "Deal 4 Damage to one of the enemies with the lowest health and apply 2 Infection.";
            blight.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Purple };
            blight.effects = new Effect[1];
            blight.effects[0] = new Effect(blightdam1,
                4, IntentType.Damage_3_6, allenemies);
            blight.visuals = LoadedAssetsHandler.GetCharacterAbility("Amalgam_1_A").visuals;
            blight.animationTarget = allenemies;

            Ability blight1 = new Ability();
            blight1.name = "Harmful Blight";
            blight1.sprite = ResourceLoader.LoadSprite("BlightIcon");
            blight1.description = "Deal 6 Damage to one of the enemies with the lowest health and apply 2 Infection.";
            blight1.cost = new ManaColorSO[2] { Pigments.Red, Pigments.SplitPigment(Pigments.Purple, Pigments.Red) };
            blight1.effects = new Effect[1];
            blight1.effects[0] = new Effect(blightdam1,
                6, IntentType.Damage_3_6, allenemies);
            blight1.visuals = LoadedAssetsHandler.GetCharacterAbility("Amalgam_1_A").visuals;
            blight1.animationTarget = allenemies;

            DamageToLowestEffect blightdam2 = ScriptableObject.CreateInstance<DamageToLowestEffect>();
            blightdam2._infection = 3;

            Ability blight2 = new Ability();
            blight2.name = "Malicious Blight";
            blight2.sprite = ResourceLoader.LoadSprite("BlightIcon");
            blight2.description = "Deal 8 Damage to one of the enemies with the lowest health and apply 3 Infection.";
            blight2.cost = new ManaColorSO[2] { Pigments.Red, Pigments.SplitPigment(Pigments.Purple, Pigments.Red) };
            blight2.effects = new Effect[1];
            blight2.effects[0] = new Effect(blightdam2,
                8, IntentType.Damage_7_10, allenemies);
            blight2.visuals = LoadedAssetsHandler.GetCharacterAbility("Amalgam_1_A").visuals;
            blight2.animationTarget = allenemies;

            Ability blight3 = new Ability();
            blight3.name = "Reprehensible Blight";
            blight3.sprite = ResourceLoader.LoadSprite("BlightIcon");
            blight3.description = "Deal 10 Damage to one of the enemies with the lowest health and apply 3 Infection.";
            blight3.cost = new ManaColorSO[2] { Pigments.Red, Pigments.SplitPigment(Pigments.Purple, Pigments.Red) };
            blight3.effects = new Effect[1];
            blight3.effects[0] = new Effect(blightdam2,
                10, IntentType.Damage_7_10, allenemies);
            blight3.visuals = LoadedAssetsHandler.GetCharacterAbility("Amalgam_1_A").visuals;
            blight3.animationTarget = allenemies;


            flesh.levels = new CharacterRankedData[4];
            flesh.AddLevel(14, new Ability[3] { dismember, barrage, blight }, 0);
            flesh.AddLevel(14, new Ability[3] { dismember1, barrage1, blight1 }, 1);
            flesh.AddLevel(16, new Ability[3] { dismember2, barrage2, blight2 }, 2);
            flesh.AddLevel(16, new Ability[3] { dismember3, barrage3, blight3 }, 3);
            flesh.AddCharacter();
        }
    
    }
}
