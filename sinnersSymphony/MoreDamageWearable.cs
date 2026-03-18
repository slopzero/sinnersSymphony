using System;
using BrutalAPI;
using UnityEngine;

namespace sinnersSymphony
{
	// Token: 0x0200002B RID: 43
	public class MoreDamageWearable : Item
	{
		// Token: 0x0600004E RID: 78 RVA: 0x0000D72C File Offset: 0x0000B92C
		public override BaseWearableSO Wearable()
		{
			AdditionDamageModifierSetterWearable additionDamageModifierSetterWearable = ScriptableObject.CreateInstance<AdditionDamageModifierSetterWearable>();
			additionDamageModifierSetterWearable.BaseWearable(this);
			additionDamageModifierSetterWearable._toAdd = this.toAdd;
			additionDamageModifierSetterWearable._useDealt = this.useDealt;
			return additionDamageModifierSetterWearable;
		}

		// Token: 0x04000035 RID: 53
		public Effect[] effects = new Effect[0];

		// Token: 0x04000036 RID: 54
		public bool immediate = false;

		// Token: 0x04000037 RID: 55
		public bool useDealt = true;

		// Token: 0x04000038 RID: 56
		[SerializeField]
		[Min(1f)]
		public int toAdd = 50;
	}
}