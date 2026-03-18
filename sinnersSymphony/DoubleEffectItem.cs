using System;
using UnityEngine;

namespace BrutalAPI
{
	// Token: 0x02000009 RID: 9
	public class DoubleEffectItem : Item
	{
		// Token: 0x06000018 RID: 24 RVA: 0x0000BFF4 File Offset: 0x0000A1F4
		public override BaseWearableSO Wearable()
		{
			CustomDoublePerformEffectWearable customDoublePerformEffectWearable = ScriptableObject.CreateInstance<CustomDoublePerformEffectWearable>();
			customDoublePerformEffectWearable.BaseWearable(this);
			customDoublePerformEffectWearable._firstEffects = ExtensionMethods.ToEffectInfoArray(this.effects);
			customDoublePerformEffectWearable._firstImmediateEffect = this._firsteEffectImmediat;
			customDoublePerformEffectWearable.doesItemPopUp = this.firstPopUp;
			customDoublePerformEffectWearable._secondEffects = ExtensionMethods.ToEffectInfoArray(this.secondEffects);
			customDoublePerformEffectWearable._secondImmediateEffect = this._firsteEffectImmediat;
			customDoublePerformEffectWearable._secondPerformTriggersOn = this.SecondTrigger;
			customDoublePerformEffectWearable._secondDoesPerformItemPopUp = this.secondPopUp;
			customDoublePerformEffectWearable._secondPerformConditions = this.secondTriggerConditions;
			return customDoublePerformEffectWearable;
		}

		// Token: 0x04000004 RID: 4
		public Effect[] effects = new Effect[0];

		// Token: 0x04000005 RID: 5
		public Effect[] secondEffects = new Effect[0];

		// Token: 0x04000006 RID: 6
		public bool _firsteEffectImmediat = false;

		// Token: 0x04000007 RID: 7
		public bool _secondImmediateEffect = false;

		// Token: 0x04000008 RID: 8
		public TriggerCalls[] SecondTrigger = new TriggerCalls[0];

		// Token: 0x04000009 RID: 9
		public bool firstPopUp = true;

		// Token: 0x0400000A RID: 10
		public bool secondPopUp = true;

		// Token: 0x0400000B RID: 11
		public EffectorConditionSO[] secondTriggerConditions = new EffectorConditionSO[0];

	}
}
