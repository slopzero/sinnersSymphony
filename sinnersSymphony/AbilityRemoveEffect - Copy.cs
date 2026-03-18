using System;
using BepInEx;
using BrutalAPI;
using UnityEngine;
using BepInEx.Bootstrap;
using Album;
using System.Collections.Generic;
using System.Text;

namespace sinnersSymphony
{
    class AbilityRemoveEffect : EffectSO
    {
		public bool _usePreviousExitValue;
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			if (this._usePreviousExitValue)
			{
				entryVariable *= base.PreviousExitValue;
			}
			exitAmount = 0;
			bool flag = false;
			foreach (TargetSlotInfo targetSlotInfo in targets)
			{
				if (targetSlotInfo.HasUnit && !targetSlotInfo.IsTargetCharacterSlot)
				{
					int turnsToReRoll = 1;
					EnemyCombat unit = stats.TryGetEnemyOnField(targetSlotInfo.Unit.ID);
					exitAmount += stats.timeline.TryRemoveRandomEnemyTurns(unit, turnsToReRoll);
				}
			}
			return exitAmount > 0;
		}
	}
}
