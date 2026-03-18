using System;
using UnityEngine;

namespace sinnersSymphony
{
	// Token: 0x0200000D RID: 13
	public class CasterStoredValueParasiteEffect : EffectSO
	{
		// Token: 0x06000017 RID: 23 RVA: 0x000074FC File Offset: 0x000056FC
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			exitAmount = 0;
			foreach (TargetSlotInfo targetSlotInfo in targets)
			{
				bool hasUnit = targetSlotInfo.HasUnit;
				if (hasUnit)
				{
					IUnit unit = targetSlotInfo.Unit;
					bool initialize = this._initialize;
					if (initialize)
					{
						int newValue = Mathf.Max(1, unit.CurrentHealth);
						int newValue2 = unit.IsUnitCharacter ? (1 + unit.ID) : (-(1 + unit.ID));
						caster.SetStoredValue(UnitStoredValueNames.ParasiteIDPA, newValue2);
						caster.SetStoredValue(UnitStoredValueNames.ParasiteCurrentHealthPA, newValue);
						exitAmount++;
					}
					else
					{
						bool usePreviousExitValue = this._usePreviousExitValue;
						if (usePreviousExitValue)
						{
							entryVariable *= base.PreviousExitValue;
						}
						int num = caster.GetStoredValue(UnitStoredValueNames.ParasiteCurrentHealthPA);
						num += entryVariable;
						caster.SetStoredValue(UnitStoredValueNames.ParasiteCurrentHealthPA, num);
						exitAmount += entryVariable;
					}
				}
			}
			return exitAmount > 0;
		}

		// Token: 0x04000017 RID: 23
		[SerializeField]
		public bool _initialize;

		// Token: 0x04000018 RID: 24
		[SerializeField]
		public bool _usePreviousExitValue = true;
	}
}

