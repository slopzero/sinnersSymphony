using System;

namespace sinnersSymphony
{
	// Token: 0x02000078 RID: 120
	public class CasterCheckStoredValueCondition : EffectConditionSO
	{
		// Token: 0x0600009C RID: 156 RVA: 0x0001D84C File Offset: 0x0001BA4C
		public override bool MeetCondition(IUnit caster, EffectInfo[] effects, int currentIndex)
		{
			int storedValue = caster.GetStoredValue(this._valueName);
			return storedValue <= this.maximumAmount && storedValue >= this.minimumAmount;
		}

		// Token: 0x04000020 RID: 32
		public UnitStoredValueNames _valueName = UnitStoredValueNames.None;

		// Token: 0x04000021 RID: 33
		public int minimumAmount = 1;

		// Token: 0x04000022 RID: 34
		public int maximumAmount = 2;
	}
}