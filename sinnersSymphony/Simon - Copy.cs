using System;
using System.Reflection;
using BrutalAPI;
using UnityEngine;
using MonoMod.RuntimeDetour;
namespace sinnersSymphony
{
    class Simon
    {

        public static void Add()
        {
            const BindingFlags AllFlags = (BindingFlags)(-1);
            IDetour AddJBurnoutStoredValueNameHook = new Hook(
                            typeof(TooltipTextHandlerSO).GetMethod("ProcessStoredValue", AllFlags),
                            typeof(Simon).GetMethod("AddMomentumStoredValue", AllFlags),
                            typeof(Simon).GetMethod("AddStoredValue", AllFlags));

            CasterStoredValueChangeEffect momup = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            momup._minimumValue = 0;
            momup._valueName = (UnitStoredValueNames)247364;
            momup._increase = true;

            CasterStoredValueChangeEffect momdown = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            momdown._minimumValue = 0;
            momdown._minimumValue = 0;
            momdown._valueName = (UnitStoredValueNames)247364;
            momdown._increase = false;

            CasterStoreValueCheckEffect momcheck = ScriptableObject.CreateInstance<CasterStoreValueCheckEffect>();
            momcheck._valueName = (UnitStoredValueNames)247364;

            CountdownCheckCondition momcapcheck = ScriptableObject.CreateInstance<CountdownCheckCondition>();
            momcapcheck._valueName = (UnitStoredValueNames)247364;
            momcapcheck._checkis = true;
            momcapcheck.higherthanor = true;
            momcapcheck.checkagainst = 10;

            PerformEffectPassiveAbility momentum = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            momentum._passiveName = "Momentum";
            momentum.passiveIcon = ResourceLoader.LoadSprite("MomentumIcon", 1, null);
            momentum.type = (PassiveAbilityTypes)8573959;
            momentum._enemyDescription = "This Shouldn't Have Happened";
            momentum._characterDescription = "This party member's momentum will increase upon moving or being moved. Momentum caps at 10.";
            momentum.specialStoredValue = (UnitStoredValueNames)247364;
            momentum.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(momup, 1, null, Slots.Self, momcapcheck),
            });
            momentum._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnMoved
            };


            Character simon = new Character();
            simon.name = "Simon";
            simon.entityID = (EntityIDs)6387149;
            simon.healthColor = Pigments.Purple;
            simon.passives = new BasePassiveAbilitySO[2] { momentum, Passives.Skittish };
            simon.menuChar = true;
            simon.usesAllAbilities = false;
            simon.walksInOverworld = true;
            simon.isSecret = false;
            simon.isSupport = false;
            simon.usesBaseAbility = true;
            simon.hurtSound = LoadedAssetsHandler.GetCharcater("SmokeStacks_CH").damageSound;
            simon.deathSound = LoadedAssetsHandler.GetCharcater("SmokeStacks_CH").deathSound;
            simon.frontSprite = ResourceLoader.LoadSprite("SimonFront");
            simon.backSprite = ResourceLoader.LoadSprite("SimonBack");
            simon.overworldSprite = ResourceLoader.LoadSprite("SimonOverworld", 32, new Vector2(0.5f, 0));
            simon.unlockedSprite = ResourceLoader.LoadSprite("SimonUnlocked");
            simon.lockedSprite = ResourceLoader.LoadSprite("SimonLocked");

            SpecialDamageEffect damplusprev = ScriptableObject.CreateInstance<SpecialDamageEffect>();
            damplusprev._addPreviousExitValue = true;

            SpecialDamageEffect dambyprev = ScriptableObject.CreateInstance<SpecialDamageEffect>();
            dambyprev._usePreviousExitValue = true;

            SpecialDamageEffect dambyprevind = ScriptableObject.CreateInstance<SpecialDamageEffect>();
            dambyprevind._usePreviousExitValue = true;
            dambyprevind._indirect = true;

            Ability reaction = new Ability();
            reaction.name = "Delayed Reaction";
            reaction.sprite = ResourceLoader.LoadSprite("ReactionIcon");
            reaction.description = "Move this party member left or right and deal 6 damage to the opposing enemy. This damage is increased by this party member's current momentum. Reset this party member's momentum.";
            reaction.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Red };
            reaction.effects = new Effect[4];
            reaction.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            reaction.effects[1] = new Effect(momcheck,
               1, null, Slots.Self);
            reaction.effects[2] = new Effect(damplusprev,
               6, IntentType.Damage_3_6, Slots.Front);
            reaction.effects[3] = new Effect(momdown,
               11, IntentType.Misc, Slots.Self);
            reaction.visuals = LoadedAssetsHandler.GetCharacterAbility("Contusion_1_A").visuals;
            reaction.animationTarget = Slots.LeftRight;

            Ability reaction1 = new Ability();
            reaction1.name = "Knee-Jerk Reaction";
            reaction1.sprite = ResourceLoader.LoadSprite("ReactionIcon");
            reaction1.description = "Move this party member left or right and deal 8 damage to the opposing enemy. This damage is increased by this party member's current momentum. Reset this party member's momentum.";
            reaction1.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Red };
            reaction1.effects = new Effect[4];
            reaction1.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            reaction1.effects[1] = new Effect(momcheck,
               1, null, Slots.Self);
            reaction1.effects[2] = new Effect(damplusprev,
               8, IntentType.Damage_7_10, Slots.Front);
            reaction1.effects[3] = new Effect(momdown,
               11, IntentType.Misc, Slots.Self);
            reaction1.visuals = LoadedAssetsHandler.GetCharacterAbility("Contusion_1_A").visuals;
            reaction1.animationTarget = Slots.LeftRight;

            Ability reaction2 = new Ability();
            reaction2.name = "Swift Reaction";
            reaction2.sprite = ResourceLoader.LoadSprite("ReactionIcon");
            reaction2.description = "Move this party member left or right and deal 10 damage to the opposing enemy. This damage is increased by this party member's current momentum. Reset this party member's momentum.";
            reaction2.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Red };
            reaction2.effects = new Effect[4];
            reaction2.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            reaction2.effects[1] = new Effect(momcheck,
               1, null, Slots.Self);
            reaction2.effects[2] = new Effect(damplusprev,
               10, IntentType.Damage_7_10, Slots.Front);
            reaction2.effects[3] = new Effect(momdown,
               11, IntentType.Misc, Slots.Self);
            reaction2.visuals = LoadedAssetsHandler.GetCharacterAbility("Contusion_1_A").visuals;
            reaction2.animationTarget = Slots.LeftRight;

            Ability reaction3 = new Ability();
            reaction3.name = "Instant Reaction";
            reaction3.sprite = ResourceLoader.LoadSprite("ReactionIcon");
            reaction3.description = "Move this party member left or right and deal 12 damage to the opposing enemy. This damage is increased by this party member's current momentum. Reset this party member's momentum.";
            reaction3.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Red };
            reaction3.effects = new Effect[4];
            reaction3.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            reaction3.effects[1] = new Effect(momcheck,
               1, null, Slots.Self);
            reaction3.effects[2] = new Effect(damplusprev,
               12, IntentType.Damage_11_15, Slots.Front);
            reaction3.effects[3] = new Effect(momdown,
               11, IntentType.Misc, Slots.Self);
            reaction3.visuals = LoadedAssetsHandler.GetCharacterAbility("Contusion_1_A").visuals;
            reaction3.animationTarget = Slots.LeftRight;

            Ability aggress = new Ability();
            aggress.name = "Awkwardly Aggress";
            aggress.sprite = ResourceLoader.LoadSprite("AggressIcon");
            aggress.description = "Deal 2 damage to the opposing enemy. This damage is increased by this party member's current momentum. Reset this party member's momentum.";
            aggress.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.Yellow, Pigments.Red };
            aggress.effects = new Effect[3];
            aggress.effects[0] = new Effect(momcheck,
               1, null, Slots.Self);
            aggress.effects[1] = new Effect(damplusprev,
               2, IntentType.Damage_1_2, Slots.Front);
            aggress.effects[2] = new Effect(momdown,
               11, IntentType.Misc, Slots.Self);
            aggress.visuals = LoadedAssetsHandler.GetCharacterAbility("Clobber_1_A").visuals;
            aggress.animationTarget = Slots.Front;

            Ability aggress1 = new Ability();
            aggress1.name = "Aptly Aggress";
            aggress1.sprite = ResourceLoader.LoadSprite("AggressIcon");
            aggress1.description = "Deal 4 damage to the opposing enemy. This damage is increased by this party member's current momentum. Reset this party member's momentum.";
            aggress1.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.Yellow, Pigments.Red };
            aggress1.effects = new Effect[3];
            aggress1.effects[0] = new Effect(momcheck,
               1, null, Slots.Self);
            aggress1.effects[1] = new Effect(damplusprev,
               4, IntentType.Damage_3_6, Slots.Front);
            aggress1.effects[2] = new Effect(momdown,
               11, IntentType.Misc, Slots.Self);
            aggress1.visuals = LoadedAssetsHandler.GetCharacterAbility("Clobber_1_A").visuals;
            aggress1.animationTarget = Slots.Front;

            Ability aggress2 = new Ability();
            aggress2.name = "Skillfully Aggress";
            aggress2.sprite = ResourceLoader.LoadSprite("AggressIcon");
            aggress2.description = "Deal 6 damage to the opposing enemy. This damage is increased by this party member's current momentum. Reset this party member's momentum.";
            aggress2.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.SplitPigment(Pigments.Yellow, Pigments.Red), Pigments.Red };
            aggress2.effects = new Effect[3];
            aggress2.effects[0] = new Effect(momcheck,
               1, null, Slots.Self);
            aggress2.effects[1] = new Effect(damplusprev,
               6, IntentType.Damage_3_6, Slots.Front);
            aggress2.effects[2] = new Effect(momdown,
               11, IntentType.Misc, Slots.Self);
            aggress2.visuals = LoadedAssetsHandler.GetCharacterAbility("Clobber_1_A").visuals;
            aggress2.animationTarget = Slots.Front;

            Ability aggress3 = new Ability();
            aggress3.name = "Powerfully Aggress";
            aggress3.sprite = ResourceLoader.LoadSprite("AggressIcon");
            aggress3.description = "Deal 8 damage to the opposing enemy. This damage is increased by this party member's current momentum. Reset this party member's momentum.";
            aggress3.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.SplitPigment(Pigments.Yellow, Pigments.Red), Pigments.Red };
            aggress3.effects = new Effect[3];
            aggress3.effects[0] = new Effect(momcheck,
               1, null, Slots.Self);
            aggress3.effects[1] = new Effect(damplusprev,
               8, IntentType.Damage_7_10, Slots.Front);
            aggress3.effects[2] = new Effect(momdown,
               11, IntentType.Misc, Slots.Self);
            aggress3.visuals = LoadedAssetsHandler.GetCharacterAbility("Clobber_1_A").visuals;
            aggress3.animationTarget = Slots.Front;

            Targetting_ByUnit_Side allenemies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
            allenemies.getAllies = false;

            DamageEffect indirect = ScriptableObject.CreateInstance<DamageEffect>();
            indirect._indirect = true;

            AttackVisualsSO adrenanim = ScriptableObject.CreateInstance<AttackVisualsSO>();
            adrenanim.audioReference = "event:/AdrenalineSound";
            adrenanim.isAnimationFullScreen = false;
            adrenanim.animation = sinnersSymphony.assetBundle.LoadAsset<AnimationClip>("Assets/Animations/AdrenalineAnm.anim");

            Ability frenzy = new Ability();
            frenzy.name = "Painful Adrenaline";
            frenzy.sprite = ResourceLoader.LoadSprite("FrenzyIcon");
            frenzy.description = "Deal 3 indirect damage to this party member. Increase this party member's momentum by 2. This increase can exceed the momentum cap.";
            frenzy.cost = new ManaColorSO[2] { Pigments.Yellow, Pigments.Red };
            frenzy.effects = new Effect[2];
            frenzy.effects[0] = new Effect(indirect,
               3, IntentType.Damage_3_6, Slots.Self);
            frenzy.effects[1] = new Effect(momup,
               2, IntentType.Misc, Slots.Self);
            frenzy.visuals = adrenanim;
            frenzy.animationTarget = Slots.Self;

            Ability frenzy1 = new Ability();
            frenzy1.name = "Spontaneous Adrenaline";
            frenzy1.sprite = ResourceLoader.LoadSprite("FrenzyIcon");
            frenzy1.description = "Deal 3 indirect damage to this party member. Increase this party member's momentum by 3. This increase can exceed the momentum cap.";
            frenzy1.cost = new ManaColorSO[2] { Pigments.Yellow, Pigments.Red };
            frenzy1.effects = new Effect[2];
            frenzy1.effects[0] = new Effect(indirect,
               3, IntentType.Damage_1_2, Slots.Self);
            frenzy1.effects[1] = new Effect(momup,
               3, IntentType.Misc, Slots.Self);
            frenzy1.visuals = adrenanim;
            frenzy1.animationTarget = Slots.Self;

            Ability frenzy2 = new Ability();
            frenzy2.name = "Volatile Adrenaline";
            frenzy2.sprite = ResourceLoader.LoadSprite("FrenzyIcon");
            frenzy2.description = "Deal 2 indirect damage to this party member. Increase this party member's momentum by 3. This increase can exceed the momentum cap.";
            frenzy2.cost = new ManaColorSO[2] { Pigments.Yellow, Pigments.Red };
            frenzy2.effects = new Effect[2];
            frenzy2.effects[0] = new Effect(indirect,
               2, IntentType.Damage_1_2, Slots.Self);
            frenzy2.effects[1] = new Effect(momup,
               3, IntentType.Misc, Slots.Self);
            frenzy2.visuals = adrenanim;
            frenzy2.animationTarget = Slots.Self;

            Ability frenzy3 = new Ability();
            frenzy3.name = "Explosive Adrenaline";
            frenzy3.sprite = ResourceLoader.LoadSprite("FrenzyIcon");
            frenzy3.description = "Deal 2 indirect damage to this party member. Increase this party member's momentum by 4. This increase can exceed the momentum cap.";
            frenzy3.cost = new ManaColorSO[2] { Pigments.Yellow, Pigments.Red };
            frenzy3.effects = new Effect[2];
            frenzy3.effects[0] = new Effect(indirect,
               2, IntentType.Damage_1_2, Slots.Self);
            frenzy3.effects[1] = new Effect(momup,
               4, IntentType.Misc, Slots.Self);
            frenzy3.visuals = adrenanim;
            frenzy3.animationTarget = Slots.Self;

            simon.levels = new CharacterRankedData[4];
            simon.AddLevel(12, new Ability[3] { reaction, aggress, frenzy }, 0);
            simon.AddLevel(15, new Ability[3] { reaction1, aggress1, frenzy1 }, 1);
            simon.AddLevel(15, new Ability[3] { reaction2, aggress2, frenzy2 }, 2);
            simon.AddLevel(17, new Ability[3] { reaction3, aggress3, frenzy3 }, 3);
            simon.AddCharacter();
        }

        public static string AddMomentumStoredValue(Func<TooltipTextHandlerSO, UnitStoredValueNames, int, string> orig, TooltipTextHandlerSO self, UnitStoredValueNames storedValue, int value)
        {
            string text = "";
            Color color = Color.blue;
            if (storedValue == ((UnitStoredValueNames)247364))
            {
                if (value <= 0)
                {
                    return "";
                }
                text = "Momentum" + string.Format(" +{0}", value); //Change the "+" to a "-" for negative effects
                color = self._positiveSTColor; //You can change this to make the value red or blue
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
