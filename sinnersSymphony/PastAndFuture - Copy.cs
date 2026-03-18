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
    class PastAndFuture
    {
        public static void Add()
        {
            AttackVisualsSO shaveanim = ScriptableObject.CreateInstance<AttackVisualsSO>();
            shaveanim.audioReference = "event:/ShaveSound";
            shaveanim.isAnimationFullScreen = false;
            shaveanim.animation = sinnersSymphony.assetBundle.LoadAsset<AnimationClip>("Assets/Animations/ShaveAnim.anim");

            AttackVisualsSO clockanim = ScriptableObject.CreateInstance<AttackVisualsSO>();
            clockanim.audioReference = "event:/ClockSmashSound";
            clockanim.isAnimationFullScreen = false;
            clockanim.animation = sinnersSymphony.assetBundle.LoadAsset<AnimationClip>("Assets/Animations/ClockBashAnim.anim");

            const BindingFlags AllFlags = (BindingFlags)(-1);
            IDetour AddCBurnoutStoredValueNameHook = new Hook(
                            typeof(TooltipTextHandlerSO).GetMethod("ProcessStoredValue", AllFlags),
                            typeof(PastAndFuture).GetMethod("AddOtherStoredValue", AllFlags),
                            typeof(PastAndFuture).GetMethod("AddStoredValue", AllFlags));

            IDetour AddDBurnoutStoredValueNameHook = new Hook(
                            typeof(TooltipTextHandlerSO).GetMethod("ProcessStoredValue", AllFlags),
                            typeof(PastAndFuture).GetMethod("AddOtherOtherStoredValue", AllFlags),
                            typeof(PastAndFuture).GetMethod("AddStoredValue", AllFlags));

            IDetour AddEBurnoutStoredValueNameHook = new Hook(
                            typeof(TooltipTextHandlerSO).GetMethod("ProcessStoredValue", AllFlags),
                            typeof(PastAndFuture).GetMethod("AddOtherOtherOtherStoredValue", AllFlags),
                            typeof(PastAndFuture).GetMethod("AddStoredValue", AllFlags));

            CasterStoredValueChangeEffect countdownup = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            countdownup._minimumValue = 0;
            countdownup._valueName = (UnitStoredValueNames)39847;
            countdownup._increase = true;

            CasterStoredValueChangeEffect countdowndown = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            countdowndown._minimumValue = 0;
            countdowndown._valueName = (UnitStoredValueNames)39847;
            countdowndown._increase = false;

            CasterStoreValueCheckEffect countdowncheck = ScriptableObject.CreateInstance<CasterStoreValueCheckEffect>();
            countdowncheck._valueName = (UnitStoredValueNames)39847;

            DirectDeathEffect countdeath = ScriptableObject.CreateInstance<DirectDeathEffect>();
            countdeath._obliterationDeath = true;

            CountdownCheckCondition countcheck = ScriptableObject.CreateInstance<CountdownCheckCondition>();
            countcheck._valueName = (UnitStoredValueNames)39847;
            countcheck.higherthanor = true;
            countcheck.checkagainst = 10;

            CountdownCheckCondition volcheck = ScriptableObject.CreateInstance<CountdownCheckCondition>();
            volcheck._valueName = (UnitStoredValueNames)39847;
            volcheck.higherthanor = true;
            volcheck.checkagainst = 6;

            CountdownCheckCondition unvolcheck = ScriptableObject.CreateInstance<CountdownCheckCondition>();
            unvolcheck._valueName = (UnitStoredValueNames)39847;
            unvolcheck.higherthanor = false;
            unvolcheck.checkagainst = 6;

            ExtraCCSprites_ArraySO chromeSprites = ScriptableObject.CreateInstance<ExtraCCSprites_ArraySO>();
            chromeSprites._useDefault = ExtraSpriteType.None;
            chromeSprites._doesLoop = false;
            chromeSprites._useSpecial = (ExtraSpriteType)4889;
            chromeSprites._frontSprite = new Sprite[]
            {
                ResourceLoader.LoadSprite("TimeGuyFront_Unstable", 1, null)
            };
            chromeSprites._backSprite = new Sprite[]
            {
                ResourceLoader.LoadSprite("TimeGuyBack_Unstable", 1, null)
            };

            ExtraCCSprites_ArraySO unchromeSprites = ScriptableObject.CreateInstance<ExtraCCSprites_ArraySO>();
            unchromeSprites._useDefault = ExtraSpriteType.None;
            unchromeSprites._doesLoop = false;
            unchromeSprites._useSpecial = (ExtraSpriteType)3578;
            unchromeSprites._frontSprite = new Sprite[]
            {
                ResourceLoader.LoadSprite("TimeGuyFront_Unstable", 1, null)
            };
            unchromeSprites._backSprite = new Sprite[]
            {
                ResourceLoader.LoadSprite("TimeGuyBack_Unstable", 1, null)
            };

            SetCasterExtraSpritesEffect unchromeSet = ScriptableObject.CreateInstance<SetCasterExtraSpritesEffect>();
            unchromeSet._spriteType = (ExtraSpriteType)3578;

            SetCasterExtraSpritesEffect chromeSet = ScriptableObject.CreateInstance<SetCasterExtraSpritesEffect>();
            chromeSet._spriteType = (ExtraSpriteType)4889;

            PerformEffectPassiveAbility Countdown = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            Countdown._passiveName = "Countdown";
            Countdown.passiveIcon = ResourceLoader.LoadSprite("CountdownIcon", 1, null);
            Countdown.type = (PassiveAbilityTypes)764687;
            Countdown._enemyDescription = "This Shouldn't Have Happened";
            Countdown._characterDescription = "This party member's countdown increases by 1 at the start of each turn. If this party member's Countdown reaches 10, they will instantly die.";
            Countdown.specialStoredValue = (UnitStoredValueNames)39847;
            Countdown.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(countdownup, 1, null, Slots.Self, null),
                new Effect(chromeSet, 0, null, Slots.Self, volcheck),
                new Effect(countdeath, 1, null, Slots.Self, countcheck),
            });
            Countdown._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnTurnStart
            };

            PerformEffectPassiveAbility Timeshare = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            Timeshare._passiveName = "Timeshare";
            Timeshare.passiveIcon = ResourceLoader.LoadSprite("TimeshareIcon", 1, null);
            Timeshare.type = (PassiveAbilityTypes)934653;
            Timeshare._enemyDescription = "This Shouldn't Have Happened";
            Timeshare._characterDescription = "Upon killing an enemy, reset this party member's countdown.";
            Timeshare.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(countdowndown, 999, null, Slots.Self, null),
                new Effect(unchromeSet,0, null, Slots.Self, unvolcheck),
            });
            Timeshare._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnKill
            };

            

            RandomizeAllManaEffect volpig = ScriptableObject.CreateInstance<RandomizeAllManaEffect>();
            volpig.manaRandomOptions = new ManaColorSO[2] { Pigments.Blue, Pigments.Red };

            ChangeToRandomHealthColorEffect volhel = ScriptableObject.CreateInstance<ChangeToRandomHealthColorEffect>();
            volhel._healthColors= new ManaColorSO[2] { Pigments.Blue, Pigments.Red };

            PerformEffectPassiveAbility Volatile = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            Volatile._passiveName = "Volatile";
            Volatile.passiveIcon = ResourceLoader.LoadSprite("VolatileIcon", 1, null);
            Volatile.type = (PassiveAbilityTypes)253740;
            Volatile._enemyDescription = "This Shouldn't Have Happened";
            Volatile._characterDescription = "If this party member's countdown is at 6 or above, randomize all stored pigment and ally health colours to red or blue upon taking direct damage.";
            Volatile.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(volpig, 1, null, Slots.Self, volcheck),
                new Effect(volhel, 1, null, Slots.SlotTarget(new int[9] { -4, -3, -2, -1, 0, 1, 2, 3, 4 }, true), volcheck),
            });
            Volatile._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnDirectDamaged
            };


            SpecialCasterStoredValueChangeEffect countdowndownspec = ScriptableObject.CreateInstance<SpecialCasterStoredValueChangeEffect>();
            countdowndownspec._minimumValue = 0;
            countdowndownspec._valueName = (UnitStoredValueNames)39847;
            countdowndownspec._increase = false;
            countdowndownspec._usePrevious = true;

            Ability shave = new Ability();
            shave.name = "Shave Seconds";
            shave.sprite = ResourceLoader.LoadSprite("ShaveIcon");
            shave.description = "Curse and Deal 1-5 damage to this party member. Reduce this party member's countdown by however much damage is dealt.";
            shave.cost = new ManaColorSO[1] { Pigments.Blue };
            shave.effects = new Effect[5];
            shave.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyCursedEffect>(),
                1, IntentType.Status_Cursed, Slots.Self);
            shave.effects[1] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                0, null, Slots.Self);
            shave.effects[2] = new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(),
                5, IntentType.Damage_3_6, Slots.Self);
            shave.effects[3] = new Effect(countdowndownspec,
                1, IntentType.Misc, Slots.Self);
            shave.effects[4] = new Effect(unchromeSet,
                0, null, Slots.Self, unvolcheck);
            shave.visuals = shaveanim;
            shave.animationTarget = Slots.Self;

            Character chrome = new Character();
            chrome.name = "Chrome";
            chrome.entityID = (EntityIDs)948372;
            chrome.healthColor = Pigments.Gray;
            chrome.passives = new BasePassiveAbilitySO[3] { Countdown, Timeshare, Volatile };
            chrome.menuChar = true;
            chrome.usesAllAbilities = false;
            chrome.baseAbility = shave;
            chrome.walksInOverworld = true;
            chrome.isSecret = false;
            chrome.isSupport = false;
            chrome.hurtSound = LoadedAssetsHandler.GetCharcater("SmokeStacks_CH").damageSound;
            chrome.deathSound = LoadedAssetsHandler.GetCharcater("SmokeStacks_CH").deathSound;
            chrome.frontSprite = ResourceLoader.LoadSprite("TimeGuyFront");
            chrome.backSprite = ResourceLoader.LoadSprite("TimeGuyBack");
            chrome.overworldSprite = ResourceLoader.LoadSprite("TimeGuyOverworld", 32, new Vector2(0.5f, 0));
            chrome.unlockedSprite = ResourceLoader.LoadSprite("TimeGuyUnlocked");

            Ability setback = new Ability();
            setback.name = "Short-Term Setback";
            setback.sprite = ResourceLoader.LoadSprite("SetbackIcon");
            setback.description = "Deal 6 damage to the opposing enemy. 75% chance to remove 1 ability from the opposing enemy. Increase this party member's countdown by 1.";
            setback.cost = new ManaColorSO [2] { Pigments.Blue, Pigments.Red };
            setback.effects = new Effect[4];
            setback.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                6, IntentType.Damage_3_6, Slots.Front);
            setback.effects[1] = new Effect(ScriptableObject.CreateInstance<AbilityRemoveEffect>(),
                1, IntentType.Misc, Slots.Front, Conditions.Chance(75));
            setback.effects[2] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self);
            setback.effects[3] = new Effect(chromeSet,
                0, null, Slots.Self, volcheck);
            setback.visuals = clockanim;
            setback.animationTarget = Slots.Front;

            Ability setback1 = new Ability();
            setback1.name = "Long-Term Setback";
            setback1.sprite = ResourceLoader.LoadSprite("SetbackIcon");
            setback1.description = "Deal 8 damage to the opposing enemy. 75% chance to remove 1 ability from the opposing enemy. Increase this party member's countdown by 1.";
            setback1.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Red };
            setback1.effects = new Effect[4];
            setback1.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                8, IntentType.Damage_7_10, Slots.Front);
            setback1.effects[1] = new Effect(ScriptableObject.CreateInstance<AbilityRemoveEffect>(),
                1, IntentType.Misc, Slots.Front, Conditions.Chance(75));
            setback1.effects[2] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self);
            setback1.effects[3] = new Effect(chromeSet,
                0, null, Slots.Self, volcheck);
            setback1.visuals = clockanim;
            setback1.animationTarget = Slots.Front;

            Ability setback2 = new Ability();
            setback2.name = "Extensive Setback";
            setback2.sprite = ResourceLoader.LoadSprite("SetbackIcon");
            setback2.description = "Deal 10 damage to the opposing enemy. 80% chance to remove 1 ability from the opposing enemy. Increase this party member's countdown by 1.";
            setback2.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Red };
            setback2.effects = new Effect[4];
            setback2.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                10, IntentType.Damage_7_10, Slots.Front);
            setback2.effects[1] = new Effect(ScriptableObject.CreateInstance<AbilityRemoveEffect>(),
                1, IntentType.Misc, Slots.Front, Conditions.Chance(80));
            setback2.effects[2] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self);
            setback2.effects[3] = new Effect(chromeSet,
                0, null, Slots.Self, volcheck);
            setback2.visuals = clockanim;
            setback2.animationTarget = Slots.Front;

            Ability setback3 = new Ability();
            setback3.name = "Unending Setback";
            setback3.sprite = ResourceLoader.LoadSprite("SetbackIcon");
            setback3.description = "Deal 12 damage to the opposing enemy. 80% chance to remove 1 ability from the opposing enemy. Increase this party member's countdown by 1.";
            setback3.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Red };
            setback3.effects = new Effect[4];
            setback3.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                12, IntentType.Damage_7_10, Slots.Front);
            setback3.effects[1] = new Effect(ScriptableObject.CreateInstance<AbilityRemoveEffect>(),
                1, IntentType.Misc, Slots.Front, Conditions.Chance(80));
            setback3.effects[2] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self);
            setback3.effects[3] = new Effect(chromeSet,
                0, null, Slots.Self, volcheck);
            setback3.visuals = clockanim;
            setback3.animationTarget = Slots.Front;

            Ability unwind = new Ability();
            unwind.name = "Woefully Unwind";
            unwind.sprite = ResourceLoader.LoadSprite("UnwindIcon");
            unwind.description = "Deal 10 damage to the opposing enemy. 30% chance to remove 1 ability from the opposing enemy. Increase this party member's countdown by 1-2.";
            unwind.cost = new ManaColorSO[4] { Pigments.Blue, Pigments.Red, Pigments.Red, Pigments.Red };
            unwind.effects = new Effect[5];
            unwind.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                10, IntentType.Damage_11_15, Slots.Front);
            unwind.effects[1] = new Effect(ScriptableObject.CreateInstance<AbilityRemoveEffect>(),
                1, IntentType.Misc, Slots.Front, Conditions.Chance(30));
            unwind.effects[2] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self);
            unwind.effects[3] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self, Conditions.Chance(50));
            unwind.effects[4] = new Effect(chromeSet,
                0, null, Slots.Self, volcheck);
            unwind.visuals = LoadedAssetsHandler.GetCharcater("Splig_CH").rankedData[0].rankAbilities[0].ability.visuals;
            unwind.animationTarget = Slots.Front;

            Ability unwind1 = new Ability();
            unwind1.name = "Haphazardly Unwind";
            unwind1.sprite = ResourceLoader.LoadSprite("UnwindIcon");
            unwind1.description = "Deal 12 damage to the opposing enemy. 35% chance to remove 1 ability from the opposing enemy. Increase this party member's countdown by 1-2.";
            unwind1.cost = new ManaColorSO[4] { Pigments.Blue, Pigments.Red, Pigments.Red, Pigments.Red };
            unwind1.effects = new Effect[5];
            unwind1.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                12, IntentType.Damage_11_15, Slots.Front);
            unwind1.effects[1] = new Effect(ScriptableObject.CreateInstance<AbilityRemoveEffect>(),
                1, IntentType.Misc, Slots.Front, Conditions.Chance(35));
            unwind1.effects[2] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self);
            unwind1.effects[3] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self, Conditions.Chance(50));
            unwind1.effects[4] = new Effect(chromeSet,
                0, null, Slots.Self, volcheck);
            unwind1.visuals = LoadedAssetsHandler.GetCharcater("Splig_CH").rankedData[0].rankAbilities[0].ability.visuals;
            unwind1.animationTarget = Slots.Front;

            Ability unwind2 = new Ability();
            unwind2.name = "Viciously Unwind";
            unwind2.sprite = ResourceLoader.LoadSprite("UnwindIcon");
            unwind2.description = "Deal 15 damage to the opposing enemy. 40% chance to remove 1 ability from the opposing enemy. Increase this party member's countdown by 1-2.";
            unwind2.cost = new ManaColorSO[3] { Pigments.Blue, Pigments.Red, Pigments.Red };
            unwind2.effects = new Effect[5];
            unwind2.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                15, IntentType.Damage_16_20, Slots.Front);
            unwind2.effects[1] = new Effect(ScriptableObject.CreateInstance<AbilityRemoveEffect>(),
                1, IntentType.Misc, Slots.Front, Conditions.Chance(40));
            unwind2.effects[2] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self);
            unwind2.effects[3] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self, Conditions.Chance(50));
            unwind2.effects[4] = new Effect(chromeSet,
                0, null, Slots.Self, volcheck);
            unwind2.visuals = LoadedAssetsHandler.GetCharcater("Splig_CH").rankedData[0].rankAbilities[0].ability.visuals;
            unwind2.animationTarget = Slots.Front;

            Ability unwind3 = new Ability();
            unwind3.name = "Mortally Unwind";
            unwind3.sprite = ResourceLoader.LoadSprite("UnwindIcon");
            unwind3.description = "Deal 18 damage to the opposing enemy. 45% chance to remove 1 ability from the opposing enemy. Increase this party member's countdown by 2.";
            unwind3.cost = new ManaColorSO[3] { Pigments.Blue, Pigments.Red, Pigments.Red };
            unwind3.effects = new Effect[5];
            unwind3.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                18, IntentType.Damage_16_20, Slots.Front);
            unwind3.effects[1] = new Effect(ScriptableObject.CreateInstance<AbilityRemoveEffect>(),
                1, IntentType.Misc, Slots.Front, Conditions.Chance(45));
            unwind3.effects[2] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self);
            unwind3.effects[3] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self);
            unwind3.effects[4] = new Effect(chromeSet,
                0, null, Slots.Self, volcheck);
            unwind3.visuals = LoadedAssetsHandler.GetCharcater("Splig_CH").rankedData[0].rankAbilities[0].ability.visuals;
            unwind3.animationTarget = Slots.Front;

            DamageEffect indirect = ScriptableObject.CreateInstance<DamageEffect>();
            indirect._indirect = true;

            Ability repeat = new Ability();
            repeat.name = "Glitchy Repeat";
            repeat.sprite = ResourceLoader.LoadSprite("RepeatIcon");
            repeat.description = "Attack the opposing enemy for 4 indirect damage twice. Increase this party member's countdown by 0-1.";
            repeat.cost = new ManaColorSO[3] { Pigments.Blue, Pigments.SplitPigment(Pigments.Blue, Pigments.Red), Pigments.Red  };
            repeat.effects = new Effect[4];
            repeat.effects[0] = new Effect(indirect,
                4, IntentType.Damage_3_6, Slots.Front);
            repeat.effects[1] = new Effect(indirect,
                4, IntentType.Damage_3_6, Slots.Front);
            repeat.effects[2] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self, Conditions.Chance(50));
            repeat.effects[3] = new Effect(chromeSet,
                0, null, Slots.Self, volcheck);
            repeat.visuals = LoadedAssetsHandler.GetCharcater("Clive_CH").rankedData[0].rankAbilities[0].ability.visuals;
            repeat.animationTarget = Slots.Front;

            Ability repeat1 = new Ability();
            repeat1.name = "Consistent Repeat";
            repeat1.sprite = ResourceLoader.LoadSprite("RepeatIcon");
            repeat1.description = "Attack the opposing enemy for 5 indirect damage twice. Increase this party member's countdown by 0-1.";
            repeat1.cost = new ManaColorSO[3] { Pigments.Blue, Pigments.SplitPigment(Pigments.Blue, Pigments.Red), Pigments.Red };
            repeat1.effects = new Effect[4];
            repeat1.effects[0] = new Effect(indirect,
                5, IntentType.Damage_3_6, Slots.Front);
            repeat1.effects[1] = new Effect(indirect,
                5, IntentType.Damage_3_6, Slots.Front);
            repeat1.effects[2] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self, Conditions.Chance(50));
            repeat1.effects[3] = new Effect(chromeSet,
                0, null, Slots.Self, volcheck);
            repeat1.visuals = LoadedAssetsHandler.GetCharcater("Clive_CH").rankedData[0].rankAbilities[0].ability.visuals;
            repeat1.animationTarget = Slots.Front;

            Ability repeat2 = new Ability();
            repeat2.name = "Precise Repeat";
            repeat2.sprite = ResourceLoader.LoadSprite("RepeatIcon");
            repeat2.description = "Attack the opposing enemy for 6 indirect damage twice. Increase this party member's countdown by 0-1.";
            repeat2.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.SplitPigment(Pigments.Blue, Pigments.Red) };
            repeat2.effects = new Effect[4];
            repeat2.effects[0] = new Effect(indirect,
                6, IntentType.Damage_3_6, Slots.Front);
            repeat2.effects[1] = new Effect(indirect,
                6, IntentType.Damage_3_6, Slots.Front);
            repeat2.effects[2] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self, Conditions.Chance(50));
            repeat2.effects[3] = new Effect(chromeSet,
                0, null, Slots.Self, volcheck);
            repeat2.visuals = LoadedAssetsHandler.GetCharcater("Clive_CH").rankedData[0].rankAbilities[0].ability.visuals;
            repeat2.animationTarget = Slots.Front;

            Ability repeat3 = new Ability();
            repeat3.name = "Perfect Repeat";
            repeat3.sprite = ResourceLoader.LoadSprite("RepeatIcon");
            repeat3.description = "Attack the opposing enemy for 7 indirect damage twice. Increase this party member's countdown by 0-1.";
            repeat3.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.SplitPigment(Pigments.Blue, Pigments.Red) };
            repeat3.effects = new Effect[4];
            repeat3.effects[0] = new Effect(indirect,
                7, IntentType.Damage_3_6, Slots.Front);
            repeat3.effects[1] = new Effect(indirect,
                7, IntentType.Damage_3_6, Slots.Front);
            repeat3.effects[2] = new Effect(countdownup,
                1, IntentType.Misc, Slots.Self, Conditions.Chance(50));
            repeat3.effects[3] = new Effect(chromeSet,
                0, null, Slots.Self, volcheck);
            repeat3.visuals = LoadedAssetsHandler.GetCharcater("Clive_CH").rankedData[0].rankAbilities[0].ability.visuals;
            repeat3.animationTarget = Slots.Front;

            chrome.levels = new CharacterRankedData[4];
            chrome.AddLevel(20, new Ability[3] { setback, unwind, repeat }, 0);
            chrome.AddLevel(24, new Ability[3] { setback1, unwind1, repeat1 }, 1);
            chrome.AddLevel(24, new Ability[3] { setback2, unwind2, repeat2 }, 2);
            chrome.AddLevel(28, new Ability[3] { setback3, unwind3, repeat3 }, 3);
            chrome.AddCharacter();

            CasterStoredValueChangeEffect spikesup = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            spikesup._minimumValue = 0;
            spikesup._valueName = (UnitStoredValueNames)92847;
            spikesup._increase = true;

            CasterStoredValueChangeEffect spikesdown = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            spikesdown._minimumValue = 0;
            spikesdown._valueName = (UnitStoredValueNames)92847;
            spikesdown._increase = false;

            CasterStoreValueCheckEffect spikescheck = ScriptableObject.CreateInstance<CasterStoreValueCheckEffect>();
            spikescheck._valueName = (UnitStoredValueNames)92847;

            RupturedDamageEffect spikesDam = ScriptableObject.CreateInstance<RupturedDamageEffect>();
            spikesDam._addPreviousExitValue = true;

            PerformEffectPassiveAbility Spikes = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            Spikes._passiveName = "Spikes (5)";
            Spikes.passiveIcon = ResourceLoader.LoadSprite("SpikesIcon", 1, null);
            Spikes.type = (PassiveAbilityTypes)764687;
            Spikes._enemyDescription = "Upon this enemy taking direct damage, Deal ruptured damage to the opposing party member equal to this enemy's spikes.";
            Spikes._characterDescription = "Upon this party member taking direct damage, Deal ruptured damage to the opposing enemy equal to this party member's spikes.";
            Spikes.specialStoredValue = (UnitStoredValueNames)92847;
            Spikes.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(spikescheck, 1, null, Slots.Self, null),
                new Effect(spikesDam, 5, null, Slots.Front),
            });
            Spikes._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnDirectDamaged
            };

            Character maiden = new Character();
            maiden.name = "Felina";
            maiden.entityID = (EntityIDs)523794;
            maiden.healthColor = Pigments.Gray;
            maiden.passives = new BasePassiveAbilitySO[4] { Passives.Dying, Passives.Constricting, Spikes, Passives.Withering };
            maiden.menuChar = true;
            maiden.usesAllAbilities = true;
            maiden.usesBaseAbility = false;
            maiden.walksInOverworld = false;
            maiden.isSecret = false;
            maiden.isSupport = true;
            maiden.hurtSound = LoadedAssetsHandler.GetCharcater("Gospel_CH").damageSound;
            maiden.deathSound = LoadedAssetsHandler.GetEnemy("ShiveringHomunculus_EN").deathSound;
            maiden.frontSprite = ResourceLoader.LoadSprite("MaidenFront");
            maiden.backSprite = ResourceLoader.LoadSprite("MaidenBack");
            maiden.overworldSprite = ResourceLoader.LoadSprite("MaidenOverworld", 32, new Vector2(0.5f, 0));
            maiden.unlockedSprite = ResourceLoader.LoadSprite("MaidenUnlocked");
            maiden.lockedSprite = ResourceLoader.LoadSprite("MaidenLocked");

            PreviousEffectCondition didDamage = ScriptableObject.CreateInstance<PreviousEffectCondition>();
            didDamage.wasSuccessful = false;

            Ability broken = new Ability();
            broken.name = "We are Broken";
            broken.sprite = ResourceLoader.LoadSprite("BrokenIcon");
            broken.description = "Apply 3 Frail to the Opposing Enemy and 2 Frail to this party member. If this party member was already frail, deal 2 damage to this party member and do not apply frail. Increase this party member's Spikes by 1.";
            broken.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Red };
            broken.effects = new Effect[4];
            broken.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(),
                3, IntentType.Status_Frail, Slots.Front);
            broken.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageIfFrail>(),
                2, IntentType.Damage_1_2, Slots.Self);
            broken.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(),
                2, IntentType.Status_Frail, Slots.Self, didDamage);
            broken.effects[3] = new Effect(spikesup,
                1, IntentType.Status_Frail, Slots.Self);
            broken.visuals = LoadedAssetsHandler.GetEnemy("OsmanSinnoks_BOSS").abilities[2].ability.visuals;
            broken.animationTarget = Slots.Front;

            CasterStoredValueChangeEffect boneup = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            boneup._minimumValue = 0;
            boneup._increase = true;
            boneup._valueName = UnitStoredValueNames.BoneSpursPA;

            Ability mortal = new Ability();
            mortal.name = "We are Mortal";
            mortal.sprite = ResourceLoader.LoadSprite("MortalIcon");
            mortal.description = "Apply 3 Ruptured to the Opposing Enemy. Move this party member to the left or right. Increase this party member's Spikes by 2.";
            mortal.cost = new ManaColorSO[3] { Pigments.Red, Pigments.SplitPigment(Pigments.Red, Pigments.Blue), Pigments.Blue };
            mortal.effects = new Effect[3];
            mortal.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                3, IntentType.Status_Ruptured, Slots.Front);
            mortal.effects[1] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            mortal.effects[2] = new Effect(spikesup,
                2, IntentType.Misc, Slots.Self);
            mortal.visuals = LoadedAssetsHandler.GetCharcater("Fennec_CH").rankedData[0].rankAbilities[0].ability.visuals;
            mortal.animationTarget = Slots.Self;

            Ability weak = new Ability();
            weak.name = "We are Weak";
            weak.sprite = ResourceLoader.LoadSprite("WeakIcon");
            weak.description = "Apply 1-2 Scars to the Opposing Enemy. 40% Chance to decrease this party member's spikes by 1.";
            weak.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Purple };
            weak.effects = new Effect[3];
            weak.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyScarsEffect>(),
                1, IntentType.Status_Scars, Slots.Front);
            weak.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyScarsEffect>(),
                1, null, Slots.Front, Conditions.Chance(50));
            weak.effects[2] = new Effect(spikesdown,
                1, null, Slots.Self, Conditions.Chance(40));
            weak.animationTarget = Slots.Self;

            maiden.levels = new CharacterRankedData[1];
            maiden.AddLevel(100, new Ability[3] { broken, mortal, weak }, 0);
            maiden.AddCharacter();

            

            PerformDoubleEffectPassiveAbility windswept = ScriptableObject.CreateInstance<PerformDoubleEffectPassiveAbility>();
            windswept._passiveName = "Windswept";
            windswept.passiveIcon = ResourceLoader.LoadSprite("SwiftIcon", 1, null);
            windswept._enemyDescription = "This shouldn't be on an enemy.";
            windswept._characterDescription = "This party member can move twice each turn.";
            windswept.type = (PassiveAbilityTypes)48365;
            windswept.specialStoredValue = (UnitStoredValueNames)638546;
            CasterStoreValueSetterEffect swiftmove = ScriptableObject.CreateInstance<CasterStoreValueSetterEffect>();
            swiftmove._valueName = (UnitStoredValueNames)638546;
            CasterStoreValueCheckEffect windchecked = ScriptableObject.CreateInstance<CasterStoreValueCheckEffect>();
            windchecked._valueName = (UnitStoredValueNames)638546;
            PreviousEffectCondition windcheck = ScriptableObject.CreateInstance<PreviousEffectCondition>();
            windcheck.previousAmount = 1;
            CasterStoredValueChangeEffect windup = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            windup._valueName = (UnitStoredValueNames)638546;
            windup._minimumValue = 0;
            windup._increase = true;
            CasterStoredValueChangeEffect winddown = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            winddown._valueName = (UnitStoredValueNames)638546;
            winddown._increase = false;
            winddown._minimumValue = 0;
            windswept._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnTurnStart
            };
            windswept.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(windup, 1, null, Slots.Self, null)
            });
            windswept._secondTriggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnSwapTo,
            };
            windswept._secondEffects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(windchecked, 1, null, Slots.Self),
                new Effect(ScriptableObject.CreateInstance<RestoreSwapUseEffect>(), 1, null, Slots.Self, windcheck),
                new Effect(winddown, 1, null, Slots.Self)
            });
            windswept.doesPassiveTriggerInformationPanel = true;
            windswept._secondDoesPerformPopUp = true;

            Character windy = new Character();
            windy.name = "Balam";
            windy.entityID = (EntityIDs)973561;
            windy.healthColor = Pigments.Purple;
            windy.passives = new BasePassiveAbilitySO[1] { windswept };
            windy.menuChar = true;
            windy.usesAllAbilities = false;
            windy.usesBaseAbility = true;
            windy.walksInOverworld = true;
            windy.isSecret = false;
            windy.isSupport = false;
            windy.hurtSound = LoadedAssetsHandler.GetCharcater("Thype_CH").damageSound;
            windy.deathSound = LoadedAssetsHandler.GetCharcater("Thype_CH").deathSound;
            windy.frontSprite = ResourceLoader.LoadSprite("WindyGuyFront");
            windy.backSprite = ResourceLoader.LoadSprite("WindyGuyBack");
            windy.overworldSprite = ResourceLoader.LoadSprite("WindyGuyOverworld", 32, new Vector2(0.5f, 0));
            windy.unlockedSprite = ResourceLoader.LoadSprite("WindyGuyUnlocked");
            windy.lockedSprite = ResourceLoader.LoadSprite("WindyGuyLocked");

            RandomDamageBetweenPreviousAndEntryEffect indirectrand = ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>();
            indirectrand._indirect = true;

            Ability gust = new Ability();
            gust.name = "Gust of Blades";
            gust.sprite = ResourceLoader.LoadSprite("GustIcon");
            gust.description = "Deal 0-3 indirect damage to the left and right enemies. Apply 1 ruptured to the left and right enemies and move them left or right.";
            gust.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Yellow };
            gust.effects = new Effect[4];
            gust.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                0, null, Slots.Front);
            gust.effects[1] = new Effect(indirectrand,
                3, IntentType.Damage_3_6, Slots.LeftRight);
            gust.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                1, IntentType.Status_Ruptured, Slots.LeftRight);
            gust.effects[3] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.LeftRight);
            gust.animationTarget = Slots.LeftRight;

            Ability gust1 = new Ability();
            gust1.name = "Tornado of Blades";
            gust1.sprite = ResourceLoader.LoadSprite("GustIcon");
            gust1.description = "Deal 0-4 indirect damage to the left and right enemies. Apply 2 ruptured to the left and right enemies and move them left or right.";
            gust1.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Yellow };
            gust1.effects = new Effect[4];
            gust1.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                0, null, Slots.Front);
            gust1.effects[1] = new Effect(indirectrand,
                4, IntentType.Damage_3_6, Slots.LeftRight);
            gust1.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                2, IntentType.Status_Ruptured, Slots.LeftRight);
            gust1.effects[3] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.LeftRight);
            gust1.animationTarget = Slots.LeftRight;

            Ability gust2 = new Ability();
            gust2.name = "Hurricane of Blades";
            gust2.sprite = ResourceLoader.LoadSprite("GustIcon");
            gust2.description = "Deal 0-5 indirect damage to the left, right and opposing enemies. Apply 2 ruptured to the left, right and opposing enemies and move them left or right.";
            gust2.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Yellow };
            gust2.effects = new Effect[4];
            gust2.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                0, null, Slots.Front);
            gust2.effects[1] = new Effect(indirectrand,
                5, IntentType.Damage_3_6, Slots.FrontLeftRight);
            gust2.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                2, IntentType.Status_Ruptured, Slots.FrontLeftRight);
            gust2.effects[3] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.FrontLeftRight);
            gust2.animationTarget = Slots.LeftRight;

            Ability gust3 = new Ability();
            gust3.name = "Whirlwind of Blades";
            gust3.sprite = ResourceLoader.LoadSprite("GustIcon");
            gust3.description = "Deal 1-6 indirect damage to the left, right and opposing enemies. Apply 2 ruptured to the left, right and opposing enemies and move them left or right.";
            gust3.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Yellow };
            gust3.effects = new Effect[4];
            gust3.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(),
                1, null, Slots.Front);
            gust3.effects[1] = new Effect(indirectrand,
                6, IntentType.Damage_3_6, Slots.FrontLeftRight);
            gust3.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                2, IntentType.Status_Ruptured, Slots.FrontLeftRight);
            gust3.effects[3] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.FrontLeftRight);
            gust3.animationTarget = Slots.LeftRight;

            PreviousEffectCondition prevfailed = ScriptableObject.CreateInstance<PreviousEffectCondition>();
            prevfailed.wasSuccessful = false;

            PreviousEffectCondition prevsucceeded = ScriptableObject.CreateInstance<PreviousEffectCondition>();
            prevsucceeded.wasSuccessful = true;

            Ability tailwind = new Ability();
            tailwind.name = "Swift Tailwind";
            tailwind.sprite = ResourceLoader.LoadSprite("TailwindIcon");
            tailwind.description = "Move this party member left or right twice. Deal 10 Damage and apply 2 Ruptured to the Opposing Enemy.";
            tailwind.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Blue };
            tailwind.effects = new Effect[4];
            tailwind.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            tailwind.effects[1] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            tailwind.effects[2] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                10, IntentType.Damage_7_10, Slots.Front);
            tailwind.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                2, IntentType.Status_Ruptured, Slots.Front);
            tailwind.animationTarget = Slots.Front;

            Ability tailwind1 = new Ability();
            tailwind1.name = "Drafty Tailwind";
            tailwind1.sprite = ResourceLoader.LoadSprite("TailwindIcon");
            tailwind1.description = "Move this party member left or right twice. Deal 13 Damage and apply 2 Ruptured to the Opposing Enemy.";
            tailwind1.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Blue };
            tailwind1.effects = new Effect[4];
            tailwind1.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            tailwind1.effects[1] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            tailwind1.effects[2] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                13, IntentType.Damage_11_15, Slots.Front);
            tailwind1.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                2, IntentType.Status_Ruptured, Slots.Front);
            tailwind1.animationTarget = Slots.Front;

            Ability tailwind2 = new Ability();
            tailwind2.name = "Rapid Tailwind";
            tailwind2.sprite = ResourceLoader.LoadSprite("TailwindIcon");
            tailwind2.description = "Move this party member left or right twice. Deal 16 Damage and apply 3 Ruptured to the Opposing Enemy.";
            tailwind2.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Blue };
            tailwind2.effects = new Effect[4];
            tailwind2.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            tailwind2.effects[1] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            tailwind2.effects[2] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                16, IntentType.Damage_11_15, Slots.Front);
            tailwind2.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                3, IntentType.Status_Ruptured, Slots.Front);
            tailwind2.animationTarget = Slots.Front;

            Ability tailwind3 = new Ability();
            tailwind3.name = "Bursting Tailwind";
            tailwind3.sprite = ResourceLoader.LoadSprite("TailwindIcon");
            tailwind3.description = "Move this party member left or right twice. Deal 19 Damage and apply 3 Ruptured to the Opposing Enemy.";
            tailwind3.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Blue };
            tailwind3.effects = new Effect[4];
            tailwind3.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            tailwind3.effects[1] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            tailwind3.effects[2] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                19, IntentType.Damage_11_15, Slots.Front);
            tailwind3.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                3, IntentType.Status_Ruptured, Slots.Front);
            tailwind3.animationTarget = Slots.Front;

            Ability twister = new Ability();
            twister.name = "Gentle Twister";
            twister.sprite = ResourceLoader.LoadSprite("TwisterIcon");
            twister.description = "Move the left and right enemies to the left or right. Deal 8 Damage to the opposing enemy. If this attack deals no damage, refresh this party member's ability usage.";
            twister.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Yellow };
            twister.effects = new Effect[3];
            twister.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.LeftRight);
            twister.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                8, IntentType.Damage_7_10, Slots.Front);
            twister.effects[2] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self, prevfailed);
            twister.animationTarget = Slots.Front;

            Ability twister1 = new Ability();
            twister1.name = "Hasty Twister";
            twister1.sprite = ResourceLoader.LoadSprite("TwisterIcon");
            twister1.description = "Move the left and right enemies to the left or right. Deal 10 Damage to the opposing enemy. If this attack deals no damage, refresh this party member's ability usage.";
            twister1.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Yellow };
            twister1.effects = new Effect[3];
            twister1.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.LeftRight);
            twister1.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                10, IntentType.Damage_7_10, Slots.Front);
            twister1.effects[2] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self, prevfailed);
            twister1.animationTarget = Slots.Front;

            Ability twister2 = new Ability();
            twister2.name = "Windy Twister";
            twister2.sprite = ResourceLoader.LoadSprite("TwisterIcon");
            twister2.description = "Move the left and right enemies to the left or right. Deal 12 Damage to the opposing enemy. If this attack deals no damage, refresh this party member's ability usage.";
            twister2.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Yellow };
            twister2.effects = new Effect[3];
            twister2.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.LeftRight);
            twister2.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                12, IntentType.Damage_11_15, Slots.Front);
            twister2.effects[2] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self, prevfailed);
            twister2.animationTarget = Slots.Front;

            Ability twister3 = new Ability();
            twister3.name = "Whooshing Twister";
            twister3.sprite = ResourceLoader.LoadSprite("TwisterIcon");
            twister3.description = "Move the left and right enemies to the left or right. Deal 14 Damage to the opposing enemy. If this attack deals no damage, refresh this party member's ability usage.";
            twister3.cost = new ManaColorSO[2] { Pigments.Blue, Pigments.Yellow };
            twister3.effects = new Effect[3];
            twister3.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.LeftRight);
            twister3.effects[1] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                14, IntentType.Damage_11_15, Slots.Front);
            twister3.effects[2] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, IntentType.Other_Refresh, Slots.Self, prevfailed);
            twister3.animationTarget = Slots.Front;

            windy.levels = new CharacterRankedData[4];
            windy.AddLevel(12, new Ability[3] { gust, tailwind, twister }, 0);
            windy.AddLevel(14, new Ability[3] { gust1, tailwind1, twister1 }, 1);
            windy.AddLevel(14, new Ability[3] { gust2, tailwind2, twister2 }, 2);
            windy.AddLevel(16, new Ability[3] { gust3, tailwind3, twister3 }, 3);
            windy.AddCharacter();
        }

        public static string AddOtherStoredValue(Func<TooltipTextHandlerSO, UnitStoredValueNames, int, string> orig, TooltipTextHandlerSO self, UnitStoredValueNames storedValue, int value)
        {
            string text = "";
            Color color = Color.blue;
            if (storedValue == ((UnitStoredValueNames)39847))
            {
                if (value <= 0)
                {
                    return "";
                }
                text = "Countdown" + string.Format(" +{0}", value); //Change the "+" to a "-" for negative effects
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

        public static string AddOtherOtherStoredValue(Func<TooltipTextHandlerSO, UnitStoredValueNames, int, string> orig, TooltipTextHandlerSO self, UnitStoredValueNames storedValue, int value)
        {
            string text = "";
            Color color = Color.blue;
            if (storedValue == ((UnitStoredValueNames)92847))
            {
                if (value <= 0)
                {
                    return "";
                }
                text = "Spikes" + string.Format(" +{0}", value); //Change the "+" to a "-" for negative effects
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

        public static string AddOtherOtherOtherStoredValue(Func<TooltipTextHandlerSO, UnitStoredValueNames, int, string> orig, TooltipTextHandlerSO self, UnitStoredValueNames storedValue, int value)
        {
            string text = "";
            Color color = Color.blue;
            if (storedValue == ((UnitStoredValueNames)638546))
            {
                if (value <= 0)
                {
                    return "";
                }
                text = "Extra Movement Unused"; //Change the "+" to a "-" for negative effects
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
