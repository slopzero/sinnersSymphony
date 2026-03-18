using System;

namespace sinnersSymphony
{
	// Token: 0x02000012 RID: 18
	public class PaymentCheckStoredValueCondition : EffectConditionSO
	{
		// Token: 0x06000021 RID: 33 RVA: 0x0000CB48 File Offset: 0x0000AD48
		public override bool MeetCondition(IUnit caster, EffectInfo[] effects, int currentIndex)
		{
			int storedValue = caster.GetStoredValue(this._valueName);
			return storedValue <= 0;
		}

		// Token: 0x0400000B RID: 11
		public UnitStoredValueNames _valueName = UnitStoredValueNames.None;

		// Token: 0x0400000C RID: 12
		public int minimumAmount = 0;
	}
}
