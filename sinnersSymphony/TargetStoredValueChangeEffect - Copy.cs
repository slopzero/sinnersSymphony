using System;
using UnityEngine;

namespace sinnersSymphony
{
	// Token: 0x0200009A RID: 154
	public class TargetStoredValueChangeEffect : EffectSO
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x00020344 File Offset: 0x0001E544
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			exitAmount = 0;
			foreach (TargetSlotInfo targetSlotInfo in targets)
			{
				exitAmount = targetSlotInfo.Unit.GetStoredValue(this._valueName);
				bool randomBetweenPrevious = this._randomBetweenPrevious;
				if (randomBetweenPrevious)
				{
					entryVariable = UnityEngine.Random.Range(base.PreviousExitValue, entryVariable + 1);
				}
				exitAmount += (this._increase ? entryVariable : (-entryVariable));
				exitAmount = Mathf.Max(this._minimumValue, exitAmount);
				targetSlotInfo.Unit.SetStoredValue(this._valueName, exitAmount);
			}
			return exitAmount > 0;
		}

		// Token: 0x04000071 RID: 113
		[SerializeField]
		public bool _increase = true;

		// Token: 0x04000072 RID: 114
		[SerializeField]
		public int _minimumValue = 1;

		// Token: 0x04000073 RID: 115
		[SerializeField]
		public UnitStoredValueNames _valueName = UnitStoredValueNames.PunchA;

		// Token: 0x04000074 RID: 116
		[SerializeField]
		public bool _randomBetweenPrevious;
	}
}
