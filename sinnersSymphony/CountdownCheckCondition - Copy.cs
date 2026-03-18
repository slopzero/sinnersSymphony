using System;

namespace sinnersSymphony
{
	// Token: 0x02000012 RID: 18
	public class CountdownCheckCondition : EffectConditionSO
	{
		public int checkagainst = 0;

		public bool higherthanor = false;
		// Token: 0x06000021 RID: 33 RVA: 0x0000CB48 File Offset: 0x0000AD48
		public override bool MeetCondition(IUnit caster, EffectInfo[] effects, int currentIndex)
        {
            int storedValue = caster.GetStoredValue(this._valueName);
			if (this.higherthanor == false)
			{
				return storedValue <= checkagainst;
			}
			else if (this._checkis == true)
            {
				return storedValue != checkagainst;
            }
			else
			{
				return storedValue >= checkagainst;
			}
		}

        // Token: 0x0400000B RID: 11
        public UnitStoredValueNames _valueName = UnitStoredValueNames.None;

		// Token: 0x0400000C RID: 12
		public int minimumAmount = 0;

		public bool _checkis = false;

		
	}
}
