using System;
using BrutalAPI;
using UnityEngine;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;
using UnityEngine;

namespace sinnersSymphony
{
	// Token: 0x02000008 RID: 8
	internal class SinnersItems
    {
        // Token: 0x0600000E RID: 14 RVA: 0x00002588 File Offset: 0x00000788
        public static void Add()
        {
            PerformEffectPassiveAbility performEffectPassiveAbility = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            performEffectPassiveAbility._passiveName = "Reaper Touch";
            performEffectPassiveAbility.passiveIcon = ResourceLoader.LoadSprite("ReapersTouchIcon", 1, null);
            performEffectPassiveAbility.type = (PassiveAbilityTypes)59044;
            performEffectPassiveAbility._enemyDescription = "Upon taking direct damage, this enemy will apply 1 frail to the opposing.";
            performEffectPassiveAbility._characterDescription = "Upon taking direct damage, this party member will apply 1 frail to the Opposing Enemy.";
            ApplyFrailEffect effect = ScriptableObject.CreateInstance<ApplyFrailEffect>();
            performEffectPassiveAbility.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(effect, 2, null, Slots.Front, null)
            });
            performEffectPassiveAbility._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnDirectDamaged
            };
            AddPassiveEffect addPassiveEffect = ScriptableObject.CreateInstance<AddPassiveEffect>();
            addPassiveEffect._passiveToAdd = performEffectPassiveAbility;
            EffectItem pakeFemur = new EffectItem();
            pakeFemur.name = "Pake's Femur";
            pakeFemur.flavorText = "\"We all crumble sooner or later...\"";
            pakeFemur.description = "Adds 'Reaper's Touch' as a passive to wearer.";
            pakeFemur.sprite = ResourceLoader.LoadSprite("PakeFemur");
            pakeFemur.effects = new Effect[1];
            pakeFemur.effects[0] = new Effect(addPassiveEffect, 1, null, Slots.Self, null);
            pakeFemur.trigger = TriggerCalls.OnCombatStart;
            pakeFemur.itemPools = ItemPools.Shop;
            pakeFemur.shopPrice = 7;
            pakeFemur.namePopup = true;
            pakeFemur.unlockableID = (UnlockableID)845992;
            pakeFemur.consumeTrigger = TriggerCalls.Count;

            DamageEffect damageEffect = ScriptableObject.CreateInstance<DamageEffect>();
            damageEffect._indirect = true;
            PercentageEffectorCondition percentageEffectorCondition = ScriptableObject.CreateInstance<PercentageEffectorCondition>();
            percentageEffectorCondition.triggerPercentage = 50;
            Debug.Log("Femur Initialised.");
            EffectItem deadhedgehog = new EffectItem();
            Debug.Log("deadgehog Initialised.");
            deadhedgehog.name = "Dead Hedgehog";
            deadhedgehog.flavorText = "\"Super Automatic!\"";
            deadhedgehog.description = "Upon taking any form of damage, there is a 50% chance that 1 indirect damage will be dealt to every party member and enemy.";
            deadhedgehog.sprite = ResourceLoader.LoadSprite("DeadHedgehog", 1, null);
            deadhedgehog.effects = new Effect[2];
            deadhedgehog.effects[0] = new Effect(damageEffect, 1, null, Slots.SlotTarget(new int[]
            {
                -4,
                -3,
                -2,
                -1,
                0,
                1,
                2,
                3,
                4
            }, false), null);
            deadhedgehog.effects[1] = new Effect(damageEffect, 1, null, Slots.SlotTarget(new int[]
            {
                -4,
                -3,
                -2,
                -1,
                0,
                1,
                2,
                3,
                4
            }, true), null);
            deadhedgehog.trigger = TriggerCalls.OnDamaged;
            deadhedgehog.triggerConditions = new EffectorConditionSO[]
            {
                percentageEffectorCondition
            };
            deadhedgehog.itemPools = ItemPools.Fish;
            deadhedgehog.shopPrice = 0;
            deadhedgehog.namePopup = true;
            deadhedgehog.unlockableID = (UnlockableID)777429;
            deadhedgehog.consumeTrigger = TriggerCalls.Count;

            EffectItem chompcall = new EffectItem();
            Debug.Log("chompcall Initialised.");
            chompcall.name = "Chomp Call";
            chompcall.flavorText = "\"FWEET!\"";
            chompcall.description = "Upon combat start, move this party member to a random position. 50% chance to apply spotlight to this party member.";
            chompcall.sprite = ResourceLoader.LoadSprite("ChompCall", 1, null);
            chompcall.effects = new Effect[2];
            chompcall.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToRandomZoneEffect>(), 1, null, Slots.Self);
            chompcall.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplySpotlightEffect>(), 1, null, Slots.Self, Conditions.Chance(50));
            chompcall.trigger = TriggerCalls.OnCombatStart;
            chompcall.itemPools = ItemPools.Shop;
            chompcall.shopPrice = 6;
            chompcall.namePopup = true;
            chompcall.unlockableID = (UnlockableID)98832;
            chompcall.consumeTrigger = TriggerCalls.Count;

            GenerateColorManaEffect oilmake = ScriptableObject.CreateInstance<GenerateColorManaEffect>();
            oilmake.mana = sinnersSymphony.Oil;

            EffectItem murica = new EffectItem();
            Debug.Log("murica Initialised.");
            murica.name = "Murica";
            murica.flavorText = "\"Fuck yeah.\"";
            murica.description = "Upon using an ability, produce 1 oil. Apply 1-2 fire to the opposing slot.";
            murica.sprite = ResourceLoader.LoadSprite("Murica", 1, null);
            murica.effects = new Effect[2];
            murica.effects[0] = new Effect(oilmake, 1, null, Slots.Self, null);
            murica.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyRandomFireBetweenPreviousAndEntryEffect>(), 2, null, Slots.Front, null);
            murica.trigger = TriggerCalls.OnAbilityUsed;
            murica.itemPools = ItemPools.Shop;
            murica.shopPrice = 3;
            murica.namePopup = true;
            murica.unlockableID = (UnlockableID)768892;
            murica.consumeTrigger = TriggerCalls.Count;

            EffectItem lostcontract = new EffectItem();
            Debug.Log("lostcontract Initialised.");
            lostcontract.name = "Lost Contract";
            lostcontract.flavorText = "\"Sign here.\"";
            lostcontract.description = "15% chance to refresh wearer upon performing an ability. 15% chance to apply 2 gutted to the wearer.";
            lostcontract.sprite = ResourceLoader.LoadSprite("LostContract", 1, null);
            lostcontract.effects = new Effect[2];
            lostcontract.effects[0] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(), 1, null, Slots.Self, Conditions.Chance(15));
            lostcontract.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyGuttedEffect>(), 2, null, Slots.Self, Conditions.Chance(15));
            lostcontract.trigger = TriggerCalls.OnAbilityUsed;
            lostcontract.itemPools = ItemPools.Treasure;
            lostcontract.shopPrice = 0;
            lostcontract.namePopup = false;
            lostcontract.unlockableID = (UnlockableID)570834;
            lostcontract.consumeTrigger = TriggerCalls.Count;

            RandomHealBetweenPreviousAndEntryEffect crackheal = ScriptableObject.CreateInstance<RandomHealBetweenPreviousAndEntryEffect>();
            crackheal._directHeal = true;

            EffectItem crack = new EffectItem();
            Debug.Log("Crack! Initialised.");
            crack.name = "Crack!";
            crack.flavorText = "\"Makes my nose tickle.\"";
            crack.description = "Upon getting a kill with this party member, heal the left and right allies 2-8 health.";
            crack.sprite = ResourceLoader.LoadSprite("Crack", 1, null);
            crack.effects = new Effect[2];
            crack.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 2, null, Slots.Self);
            crack.effects[1] = new Effect(crackheal, 8, null, Slots.SlotTarget(new int[2] { -1, 1 }, true));
            crack.trigger = TriggerCalls.OnKill;
            crack.itemPools = ItemPools.Shop;
            crack.shopPrice = 7;
            crack.namePopup = true;
            crack.unlockableID = (UnlockableID)420834;
            crack.consumeTrigger = TriggerCalls.Count;

            Ability drainage = new Ability();
            drainage.name = "Drainage";
            drainage.sprite = ResourceLoader.LoadSprite("DrainageIcon");
            drainage.description = "50% chance to refresh this party member.";
            drainage.cost = new ManaColorSO[1] { Pigments.Gray };
            drainage.effects = new Effect[1];
            drainage.effects[0] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(),
                1, null, Slots.Self, Conditions.Chance(50));

            EffectItem leakypipe = new EffectItem();
            Debug.Log("leakypipe Initialised.");
            leakypipe.name = "Leaky Pipe";
            leakypipe.flavorText = "\"Taxes Wasted\"";
            leakypipe.description = "Adds 'Drainage' as an ability to this party member, a highly useless but repeatable move with a very flexible cost.";
            leakypipe.sprite = ResourceLoader.LoadSprite("LeakyPipe", 1, null);
            leakypipe.effects = new Effect[0];
            leakypipe.trigger = TriggerCalls.Count;
            leakypipe.itemPools = ItemPools.Treasure;
            leakypipe.shopPrice = 0;
            leakypipe.namePopup = false;
            leakypipe.unlockableID = (UnlockableID)427452;
            leakypipe.consumeTrigger = TriggerCalls.Count;
            leakypipe.equippedModifiers = new WearableStaticModifierSetterSO[1];
            leakypipe.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraAbility_Wearable_SMS>();
            ((ExtraAbility_Wearable_SMS)leakypipe.equippedModifiers[0])._extraAbility = drainage.CharacterAbility();



            RandomDamageBetweenPreviousAndEntryEffect teledam = ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>();
            teledam._indirect = true;

            EffectItem faultyteleporter = new EffectItem();
            Debug.Log("faultyteleporter Initialised.");
            faultyteleporter.name = "Faulty Teleporter";
            faultyteleporter.flavorText = "\"You have been banned from this server for hacking.\"";
            faultyteleporter.description = "Upon taking direct damage, move this Party Member to a random position and deal 1-8 indirect damage to the opposing enemy.";
            faultyteleporter.sprite = ResourceLoader.LoadSprite("FaultyTeleporter", 1, null);
            faultyteleporter.effects = new Effect[3];
            faultyteleporter.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToRandomZoneEffect>(), 1, null, Slots.Self);
            faultyteleporter.effects[1] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 1, null, Slots.Self);
            faultyteleporter.effects[2] = new Effect(teledam, 8, null, Slots.Front);
            faultyteleporter.trigger = TriggerCalls.OnDirectDamaged;
            faultyteleporter.itemPools = ItemPools.Shop;
            faultyteleporter.shopPrice = 4;
            faultyteleporter.namePopup = true;
            faultyteleporter.unlockableID = (UnlockableID)955234;
            faultyteleporter.consumeTrigger = TriggerCalls.Count;

            HealEffect nbheal = ScriptableObject.CreateInstance<HealEffect>();
            nbheal._directHeal = false;

            DamageEffect indirect = ScriptableObject.CreateInstance<DamageEffect>();
            indirect._indirect = true;

            EffectItem noisebomb = new EffectItem();
            Debug.Log("noisebomb Initialised.");
            noisebomb.name = "Noise Bomb";
            noisebomb.flavorText = "\"As seen on NTV!\"";
            noisebomb.description = "When this party member takes direct damage, Heal this party member for 50 and move them to a random position. Deal 10 indirect damage to the opposing enemy. This item is destroyed upon use.";
            noisebomb.sprite = ResourceLoader.LoadSprite("NoiseBombSprite", 1, null);
            noisebomb.effects = new Effect[3];
            noisebomb.effects[0] = new Effect(nbheal, 50, null, Slots.Self);
            noisebomb.effects[1] = new Effect(ScriptableObject.CreateInstance<SwapToRandomZoneEffect>(), 1, null, Slots.Self);
            noisebomb.effects[2] = new Effect(indirect, 10, null, Slots.Front);
            noisebomb.trigger = TriggerCalls.OnDirectDamaged;
            noisebomb.itemPools = ItemPools.Shop;
            noisebomb.shopPrice = 7;
            noisebomb.namePopup = true;
            noisebomb.unlockableID = (UnlockableID)732648;
            noisebomb.consumedOnUse = true;

            EffectItem jerrycan = new EffectItem();
            Debug.Log("jerrycan Initialised.");
            jerrycan.name = "Jerry Can";
            jerrycan.flavorText = "\"Arsonist's Wet Dream.\"";
            jerrycan.description = "On Combat Start, Apply 3 Oil-Slicked to all enemies.";
            jerrycan.sprite = ResourceLoader.LoadSprite("JerryCan", 1, null);
            jerrycan.effects = new Effect[1];
            jerrycan.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(), 3, null, Slots.SlotTarget(new int[9] { -4, -3, -2, -1, 0, 1, 2, 3, 4 }, false));
            jerrycan.trigger = TriggerCalls.OnCombatStart;
            jerrycan.itemPools = ItemPools.Shop;
            jerrycan.shopPrice = 2;
            jerrycan.namePopup = true;
            jerrycan.unlockableID = (UnlockableID)632748;
            jerrycan.consumeTrigger = TriggerCalls.Count;
            jerrycan.consumedOnUse = false;

            EffectItem ironboots = new EffectItem();
            Debug.Log("ironboots Initialised.");
            ironboots.name = "Iron Boots";
            ironboots.flavorText = "\"Heavy Footed.\"";
            ironboots.description = "Whenever this party member is moved, apply 3 shield to their new position.";
            ironboots.sprite = ResourceLoader.LoadSprite("IronBoots", 1, null);
            ironboots.effects = new Effect[1];
            ironboots.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 3, null, Slots.Self);
            ironboots.trigger = TriggerCalls.OnMoved;
            ironboots.itemPools = ItemPools.Treasure;
            ironboots.shopPrice = 0;
            ironboots.namePopup = true;
            ironboots.unlockableID = (UnlockableID)553740;
            ironboots.consumeTrigger = TriggerCalls.Count;
            ironboots.consumedOnUse = false;

            EffectItem d4 = new EffectItem();
            Debug.Log("d4 Initialised.");
            d4.name = "D4";
            d4.flavorText = "\"Coward's Gamble.\"";
            d4.description = "On recieving any kind of damage, this party member will perform a random ability.";
            d4.sprite = ResourceLoader.LoadSprite("D4", 1, null);
            d4.effects = new Effect[1];
            d4.effects[0] = new Effect(ScriptableObject.CreateInstance<PerformRandomAbilityFromCharacterEffect>(), 1, null, Slots.Self);
            d4.trigger = TriggerCalls.OnDamaged;
            d4.itemPools = ItemPools.Shop;
            d4.shopPrice = 4;
            d4.namePopup = true;
            d4.unlockableID = (UnlockableID)440042;
            d4.consumeTrigger = TriggerCalls.Count;
            d4.consumedOnUse = false;

            EffectItem d20 = new EffectItem();
            Debug.Log("d20 Initialised.");
            d20.name = "D20";
            d20.flavorText = "\"Lunatic's Gamble.\"";
            d20.description = "On recieving any kind of damage, this party member will perform 10 random abilities. This item is destroyed upon activation.";
            d20.sprite = ResourceLoader.LoadSprite("D20", 1, null);
            d20.effects = new Effect[10];
            d20.effects[0] = new Effect(ScriptableObject.CreateInstance<PerformRandomAbilityFromCharacterEffect>(), 1, null, Slots.Self);
            d20.effects[1] = new Effect(ScriptableObject.CreateInstance<PerformRandomAbilityFromCharacterEffect>(), 1, null, Slots.Self);
            d20.effects[2] = new Effect(ScriptableObject.CreateInstance<PerformRandomAbilityFromCharacterEffect>(), 1, null, Slots.Self);
            d20.effects[3] = new Effect(ScriptableObject.CreateInstance<PerformRandomAbilityFromCharacterEffect>(), 1, null, Slots.Self);
            d20.effects[4] = new Effect(ScriptableObject.CreateInstance<PerformRandomAbilityFromCharacterEffect>(), 1, null, Slots.Self);
            d20.effects[5] = new Effect(ScriptableObject.CreateInstance<PerformRandomAbilityFromCharacterEffect>(), 1, null, Slots.Self);
            d20.effects[6] = new Effect(ScriptableObject.CreateInstance<PerformRandomAbilityFromCharacterEffect>(), 1, null, Slots.Self);
            d20.effects[7] = new Effect(ScriptableObject.CreateInstance<PerformRandomAbilityFromCharacterEffect>(), 1, null, Slots.Self);
            d20.effects[8] = new Effect(ScriptableObject.CreateInstance<PerformRandomAbilityFromCharacterEffect>(), 1, null, Slots.Self);
            d20.effects[9] = new Effect(ScriptableObject.CreateInstance<PerformRandomAbilityFromCharacterEffect>(), 1, null, Slots.Self);
            d20.trigger = TriggerCalls.OnDamaged;
            d20.itemPools = ItemPools.Shop;
            d20.shopPrice = 10;
            d20.namePopup = true;
            d20.unlockableID = (UnlockableID)726482;
            d20.consumeTrigger = TriggerCalls.Count;
            d20.consumedOnUse = true;

            AddPassiveEffect slipup = ScriptableObject.CreateInstance<AddPassiveEffect>();
            slipup._passiveToAdd = Passives.Slippery;

            EffectItem mcCranes = new EffectItem();
            Debug.Log("mcCranes Initialised.");
            mcCranes.name = "McCranes";
            mcCranes.flavorText = "\"Budget Food.\"";
            mcCranes.description = "On Combat Start, Heal this party member 10 Health. This Party Member now has slippery as a passive. This item is destroyed upon use.";
            mcCranes.sprite = ResourceLoader.LoadSprite("McCranes", 1, null);
            mcCranes.effects = new Effect[2];
            mcCranes.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 10, null, Slots.Self);
            mcCranes.effects[1] = new Effect(slipup, 1, null, Slots.Self);
            mcCranes.trigger = TriggerCalls.OnCombatStart;
            mcCranes.itemPools = ItemPools.Shop;
            mcCranes.shopPrice = 3;
            mcCranes.namePopup = true;
            mcCranes.unlockableID = (UnlockableID)780552;
            mcCranes.consumeTrigger = TriggerCalls.Count;
            mcCranes.consumedOnUse = true;

            DoubleEffectItem mysteryBoomerang = new DoubleEffectItem();
            Debug.Log("mysteryBoomerang Initialised.");
            mysteryBoomerang.name = "Mystery Boomerang";
            mysteryBoomerang.flavorText = "\"What goes around...\"";
            mysteryBoomerang.description = "Upon combat start, deal 15 indirect damage to the opposing enemy. At the end of each turn, there is a 10% chance to recieve 5 indirect damage.";
            mysteryBoomerang.sprite = ResourceLoader.LoadSprite("MysteryBoomerang", 1, null);
            mysteryBoomerang.trigger = TriggerCalls.OnCombatStart;
            mysteryBoomerang.SecondTrigger = new TriggerCalls[] { TriggerCalls.OnTurnFinished };
            mysteryBoomerang.itemPools = ItemPools.Shop;
            mysteryBoomerang.shopPrice = 2;
            mysteryBoomerang.effects = new Effect[1];
            mysteryBoomerang.effects[0] = new Effect(indirect, 15, null, Slots.Front);
            mysteryBoomerang.secondEffects = new Effect[1];
            mysteryBoomerang.secondEffects[0] = new Effect(indirect, 5, null, Slots.Self, Conditions.Chance(10));
            mysteryBoomerang.namePopup = true;
            mysteryBoomerang.secondPopUp = true;
            mysteryBoomerang.unlockableID = (UnlockableID)656452;
            mysteryBoomerang.consumeTrigger = TriggerCalls.Count;
            mysteryBoomerang.consumedOnUse = false;

            GenerateRandomManaBetweenEffect blueprod = ScriptableObject.CreateInstance<GenerateRandomManaBetweenEffect>();
            blueprod.possibleMana = new ManaColorSO[1] { Pigments.Blue };

            DoubleEffectItem magic8 = new DoubleEffectItem();
            Debug.Log("magic8 Initialised.");
            magic8.name = "Magic 8 Ball";
            magic8.flavorText = "\"Focus and Ask Again.\"";
            magic8.description = "At the end of each turn, deal 0-8 indirect damage to the opposing enemy. Upon receiving direct damage, destroy this item and produce 4 blue pigment.";
            magic8.sprite = ResourceLoader.LoadSprite("Magic8", 1, null);
            magic8.trigger = TriggerCalls.OnDirectDamaged;
            magic8.SecondTrigger = new TriggerCalls[] { TriggerCalls.OnTurnFinished };
            magic8.itemPools = ItemPools.Treasure;
            magic8.shopPrice = 2;
            magic8.secondEffects = new Effect[2];
            magic8.secondEffects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 0, null, Slots.Self);
            magic8.secondEffects[1] = new Effect(teledam, 8, null, Slots.Front);
            magic8.effects = new Effect[1];
            magic8.effects[0] = new Effect(blueprod, 4, null, Slots.Self);
            magic8.namePopup = true;
            magic8.secondPopUp = true;
            magic8.unlockableID = (UnlockableID)686524;
            magic8.consumeTrigger = TriggerCalls.Count;
            magic8.consumedOnUse = true;
            magic8._firsteEffectImmediat = true;
            magic8._secondImmediateEffect = true;

            PerformEffectPassiveAbility hemochromia = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();

            hemochromia._passiveName = "Hemochromia";
            hemochromia.passiveIcon = ResourceLoader.LoadSprite("HemochromiaIcon");
            hemochromia.type = (PassiveAbilityTypes)78332;
            hemochromia._enemyDescription = "Upon receiving any kind of damage, randomize this enemy's health colour.";
            hemochromia._characterDescription = "Upon receiving any kind of damage, randomize this party member's health colour.";

            ChangeToRandomHealthColorEffect hemochromix = ScriptableObject.CreateInstance<ChangeToRandomHealthColorEffect>();
            hemochromix._healthColors = new ManaColorSO[4] { Pigments.Blue, Pigments.Red, Pigments.Yellow, Pigments.Purple };

            hemochromia.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(hemochromix, 1, null, Slots.Self) });
            hemochromia._triggerOn = new TriggerCalls[1] { TriggerCalls.OnDamaged };

            AddPassiveEffect chromeup = ScriptableObject.CreateInstance<AddPassiveEffect>();
            chromeup._passiveToAdd = hemochromia;

            ChangeMaxHealthEffect defhp = ScriptableObject.CreateInstance<ChangeMaxHealthEffect>();
            defhp._increase = true;

            EffectItem defacedSkull = new EffectItem();
            Debug.Log("defacedSkull Initialised.");
            defacedSkull.name = "Defaced Skull";
            defacedSkull.flavorText = "\"The enlightened bleed in all hues.\"";
            defacedSkull.description = "Increase this party member's maximum health by 7. This party member now has hemochromia as a passive.";
            defacedSkull.sprite = ResourceLoader.LoadSprite("DefacedSkull", 1, null);
            defacedSkull.itemPools = ItemPools.Treasure;
            defacedSkull.effects = new Effect[0];
            defacedSkull.shopPrice = 3;
            defacedSkull.namePopup = false;
            defacedSkull.unlockableID = (UnlockableID)428152;
            defacedSkull.consumeTrigger = TriggerCalls.Count;
            defacedSkull.consumedOnUse = false;
            defacedSkull.equippedModifiers = new WearableStaticModifierSetterSO[2];
            defacedSkull.equippedModifiers[0] = ScriptableObject.CreateInstance<MaxHealthChange_Wearable_SMS>();
            ((MaxHealthChange_Wearable_SMS)defacedSkull.equippedModifiers[0]).maxHealthChange = 7;
            defacedSkull.equippedModifiers[1] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)defacedSkull.equippedModifiers[1])._extraPassiveAbility = hemochromia;

            ChangeToRandomHealthColorEffect greenow = ScriptableObject.CreateInstance<ChangeToRandomHealthColorEffect>();
            greenow._healthColors = new ManaColorSO[1] { Pigments.Green };


            EffectItem artisthead = new EffectItem();
            Debug.Log("artisthead Initialised.");
            artisthead.name = "Head of The Artist's Sin";
            artisthead.flavorText = "\"Some things are best left forgotten.\"";
            artisthead.description = "At the end of each turn, Apply 4 shield to this party member's current position and change their health colour to green.";
            artisthead.sprite = ResourceLoader.LoadSprite("HeadOfTheArtistsSin", 1, null);
            artisthead.effects = new Effect[2];
            artisthead.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 4, null, Slots.Self);
            artisthead.effects[1] = new Effect(greenow, 1, null, Slots.Self);
            artisthead.trigger = TriggerCalls.OnTurnFinished;
            artisthead.itemPools = ItemPools.Treasure;
            artisthead.shopPrice = 0;
            artisthead.namePopup = true;
            artisthead.unlockableID = (UnlockableID)792334;
            artisthead.consumeTrigger = TriggerCalls.Count;

            EffectItem flamesoffate = new EffectItem();
            Debug.Log("flamesoffate Initialised.");
            flamesoffate.name = "Flames of Fate";
            flamesoffate.flavorText = "\"Bound by Fire\"";
            flamesoffate.description = "At the end of each turn, apply 1-2 fire to the opposing enemy position. This party member now has 'Inferno' as a passive.";
            flamesoffate.sprite = ResourceLoader.LoadSprite("FlamesOfFate", 1, null);
            flamesoffate.itemPools = ItemPools.Treasure;
            flamesoffate.effects = new Effect[2];
            flamesoffate.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, null, Slots.Front);
            flamesoffate.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, null, Slots.Front, Conditions.Chance(50));
            flamesoffate.trigger = TriggerCalls.OnTurnFinished;
            flamesoffate.shopPrice = 0;
            flamesoffate.namePopup = true;
            flamesoffate.unlockableID = (UnlockableID)455872;
            flamesoffate.consumeTrigger = TriggerCalls.Count;
            flamesoffate.consumedOnUse = false;
            flamesoffate.equippedModifiers = new WearableStaticModifierSetterSO[1];
            flamesoffate.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)flamesoffate.equippedModifiers[0])._extraPassiveAbility = Passives.Inferno;

            Character eucli = new Character();

            eucli.name = "Eucli";
            eucli.entityID = (EntityIDs)349320;
            eucli.healthColor = Pigments.Purple;
            eucli.passives = new BasePassiveAbilitySO[2] { LoadedAssetsHandler.GetCharcater("MiniMordrake_CH").passiveAbilities[0], Passives.Withering };
            eucli.menuChar = false;
            eucli.usesAllAbilities = true;
            eucli.walksInOverworld = true;
            eucli.isSecret = true;
            eucli.appearsInShops = false;
            eucli.isSupport = false;
            eucli.usesBaseAbility = false;
            eucli.hurtSound = LoadedAssetsHandler.GetEnemy("JumbleGuts_Waning_EN").damageSound;
            eucli.deathSound = LoadedAssetsHandler.GetEnemy("JumbleGuts_Waning_EN").deathSound;
            eucli.frontSprite = ResourceLoader.LoadSprite("EucliFront");
            eucli.backSprite = ResourceLoader.LoadSprite("EucliBack");
            eucli.overworldSprite = ResourceLoader.LoadSprite("DianOverworld", 32, new Vector2(0.5f, 0));
            eucli.lockedSprite = ResourceLoader.LoadSprite("DianLocked");
            eucli.unlockedSprite = ResourceLoader.LoadSprite("DianUnlocked");


            AddPassiveEffect infest = ScriptableObject.CreateInstance<AddPassiveEffect>();
            infest._passiveToAdd = LoadedAssetsHandler.GetCharcater("MiniMordrake_CH").passiveAbilities[0];

            RemovePassiveEffect uninfest = ScriptableObject.CreateInstance<RemovePassiveEffect>();
            uninfest._passiveToRemove = PassiveAbilityTypes.Infestation;

            ChangeToRandomHealthColorEffect healthchange = ScriptableObject.CreateInstance<ChangeToRandomHealthColorEffect>();
            healthchange._healthColors = new ManaColorSO[4] { Pigments.Blue, Pigments.Red, Pigments.Purple, Pigments.Yellow };

            RandomHealBetweenPreviousAndEntryEffect dianheal = ScriptableObject.CreateInstance<RandomHealBetweenPreviousAndEntryEffect>();
            dianheal._directHeal = true;

            HealEffect eucliheal = ScriptableObject.CreateInstance<HealEffect>();
            eucliheal.usePreviousExitValue = true;

            Ability infestab = new Ability();
            infestab.name = "Infest";
            infestab.sprite = ResourceLoader.LoadSprite("InfectIcon");
            infestab.description = "Deal 2 damage to the opposing enemy. Heal the left and right ally for as much as the damage dealt. 30% chance to Increase healed allies' infestation by 1.";
            infestab.cost = new ManaColorSO[2] { Pigments.Yellow, Pigments.Red };
            infestab.effects = new Effect[4];
            infestab.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                2, IntentType.Damage_1_2, Slots.Front);
            infestab.effects[1] = new Effect(eucliheal,
                1, IntentType.Heal_1_4, Slots.SlotTarget(new int[2] { -1, 1 }, true));
            infestab.effects[2] = new Effect(ScriptableObject.CreateInstance<IncreaseInfestation>(),
                1, IntentType.Misc, Slots.SlotTarget(new int[1] { -1 }, true), Conditions.Chance(30));
            infestab.effects[3] = new Effect(ScriptableObject.CreateInstance<IncreaseInfestation>(),
                1, IntentType.Misc, Slots.SlotTarget(new int[1] { 1 }, true), Conditions.Chance(30));
            infestab.visuals = LoadedAssetsHandler.GetCharcater("Splig_CH").rankedData[0].rankAbilities[2].ability.visuals;
            infestab.animationTarget = Slots.Front;

            eucli.levels = new CharacterRankedData[1];
            eucli.AddLevel(10, new Ability[1] { infestab }, 0);
            eucli.AddCharacter();

            SpawnEucliEffect euclispawn = ScriptableObject.CreateInstance<SpawnEucliEffect>();
            euclispawn._rank = 0;
            euclispawn._permanentSpawn = false;
            euclispawn._usePreviousAsHealth = false;

            EffectItem petridish = new EffectItem();
            Debug.Log("guildedblades Initialised.");
            petridish.name = "Petri Dish";
            petridish.flavorText = "\"Non-Euclidian Army\"";
            petridish.description = "At the start of combat, spawn as many 'pathogens' on your team as possible.";
            petridish.sprite = ResourceLoader.LoadSprite("PetriDish", 1, null);
            petridish.effects = new Effect[4];
            petridish.effects[0] = new Effect(euclispawn, 0, null, Slots.Self);
            petridish.effects[1] = new Effect(euclispawn, 0, null, Slots.Self);
            petridish.effects[2] = new Effect(euclispawn, 0, null, Slots.Self);
            petridish.effects[3] = new Effect(euclispawn, 0, null, Slots.Self);
            petridish.trigger = TriggerCalls.OnCombatStart;
            petridish.itemPools = ItemPools.Shop;
            petridish.shopPrice = 6;
            petridish.namePopup = true;
            petridish.unlockableID = (UnlockableID)947368;
            petridish.consumeTrigger = TriggerCalls.Count;

            EffectItem gildedblades = new EffectItem();
            Debug.Log("guildedblades Initialised.");
            gildedblades.name = "Gilded Blades";
            gildedblades.flavorText = "\"No gain without pain...\"";
            gildedblades.description = "At the end of each turn, deal 1 indirect damage to this party member. This party member now has 'Cashout' as a passive. This item has a 3% to destroy itself upon being triggered.";
            gildedblades.sprite = ResourceLoader.LoadSprite("GuildedBlades", 1, null);
            gildedblades.effects = new Effect[1];
            gildedblades.effects[0] = new Effect(indirect, 1, null, Slots.Self);
            gildedblades.trigger = TriggerCalls.OnTurnFinished;
            gildedblades.itemPools = ItemPools.Shop;
            gildedblades.shopPrice = 3;
            gildedblades.namePopup = true;
            gildedblades.unlockableID = (UnlockableID)417364;
            gildedblades.consumeTrigger = TriggerCalls.Count;
            gildedblades.equippedModifiers = new WearableStaticModifierSetterSO[1];
            gildedblades.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)gildedblades.equippedModifiers[0])._extraPassiveAbility = Passives.Cashout;
            gildedblades.consumeConditions = new EffectorConditionSO[]
            {
                ScriptableObject.CreateInstance<PercentageEffectorCondition>()
            };
            ((PercentageEffectorCondition)gildedblades.consumeConditions[0]).triggerPercentage = 3;
            gildedblades.consumedOnUse = false;

            EffectItem tearsofthesufferer = new EffectItem();
            Debug.Log("tearsofthesufferer Initialised.");
            tearsofthesufferer.name = "Tears of the Sufferer";
            tearsofthesufferer.flavorText = "\"You will know my pain.\"";
            tearsofthesufferer.description = "At the end of each turn, deal 2 damage to this party member, heal this party member for 2 and apply 2-3 linked to the opposing enemy. This party member now has 'Catalyst' and 'Leaky' as a passive.";
            tearsofthesufferer.sprite = ResourceLoader.LoadSprite("TearsOfTheSufferer", 1, null);
            tearsofthesufferer.effects = new Effect[4];
            tearsofthesufferer.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 2, null, Slots.Self);
            tearsofthesufferer.effects[1] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 2, null, Slots.Self);
            tearsofthesufferer.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyLinkedEffect>(), 2, null, Slots.Front);
            tearsofthesufferer.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyLinkedEffect>(), 1, null, Slots.Front, Conditions.Chance(50));
            tearsofthesufferer.trigger = TriggerCalls.OnTurnFinished;
            tearsofthesufferer.itemPools = ItemPools.Treasure;
            tearsofthesufferer.shopPrice = 0;
            tearsofthesufferer.namePopup = true;
            tearsofthesufferer.unlockableID = (UnlockableID)314786;
            tearsofthesufferer.consumeTrigger = TriggerCalls.Count;
            tearsofthesufferer.equippedModifiers = new WearableStaticModifierSetterSO[2];
            tearsofthesufferer.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)tearsofthesufferer.equippedModifiers[0])._extraPassiveAbility = Passives.Catalyst;
            tearsofthesufferer.equippedModifiers[1] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)tearsofthesufferer.equippedModifiers[1])._extraPassiveAbility = Passives.Leaky;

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

            EffectItem baitedleg = new EffectItem();
            Debug.Log("baitedleg Initialised.");
            baitedleg.name = "Baited Leg";
            baitedleg.flavorText = "\"Pain cannot be run from.\"";
            baitedleg.description = "This party member now has Constricting and Spikes (5) as a passive.";
            baitedleg.sprite = ResourceLoader.LoadSprite("BaitedLeg", 1, null);
            baitedleg.effects = new Effect[0];
            baitedleg.trigger = TriggerCalls.OnTurnFinished;
            baitedleg.itemPools = ItemPools.Shop;
            baitedleg.shopPrice = 4;
            baitedleg.namePopup = false;
            baitedleg.unlockableID = (UnlockableID)135499;
            baitedleg.consumeTrigger = TriggerCalls.Count;
            baitedleg.equippedModifiers = new WearableStaticModifierSetterSO[2];
            baitedleg.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)baitedleg.equippedModifiers[0])._extraPassiveAbility = Passives.Constricting;
            baitedleg.equippedModifiers[1] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)baitedleg.equippedModifiers[1])._extraPassiveAbility = Spikes;

            EffectItem threeheadedlakebird = new EffectItem();
            Debug.Log("threeheadedlakebird Initialised.");
            threeheadedlakebird.name = "Three Headed Lakebird";
            threeheadedlakebird.flavorText = "\"Triple threat.\"";
            threeheadedlakebird.description = "Upon moving, deal 3 indirect damage to the opposing enemy. This party member now has skittish as a passive.";
            threeheadedlakebird.sprite = ResourceLoader.LoadSprite("ThreeHeadedLakebird", 1, null);
            threeheadedlakebird.effects = new Effect[1];
            threeheadedlakebird.effects[0] = new Effect(indirect, 3, null, Slots.Front);
            threeheadedlakebird.trigger = TriggerCalls.OnMoved;
            threeheadedlakebird.itemPools = ItemPools.Treasure;
            threeheadedlakebird.shopPrice = 0;
            threeheadedlakebird.namePopup = true;
            threeheadedlakebird.unlockableID = (UnlockableID)932650;
            threeheadedlakebird.consumeTrigger = TriggerCalls.Count;
            threeheadedlakebird.equippedModifiers = new WearableStaticModifierSetterSO[1];
            threeheadedlakebird.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)threeheadedlakebird.equippedModifiers[0])._extraPassiveAbility = Passives.Skittish;

            Ability spearfish = new Ability();
            spearfish.name = "Spearfish";
            spearfish.sprite = ResourceLoader.LoadSprite("SpearFishIcon");
            spearfish.description = "Deal 3 damage and apply 2 ruptured to the far left and far right enemy.";
            spearfish.cost = new ManaColorSO[2] { Pigments.Red, Pigments.Blue };
            spearfish.effects = new Effect[2];
            spearfish.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                3, IntentType.Damage_3_6, Slots.SlotTarget(new int[2] { -2, 2 }, false), null);
            spearfish.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(),
                2, IntentType.Status_Ruptured, Slots.SlotTarget(new int[2] { -2, 2 }, false), null);

            EffectItem fishingspear = new EffectItem();
            Debug.Log("leakypipe Initialised.");
            fishingspear.name = "Fishing Spear";
            fishingspear.flavorText = "\"Oh... To see her again...\"";
            fishingspear.description = "Adds 'Spearfish' as an ability to this party member, a long ranged attack that applies ruptured.";
            fishingspear.sprite = ResourceLoader.LoadSprite("FishingSpear", 1, null);
            fishingspear.effects = new Effect[0];
            fishingspear.trigger = TriggerCalls.Count;
            fishingspear.itemPools = ItemPools.Extra;
            fishingspear.shopPrice = 0;
            fishingspear.namePopup = false;
            fishingspear.unlockableID = (UnlockableID)19364;
            fishingspear.consumeTrigger = TriggerCalls.Count;
            fishingspear.equippedModifiers = new WearableStaticModifierSetterSO[1];
            fishingspear.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraAbility_Wearable_SMS>();
            ((ExtraAbility_Wearable_SMS)fishingspear.equippedModifiers[0])._extraAbility = spearfish.CharacterAbility();
            fishingspear.AddItem();

            EffectItem haggis = new EffectItem();
            Debug.Log("haggis Initialised.");
            haggis.name = "Haggis";
            haggis.flavorText = "\"Reluctant Feast.\"";
            haggis.description = "At the start of each turn, heal this party member 2 health. 15% chance to destroy this item upon activation";
            haggis.sprite = ResourceLoader.LoadSprite("Haggis", 1, null);
            haggis.effects = new Effect[1];
            haggis.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 2, null, Slots.Self);
            haggis.trigger = TriggerCalls.OnTurnStart;
            haggis.itemPools = ItemPools.Shop;
            haggis.shopPrice = 1;
            haggis.namePopup = true;
            haggis.unlockableID = (UnlockableID)98274;
            haggis.consumeTrigger = TriggerCalls.OnTurnStart;
            haggis.consumeConditions = new EffectorConditionSO[]
            {
                ScriptableObject.CreateInstance<PercentageEffectorCondition>()
            };
            ((PercentageEffectorCondition)haggis.consumeConditions[0]).triggerPercentage = 15;
            haggis.consumedOnUse = false;

            Character savedchild = new Character();

            savedchild.name = "Child";
            savedchild.entityID = (EntityIDs)32948;
            savedchild.healthColor = Pigments.Red;
            savedchild.passives = new BasePassiveAbilitySO[0] { };
            savedchild.menuChar = false;
            savedchild.usesAllAbilities = true;
            savedchild.walksInOverworld = true;
            savedchild.isSecret = true;
            savedchild.appearsInShops = false;
            savedchild.isSupport = false;
            savedchild.usesBaseAbility = false;
            savedchild.hurtSound = LoadedAssetsHandler.GetEnemy("ManicHips_EN").damageSound;
            savedchild.deathSound = LoadedAssetsHandler.GetEnemy("ManicHips_EN").deathSound;
            savedchild.frontSprite = ResourceLoader.LoadSprite("LostChildFront");
            savedchild.backSprite = ResourceLoader.LoadSprite("LostChildBack");
            savedchild.overworldSprite = ResourceLoader.LoadSprite("LostChildOverworldChar", 32, new Vector2(0.5f, 0));
            savedchild.lockedSprite = ResourceLoader.LoadSprite("DianLocked");
            savedchild.unlockedSprite = ResourceLoader.LoadSprite("DianUnlocked");

            Ability wriggle = new Ability();
            wriggle.name = "Wriggle";
            wriggle.sprite = ResourceLoader.LoadSprite("WriggleIcon");
            wriggle.description = "Deal 3 Damage to the opposing enemy.";
            wriggle.cost = new ManaColorSO[1] { Pigments.SplitPigment(Pigments.Red, Pigments.Yellow) };
            wriggle.effects = new Effect[1];
            wriggle.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                3, IntentType.Damage_3_6, Slots.Front);
            wriggle.visuals = LoadedAssetsHandler.GetEnemy("Voboola_EN").abilities[2].ability.visuals;
            wriggle.animationTarget = Slots.Front;

            GenerateRandomManaBetweenEffect purpleprod = ScriptableObject.CreateInstance<GenerateRandomManaBetweenEffect>();
            purpleprod.possibleMana = new ManaColorSO[1] { Pigments.Purple };

            Ability puke = new Ability();
            puke.name = "Puke";
            puke.sprite = ResourceLoader.LoadSprite("PukeIcon");
            puke.description = "Produce 1 Purple Pigment.";
            puke.cost = new ManaColorSO[1] { Pigments.Gray };
            puke.effects = new Effect[1];
            puke.effects[0] = new Effect(purpleprod,
                1, IntentType.Mana_Generate, Slots.Self);
            puke.visuals = LoadedAssetsHandler.GetEnemy("Flarblet_EN").abilities[1].ability.visuals;
            puke.animationTarget = Slots.Front;

            Ability jiggle = new Ability();
            jiggle.name = "Jiggle";
            jiggle.sprite = ResourceLoader.LoadSprite("JiggleIcon");
            jiggle.description = "Move this party member left or right. Heal The left and right party members 2 health.";
            jiggle.cost = new ManaColorSO[1] { Pigments.Blue };
            jiggle.effects = new Effect[2];
            jiggle.effects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(),
                1, IntentType.Swap_Sides, Slots.Self);
            jiggle.effects[1] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                2, IntentType.Heal_1_4, Slots.SlotTarget(new int[2] { -1, 1 }, true));
            jiggle.visuals = LoadedAssetsHandler.GetEnemy("Voboola_EN").abilities[2].ability.visuals;
            jiggle.animationTarget = Slots.Self;

            savedchild.levels = new CharacterRankedData[1];
            savedchild.AddLevel(6, new Ability[3] { wriggle, puke, jiggle }, 0);
            savedchild.AddCharacter();

            SpawnEucliEffect childspawn = ScriptableObject.CreateInstance<SpawnEucliEffect>();
            childspawn._rank = 0;
            childspawn._permanentSpawn = false;
            childspawn._usePreviousAsHealth = false;
            childspawn._isChild = true;

            EffectItem saveditem = new EffectItem();
            Debug.Log("guildedblades Initialised.");
            saveditem.name = "Saved Child";
            saveditem.flavorText = "\"Lost and Found.\"";
            saveditem.description = "At the start of combat, spawn the saved child as an ally.";
            saveditem.sprite = ResourceLoader.LoadSprite("SavedChild", 1, null);
            saveditem.effects = new Effect[1];
            saveditem.effects[0] = new Effect(childspawn, 0, null, Slots.Self);
            saveditem.trigger = TriggerCalls.OnCombatStart;
            saveditem.itemPools = ItemPools.Extra;
            saveditem.shopPrice = 0;
            saveditem.namePopup = true;
            saveditem.unlockableID = (UnlockableID)348392;
            saveditem.consumeTrigger = TriggerCalls.Count;
            saveditem.AddItem();

            EffectItem warmachine = new EffectItem();
            Debug.Log("warmachine Initialised.");
            warmachine.name = "War Machine";
            warmachine.flavorText = "\"All is fair.\"";
            warmachine.description = "At the end of each turn, apply 0-1 Fire to all enemy positions.";
            warmachine.sprite = ResourceLoader.LoadSprite("WarMachine", 1, null);
            warmachine.effects = new Effect[9];
            warmachine.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { -4 }, false), Conditions.Chance(50));
            warmachine.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { -3 }, false), Conditions.Chance(50));
            warmachine.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { -2 }, false), Conditions.Chance(50));
            warmachine.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { -1 }, false), Conditions.Chance(50));
            warmachine.effects[4] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { 0 }, false), Conditions.Chance(50));
            warmachine.effects[5] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { 1 }, false), Conditions.Chance(50));
            warmachine.effects[6] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { 2 }, false), Conditions.Chance(50));
            warmachine.effects[7] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { 3 }, false), Conditions.Chance(50));
            warmachine.effects[8] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, IntentType.Field_Fire, Slots.SlotTarget(new int[1] { 4 }, false), Conditions.Chance(50));
            warmachine.trigger = TriggerCalls.OnTurnFinished;
            warmachine.itemPools = ItemPools.Extra;
            warmachine.shopPrice = 0;
            warmachine.namePopup = true;
            warmachine.unlockableID = (UnlockableID)254738;
            warmachine.consumeTrigger = TriggerCalls.Count;
            warmachine.AddItem();

            PerformEffectPassiveAbility ravenous = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            ravenous._passiveName = "Ravenous";
            ravenous.passiveIcon = ResourceLoader.LoadSprite("RavenousEffect");
            ravenous.type = (PassiveAbilityTypes)44735;
            ravenous._enemyDescription = "Whenever this enemy takes damage, they will consume one random pigment.";
            ravenous._characterDescription = "Whenever this party member takes damage, they will consume one random pigment.";
            ConsumeRandomManaEffect consume = ScriptableObject.CreateInstance<ConsumeRandomManaEffect>();
            ravenous.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(consume, 1, null, Slots.Self) });
            ravenous._triggerOn = new TriggerCalls[1] { TriggerCalls.OnDamaged };

            GenerateRandomManaBetweenEffect randomsplit = ScriptableObject.CreateInstance<GenerateRandomManaBetweenEffect>();
            randomsplit.possibleMana = new ManaColorSO[]
            {
                Pigments.SplitPigment(Pigments.Yellow, Pigments.Red),
                Pigments.SplitPigment(Pigments.Yellow, Pigments.Blue),
                Pigments.SplitPigment(Pigments.Yellow, Pigments.Purple),
                Pigments.SplitPigment(Pigments.Red, Pigments.Blue),
                Pigments.SplitPigment(Pigments.Red, Pigments.Purple),
                Pigments.SplitPigment(Pigments.Blue, Pigments.Purple)
            };

            EffectItem magicpencil = new EffectItem();
            Debug.Log("magicpencil Initialised.");
            magicpencil.name = "Magic Pencil";
            magicpencil.flavorText = "\"Mightier than the sword.\"";
            magicpencil.description = "At the end of each turn, consume one random pigment from the pigment tray and produce one random split pigment.";
            magicpencil.sprite = ResourceLoader.LoadSprite("MagicPencil", 1, null);
            magicpencil.effects = new Effect[2];
            magicpencil.effects[0] = new Effect(consume, 1, null, Slots.Self);
            magicpencil.effects[1] = new Effect(randomsplit, 1, null, Slots.Self);
            magicpencil.trigger = TriggerCalls.OnTurnFinished;
            magicpencil.itemPools = ItemPools.Shop;
            magicpencil.shopPrice = 3;
            magicpencil.namePopup = true;
            magicpencil.unlockableID = (UnlockableID)254799;
            magicpencil.consumeTrigger = TriggerCalls.Count;

            EffectItem latexknife = new EffectItem();
            Debug.Log("latexknife Initialised.");
            latexknife.name = "Latex Blade";
            latexknife.flavorText = "\"Sensual suffering.\"";
            latexknife.description = "At the end of each turn, deal 1 indirect damage and heal 1-2 health to this party member. This party member now has 'ravenous' as a passive.";
            latexknife.sprite = ResourceLoader.LoadSprite("LatexBlade", 1, null);
            latexknife.effects = new Effect[3];
            latexknife.effects[0] = new Effect(indirect, 1, null, Slots.Self);
            latexknife.effects[1] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 1, null, Slots.Self);
            latexknife.effects[2] = new Effect(ScriptableObject.CreateInstance<RandomHealBetweenPreviousAndEntryEffect>(), 2, null, Slots.Self);
            latexknife.trigger = TriggerCalls.OnTurnFinished;
            latexknife.itemPools = ItemPools.Treasure;
            latexknife.shopPrice = 0;
            latexknife.namePopup = true;
            latexknife.unlockableID = (UnlockableID)427648;
            latexknife.consumeTrigger = TriggerCalls.Count;
            latexknife.equippedModifiers = new WearableStaticModifierSetterSO[1];
            latexknife.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)latexknife.equippedModifiers[0])._extraPassiveAbility = ravenous;

            HealEffect healbyprev = ScriptableObject.CreateInstance<HealEffect>();
            healbyprev.usePreviousExitValue = true;

            ConsumeColorManaEffect conpurp = ScriptableObject.CreateInstance<ConsumeColorManaEffect>();
            conpurp.mana = Pigments.Purple;

            EffectItem gleefulinjection = new EffectItem();
            Debug.Log("gleefulinjection Initialised.");
            gleefulinjection.name = "Gleeful Injection";
            gleefulinjection.flavorText = "\"Back in you go!\"";
            gleefulinjection.description = "At the end of each turn, consume all purple pigment from the pigment tray. Heal this party member equivilant to the amount of pigment consumed.";
            gleefulinjection.sprite = ResourceLoader.LoadSprite("GleefulInjection", 1, null);
            gleefulinjection.effects = new Effect[2];
            gleefulinjection.effects[0] = new Effect(conpurp, 10, null, Slots.Self);
            gleefulinjection.effects[1] = new Effect(healbyprev, 1, null, Slots.Self);
            gleefulinjection.trigger = TriggerCalls.OnTurnFinished;
            gleefulinjection.itemPools = ItemPools.Shop;
            gleefulinjection.shopPrice = 5;
            gleefulinjection.namePopup = true;
            gleefulinjection.unlockableID = (UnlockableID)648294;
            gleefulinjection.consumeTrigger = TriggerCalls.Count;

            SpecialGainPlayerCurrencyEffect BloodGoldgain = ScriptableObject.CreateInstance<SpecialGainPlayerCurrencyEffect>();
            BloodGoldgain._usePreviousExitValue = true;

            EffectItem bloodmoney = new EffectItem();
            Debug.Log("bloodmoney Initialised.");
            bloodmoney.name = "Blood Money";
            bloodmoney.flavorText = "\"It's honest work.\"";
            bloodmoney.description = "At the start of combat, deal 1-4 direct damage to this party member. Gain an amount of coins equal to double the damage dealt. This item has a 10% chance to destroy itself upon activation.";
            bloodmoney.sprite = ResourceLoader.LoadSprite("BloodMoney", 1, null);
            bloodmoney.effects = new Effect[3];
            bloodmoney.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 1, null, Slots.Self);
            bloodmoney.effects[1] = new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(), 4, null, Slots.Self);
            bloodmoney.effects[2] = new Effect(BloodGoldgain, 2, null, Slots.Self);
            bloodmoney.trigger = TriggerCalls.OnCombatStart;
            bloodmoney.itemPools = ItemPools.Treasure;
            bloodmoney.shopPrice = 0;
            bloodmoney.namePopup = true;
            bloodmoney.unlockableID = (UnlockableID)389742;
            bloodmoney.consumeTrigger = TriggerCalls.Count;
            bloodmoney.consumeConditions = new EffectorConditionSO[]
            {
                ScriptableObject.CreateInstance<PercentageEffectorCondition>()
            };
            ((PercentageEffectorCondition)bloodmoney.consumeConditions[0]).triggerPercentage = 10;
            bloodmoney.consumedOnUse = false;

            EffectItem bluecurry = new EffectItem();
            Debug.Log("bluecurry Initialised.");
            bluecurry.name = "Blue Curry";
            bluecurry.flavorText = "\"What's wrong, Babe?\"";
            bluecurry.description = "Decrease this party member's maximum health by 3. At the start of each turn, apply 4 shield to this party member's current position. This party member's health is now blue.";
            bluecurry.sprite = ResourceLoader.LoadSprite("BlueCurry", 1, null);
            bluecurry.itemPools = ItemPools.Shop;
            bluecurry.effects = new Effect[1];
            bluecurry.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 4, null, Slots.Self);
            bluecurry.shopPrice = 7;
            bluecurry.namePopup = true;
            bluecurry.trigger = TriggerCalls.OnTurnStart;
            bluecurry.unlockableID = (UnlockableID)926454;
            bluecurry.consumeTrigger = TriggerCalls.Count;
            bluecurry.consumedOnUse = false;
            bluecurry.equippedModifiers = new WearableStaticModifierSetterSO[2];
            bluecurry.equippedModifiers[0] = ScriptableObject.CreateInstance<MaxHealthChange_Wearable_SMS>();
            ((MaxHealthChange_Wearable_SMS)bluecurry.equippedModifiers[0]).maxHealthChange = -3;
            bluecurry.equippedModifiers[1] = ScriptableObject.CreateInstance<HealthColorChange_Wearable_SMS>();
            ((HealthColorChange_Wearable_SMS)bluecurry.equippedModifiers[1])._healthColor = Pigments.Blue;



            Character testman = new Character();
            testman.name = "Testman";
            testman.entityID = (EntityIDs)21111;
            testman.healthColor = Pigments.Gray;
            testman.menuChar = false;
            testman.usesAllAbilities = true;
            testman.walksInOverworld = false;
            testman.isSecret = true;
            testman.appearsInShops = false;
            testman.hurtSound = LoadedAssetsHandler.GetCharcater("Boyle_CH").damageSound;
            testman.deathSound = LoadedAssetsHandler.GetCharcater("Boyle_CH").deathSound;
            testman.frontSprite = ResourceLoader.LoadSprite("TestFront");
            testman.backSprite = ResourceLoader.LoadSprite("TestBack");
            testman.overworldSprite = ResourceLoader.LoadSprite("TestOverworld", 32, new Vector2(0.5f, 0));
            testman.lockedSprite = ResourceLoader.LoadSprite("TestLocked");
            testman.unlockedSprite = ResourceLoader.LoadSprite("TestUnlocked");

            Ability statattack = new Ability();
            statattack.name = "Stat Attack";
            statattack.description = "Deal 5 damage to the opposing enemy. Apply 1 frail to opposing enemy";
            statattack.cost = new ManaColorSO[1] { Pigments.Red };
            statattack.effects = new Effect[2];
            statattack.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                5, IntentType.Damage_3_6, Slots.Front);
            statattack.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(),
                1, IntentType.Status_Frail, Slots.Front);
            statattack.visuals = LoadedAssetsHandler.GetEnemy("Voboola_EN").abilities[0].ability.visuals;
            statattack.animationTarget = Slots.Front;

            Ability bigheal = new Ability();
            bigheal.name = "Big Heal";
            bigheal.description = "Heal yourself, left ally and right ally 1.";
            bigheal.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.Yellow, Pigments.Yellow };
            bigheal.effects = new Effect[2];
            bigheal.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                1, IntentType.Heal_1_4, Slots.Self);
            bigheal.effects[1] = new Effect(ScriptableObject.CreateInstance<HealEffect>(),
                1, IntentType.Heal_1_4, Slots.Sides);
            bigheal.visuals = LoadedAssetsHandler.GetEnemy("HickoryFuel_BOSS").abilities[0].ability.visuals;
            bigheal.animationTarget = Slots.Self;

            testman.levels = new CharacterRankedData[1];
            testman.AddLevel(30, new Ability[2] { statattack, bigheal }, 0);
            testman.AddCharacter();

            SpawnEucliEffect testmanspawn = ScriptableObject.CreateInstance<SpawnEucliEffect>();
            testmanspawn._rank = 0;
            testmanspawn._permanentSpawn = false;
            testmanspawn._usePreviousAsHealth = false;
            testmanspawn._isChild = false;
            testmanspawn._isTM = true;

            EffectItem effectitem36 = new EffectItem();
            Debug.Log("effectitem36 Initialised.");
            effectitem36.name = "effectitem36";
            effectitem36.flavorText = "\"Object not set to instance of object.\"";
            effectitem36.description = "Debug.Log(\"Something went wrong :(\");";
            effectitem36.sprite = ResourceLoader.LoadSprite("EffectItem36", 1, null);
            effectitem36.effects = new Effect[1];
            effectitem36.effects[0] = new Effect(testmanspawn, 0, null, Slots.Self);
            effectitem36.trigger = TriggerCalls.OnCombatStart;
            effectitem36.itemPools = ItemPools.Treasure;
            effectitem36.shopPrice = 0;
            effectitem36.namePopup = true;
            effectitem36.unlockableID = (UnlockableID)211123;
            effectitem36.consumeTrigger = TriggerCalls.Count;

            Character infectman = new Character();
            infectman.name = "InfectMan";
            infectman.entityID = (EntityIDs)21231;
            infectman.healthColor = Pigments.Red;
            infectman.menuChar = false;
            infectman.usesAllAbilities = true;
            infectman.walksInOverworld = true;
            infectman.isSecret = true;
            infectman.appearsInShops = false;
            infectman.hurtSound = LoadedAssetsHandler.GetCharcater("Boyle_CH").damageSound;
            infectman.deathSound = LoadedAssetsHandler.GetCharcater("Boyle_CH").deathSound;
            infectman.frontSprite = ResourceLoader.LoadSprite("InfectFront");
            infectman.backSprite = ResourceLoader.LoadSprite("InfectBack");
            infectman.overworldSprite = ResourceLoader.LoadSprite("InfectOverworld", 32, new Vector2(0.5f, 0));
            infectman.lockedSprite = ResourceLoader.LoadSprite("InfectLocked");
            infectman.unlockedSprite = ResourceLoader.LoadSprite("InfectUnlocked");

            Ability infectyou = new Ability();
            infectyou.name = "Infect You";
            infectyou.description = "Apply 1 Infection to the opposing enemy.";
            infectyou.cost = new ManaColorSO[1] { Pigments.Yellow };
            infectyou.effects = new Effect[1];
            infectyou.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(),
                1, (IntentType)82364, Slots.Front);
            infectyou.visuals = LoadedAssetsHandler.GetEnemy("Voboola_EN").abilities[0].ability.visuals;
            infectyou.animationTarget = Slots.Front;

            Ability infectme = new Ability();
            infectme.name = "Infect Me";
            infectme.description = "Apply 1 Infection to this party member.";
            infectme.cost = new ManaColorSO[3] { Pigments.Yellow, Pigments.Yellow, Pigments.Yellow };
            infectme.effects = new Effect[1];
            infectme.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(),
                1, (IntentType)82364, Slots.Self);
            infectme.visuals = LoadedAssetsHandler.GetEnemy("HickoryFuel_BOSS").abilities[0].ability.visuals;
            infectme.animationTarget = Slots.Self;

            infectman.levels = new CharacterRankedData[1];
            infectman.AddLevel(30, new Ability[2] { infectyou, infectme }, 0);
            infectman.AddCharacter();


            Character blessman = new Character();
            blessman.name = "BlessMan";
            blessman.entityID = (EntityIDs)21299;
            blessman.healthColor = Pigments.Green;
            blessman.menuChar = false;
            blessman.usesAllAbilities = true;
            blessman.walksInOverworld = true;
            blessman.isSecret = true;
            blessman.appearsInShops = false;
            blessman.hurtSound = LoadedAssetsHandler.GetCharcater("Boyle_CH").damageSound;
            blessman.deathSound = LoadedAssetsHandler.GetCharcater("Boyle_CH").deathSound;
            blessman.frontSprite = ResourceLoader.LoadSprite("BlessFront");
            blessman.backSprite = ResourceLoader.LoadSprite("BlessBack");
            blessman.overworldSprite = ResourceLoader.LoadSprite("BlessOverworld", 32, new Vector2(0.5f, 0));
            blessman.lockedSprite = ResourceLoader.LoadSprite("InfectLocked");
            blessman.unlockedSprite = ResourceLoader.LoadSprite("BlessUnlocked");

            Ability blessyou = new Ability();
            blessyou.name = "Bless You";
            blessyou.description = "Apply Bless to the opposing enemy.";
            blessyou.cost = new ManaColorSO[1] { Pigments.Yellow };
            blessyou.effects = new Effect[1];
            blessyou.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyBlessEffect>(),
                1, (IntentType)71953, Slots.Front);
            blessyou.visuals = LoadedAssetsHandler.GetEnemy("Voboola_EN").abilities[0].ability.visuals;
            blessyou.animationTarget = Slots.Front;

            Ability blessme = new Ability();
            blessme.name = "Bless Me";
            blessme.description = "Apply Bless to this party member.";
            blessme.cost = new ManaColorSO[1] { Pigments.Yellow };
            blessme.effects = new Effect[1];
            blessme.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyBlessEffect>(),
                1, (IntentType)71953, Slots.Self);
            blessme.visuals = LoadedAssetsHandler.GetEnemy("HickoryFuel_BOSS").abilities[0].ability.visuals;
            blessme.animationTarget = Slots.Self;

            blessman.levels = new CharacterRankedData[1];
            blessman.AddLevel(30, new Ability[2] { blessyou, blessme }, 0);
            blessman.AddCharacter();

            PerformDoubleEffectPassiveAbility windswept = ScriptableObject.CreateInstance<PerformDoubleEffectPassiveAbility>();
            windswept._passiveName = "Windswept";
            windswept.passiveIcon = ResourceLoader.LoadSprite("SwiftIcon", 1, null);
            windswept._enemyDescription = "This shouldn't be on an enemy.";
            windswept._characterDescription = "This party member can move twice each turn.";
            windswept.type = (PassiveAbilityTypes)48367;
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

            EffectItem rustyNail = new EffectItem();
            Debug.Log("rustyNail Initialised.");
            rustyNail.name = "Rusty Nail";
            rustyNail.flavorText = "\"There goes that leg...\"";
            rustyNail.description = "Add 'Windswept' to this party member as a passive. 25% to apply 1 infection to this party member upon moving this party member.";
            rustyNail.sprite = ResourceLoader.LoadSprite("RustyNail", 1, null);
            rustyNail.effects = new Effect[1];
            rustyNail.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(), 1, null, Slots.Self, Conditions.Chance(25));
            rustyNail.trigger = TriggerCalls.OnSwapTo;
            rustyNail.itemPools = ItemPools.Shop;
            rustyNail.shopPrice = 5;
            rustyNail.namePopup = true;
            rustyNail.unlockableID = (UnlockableID)7264992;
            rustyNail.consumeTrigger = TriggerCalls.Count;
            rustyNail.equippedModifiers = new WearableStaticModifierSetterSO[1];
            rustyNail.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)rustyNail.equippedModifiers[0])._extraPassiveAbility = windswept;

            Targetting_ByUnit_Side allenemies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
            allenemies.getAllies = false;

            Targetting_ByUnit_Side allallies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
            allallies.getAllies = true;

            EffectItem festeringfiend = new EffectItem();
            Debug.Log("festeringfiend Initialised.");
            festeringfiend.name = "Festering Fiend";
            festeringfiend.flavorText = "\"It's in my skin.\"";
            festeringfiend.description = "At the start of combat, apply 1 infection to all enemies and 5 infection to this party member.";
            festeringfiend.sprite = ResourceLoader.LoadSprite("FesteringFiend", 1, null);
            festeringfiend.effects = new Effect[2];
            festeringfiend.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(), 1, null, allenemies);
            festeringfiend.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(), 4, null, Slots.Self);
            festeringfiend.trigger = TriggerCalls.OnCombatStart;
            festeringfiend.itemPools = ItemPools.Treasure;
            festeringfiend.shopPrice = 0;
            festeringfiend.namePopup = true;
            festeringfiend.unlockableID = (UnlockableID)234623;
            festeringfiend.consumeTrigger = TriggerCalls.Count;

            EffectItem handoftime = new EffectItem();
            handoftime.name = "Hand of Time";
            Debug.Log("handoftime Initialised.");
            handoftime.flavorText = "\"One step back...\"";
            handoftime.description = "Upon receiving any kind of damage, Remove 1 of the abilities in the timeline from the Opposing enemy.";
            handoftime.sprite = ResourceLoader.LoadSprite("HandOfTime", 1, null);
            handoftime.effects = new Effect[1];
            handoftime.effects[0] = new Effect(ScriptableObject.CreateInstance<AbilityRemoveEffect>(), 1, null, Slots.Front);
            handoftime.trigger = TriggerCalls.OnDamaged;
            handoftime.itemPools = ItemPools.Treasure;
            handoftime.shopPrice = 0;
            handoftime.namePopup = true;
            handoftime.unlockableID = (UnlockableID)7455578;
            handoftime.consumeTrigger = TriggerCalls.Count;

            EffectItem brokenkey = new EffectItem();
            brokenkey.name = "Broken Key";
            Debug.Log("brokenkey Initialised.");
            brokenkey.flavorText = "\"Lockdown Protocol.\"";
            brokenkey.description = "Upon this party member receiving direct damage, apply 1 constricted to all enemy positions.";
            brokenkey.sprite = ResourceLoader.LoadSprite("BrokenKey", 1, null);
            brokenkey.effects = new Effect[1];
            brokenkey.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyConstrictedSlotEffect>(), 1, null, allenemies);
            brokenkey.trigger = TriggerCalls.OnDirectDamaged;
            brokenkey.itemPools = ItemPools.Shop;
            brokenkey.shopPrice = 4;
            brokenkey.namePopup = true;
            brokenkey.unlockableID = (UnlockableID)36636674;
            brokenkey.consumeTrigger = TriggerCalls.Count;

            DoubleEffectItem fruitsoflabour = new DoubleEffectItem();
            fruitsoflabour.name = "Fruits of Labour";
            Debug.Log("fruitsoflabour Initialised.");
            fruitsoflabour.flavorText = "\"Praise and Punishment.\"";
            fruitsoflabour.description = "Upon this party member being healed, refresh this party member. Upon this party member being damaged, apply 1 stun to them.";
            fruitsoflabour.sprite = ResourceLoader.LoadSprite("FruitsOfLabour", 1, null);
            fruitsoflabour.effects = new Effect[1];
            fruitsoflabour.effects[0] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(), 1, null, Slots.Self);
            fruitsoflabour.trigger = TriggerCalls.OnHealed;
            fruitsoflabour.secondEffects = new Effect[1];
            fruitsoflabour.secondEffects[0] = new Effect(ScriptableObject.CreateInstance<ApplyStunnedEffect>(), 1, null, Slots.Self);
            fruitsoflabour.SecondTrigger = new TriggerCalls[] { TriggerCalls.OnDamaged };
            fruitsoflabour.itemPools = ItemPools.Treasure;
            fruitsoflabour.shopPrice = 0;
            fruitsoflabour.namePopup = true;
            fruitsoflabour.unlockableID = (UnlockableID)7452434;
            fruitsoflabour.consumeTrigger = TriggerCalls.Count;

            DamageToHighestEffect elixirdam = ScriptableObject.CreateInstance<DamageToHighestEffect>();
            elixirdam._infection = 1;
            elixirdam._indirect = true;

            EffectItem malelixir = new EffectItem();
            malelixir.name = "Malicious Elixir";
            Debug.Log("malelixir Initialised.");
            malelixir.flavorText = "\"Spiked.\"";
            malelixir.description = "Upon turn start, deal 1 indirect damage and apply 1 infection to 1 of the enemies and party members with the highest health.";
            malelixir.sprite = ResourceLoader.LoadSprite("MaliciousElixir", 1, null);
            malelixir.effects = new Effect[2];
            malelixir.effects[0] = new Effect(elixirdam, 0, null, allenemies);
            malelixir.effects[1] = new Effect(elixirdam, 0, null, allallies);
            malelixir.trigger = TriggerCalls.OnTurnStart;
            malelixir.itemPools = ItemPools.Shop;
            malelixir.shopPrice = 7;
            malelixir.namePopup = true;
            malelixir.unlockableID = (UnlockableID)6747987;
            malelixir.consumeTrigger = TriggerCalls.Count;

            EffectItem dismortal = new EffectItem();
            dismortal.name = "Distilled Mortality";
            Debug.Log("dismortal Initialised.");
            dismortal.flavorText = "\"Drippings of the garden.\"";
            dismortal.description = "Upon using the wrong pigment, consume 2 pigment from the pigment tray and apply 3 shield to all party members.";
            dismortal.sprite = ResourceLoader.LoadSprite("DistilledMortality", 1, null);
            dismortal.effects = new Effect[2];
            dismortal.effects[0] = new Effect(ScriptableObject.CreateInstance<ConsumeRandomManaEffect>(), 2, null, Slots.Self);
            dismortal.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 3, null, allallies);
            dismortal.trigger = TriggerCalls.OnWillReceiveCostDamage;
            dismortal.itemPools = ItemPools.Shop;
            dismortal.shopPrice = 4;
            dismortal.namePopup = true;
            dismortal.unlockableID = (UnlockableID)3563578;
            dismortal.consumeTrigger = TriggerCalls.Count;

            Targetting_ByUnit_Side allotherallies = ScriptableObject.CreateInstance<Targetting_ByUnit_Side>();
            allotherallies.getAllies = true;
            allotherallies.ignoreCastSlot = true;

            EffectItem martyrhalo = new EffectItem();
            martyrhalo.name = "Martyr's Halo";
            Debug.Log("martyrhalo Initialised.");
            martyrhalo.flavorText = "\"Crown of thorns.\"";
            martyrhalo.description = "Upon receiving any kind of damage, apply 3 shield to all allies.";
            martyrhalo.sprite = ResourceLoader.LoadSprite("MartyrsHalo", 1, null);
            martyrhalo.effects = new Effect[1];
            martyrhalo.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 3, null, allotherallies);
            martyrhalo.trigger = TriggerCalls.OnDamaged;
            martyrhalo.itemPools = ItemPools.Treasure;
            martyrhalo.shopPrice = 0;
            martyrhalo.namePopup = true;
            martyrhalo.unlockableID = (UnlockableID)6472355;
            martyrhalo.consumeTrigger = TriggerCalls.Count;

            PreviousEffectCondition succeeded = ScriptableObject.CreateInstance<PreviousEffectCondition>();
            succeeded.wasSuccessful = true;

            EffectItem tinywhiskey = new EffectItem();
            tinywhiskey.name = "Tiny Whiskey";
            Debug.Log("tinywhiskey Initialised.");
            tinywhiskey.flavorText = "\"Hiccup.\"";
            tinywhiskey.description = "At the end of each turn, consume 1 random pigment and perform a random ability. If no pigment is consumed, no ability is performed.";
            tinywhiskey.sprite = ResourceLoader.LoadSprite("TinyWhiskey", 1, null);
            tinywhiskey.effects = new Effect[2];
            tinywhiskey.effects[0] = new Effect(ScriptableObject.CreateInstance<ConsumeRandomManaEffect>(), 1, null, Slots.Self);
            tinywhiskey.effects[1] = new Effect(ScriptableObject.CreateInstance<PerformRandomAbilityFromCharacterEffect>(), 1, null, Slots.Self);
            tinywhiskey.trigger = TriggerCalls.OnTurnFinished;
            tinywhiskey.itemPools = ItemPools.Shop;
            tinywhiskey.shopPrice = 6;
            tinywhiskey.namePopup = true;
            tinywhiskey.unlockableID = (UnlockableID)351577;
            tinywhiskey.consumeTrigger = TriggerCalls.Count;

            PerformEffectPassiveAbility grayess = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();

            grayess._passiveName = "Gray Essence";
            Debug.Log("grayess Initialised.");
            grayess.passiveIcon = ResourceLoader.LoadSprite("GrayEssenceIcon");
            grayess.type = (PassiveAbilityTypes)38788;
            grayess._enemyDescription = "This shouldn't be on an enemy.";
            grayess._characterDescription = "Allows lucky pigment to be toggled to Gray.";

            grayess.doesPassiveTriggerInformationPanel = false;

            LuckyBlueColorSetEffect Grayes = ScriptableObject.CreateInstance<LuckyBlueColorSetEffect>();
            Grayes._luckyColor = Pigments.Gray;

            grayess.effects = BrutalAPI.ExtensionMethods.ToEffectInfoArray(new Effect[1] { new Effect(Grayes, 1, null, Slots.Self) });
            grayess._triggerOn = new TriggerCalls[1] { TriggerCalls.OnCombatStart };

            EffectItem secondsmoke = new EffectItem();
            secondsmoke.name = "Second-Hand Smoke";
            Debug.Log("secondsmoke Initialised.");
            secondsmoke.flavorText = "\"Coughing in harmony.\"";
            secondsmoke.description = "Adds Gray Essence to this party member as a passive. Essence allows lucky pigment to be toggled to colours other than just blue.";
            secondsmoke.sprite = ResourceLoader.LoadSprite("SecondHandSmoke", 1, null);
            secondsmoke.effects = new Effect[0];
            secondsmoke.trigger = TriggerCalls.OnCombatStart;
            secondsmoke.itemPools = ItemPools.Shop;
            secondsmoke.shopPrice = 9;
            secondsmoke.namePopup = true;
            secondsmoke.unlockableID = (UnlockableID)3484389;
            secondsmoke.consumeTrigger = TriggerCalls.Count;
            secondsmoke.equippedModifiers = new WearableStaticModifierSetterSO[1];
            secondsmoke.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)secondsmoke.equippedModifiers[0])._extraPassiveAbility = grayess;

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

            PerformEffectPassiveAbility Countdown = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            Countdown._passiveName = "Countdown";
            Countdown.passiveIcon = ResourceLoader.LoadSprite("CountdownIcon", 1, null);
            Countdown.type = (PassiveAbilityTypes)764689;
            Countdown._enemyDescription = "This Shouldn't Have Happened";
            Countdown._characterDescription = "This party member's countdown increases by 1 at the start of each turn. If this party member's Countdown reaches 10, they will instantly die.";
            Countdown.specialStoredValue = (UnitStoredValueNames)39847;
            Countdown.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(countdownup, 1, null, Slots.Self, null),
                new Effect(countdeath, 1, null, Slots.Self, countcheck),
            });
            Countdown._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnTurnStart
            };

            DamageEffect dambyprev = ScriptableObject.CreateInstance<DamageEffect>();
            dambyprev._usePreviousExitValue = true;

            EffectItem improbabilitydrive = new EffectItem();
            improbabilitydrive.name = "Improbability Drive";
            Debug.Log("instabilitydevice Initialised.");
            improbabilitydrive.flavorText = "\"HAAAAAAAAAANK!\"";
            improbabilitydrive.description = "Adds 'Countdown' to this party member as a passive. At the end of each turn, There is a 30 % chance that damage equal to double this party member's countdown will be dealt to the opposing enemy.";
            improbabilitydrive.sprite = ResourceLoader.LoadSprite("ImprobabilityDrive", 1, null);
            improbabilitydrive.effects = new Effect[2];
            improbabilitydrive.effects[0] = new Effect(countdowncheck, 1, null, Slots.Self, null);
            improbabilitydrive.effects[1] = new Effect(dambyprev, 2, null, Slots.Front, Conditions.Chance(30));
            improbabilitydrive.trigger = TriggerCalls.OnTurnFinished;
            improbabilitydrive.itemPools = ItemPools.Treasure;
            improbabilitydrive.shopPrice = 9;
            improbabilitydrive.namePopup = true;
            improbabilitydrive.unlockableID = (UnlockableID)8753977;
            improbabilitydrive.consumeTrigger = TriggerCalls.Count;
            improbabilitydrive.equippedModifiers = new WearableStaticModifierSetterSO[1];
            improbabilitydrive.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)improbabilitydrive.equippedModifiers[0])._extraPassiveAbility = Countdown;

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
            pristinePassive.type = (PassiveAbilityTypes)18736;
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

            EffectItem essentialoils = new EffectItem();
            Debug.Log("essentialoils Initialised.");
            essentialoils.name = "Essential Oils";
            essentialoils.flavorText = "\"No, it's not that. Grow up.\"";
            essentialoils.description = "Adds 'Pristine' to this party member as a passive. Decrease this party member's maximum health by 6.";
            essentialoils.sprite = ResourceLoader.LoadSprite("EssentialOils", 1, null);
            essentialoils.itemPools = ItemPools.Treasure;
            essentialoils.effects = new Effect[0];
            essentialoils.shopPrice = 3;
            essentialoils.namePopup = false;
            essentialoils.unlockableID = (UnlockableID)4873699;
            essentialoils.consumeTrigger = TriggerCalls.Count;
            essentialoils.consumedOnUse = false;
            essentialoils.equippedModifiers = new WearableStaticModifierSetterSO[2];
            essentialoils.equippedModifiers[0] = ScriptableObject.CreateInstance<MaxHealthChange_Wearable_SMS>();
            ((MaxHealthChange_Wearable_SMS)essentialoils.equippedModifiers[0]).maxHealthChange = -6;
            essentialoils.equippedModifiers[1] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)essentialoils.equippedModifiers[1])._extraPassiveAbility = pristinePassive;

            MultiplyPercentDamageItem burntbandages = new MultiplyPercentDamageItem();
            burntbandages.name = "Burnt Bandages";
            Debug.Log("burntbandages Initialised.");
            burntbandages.flavorText = "\"Failed Effort.\"";
            burntbandages.description = "At the start of each turn, apply 2 oil-slicked to this party member and apply 2 fire to this party member's current position. This party member does 50% more damage than they otherwise would have.";
            burntbandages.sprite = ResourceLoader.LoadSprite("BurntBandages", 1, null);
            burntbandages.secondEffects = new Effect[2];
            burntbandages.secondEffects[0] = new Effect(ScriptableObject.CreateInstance<ApplyOilSlickedEffect>(), 2, null, Slots.Self);
            burntbandages.secondEffects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 2, null, Slots.Self);
            burntbandages.SecondTrigger = new TriggerCalls[] { TriggerCalls.OnTurnStart };
            burntbandages.trigger = TriggerCalls.OnWillApplyDamage;
            burntbandages.itemPools = ItemPools.Shop;
            burntbandages.shopPrice = 7;
            burntbandages.useDealt = true;
            burntbandages._percentageToModify = 50;
            burntbandages.namePopup = true;
            burntbandages.unlockableID = (UnlockableID)357247422;
            burntbandages.consumeTrigger = TriggerCalls.Count;

            EffectItem pinkslip = new EffectItem();
            pinkslip.name = "Pink Slip";
            Debug.Log("pinkslip Initialised.");
            pinkslip.flavorText = "\"Permenant Vacation\"";
            pinkslip.description = "At the start of combat, fully heal this party member. If this party member is healed, they will flee from combat.This item is destroyed upon activation.";
            pinkslip.sprite = ResourceLoader.LoadSprite("PinkSlip", 1, null);
            pinkslip.effects = new Effect[2];
            pinkslip.effects[0] = new Effect(ScriptableObject.CreateInstance<FullHealEffect>(), 1, null, Slots.Self);
            pinkslip.effects[1] = new Effect(ScriptableObject.CreateInstance<FleeTargetEffect>(), 1, null, Slots.Self);
            pinkslip.trigger = TriggerCalls.OnCombatStart;
            pinkslip.itemPools = ItemPools.Shop;
            pinkslip.shopPrice = 0;
            pinkslip.namePopup = true;
            pinkslip.unlockableID = (UnlockableID)7362664;
            pinkslip.consumeTrigger = TriggerCalls.OnFleeting;

            ConsumeAllColorManaEffect oilcon = ScriptableObject.CreateInstance<ConsumeAllColorManaEffect>();
            oilcon._consumeMana = sinnersSymphony.Oil;

            PreviousEffectCondition prevsucc = ScriptableObject.CreateInstance<PreviousEffectCondition>();
            prevsucc.wasSuccessful = true;

            PreviousEffectCondition prevfail = ScriptableObject.CreateInstance<PreviousEffectCondition>();
            prevfail.wasSuccessful = false;

            DoubleEffectItem blackstomach = new DoubleEffectItem();
            blackstomach.name = "Black Stomach";
            Debug.Log("pinkslip Initialised.");
            blackstomach.flavorText = "\"Are you gonna finish that?\"";
            blackstomach.description = "At the start of each turn, produce 1 oil pigment. At the end of each turn, there is a 40% chance to consume all oil pigment from the pigment tray. If this is successful, heal this party member 3 health.";
            blackstomach.sprite = ResourceLoader.LoadSprite("BlackStomach", 1, null);
            blackstomach.effects = new Effect[1];
            blackstomach.effects[0] = new Effect(oilmake, 1, null, Slots.Self);
            blackstomach.secondEffects = new Effect[2];
            blackstomach.secondEffects[0] = new Effect(oilcon, 1, null, Slots.Self, Conditions.Chance(40));
            blackstomach.secondEffects[1] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 3, null, Slots.Self, prevsucc);
            blackstomach.trigger = TriggerCalls.OnTurnStart;
            blackstomach.SecondTrigger = new TriggerCalls[] { TriggerCalls.OnTurnFinished };
            blackstomach.itemPools = ItemPools.Shop;
            blackstomach.shopPrice = 4;
            blackstomach.namePopup = true;
            blackstomach.unlockableID = (UnlockableID)8463894;
            blackstomach.consumeTrigger = TriggerCalls.Count;

            MultiplyPercentDamageItem safescissors = new MultiplyPercentDamageItem();
            safescissors.name = "Safety Scissors";
            Debug.Log("safescissors Initialised.");
            safescissors.flavorText = "\"Hold at the blades.\"";
            safescissors.description = "At the end of each turn, apply 1 scar to this party member. This party member does 50% more damage than they otherwise would have.";
            safescissors.sprite = ResourceLoader.LoadSprite("SafetyScissors", 1, null);
            safescissors.secondEffects = new Effect[1];
            safescissors.secondEffects[0] = new Effect(ScriptableObject.CreateInstance<ApplyScarsEffect>(), 1, null, Slots.Self);
            safescissors.SecondTrigger = new TriggerCalls[] { TriggerCalls.OnTurnFinished };
            safescissors.trigger = TriggerCalls.OnWillApplyDamage;
            safescissors.itemPools = ItemPools.Shop;
            safescissors.shopPrice = 7;
            safescissors.useDealt = true;
            safescissors._percentageToModify = 50;
            safescissors.namePopup = true;
            safescissors.unlockableID = (UnlockableID)8472577;
            safescissors.consumeTrigger = TriggerCalls.Count;

            SpawnEucliEffect spawnBounce = ScriptableObject.CreateInstance<SpawnEucliEffect>();
            spawnBounce._isBounce = true;
            spawnBounce._isTM = true;
            spawnBounce._isChild = false;
            spawnBounce._permanentSpawn = false;

            EffectItem bounceJersey = new EffectItem();
            bounceJersey.name = "Bounce's Jersey";
            Debug.Log("bounceJersey Initialised.");
            bounceJersey.flavorText = "\"Ballin.\"";
            bounceJersey.description = "At the start of combat, this party member flees and is replaced with Bounce.";
            bounceJersey.sprite = ResourceLoader.LoadSprite("BouncesJersey", 1, null);
            bounceJersey.effects = new Effect[2];
            bounceJersey.effects[0] = new Effect(ScriptableObject.CreateInstance<FleeTargetEffect>(), 1, null, Slots.Self);
            bounceJersey.effects[1] = new Effect(spawnBounce, 1, null, Slots.Self);
            bounceJersey.trigger = TriggerCalls.OnCombatStart;
            bounceJersey.itemPools = ItemPools.Treasure;
            bounceJersey.shopPrice = 0;
            bounceJersey.namePopup = true;
            bounceJersey.unlockableID = (UnlockableID)225378;
            bounceJersey.consumeTrigger = TriggerCalls.Count;

            EffectItem botchedPHD = new EffectItem();
            botchedPHD.name = "Botched PHD";
            Debug.Log("botchedPHD Initialised.");
            botchedPHD.flavorText = "\"You have Phud?\"";
            botchedPHD.description = "Replaces this party member's \"Slap\" with \"Malpractice\".";
            botchedPHD.sprite = ResourceLoader.LoadSprite("BotchedPHD", 1, null);
            botchedPHD.effects = new Effect[0];
            botchedPHD.trigger = TriggerCalls.OnCombatStart;
            botchedPHD.itemPools = ItemPools.Shop;
            botchedPHD.shopPrice = 8;
            botchedPHD.namePopup = true;
            botchedPHD.unlockableID = (UnlockableID)53766612;
            botchedPHD.consumeTrigger = TriggerCalls.Count;
            Ability malpractice = new Ability();
            malpractice.name = "Malpractice";
            malpractice.description = "Apply 1 Frail to the Opposing enemy.";
            malpractice.cost = new ManaColorSO[3] { Pigments.Red, Pigments.Blue, Pigments.Blue };
            malpractice.sprite = ResourceLoader.LoadSprite("MalpracticeIcon", 1, null);
            malpractice.effects = new Effect[]
            {
                new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(), 1, IntentType.Status_Frail, Slots.Front, null),
            };
            malpractice.visuals = LoadedAssetsHandler.GetCharacterAbility("Malpractice_1_A").visuals;
            malpractice.animationTarget = Slots.Front;
            botchedPHD.equippedModifiers = new WearableStaticModifierSetterSO[1];
            botchedPHD.equippedModifiers[0] = ScriptableObject.CreateInstance<BasicAbilityChange_Wearable_SMS>();
            ((BasicAbilityChange_Wearable_SMS)botchedPHD.equippedModifiers[0])._basicAbility = malpractice.CharacterAbility();

            GenerateColorManaEffect greenprod = ScriptableObject.CreateInstance<GenerateColorManaEffect>();
            greenprod.mana = Pigments.Green;

            EffectItem sludgewich = new EffectItem();
            sludgewich.name = "Sludgewich";
            Debug.Log("sludgewich Initialised.");
            sludgewich.flavorText = "\"Melts in your mouth.\"";
            sludgewich.description = "At the start of combat, produce 3 green pigment and heal this party member for 10 health. This item is destroyed upon activation.";
            sludgewich.sprite = ResourceLoader.LoadSprite("Sludgewich", 1, null);
            sludgewich.effects = new Effect[2];
            sludgewich.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 10, null, Slots.Self);
            sludgewich.effects[1] = new Effect(greenprod, 3, null, Slots.Self);
            sludgewich.trigger = TriggerCalls.OnCombatStart;
            sludgewich.itemPools = ItemPools.Treasure;
            sludgewich.shopPrice = 0;
            sludgewich.namePopup = true;
            sludgewich.unlockableID = (UnlockableID)846638;
            sludgewich.consumeTrigger = TriggerCalls.OnTurnStart;

            EffectItem whitecandle = new EffectItem();
            whitecandle.name = "White Candle";
            Debug.Log("whitecandle Initialised.");
            whitecandle.flavorText = "\"Light of Hope.\"";
            whitecandle.description = "Upon killing an enemy, bless this party member.";
            whitecandle.sprite = ResourceLoader.LoadSprite("WhiteCandle", 1, null);
            whitecandle.effects = new Effect[1];
            whitecandle.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyBlessEffect>(), 1, null, Slots.Self);
            whitecandle.trigger = TriggerCalls.OnKill;
            whitecandle.itemPools = ItemPools.Shop;
            whitecandle.shopPrice = 5;
            whitecandle.namePopup = true;
            whitecandle.unlockableID = (UnlockableID)4725352;
            whitecandle.consumeTrigger = TriggerCalls.Count;

            SpecialGainPlayerCurrencyEffect Goldgain = ScriptableObject.CreateInstance<SpecialGainPlayerCurrencyEffect>();
            Goldgain._betweenEntyAndPrevious = true;

            SpecialGainPlayerCurrencyEffect Goldloss = ScriptableObject.CreateInstance<SpecialGainPlayerCurrencyEffect>();
            Goldloss._betweenEntyAndPrevious = true;
            Goldloss._gainForPlayer = false;

            DoubleEffectItem corpoeye = new DoubleEffectItem();
            corpoeye.name = "Eye of Corporate Insight";
            Debug.Log("corpoeye Initialised.");
            corpoeye.flavorText = "\"Melt into the ancient power of the markets.\"";
            corpoeye.description = "At the start and end of each turn, gain or lose up to 5 coins. This item is destroyed upon this party member taking damage.";
            corpoeye.sprite = ResourceLoader.LoadSprite("EyeOfCorporateInsight", 1, null);
            corpoeye.effects = new Effect[4];
            corpoeye.effects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 1, null, Slots.Self);
            corpoeye.effects[1] = new Effect(Goldgain, 5, null, Slots.Self, Conditions.Chance(50));
            corpoeye.effects[2] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 1, null, Slots.Self, prevfail);
            corpoeye.effects[3] = new Effect(Goldloss, 5, null, Slots.Self, prevsucc);
            corpoeye.secondEffects = new Effect[4];
            corpoeye.secondEffects[0] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 1, null, Slots.Self);
            corpoeye.secondEffects[1] = new Effect(Goldgain, 5, null, Slots.Self, Conditions.Chance(50));
            corpoeye.secondEffects[2] = new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 1, null, Slots.Self, prevfail);
            corpoeye.secondEffects[3] = new Effect(Goldloss, 5, null, Slots.Self, prevsucc);
            corpoeye.trigger = TriggerCalls.OnTurnStart;
            corpoeye.SecondTrigger = new TriggerCalls[] { TriggerCalls.OnTurnFinished };
            corpoeye.itemPools = ItemPools.Shop;
            corpoeye.shopPrice = 5;
            corpoeye.namePopup = true;
            corpoeye.unlockableID = (UnlockableID)53782664;
            corpoeye.consumeTrigger = TriggerCalls.OnDamaged;

            GainPlayerCurrencyEffect losemoney = ScriptableObject.CreateInstance<GainPlayerCurrencyEffect>();
            losemoney._gainForPlayer = false;

            EffectItem churchalms = new EffectItem();
            churchalms.name = "Church Alms";
            Debug.Log("churchalms Initialised.");
            churchalms.flavorText = "\"Donation for Salvation.\"";
            churchalms.description = "At the start of combat, consume 5 coins and bless all party members. If no coins are consumed, no blessings are given.";
            churchalms.sprite = ResourceLoader.LoadSprite("ChurchAlms", 1, null);
            churchalms.effects = new Effect[2];
            churchalms.effects[0] = new Effect(losemoney, 5, null, Slots.Self);
            churchalms.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyBlessEffect>(), 1, null, allallies);
            churchalms.trigger = TriggerCalls.OnCombatStart;
            churchalms.itemPools = ItemPools.Shop;
            churchalms.shopPrice = 0;
            churchalms.namePopup = true;
            churchalms.unlockableID = (UnlockableID)6273554;
            churchalms.consumeTrigger = TriggerCalls.Count;

            DoubleEffectItem rednecro = new DoubleEffectItem();
            rednecro.name = "Red Necronomicon";
            Debug.Log("rednecro Initialised.");
            rednecro.flavorText = "\"Shortlived divinity.\"";
            rednecro.description = "At the start of each turn, bless this party member. At the End of each turn there is a 20% chance to curse this party member.";
            rednecro.sprite = ResourceLoader.LoadSprite("RedNecronomicon", 1, null);
            rednecro.effects = new Effect[1];
            rednecro.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyBlessEffect>(), 1, null, Slots.Self);
            rednecro.trigger = TriggerCalls.OnCombatStart;
            rednecro.secondEffects = new Effect[1];
            rednecro.secondEffects[0] = new Effect(ScriptableObject.CreateInstance<ApplyCursedEffect>(), 1, null, Slots.Self, Conditions.Chance(20));
            rednecro.SecondTrigger = new TriggerCalls[] { TriggerCalls.OnTurnFinished };
            rednecro.itemPools = ItemPools.Treasure;
            rednecro.shopPrice = 0;
            rednecro.namePopup = true;
            rednecro.unlockableID = (UnlockableID)347694;
            rednecro.consumeTrigger = TriggerCalls.Count;

            GenerateColorManaEffect yelprod = ScriptableObject.CreateInstance<GenerateColorManaEffect>();
            yelprod.mana = Pigments.Yellow;

            RandomizeAllColorPigmentEffect greyran = ScriptableObject.CreateInstance<RandomizeAllColorPigmentEffect>();
            greyran._colorToRandomize = Pigments.Yellow;
            greyran._manaRandomOptions = new ManaColorSO[1] { Pigments.Gray };

            EffectItem soymilk = new EffectItem();
            soymilk.name = "Soy Milk";
            Debug.Log("soymilk Initialised.");
            soymilk.flavorText = "\"Based Greyjak!\"";
            soymilk.description = "Upon combat start, produce 3 yellow pigment and turn 3 yellow pigment grey.";
            soymilk.sprite = ResourceLoader.LoadSprite("SoyMilk", 1, null);
            soymilk.effects = new Effect[2];
            soymilk.effects[0] = new Effect(yelprod, 3, null, Slots.Self);
            soymilk.effects[1] = new Effect(greyran, 3, null, Slots.Self);
            soymilk.trigger = TriggerCalls.OnCombatStart;
            soymilk.itemPools = ItemPools.Shop;
            soymilk.shopPrice = 7;
            soymilk.namePopup = true;
            soymilk.unlockableID = (UnlockableID)5795647;
            soymilk.consumeTrigger = TriggerCalls.Count;

            PlaySoundEffect hackblood = ScriptableObject.CreateInstance<PlaySoundEffect>();
            hackblood._soundPath = "event:/HackbloodCharge";
            hackblood._waitTime = 2.8f;

            PlaySoundEffect awesome = ScriptableObject.CreateInstance<PlaySoundEffect>();
            awesome._soundPath = "event:/ImAwesome";
            awesome._waitTime = 2.2f;

            AttackVisualsSO sbladeanim = ScriptableObject.CreateInstance<AttackVisualsSO>();
            sbladeanim.audioReference = "event:/SbladeSlice";
            sbladeanim.isAnimationFullScreen = false;
            sbladeanim.animation = sinnersSymphony.assetBundle.LoadAsset<AnimationClip>("Assets/Animations/SbladeAnim.anim");

            AnimationVisualsEffect playsbladeanim = ScriptableObject.CreateInstance<AnimationVisualsEffect>();
            playsbladeanim._animationTarget = Slots.Front;
            playsbladeanim._visuals = sbladeanim;

            Ability hackbloodcharge = new Ability();
            hackbloodcharge.name = "Hackblood Charge";
            hackbloodcharge.sprite = ResourceLoader.LoadSprite("HackbloodChargeIcon");
            hackbloodcharge.description = "Deal 0 Damage to the opposing enemy. 6% chance to deal 50 damage to the opposing enemy.";
            hackbloodcharge.cost = new ManaColorSO[2] { Pigments.Yellow, Pigments.Green };
            hackbloodcharge.effects = new Effect[5];
            hackbloodcharge.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                0, null, Slots.Front);
            hackbloodcharge.effects[1] = new Effect(hackblood,
                1, null, Slots.Front, Conditions.Chance(6));
            hackbloodcharge.effects[2] = new Effect(playsbladeanim,
                1, null, Slots.Front, prevsucc);
            hackbloodcharge.effects[3] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(),
                50, IntentType.Damage_Death, Slots.Front, prevsucc);
            hackbloodcharge.effects[4] = new Effect(awesome,
                1, null, Slots.Front, prevsucc);

            EffectItem sblade = new EffectItem();
            Debug.Log("sblade Initialised.");
            sblade.name = "S-Blade";
            sblade.flavorText = "\"I'm Awesome...\"";
            sblade.description = "Gives this party member 'Hackblood Charge' as an additional ability, the most powerful ability in the game.";
            sblade.sprite = ResourceLoader.LoadSprite("SBlade", 1, null);
            sblade.effects = new Effect[0];
            sblade.trigger = TriggerCalls.OnDidApplyDamage;
            sblade.itemPools = ItemPools.Shop;
            sblade.shopPrice = -1;
            sblade.namePopup = true;
            sblade.unlockableID = (UnlockableID)507433;
            sblade.consumeTrigger = TriggerCalls.Count;
            sblade.consumedOnUse = false;
            sblade.equippedModifiers = new WearableStaticModifierSetterSO[1];
            sblade.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraAbility_Wearable_SMS>();
            ((ExtraAbility_Wearable_SMS)sblade.equippedModifiers[0])._extraAbility = hackbloodcharge.CharacterAbility();

            TargetStoredValueChangeEffect targetStoredValueChangeEffect = ScriptableObject.CreateInstance<TargetStoredValueChangeEffect>();
            targetStoredValueChangeEffect._minimumValue = 0;
            targetStoredValueChangeEffect._valueName = UnitStoredValueNames.ParasiteCurrentHealthPA;
            targetStoredValueChangeEffect._increase = true;

            AddPassiveEffect addparasite = ScriptableObject.CreateInstance<AddPassiveEffect>();
            addparasite._passiveToAdd = Passives.Parasitism;

            CheckHasUnitEffect checkuniteffect = ScriptableObject.CreateInstance<CheckHasUnitEffect>();

            EffectItem tinyliver = new EffectItem();
            tinyliver.name = "TinyLiver";
            Debug.Log("tinyliver Initialised.");
            tinyliver.flavorText = "\"Parasiteception\"";
            tinyliver.description = "At the start of combat, apply 10 Parasitism to the opposing enemy.";
            tinyliver.sprite = ResourceLoader.LoadSprite("TinyLiver", 1, null);
            tinyliver.effects = new Effect[3];
            tinyliver.effects[0] = new Effect(checkuniteffect, 1, null, Slots.Front);
            tinyliver.effects[1] = new Effect(addparasite, 1, null, Slots.Front, prevsucc);
            tinyliver.effects[2] = new Effect(targetStoredValueChangeEffect, 10, null, Slots.Front, prevsucc);
            tinyliver.trigger = TriggerCalls.OnCombatStart;
            tinyliver.itemPools = ItemPools.Treasure;
            tinyliver.shopPrice = 0;
            tinyliver.namePopup = true;
            tinyliver.unlockableID = (UnlockableID)9146949;
            tinyliver.consumeTrigger = TriggerCalls.Count;

            ImmobilePassiveAbility immobile = ScriptableObject.CreateInstance<ImmobilePassiveAbility>();
            immobile.name = "Immobile";
            immobile.passiveIcon = ResourceLoader.LoadSprite("ImmobileIcon", 1, null);
            immobile.type = (PassiveAbilityTypes)583573;
            immobile._enemyDescription = "This enemy is completely immobile and thus cannot move on their own.";
            immobile._characterDescription = "This party member is completely immobile and thus cannot move on their own.";
            immobile._triggerOn = new TriggerCalls[1] { TriggerCalls.CanSwap };
            immobile.doesPassiveTriggerInformationPanel = true;
            immobile._passiveName = "Immobile";

            EffectItem brainbullet = new EffectItem();
            brainbullet.name = "Brain Bullet";
            Debug.Log("brainbullet Initialised.");
            brainbullet.flavorText = "\"Straight from the Cranium\"";
            brainbullet.description = "Upon performing an ability, there is a 1/6 chance to deal 6 damage to this party member. If no damage is dealt, refresh this party member.";
            brainbullet.sprite = ResourceLoader.LoadSprite("BrainBullet", 1, null);
            brainbullet.effects = new Effect[2];
            brainbullet.effects[0] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 6, null, Slots.Self, Conditions.Chance(16));
            brainbullet.effects[1] = new Effect(ScriptableObject.CreateInstance<RefreshAbilityUseEffect>(), 1, null, Slots.Self, prevfail);
            brainbullet.trigger = TriggerCalls.OnAbilityUsed;
            brainbullet.itemPools = ItemPools.Treasure;
            brainbullet.shopPrice = 0;
            brainbullet.namePopup = true;
            brainbullet.unlockableID = (UnlockableID)4738716;
            brainbullet.consumeTrigger = TriggerCalls.Count;

            MultiplyPercentDamageItem latexlungs = new MultiplyPercentDamageItem();
            latexlungs.name = "Latex Lungs";
            Debug.Log("latexlungs Initialised.");
            latexlungs.flavorText = "\"Passion of Air\"";
            latexlungs.description = "This party member will flee at the end of the first turn of combat and now does 100% more damage than they otherwise would have.";
            latexlungs.sprite = ResourceLoader.LoadSprite("LatexLungs", 1, null);
            latexlungs.secondEffects = new Effect[1];
            latexlungs.secondEffects[0] = new Effect(ScriptableObject.CreateInstance<FleeTargetEffect>(), 1, null, Slots.Self);
            latexlungs.trigger = TriggerCalls.OnWillApplyDamage;
            latexlungs.SecondTrigger = new TriggerCalls[] { TriggerCalls.OnTurnFinished };
            latexlungs.useDealt = true;
            latexlungs._percentageToModify = 100;
            latexlungs.itemPools = ItemPools.Treasure;
            latexlungs.shopPrice = 0;
            latexlungs.secondPopUp = true;
            latexlungs.unlockableID = (UnlockableID)746263422;
            latexlungs.consumeTrigger = TriggerCalls.Count;

            ChangeMaxHealthEffect healthup = ScriptableObject.CreateInstance<ChangeMaxHealthEffect>();
            healthup._increase = true;

            EffectItem organicstitch = new EffectItem();
            organicstitch.name = "Organic Stitching";
            Debug.Log("organicstitch Initialised.");
            organicstitch.flavorText = "\"It's wriggling.\"";
            organicstitch.description = "At the start of each turn, increase this party member's maximum health by 1 and heal them 1 health. This item has a 2 % chance to be destroyed upon activation.";
            organicstitch.sprite = ResourceLoader.LoadSprite("OrganicStitching", 1, null);
            organicstitch.effects = new Effect[2];
            organicstitch.effects[0] = new Effect(healthup, 1, null, Slots.Self);
            organicstitch.effects[1] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 1, null, Slots.Self);
            organicstitch.trigger = TriggerCalls.OnTurnStart;
            organicstitch.itemPools = ItemPools.Shop;
            organicstitch.shopPrice = 10;
            organicstitch.namePopup = true;
            organicstitch.unlockableID = (UnlockableID)438473477;
            organicstitch.consumeTrigger = TriggerCalls.Count;
            organicstitch.consumeConditions = new EffectorConditionSO[]
            {
                ScriptableObject.CreateInstance<PercentageEffectorCondition>()
            };
            ((PercentageEffectorCondition)organicstitch.consumeConditions[0]).triggerPercentage = 2;

            CheckIsThereOverflowEffectorCondition isoverflow = ScriptableObject.CreateInstance<CheckIsThereOverflowEffectorCondition>();
            isoverflow._isOver = true;
            isoverflow._overflowAmount = 0;

            EffectItem severedtongue = new EffectItem();
            severedtongue.name = "Severed Tongue";
            Debug.Log("severedtongue Initialised.");
            severedtongue.flavorText = "\"Suck it down.\"";
            severedtongue.description = "At the end of each turn, if there is overflow pigment, consume all pigment from the pigment tray and apply 10 shield to this party member's current position. This item is destroyed upon activation.";
            severedtongue.sprite = ResourceLoader.LoadSprite("Severed Tongue", 1, null);
            severedtongue.effects = new Effect[2];
            severedtongue.effects[0] = new Effect(ScriptableObject.CreateInstance<ConsumeRandomManaEffect>(), 10, null, Slots.Self);
            severedtongue.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 10, null, Slots.Self);
            severedtongue.trigger = TriggerCalls.OnTurnFinished;
            severedtongue.immediate = true;
            severedtongue.itemPools = ItemPools.Treasure;
            severedtongue.shopPrice = 0;
            severedtongue.namePopup = true;
            severedtongue.triggerConditions = new EffectorConditionSO[1] { isoverflow };
            severedtongue.unlockableID = (UnlockableID)13551314;
            severedtongue.consumedOnUse = true;
            severedtongue.consumeTrigger = TriggerCalls.Count;

            EffectItem mysterypill = new EffectItem();
            mysterypill.name = "Mystery Pill";
            Debug.Log("mysterypill Initialised.");
            mysterypill.flavorText = "\"Something's wrong...\"";
            mysterypill.description = "At the start of combat, a myriad of effects will have a chance to take place.";
            mysterypill.sprite = ResourceLoader.LoadSprite("MysteryPill", 1, null);
            mysterypill.effects = new Effect[10];
            mysterypill.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(), 2, null, Slots.Self, Conditions.Chance(30));
            mysterypill.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFocusedEffect>(), 1, null, Slots.Self, Conditions.Chance(30));
            mysterypill.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplySpotlightEffect>(), 1, null, Slots.Self, Conditions.Chance(30));
            mysterypill.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(), 3, null, Slots.Self, Conditions.Chance(30));
            mysterypill.effects[4] = new Effect(ScriptableObject.CreateInstance<ApplyShieldSlotEffect>(), 5, null, Slots.Self, Conditions.Chance(30));
            mysterypill.effects[5] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(), 1, null, Slots.Self, Conditions.Chance(30));
            mysterypill.effects[6] = new Effect(ScriptableObject.CreateInstance<ApplyBlessEffect>(), 1, null, Slots.Self, Conditions.Chance(30));
            mysterypill.effects[7] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 2, null, Slots.Self, Conditions.Chance(30));
            mysterypill.effects[8] = new Effect(ScriptableObject.CreateInstance<DamageEffect>(), 5, null, Slots.Self, Conditions.Chance(30));
            mysterypill.effects[9] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 5, null, Slots.Self, Conditions.Chance(30));
            mysterypill.trigger = TriggerCalls.OnCombatStart;
            mysterypill.itemPools = ItemPools.Shop;
            mysterypill.shopPrice = 5;
            mysterypill.namePopup = true;
            mysterypill.unlockableID = (UnlockableID)53212311;
            mysterypill.consumeTrigger = TriggerCalls.Count;

            EffectItem nosmoke = new EffectItem();
            nosmoke.name = "No Smoking";
            Debug.Log("nosmoke Initialised.");
            nosmoke.flavorText = "\"Again but Better.\"";
            nosmoke.description = "Upon killing an enemy, apply 1 infection to every enemy and this party member.";
            nosmoke.sprite = ResourceLoader.LoadSprite("NoSmoking", 1, null);
            nosmoke.effects = new Effect[2];
            nosmoke.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(), 1, null, Slots.Self);
            nosmoke.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyInfectionEffect>(), 1, null, allenemies);
            nosmoke.trigger = TriggerCalls.OnKill;
            nosmoke.itemPools = ItemPools.Treasure;
            nosmoke.shopPrice = 0;
            nosmoke.namePopup = true;
            nosmoke.unlockableID = (UnlockableID)13424353;
            nosmoke.consumeTrigger = TriggerCalls.Count;

            IsMainCharacterEffectorCondition notnowak = ScriptableObject.CreateInstance<IsMainCharacterEffectorCondition>();

            EffectItem bustedengine = new EffectItem();
            bustedengine.name = "Busted Engine";
            Debug.Log("bustedengine Initialised.");
            bustedengine.flavorText = "\"Joyride.\"";
            bustedengine.description = "At the start of combat, this party member will blow up. This item does not activate when equipped by Nowak.";
            bustedengine.sprite = ResourceLoader.LoadSprite("BustedEngine", 1, null);
            bustedengine.effects = new Effect[5];
            bustedengine.effects[0] = new Effect(ScriptableObject.CreateInstance<FireDamageEffect>(), 50, null, Slots.Front);
            bustedengine.effects[1] = new Effect(ScriptableObject.CreateInstance<FireDamageEffect>(), 5, null, Slots.Sides);
            bustedengine.effects[2] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 3, null, Slots.Front);
            bustedengine.effects[3] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, null, Slots.Sides);
            bustedengine.effects[4] = new Effect(ScriptableObject.CreateInstance<DirectDeathEffect>(), 1, null, Slots.Self);
            bustedengine.trigger = TriggerCalls.OnCombatStart;
            bustedengine.itemPools = ItemPools.Shop;
            bustedengine.shopPrice = 0;
            bustedengine.namePopup = true;
            bustedengine.triggerConditions = new EffectorConditionSO[1] { notnowak };
            bustedengine.unlockableID = (UnlockableID)319746255;
            bustedengine.consumeTrigger = TriggerCalls.Count;

            EffectItem otherhand = new EffectItem();
            otherhand.name = "The Other Hand";
            Debug.Log("otherhand Initialised.");
            otherhand.flavorText = "\"So that's where it went.\"";
            otherhand.description = "Replaces this party member's slap ability with \"Bap\". A generally harmless ability that pushes enemies out the way.";
            otherhand.sprite = ResourceLoader.LoadSprite("TheOtherHand", 1, null);
            otherhand.effects = new Effect[0];
            otherhand.trigger = TriggerCalls.OnCombatStart;
            otherhand.itemPools = ItemPools.Shop;
            otherhand.shopPrice = 4;
            otherhand.namePopup = true;
            otherhand.unlockableID = (UnlockableID)1344324353;
            otherhand.consumeTrigger = TriggerCalls.Count;
            Ability bap = new Ability();
            bap.name = "Bap";
            bap.description = "Deal 0-3 damage to the opposing enemy and move them left or right.";
            bap.cost = new ManaColorSO[1] { Pigments.Yellow };
            bap.sprite = ResourceLoader.LoadSprite("BapIcon", 1, null);
            bap.effects = new Effect[]
            {
                new Effect(ScriptableObject.CreateInstance<ExitValueSetterEffect>(), 0, null, Slots.Front, null),
                new Effect(ScriptableObject.CreateInstance<RandomDamageBetweenPreviousAndEntryEffect>(), 3, null, Slots.Front, null),
                new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, null, Slots.Front, null),
            };
            bap.visuals = LoadedAssetsHandler.GetCharacterAbility("Slap_A").visuals;
            bap.animationTarget = Slots.Front;
            otherhand.equippedModifiers = new WearableStaticModifierSetterSO[1];
            otherhand.equippedModifiers[0] = ScriptableObject.CreateInstance<BasicAbilityChange_Wearable_SMS>();
            ((BasicAbilityChange_Wearable_SMS)otherhand.equippedModifiers[0])._basicAbility = bap.CharacterAbility();

            EffectItem nerveguide = new EffectItem();
            nerveguide.name = "Nervous System Guide";
            Debug.Log("nerveguide Initialised.");
            nerveguide.flavorText = "\"Science, Bitch!\"";
            nerveguide.description = "Whenever this party member is healed, the allies to the left and right of them will be healed 3 health.";
            nerveguide.sprite = ResourceLoader.LoadSprite("NervousSystemGuide", 1, null);
            nerveguide.effects = new Effect[1];
            nerveguide.effects[0] = new Effect(ScriptableObject.CreateInstance<HealEffect>(), 3, null, Slots.Sides);
            nerveguide.trigger = TriggerCalls.OnHealed;
            nerveguide.itemPools = ItemPools.Shop;
            nerveguide.shopPrice = 8;
            nerveguide.namePopup = true;
            nerveguide.unlockableID = (UnlockableID)134134234;
            nerveguide.consumeTrigger = TriggerCalls.Count;

            GainPlayerCurrencyEffect gainmoney = ScriptableObject.CreateInstance<GainPlayerCurrencyEffect>();
            gainmoney._gainForPlayer = true;

            EffectItem masterpiece = new EffectItem();
            masterpiece.name = "The Masterpiece";
            Debug.Log("masterpiece Initialised.");
            masterpiece.flavorText = "\"Return on Investment\"";
            masterpiece.description = "Upon combat start, produce 50 coins. This item is destroyed upon activation.";
            masterpiece.sprite = ResourceLoader.LoadSprite("TheMasterpiece", 1, null);
            masterpiece.effects = new Effect[1];
            masterpiece.effects[0] = new Effect(gainmoney, 50, null, Slots.Self);
            masterpiece.trigger = TriggerCalls.OnCombatStart;
            masterpiece.consumedOnUse = true;
            masterpiece.itemPools = ItemPools.Shop;
            masterpiece.shopPrice = 25;
            masterpiece.namePopup = true;
            masterpiece.unlockableID = (UnlockableID)53627779;
            masterpiece.consumeTrigger = TriggerCalls.Count;

            CopyAndSpawnCustomCharacterAnywhereEffect spawnmord = ScriptableObject.CreateInstance<CopyAndSpawnCustomCharacterAnywhereEffect>();
            spawnmord._characterCopy = "MiniMordrake_CH";
            spawnmord._permanentSpawn = false;
            spawnmord._rank = 0;
            spawnmord._nameAddition = NameAdditionLocID.NameAdditionNone;
            spawnmord._usePreviousAsHealth = false;
            spawnmord._extraModifiers = new WearableStaticModifierSetterSO[0];

            EffectItem brokentotem = new EffectItem();
            brokentotem.name = "Broken Totem";
            Debug.Log("brokentotem Initialised.");
            brokentotem.flavorText = "\"Back to the Meat Grinder.\"";
            brokentotem.description = "Upon this party member receiving any kind of damage, spawn a mordrake clone. This party member now has 'Dying' as a passive.";
            brokentotem.sprite = ResourceLoader.LoadSprite("BrokenTotem", 1, null);
            brokentotem.effects = new Effect[1];
            brokentotem.effects[0] = new Effect(spawnmord, 1, null, Slots.Self);
            brokentotem.trigger = TriggerCalls.OnDamaged;
            brokentotem.consumedOnUse = false;
            brokentotem.itemPools = ItemPools.Extra;
            brokentotem.shopPrice = 0;
            brokentotem.namePopup = true;
            brokentotem.unlockableID = (UnlockableID)463655363;
            brokentotem.consumeTrigger = TriggerCalls.Count;
            brokentotem.equippedModifiers = new WearableStaticModifierSetterSO[1];
            brokentotem.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)brokentotem.equippedModifiers[0])._extraPassiveAbility = Passives.Dying;
            brokentotem.AddItem();

            ExtraLootOptionsEffect extraLootOptionsEffect = ScriptableObject.CreateInstance<ExtraLootOptionsEffect>();
            extraLootOptionsEffect._itemName = "BrokenTotem_EW";

            EffectItem strangetotem = new EffectItem();
            strangetotem.name = "Strange Totem";
            Debug.Log("strangetotem Initialised.");
            strangetotem.flavorText = "\"Another Depth.\"";
            strangetotem.description = "Upon this party member receiving any kind of damage, Remove all status effects from and fully heal all party members and enemies. This item is destroyed upon activation?";
            strangetotem.sprite = ResourceLoader.LoadSprite("StrangeTotem", 1, null);
            strangetotem.effects = new Effect[5];
            strangetotem.effects[0] = new Effect(ScriptableObject.CreateInstance<RemoveAllStatusEffectsEffect>(), 1, null, allenemies);
            strangetotem.effects[1] = new Effect(ScriptableObject.CreateInstance<RemoveAllStatusEffectsEffect>(), 1, null, allallies);
            strangetotem.effects[2] = new Effect(ScriptableObject.CreateInstance<FullHealEffect>(), 1, null, allenemies);
            strangetotem.effects[3] = new Effect(ScriptableObject.CreateInstance<FullHealEffect>(), 1, null, allallies);
            strangetotem.effects[4] = new Effect(extraLootOptionsEffect, 1, null, Slots.Self);
            strangetotem.trigger = TriggerCalls.OnDamaged;
            strangetotem.consumedOnUse = true;
            strangetotem.itemPools = ItemPools.Treasure;
            strangetotem.shopPrice = 0;
            strangetotem.namePopup = true;
            strangetotem.unlockableID = (UnlockableID)463655365;
            strangetotem.consumeTrigger = TriggerCalls.Count;

            EffectItem exppathogen = new EffectItem();
            exppathogen.name = "Experimental Pathogen";
            Debug.Log("exppathogen Initialised.");
            exppathogen.flavorText = "\"Outbreak.\"";
            exppathogen.description = "At the start of combat, add infestation as a passive to all party members and enemies.";
            exppathogen.sprite = ResourceLoader.LoadSprite("ExperimentalPathogen", 1, null);
            exppathogen.effects = new Effect[2];
            exppathogen.effects[0] = new Effect(ScriptableObject.CreateInstance<IncreaseInfestation>(), 1, null, allallies);
            exppathogen.effects[1] = new Effect(ScriptableObject.CreateInstance<IncreaseInfestation>(), 1, null, allenemies);
            exppathogen.trigger = TriggerCalls.OnCombatStart;
            exppathogen.itemPools = ItemPools.Shop;
            exppathogen.shopPrice = 3;
            exppathogen.namePopup = true;
            exppathogen.unlockableID = (UnlockableID)754474456;
            exppathogen.consumeTrigger = TriggerCalls.Count;

            EffectItem triagonhead = new EffectItem();
            triagonhead.name = "Triagon Head";
            Debug.Log("triagonhead Initialised.");
            triagonhead.flavorText = "\"Life, Death and Transactions.\"";
            triagonhead.description = "Increase this Party Member's maximum health by 70. At the start of combat, fully heal this party member and add 'Immobile' and 'Withering' to them as a passive.";
            triagonhead.sprite = ResourceLoader.LoadSprite("TriagonHead", 1, null);
            triagonhead.effects = new Effect[1];
            triagonhead.effects[0] = new Effect(ScriptableObject.CreateInstance<FullHealEffect>(), 1, null, Slots.Self);
            triagonhead.trigger = TriggerCalls.OnCombatStart;
            triagonhead.consumedOnUse = false;
            triagonhead.itemPools = ItemPools.Treasure;
            triagonhead.shopPrice = 0;
            triagonhead.namePopup = true;
            triagonhead.unlockableID = (UnlockableID)45492452;
            triagonhead.consumeTrigger = TriggerCalls.Count;
            triagonhead.equippedModifiers = new WearableStaticModifierSetterSO[3];
            triagonhead.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)triagonhead.equippedModifiers[0])._extraPassiveAbility = immobile;
            triagonhead.equippedModifiers[1] = ScriptableObject.CreateInstance<MaxHealthChange_Wearable_SMS>();
            ((MaxHealthChange_Wearable_SMS)triagonhead.equippedModifiers[1]).maxHealthChange = 70;
            triagonhead.equippedModifiers[2] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)triagonhead.equippedModifiers[2])._extraPassiveAbility = Passives.Withering;

            EffectItem pakeshawl = new EffectItem();
            pakeshawl.name = "Pake's Shawl";
            Debug.Log("pakeshawl Initialised.");
            pakeshawl.flavorText = "\"Life, Death and Transactions.\"";
            pakeshawl.description = "At the start of each turn, apply 1 frail to the opposing enemy. This party member now has 'Enfeebled' as a passive.";
            pakeshawl.sprite = ResourceLoader.LoadSprite("PakesShawl", 1, null);
            pakeshawl.effects = new Effect[1];
            pakeshawl.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFrailEffect>(), 1, null, Slots.Front);
            pakeshawl.trigger = TriggerCalls.OnTurnStart;
            pakeshawl.consumedOnUse = false;
            pakeshawl.itemPools = ItemPools.Treasure;
            pakeshawl.shopPrice = 0;
            pakeshawl.namePopup = true;
            pakeshawl.unlockableID = (UnlockableID)634788233;
            pakeshawl.consumeTrigger = TriggerCalls.Count;
            pakeshawl.equippedModifiers = new WearableStaticModifierSetterSO[1];
            pakeshawl.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)pakeshawl.equippedModifiers[0])._extraPassiveAbility = Passives.Enfeebled;

            ChangeMaxHealthEffect healthdown = ScriptableObject.CreateInstance<ChangeMaxHealthEffect>();
            healthdown._increase = false;

            DoubleEffectItem fast4u = new DoubleEffectItem();
            fast4u.name = "2FAST4U";
            Debug.Log("fast4u Initialised.");
            fast4u.flavorText = "\"World Record Pace.\"";
            fast4u.description = "At the start of combat, apply Spotlight and Focused to this party member. At the end of each turn, reduce their maximum health by 1.";
            fast4u.sprite = ResourceLoader.LoadSprite("2Fast4U", 1, null);
            fast4u.effects = new Effect[2];
            fast4u.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplySpotlightEffect>(), 1, null, Slots.Self);
            fast4u.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFocusedEffect>(), 1, null, Slots.Self);
            fast4u.trigger = TriggerCalls.OnCombatStart;
            fast4u.secondEffects = new Effect[1];
            fast4u.secondEffects[0] = new Effect(healthdown, 1, null, Slots.Self);
            fast4u.SecondTrigger = new TriggerCalls[] { TriggerCalls.OnTurnFinished };
            fast4u.itemPools = ItemPools.Shop;
            fast4u.shopPrice = 10;
            fast4u.namePopup = true;
            fast4u.unlockableID = (UnlockableID)452300347;
            fast4u.consumeTrigger = TriggerCalls.Count;

            EffectItem tanglevein = new EffectItem();
            tanglevein.name = "Tangled Veins";
            Debug.Log("tanglevein Initialised.");
            tanglevein.flavorText = "\"Isn't that one an artery?\"";
            tanglevein.description = "Upon this party member receiving direct damage, apply 2 ruptured to this party member and all enemies. This party member now has 'Slippery' as a passive.";
            tanglevein.sprite = ResourceLoader.LoadSprite("TangledVein", 1, null);
            tanglevein.effects = new Effect[2];
            tanglevein.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(), 2, null, Slots.Self);
            tanglevein.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyRupturedEffect>(), 2, null, allenemies);
            tanglevein.trigger = TriggerCalls.OnDirectDamaged;
            tanglevein.consumedOnUse = false;
            tanglevein.itemPools = ItemPools.Shop;
            tanglevein.shopPrice = 4;
            tanglevein.namePopup = true;
            tanglevein.unlockableID = (UnlockableID)546377777;
            tanglevein.consumeTrigger = TriggerCalls.Count;
            tanglevein.equippedModifiers = new WearableStaticModifierSetterSO[1];
            tanglevein.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)tanglevein.equippedModifiers[0])._extraPassiveAbility = Passives.Slippery;

            PerformEffectPassiveAbility Spikes10 = ScriptableObject.CreateInstance<PerformEffectPassiveAbility>();
            Spikes10._passiveName = "Spikes (10)";
            Spikes10.passiveIcon = ResourceLoader.LoadSprite("SpikesIcon", 1, null);
            Spikes10.type = (PassiveAbilityTypes)764688;
            Spikes10._enemyDescription = "Upon this enemy taking direct damage, Deal ruptured damage to the opposing party member equal to this enemy's spikes.";
            Spikes10._characterDescription = "Upon this party member taking direct damage, Deal ruptured damage to the opposing enemy equal to this party member's spikes.";
            Spikes10.specialStoredValue = (UnitStoredValueNames)92847;
            Spikes10.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(spikescheck, 1, null, Slots.Self, null),
                new Effect(spikesDam, 10, null, Slots.Front),
            });
            Spikes10._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnDirectDamaged
            };

            EffectItem spikedhelmet = new EffectItem();
            Debug.Log("spikedhelmet Initialised.");
            spikedhelmet.name = "Spiked Helmet";
            spikedhelmet.flavorText = "\"Eternal Anguish.\"";
            spikedhelmet.description = "This party member now has Spikes (10) and Dying as additional passives";
            spikedhelmet.sprite = ResourceLoader.LoadSprite("SpikedHelmet", 1, null);
            spikedhelmet.effects = new Effect[0];
            spikedhelmet.trigger = TriggerCalls.OnTurnFinished;
            spikedhelmet.itemPools = ItemPools.Treasure;
            spikedhelmet.shopPrice = 0;
            spikedhelmet.namePopup = false;
            spikedhelmet.unlockableID = (UnlockableID)663578756;
            spikedhelmet.consumeTrigger = TriggerCalls.Count;
            spikedhelmet.equippedModifiers = new WearableStaticModifierSetterSO[2];
            spikedhelmet.equippedModifiers[0] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)spikedhelmet.equippedModifiers[0])._extraPassiveAbility = Passives.Dying;
            spikedhelmet.equippedModifiers[1] = ScriptableObject.CreateInstance<ExtraPassiveAbility_Wearable_SMS>();
            ((ExtraPassiveAbility_Wearable_SMS)spikedhelmet.equippedModifiers[1])._extraPassiveAbility = Spikes10;

            EffectItem illegalfireworks = new EffectItem();
            illegalfireworks.name = "Illegal Fireworks";
            Debug.Log("illegalfireworks Initialised.");
            illegalfireworks.flavorText = "\"Banned in 49 states.\"";
            illegalfireworks.description = "Upon this party member using an ability, there is a 30% chance to apply 1 fire to to this party member's current position. If this fails, apply 1 fire to the opposing enemy position.";
            illegalfireworks.sprite = ResourceLoader.LoadSprite("IllegalFireworks", 1, null);
            illegalfireworks.effects = new Effect[2];
            illegalfireworks.effects[0] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, null, Slots.Self, Conditions.Chance(30));
            illegalfireworks.effects[1] = new Effect(ScriptableObject.CreateInstance<ApplyFireSlotEffect>(), 1, null, Slots.Front, prevfail);
            illegalfireworks.trigger = TriggerCalls.OnAbilityUsed;
            illegalfireworks.itemPools = ItemPools.Shop;
            illegalfireworks.shopPrice = 6;
            illegalfireworks.namePopup = true;
            illegalfireworks.unlockableID = (UnlockableID)163022005;
            illegalfireworks.consumeTrigger = TriggerCalls.Count;

            ///dhhdh

            EffectItem judgemask = new EffectItem();
            judgemask.name = "Judge Mask";
            Debug.Log("judgemask Initialised.");
            judgemask.flavorText = "\"Hasta luego, Toad King.\"";
            judgemask.description = "Upon Moving, refresh this party member's movement. Upon moving, there is a 40% chance for this party member to produce a singular coin and flee.";
            judgemask.sprite = ResourceLoader.LoadSprite("JudgeMask", 1, null);
            judgemask.effects = new Effect[3];
            judgemask.effects[0] = new Effect(ScriptableObject.CreateInstance<RestoreSwapUseEffect>(), 1, null, Slots.Self);
            judgemask.effects[1] = new Effect(ScriptableObject.CreateInstance<GainPlayerCurrencyEffect>(), 1, null, Slots.Self, Conditions.Chance(40));
            judgemask.effects[2] = new Effect(ScriptableObject.CreateInstance<FleeTargetEffect>(), 1, null, Slots.Self, prevsucc);
            judgemask.trigger = TriggerCalls.OnSwapTo;
            judgemask.consumedOnUse = false; ;
            judgemask.itemPools = ItemPools.Treasure;
            judgemask.shopPrice = 0;
            judgemask.namePopup = true;
            judgemask.unlockableID = (UnlockableID)326000880;
            judgemask.consumeTrigger = TriggerCalls.Count;

            MultiplyPercentDamageItem margarita = new MultiplyPercentDamageItem();
            margarita.name = "Margarita";
            Debug.Log("margarita Initialised.");
            margarita.flavorText = "\"I think we made it to Margaritaville.\"";
            margarita.description = "Before performing an ability, this party member has a 15% chance to move left or right. This party member now does 20% more damage than they would otherwise.";
            margarita.sprite = ResourceLoader.LoadSprite("Margarita", 1, null);
            margarita.secondEffects = new Effect[1];
            margarita.secondEffects[0] = new Effect(ScriptableObject.CreateInstance<SwapToSidesEffect>(), 1, null, Slots.Self, Conditions.Chance(15));
            margarita.trigger = TriggerCalls.OnWillApplyDamage;
            margarita.SecondTrigger = new TriggerCalls[] { TriggerCalls.OnAbilityWillBeUsed };
            margarita.useDealt = true;
            margarita._percentageToModify = 20;
            margarita.itemPools = ItemPools.Shop;
            margarita.shopPrice = 6;
            margarita.secondPopUp = true;
            margarita.unlockableID = (UnlockableID)996636875;
            margarita.consumeTrigger = TriggerCalls.Count;

            AddPassiveEffect immobilize = ScriptableObject.CreateInstance<AddPassiveEffect>();
            immobilize._passiveToAdd = immobile;

            EffectItem beartrap = new EffectItem();
            beartrap.name = "Beartrap";
            Debug.Log("beartrap Initialised.");
            beartrap.flavorText = "\"Just move 3 steps to the right...\"";
            beartrap.description = "At the start of combat, add 'Immobile' as a passive to the opposing enemy. This item is destroyed upon use.";
            beartrap.sprite = ResourceLoader.LoadSprite("BearTrap", 1, null);
            beartrap.effects = new Effect[2];
            beartrap.effects[0] = new Effect(checkuniteffect, 1, null, Slots.Front);
            beartrap.effects[1] = new Effect(immobilize, 1, null, Slots.Front, prevsucc);
            beartrap.trigger = TriggerCalls.OnCombatStart;
            beartrap.consumedOnUse = true; ;
            beartrap.itemPools = ItemPools.Shop;
            beartrap.shopPrice = 10;
            beartrap.namePopup = true;
            beartrap.unlockableID = (UnlockableID)326585880;
            beartrap.consumeTrigger = TriggerCalls.Count;



            ///SATURN UNLOCKS BASE GAME

            FoolBossUnlockSystem.FoolItemPairs BoyleSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Boyle_CH"), (BossType)55983, brainbullet);
            BoyleSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs HansSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Hans_CH"), (BossType)55983, botchedPHD);
            HansSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs BurnoutSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Burnout_CH"), (BossType)55983, latexlungs);
            BurnoutSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs FennecSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Fennec_CH"), (BossType)55983, bluecurry);
            FennecSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs AntonSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Anton_CH"), (BossType)55983, mysteryBoomerang);
            AntonSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs SpligSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Splig_CH"), (BossType)55983, organicstitch);
            SpligSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs PearlSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Pearl_CH"), (BossType)55983, severedtongue);
            PearlSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs ThypeSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Thype_CH"), (BossType)55983, mysterypill);
            ThypeSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs GriffinSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Griffin_CH"), (BossType)55983, chompcall);
            GriffinSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs ArnoldSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Arnold_CH"), (BossType)55983, nosmoke);
            ArnoldSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs DimitriSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Dimitri_CH"), (BossType)55983, burntbandages);
            DimitriSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs MungSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Mung_CH"), (BossType)55983, deadhedgehog, 8);
            MungSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs LongliverSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("LongLiver_CH"), (BossType)55983, tinyliver);
            LongliverSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs CliveSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Clive_CH"), (BossType)55983, brokenkey);
            CliveSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs KleiverSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Kleiver_CH"), (BossType)55983, otherhand);
            KleiverSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs CranesSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Cranes_CH"), (BossType)55983, mcCranes);
            CranesSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs AgonSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Agon_CH"), (BossType)55983, rednecro);
            AgonSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs RagsSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Rags_CH"), (BossType)55983, martyrhalo);
            RagsSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs SmokestacksSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("SmokeStacks_CH"), (BossType)55983, leakypipe);
            SmokestacksSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs LeviatSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Leviat_CH"), (BossType)55983, nerveguide);
            LeviatSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs BiminiSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Bimini_CH"), (BossType)55983, safescissors);
            BiminiSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs GospelSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Gospel_CH"), (BossType)55983, masterpiece);
            GospelSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs MordrakeSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Mordrake_CH"), (BossType)55983, strangetotem);
            MordrakeSaturn.Add();

            ///SATURN UNLOCKS MODDED

            FoolBossUnlockSystem.FoolItemPairs BettySaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Betty_CH"), (BossType)55983, blackstomach);
            BettySaturn.AddUnlock(BossType.Heaven, bustedengine);
            BettySaturn.AddUnlock(BossType.OsmanSinnoks, jerrycan);
            BettySaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs GrumboSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Grumbo_CH"), (BossType)55983, corpoeye);
            GrumboSaturn.AddUnlock(BossType.OsmanSinnoks, bloodmoney);
            GrumboSaturn.AddUnlock(BossType.Heaven, ironboots);
            GrumboSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs HartSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Hart_CH"), (BossType)55983, fruitsoflabour);
            HartSaturn.AddUnlock(BossType.OsmanSinnoks, gleefulinjection);
            HartSaturn.AddUnlock(BossType.Heaven, latexknife);
            HartSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs JohnsonSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Johnson_CH"), (BossType)55983, secondsmoke);
            JohnsonSaturn.AddUnlock(BossType.OsmanSinnoks, magic8);
            JohnsonSaturn.AddUnlock(BossType.Heaven, lostcontract);
            JohnsonSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs NormanSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Norman_CH"), (BossType)55983, triagonhead);
            NormanSaturn.AddUnlock(BossType.OsmanSinnoks, haggis);
            NormanSaturn.AddUnlock(BossType.Heaven, soymilk);
            NormanSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs RodriguesSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Rodrigues_CH"), (BossType)55983, tinywhiskey);
            RodriguesSaturn.AddUnlock(BossType.OsmanSinnoks, d4);
            RodriguesSaturn.AddUnlock(BossType.Heaven, noisebomb);
            RodriguesSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs PakeSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Pake_CH"), (BossType)55983, pakeshawl);
            PakeSaturn.AddUnlock(BossType.OsmanSinnoks, pakeFemur);
            PakeSaturn.AddUnlock(BossType.Heaven, tearsofthesufferer);
            PakeSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs DianSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Dian_CH"), (BossType)55983, exppathogen);
            DianSaturn.AddUnlock(BossType.OsmanSinnoks, petridish);
            DianSaturn.AddUnlock(BossType.Heaven, faultyteleporter);
            DianSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs LeahSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Leah_CH"), (BossType)55983, sludgewich);
            LeahSaturn.AddUnlock(BossType.OsmanSinnoks, crack);
            LeahSaturn.AddUnlock(BossType.Heaven, artisthead);
            LeahSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs DonnieSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Donnie_CH"), (BossType)55983, illegalfireworks);
            DonnieSaturn.AddUnlock(BossType.OsmanSinnoks, flamesoffate);
            DonnieSaturn.AddUnlock(BossType.Heaven, murica);
            DonnieSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs BounceSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Bounce_CH"), (BossType)55983, bounceJersey);
            BounceSaturn.AddUnlock(BossType.OsmanSinnoks, Mauler.item);
            BounceSaturn.AddUnlock(BossType.Heaven, sblade);
            BounceSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs MercurySaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Mercury_CH"), (BossType)55983, churchalms);
            MercurySaturn.AddUnlock(BossType.OsmanSinnoks, defacedSkull);
            MercurySaturn.AddUnlock(BossType.Heaven, magicpencil);
            MercurySaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs ChromeSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Chrome_CH"), (BossType)55983, improbabilitydrive);
            ChromeSaturn.AddUnlock(BossType.OsmanSinnoks, handoftime);
            ChromeSaturn.AddUnlock(BossType.Heaven, d20);
            ChromeSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs FelinaSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Felina_CH"), (BossType)55983, spikedhelmet);
            FelinaSaturn.AddUnlock(BossType.OsmanSinnoks, baitedleg);
            FelinaSaturn.AddUnlock(BossType.Heaven, tanglevein);
            FelinaSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs BalamSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Balam_CH"), (BossType)55983, judgemask);
            BalamSaturn.AddUnlock(BossType.OsmanSinnoks, threeheadedlakebird);
            BalamSaturn.AddUnlock(BossType.Heaven, gildedblades);
            BalamSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs ChambaraSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Chambara_CH"), (BossType)55983, whitecandle);
            ChambaraSaturn.AddUnlock(BossType.OsmanSinnoks, dismortal);
            ChambaraSaturn.AddUnlock(BossType.Heaven, essentialoils);
            ChambaraSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs MaugSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Maug_CH"), (BossType)55983, malelixir);
            MaugSaturn.AddUnlock(BossType.OsmanSinnoks, rustyNail);
            MaugSaturn.AddUnlock(BossType.Heaven, festeringfiend);
            MaugSaturn.Add();
            FoolBossUnlockSystem.FoolItemPairs SimonSaturn = new FoolBossUnlockSystem.FoolItemPairs(LoadedAssetsHandler.GetCharcater("Simon_CH"), (BossType)55983, beartrap);
            SimonSaturn.AddUnlock(BossType.OsmanSinnoks, fast4u);
            SimonSaturn.AddUnlock(BossType.Heaven, margarita);
            SimonSaturn.Add();
        }
    }
}
