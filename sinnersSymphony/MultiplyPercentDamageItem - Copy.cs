using BrutalAPI;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace sinnersSymphony
{
    // Token: 0x02000018 RID: 24
    public class MultiplyPercentDamageItem : Item
    {
        // Token: 0x0600004B RID: 75 RVA: 0x00006134 File Offset: 0x00004334
        public override BaseWearableSO Wearable()
        {
            AdditionDamageModifierWithStoredValueSetterWearable performEffectWithMultiplierPercentDamageModifierSetterWearable = ScriptableObject.CreateInstance<AdditionDamageModifierWithStoredValueSetterWearable>();
            performEffectWithMultiplierPercentDamageModifierSetterWearable.BaseWearable(this);
            performEffectWithMultiplierPercentDamageModifierSetterWearable.doesItemPopUp = this.firstPopUp;
            performEffectWithMultiplierPercentDamageModifierSetterWearable._secondEffects = ExtensionMethods.ToEffectInfoArray(this.secondEffects);
            performEffectWithMultiplierPercentDamageModifierSetterWearable._secondImmediateEffect = this._firsteEffectImmediat;
            performEffectWithMultiplierPercentDamageModifierSetterWearable._secondPerformTriggersOn = this.SecondTrigger;
            performEffectWithMultiplierPercentDamageModifierSetterWearable._secondDoesPerformItemPopUp = this.secondPopUp;
            performEffectWithMultiplierPercentDamageModifierSetterWearable._secondPerformConditions = this.secondTriggerConditions;
            performEffectWithMultiplierPercentDamageModifierSetterWearable._percentageToModify = this._percentageToModify;
            performEffectWithMultiplierPercentDamageModifierSetterWearable._useDealt = this.useDealt;
            return performEffectWithMultiplierPercentDamageModifierSetterWearable;
        }

        // Token: 0x0400009E RID: 158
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

        // Token: 0x0400009F RID: 159
        public bool immediate = false;

        // Token: 0x040000A0 RID: 160
        public bool useDealt = true;

        // Token: 0x04000962 RID: 2402

        [SerializeField]
        [Min(1f)]
        public int _percentageToModify = 50;
    }
}
