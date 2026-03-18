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
    class fuckinmultiattackbro
    {
        public static void Add()
        {
            PerformDoubleEffectPassiveAbility multiattack = ScriptableObject.CreateInstance<PerformDoubleEffectPassiveAbility>();
            multiattack._passiveName = "Multiattack (3)";
            multiattack.passiveIcon = ResourceLoader.LoadSprite("MultiattackIcon", 1, null);
            multiattack._enemyDescription = "blah blah blah.";
            multiattack._characterDescription = "This Party member is able to perform 3 abilities per turn.";
            multiattack.specialStoredValue = (UnitStoredValueNames)147693;
            CasterStoreValueSetterEffect multimom = ScriptableObject.CreateInstance<CasterStoreValueSetterEffect>();
            multimom._valueName = (UnitStoredValueNames)147693;
            CasterStoreValueCheckEffect multichecked = ScriptableObject.CreateInstance<CasterStoreValueCheckEffect>();
            multichecked._valueName = (UnitStoredValueNames)147693;
            PreviousEffectCondition canperformcheck = ScriptableObject.CreateInstance<PreviousEffectCondition>();
            canperformcheck.previousAmount = 1;
            CasterStoredValueChangeEffect multiup = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            multiup._valueName = (UnitStoredValueNames)147693;
            multiup._minimumValue = 0;
            multiup._increase = true;
            CasterStoredValueChangeEffect multidown = ScriptableObject.CreateInstance<CasterStoredValueChangeEffect>();
            multidown._valueName = (UnitStoredValueNames)147693;
            multidown._increase = false;
            multidown._minimumValue = 0;
            multiattack._triggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnTurnStart
            };
            multiattack.effects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(multiup, 1, null, Slots.Self, null)
            });
            multiattack._secondTriggerOn = new TriggerCalls[]
            {
                TriggerCalls.OnSwapTo,
            };
            multiattack._secondEffects = ExtensionMethods.ToEffectInfoArray(new Effect[]
            {
                new Effect(multichecked, 1, null, Slots.Self),
                new Effect(ScriptableObject.CreateInstance<RestoreSwapUseEffect>(), 1, null, Slots.Self, canperformcheck),
                new Effect(multidown, 1, null, Slots.Self)
            });
            multiattack.doesPassiveTriggerInformationPanel = true;
            multiattack._secondDoesPerformPopUp = true;
        }


    }
}
