using System;
using BepInEx;
using BrutalAPI;
using UnityEngine;
using BepInEx.Bootstrap;
using Album;

namespace sinnersSymphony
{
    public class RemovePassiveEffect : EffectSO
    {
        [Header("Passives To Remove Data")]
        [SerializeField] public PassiveAbilityTypes _passiveToRemove = PassiveAbilityTypes.Focus;

        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = 0;
            foreach (TargetSlotInfo target in targets)
            {
                if (!target.HasUnit)
                    continue;
                bool didAdd = target.Unit.TryRemovePassiveAbility(_passiveToRemove);
                if (didAdd)
                    exitAmount++;
            }

            return exitAmount > 0;
        }
    }
}
