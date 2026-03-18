using System;
using UnityEngine;

public class CustomDoublePercentageModifierEffectWearable : BaseWearableSO
{
	// Token: 0x17000357 RID: 855
	// (get) Token: 0x06000DBE RID: 3518 RVA: 0x00021F67 File Offset: 0x00020167
	public override bool IsItemImmediate
	{
		get
		{
			return this._firstImmediateEffect;
		}
	}

	// Token: 0x17000358 RID: 856
	// (get) Token: 0x06000DBF RID: 3519 RVA: 0x00007428 File Offset: 0x00005628
	public override bool DoesItemTrigger
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000DC0 RID: 3520 RVA: 0x00021F70 File Offset: 0x00020170
	public override void TriggerPassive(object sender, object args)
	{
		IUnit caster = sender as IUnit;
        if (this._firstImmediateEffect)
        {
            CombatManager.Instance.ProcessImmediateAction(new ImmediateEffectAction(this._firstEffects, caster, 0), false);
            return;
        }
		else if (this._useSimpleInt)
		{
			IntValueChangeException ex = args as IntValueChangeException;
			if (ex != null && !ex.Equals(null))
			{
				ex.AddModifier(new PercentageValueModifier(false, this._percentageToModify, this._doesIncrease));
				return;
			}
		}
		else if (this._useDealt)
		{
			DamageDealtValueChangeException ex2 = args as DamageDealtValueChangeException;
			if (ex2 != null && !ex2.Equals(null))
			{
				ex2.AddModifier(new PercentageValueModifier(true, this._percentageToModify, this._doesIncrease));
				return;
			}
		}
		else
		{
			DamageReceivedValueChangeException ex3 = args as DamageReceivedValueChangeException;
			if (ex3 != null && !ex3.Equals(null))
			{
				ex3.AddModifier(new PercentageValueModifier(false, this._percentageToModify, this._doesIncrease));
			}
		}
		CombatManager.Instance.AddSubAction(new EffectAction(this._firstEffects, caster, 0));
	}

	// Token: 0x06000DC1 RID: 3521 RVA: 0x00021FBC File Offset: 0x000201BC
	public override void CustomOnTriggerAttached(IWearableEffector caller)
	{
		foreach (TriggerCalls triggerCalls in this._secondPerformTriggersOn)
		{
			if (triggerCalls != TriggerCalls.Count)
			{
				CombatManager.Instance.AddObserver(new Action<object, object>(this.TryPerformWearable), triggerCalls.ToString(), caller);
			}
		}
	}

	// Token: 0x06000DC2 RID: 3522 RVA: 0x00022010 File Offset: 0x00020210
	public override void CustomOnTriggerDettached(IWearableEffector caller)
	{
		foreach (TriggerCalls triggerCalls in this._secondPerformTriggersOn)
		{
			if (triggerCalls != TriggerCalls.Count)
			{
				CombatManager.Instance.RemoveObserver(new Action<object, object>(this.TryPerformWearable), triggerCalls.ToString(), caller);
			}
		}
	}

	// Token: 0x06000DC3 RID: 3523 RVA: 0x00022064 File Offset: 0x00020264
	public override void FinalizeCustomTriggerItem(object sender, object args, int triggerID)
	{
		IWearableEffector wearableEffector = sender as IWearableEffector;
		if (wearableEffector == null || wearableEffector.Equals(null))
		{
			return;
		}
		if (wearableEffector.IsWearableConsumed)
		{
			return;
		}
		bool itemConsumed = false;
		if (this._GetsConsumedOnSecondaryUse)
		{
			itemConsumed = true;
			wearableEffector.ConsumeWearable();
		}
		if (this._secondDoesPerformItemPopUp)
		{
			CombatManager.Instance.AddUIAction(new ShowItemInformationUIAction(wearableEffector.ID, base.GetItemLocData().text, itemConsumed));
		}
		IUnit caster = sender as IUnit;
		if (this._secondImmediateEffect)
		{
			CombatManager.Instance.ProcessImmediateAction(new ImmediateEffectAction(this._secondEffects, caster, 0), false);
			return;
		}
		CombatManager.Instance.AddSubAction(new EffectAction(this._secondEffects, caster, 0));
	}

	// Token: 0x06000DC4 RID: 3524 RVA: 0x00022108 File Offset: 0x00020308
	public void TryPerformWearable(object sender, object args)
	{
		IWearableEffector wearableEffector = sender as IWearableEffector;
		if (wearableEffector == null || wearableEffector.Equals(null))
		{
			return;
		}
		if (!wearableEffector.CanWearableTrigger)
		{
			return;
		}
		if (this._secondPerformConditions != null && !this._secondPerformConditions.Equals(null))
		{
			EffectorConditionSO[] secondPerformConditions = this._secondPerformConditions;
			for (int i = 0; i < secondPerformConditions.Length; i++)
			{
				if (!secondPerformConditions[i].MeetCondition(wearableEffector, args))
				{
					return;
				}
			}
		}
		if (this._secondImmediateEffect)
		{
			CombatManager.Instance.ProcessImmediateAction(new PerformItemCustomImmediateAction(this, sender, args, 0), false);
			return;
		}
		CombatManager.Instance.AddSubAction(new PerformItemCustomAction(this, sender, args, 0));
	}

	// Token: 0x04000930 RID: 2352
	[Header("Wearable Effects")]
	[SerializeField]
	public bool _firstImmediateEffect;

	// Token: 0x04000931 RID: 2353
	[SerializeField]
	public EffectInfo[] _firstEffects;

	// Token: 0x04000932 RID: 2354
	[Header("Wearable Secondary data")]
	[SerializeField]
	public TriggerCalls[] _secondPerformTriggersOn;

	// Token: 0x04000933 RID: 2355
	[SerializeField]
	public EffectorConditionSO[] _secondPerformConditions;

	// Token: 0x04000934 RID: 2356
	[SerializeField]
	public bool _secondDoesPerformItemPopUp = true;

	// Token: 0x04000935 RID: 2357
	[Header("Secondary Consume Data")]
	[SerializeField]
	public bool _GetsConsumedOnSecondaryUse;

	// Token: 0x04000936 RID: 2358
	[Header("Wearable Effects")]
	[SerializeField]
	public bool _secondImmediateEffect;

	// Token: 0x04000937 RID: 2359
	[SerializeField]
	public EffectInfo[] _secondEffects;

	// Token: 0x04000946 RID: 2374
	[Header("Percentage Multiplier Data")]
	[SerializeField]
	public bool _useDealt;

	// Token: 0x04000947 RID: 2375
	[SerializeField]
	public bool _useSimpleInt;

	// Token: 0x04000948 RID: 2376
	[SerializeField]
	public bool _doesIncrease = true;

	// Token: 0x04000949 RID: 2377
	[SerializeField]
	[Min(1f)]
	public int _percentageToModify = 50;
}
