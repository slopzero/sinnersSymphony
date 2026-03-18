using System;
using System.Collections.Generic;
using System.Text;

namespace sinnersSymphony
{
	using UnityEngine;
	class IncreaseInfestation : EffectSO
	{
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			exitAmount = 0;
			foreach (TargetSlotInfo targetSlotInfo in targets)
			{
				if (targetSlotInfo.HasUnit)
				{
					if (!targetSlotInfo.Unit.ContainsPassiveAbility(PassiveAbilityTypes.Infestation))
					{
						targetSlotInfo.Unit.AddPassiveAbility(LoadedAssetsHandler.GetEnemy("Keko_EN").passiveAbilities[1]);
					}
					else
					{
						int storedValue = targetSlotInfo.Unit.GetStoredValue(UnitStoredValueNames.InfestationPA);
						targetSlotInfo.Unit.SetStoredValue(UnitStoredValueNames.InfestationPA, storedValue + entryVariable);
					}
				}
			}
			return exitAmount > 0;
		}
	}
}
