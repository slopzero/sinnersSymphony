using System;
using System.Collections.Generic;
using System.Text;

namespace sinnersSymphony
{
    public class RemoveAbilityForCurrencyEffect : EffectSO
    {
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = 0;
            foreach (TargetSlotInfo targetSlotInfo in targets)
            {
                if (targetSlotInfo.HasUnit && !targetSlotInfo.IsTargetCharacterSlot)
                {
                    if (stats.PlayerCurrency >= entryVariable)
                    {
                        stats.TryLoseCurrency(entryVariable, true);
                        CombatManager.Instance.AddUIAction(new PlayCurrencyEffectUIAction(caster.ID, caster.IsUnitCharacter, -entryVariable, false));
                        int turnsToReRoll = 1;
                        EnemyCombat unit = stats.TryGetEnemyOnField(targetSlotInfo.Unit.ID);
                        exitAmount += stats.timeline.TryRemoveRandomEnemyTurns(unit, turnsToReRoll);
                    }
                }
            }
            return exitAmount > 0;
        }
    }
}
