using System;
using UnityEngine;

namespace sinnersSymphony { 
	// Token: 0x02000079 RID: 121
	public class CasterStoredValueChangeExitValueEffect : EffectSO
	{
		// Token: 0x0600009E RID: 158 RVA: 0x0001D8A4 File Offset: 0x0001BAA4
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			exitAmount = caster.GetStoredValue(this._valueName);
			bool randomBetweenPrevious = this._randomBetweenPrevious;
			if (randomBetweenPrevious)
			{
				entryVariable = UnityEngine.Random.Range(base.PreviousExitValue, entryVariable + 1);
			}
			exitAmount += (this._increase ? base.PreviousExitValue : (-base.PreviousExitValue));
			exitAmount = Mathf.Max(this._minimumValue, exitAmount);
			caster.SetStoredValue(this._valueName, exitAmount);
			return true;
		}

		// Token: 0x04000023 RID: 35
		[SerializeField]
		public bool _increase = true;

		// Token: 0x04000024 RID: 36
		[SerializeField]
		public int _minimumValue = 1;

		// Token: 0x04000025 RID: 37
		[SerializeField]
		public UnitStoredValueNames _valueName = UnitStoredValueNames.PunchA;

		// Token: 0x04000026 RID: 38
		[SerializeField]
		public bool _randomBetweenPrevious;
	}
}
