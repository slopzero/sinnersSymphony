using System;
using UnityEngine;

// Token: 0x02000251 RID: 593
public class InfectionStatusEffect : IStatusEffect, ITriggerEffect<IStatusEffector>
{
	// Token: 0x170002E0 RID: 736
	// (get) Token: 0x06000C6A RID: 3178 RVA: 0x0001F522 File Offset: 0x0001D722
	public int StatusContent
	{
		get
		{
			return this.Duration;
		}
	}

	// Token: 0x170002E1 RID: 737
	// (get) Token: 0x06000C6B RID: 3179 RVA: 0x0001F52A File Offset: 0x0001D72A
	// (set) Token: 0x06000C6C RID: 3180 RVA: 0x0001F532 File Offset: 0x0001D732
	public int Restrictor { get; set; }

	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x06000C6D RID: 3181 RVA: 0x0001F53B File Offset: 0x0001D73B
	public bool CanBeRemoved
	{
		get
		{
			return this.Restrictor <= 0;
		}
	}

	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x06000C6E RID: 3182 RVA: 0x00006E6E File Offset: 0x0000506E
	public bool IsPositive
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002E4 RID: 740
	// (get) Token: 0x06000C6F RID: 3183 RVA: 0x0001F54C File Offset: 0x0001D74C
	public string DisplayText
	{
		get
		{
			string text = "";
			if (this.Duration > 0)
			{
				text += this.Duration.ToString();
			}
			if (this.Restrictor > 0)
			{
				text = text + "(" + this.Restrictor.ToString() + ")";
			}
			return text;
		}
	}

	// Token: 0x170002E5 RID: 741
	// (get) Token: 0x06000C70 RID: 3184 RVA: 0x0001F5A6 File Offset: 0x0001D7A6
	// (set) Token: 0x06000C71 RID: 3185 RVA: 0x0001F5AE File Offset: 0x0001D7AE
	public int Duration { get; set; }

	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x06000C72 RID: 3186 RVA: 0x0001E8A5 File Offset: 0x0001CAA5
	public StatusEffectType EffectType
	{
		get
		{
			return (StatusEffectType)82364;
		}
	}

	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x06000C73 RID: 3187 RVA: 0x0001F5B7 File Offset: 0x0001D7B7
	// (set) Token: 0x06000C74 RID: 3188 RVA: 0x0001F5BF File Offset: 0x0001D7BF
	public StatusEffectInfoSO EffectInfo { get; set; }

	// Token: 0x06000C75 RID: 3189 RVA: 0x0001F5C8 File Offset: 0x0001D7C8
	public void SetEffectInformation(StatusEffectInfoSO effectInfo)
	{
		this.EffectInfo = effectInfo;
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x06000C76 RID: 3190 RVA: 0x0001F5D4 File Offset: 0x0001D7D4
	public bool CanReduceDuration
	{
		get
		{
			BooleanReference booleanReference = new BooleanReference(true);
			CombatManager.Instance.ProcessImmediateAction(new CheckHasStatusFieldReductionBlockIAction(booleanReference), false);
			return !booleanReference.value;
		}
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x0001F602 File Offset: 0x0001D802
	public InfectionStatusEffect(int duration, int restrictors = 0)
	{
		this.Duration = duration;
		this.Restrictor = restrictors;
	}

	// Token: 0x06000C78 RID: 3192 RVA: 0x0001F618 File Offset: 0x0001D818
	public bool AddContent(IStatusEffect content)
	{
		this.Duration += (content as InfectionStatusEffect).Duration;
		this.Restrictor += content.Restrictor;
		return true;
	}

	// Token: 0x06000C79 RID: 3193 RVA: 0x0001F646 File Offset: 0x0001D846
	public bool TryAddContent(int duration)
	{
		if (this.Duration <= 0)
		{
			return false;
		}
		this.Duration += duration;
		return true;
	}

	// Token: 0x06000C7A RID: 3194 RVA: 0x0001F662 File Offset: 0x0001D862
	public int JustRemoveAllContent()
	{
		int duration = this.Duration;
		this.Duration = 0;
		return duration;
	}

	// Token: 0x06000C7B RID: 3195 RVA: 0x0001F674 File Offset: 0x0001D874
	public void OnTriggerAttached(IStatusEffector caller)
	{
		CombatManager.Instance.AddObserver(new Action<object, object>(this.OnStatusTriggered), TriggerCalls.OnBeingDamaged.ToString(), caller);
		CombatManager.Instance.AddObserver(new Action<object, object>(this.OnStatusTick), TriggerCalls.OnTurnStart.ToString(), caller);
		CombatManager.Instance.AddObserver(new Action<object, object>(this.CompletelyRemove), TriggerCalls.OnBeingDamaged.ToString(), caller);
	}

	// Token: 0x06000C7C RID: 3196 RVA: 0x0001F6D0 File Offset: 0x0001D8D0
	public void OnTriggerDettached(IStatusEffector caller)
	{
		CombatManager.Instance.RemoveObserver(new Action<object, object>(this.OnStatusTriggered), TriggerCalls.OnBeingDamaged.ToString(), caller);
		CombatManager.Instance.RemoveObserver(new Action<object, object>(this.OnStatusTick), TriggerCalls.OnTurnStart.ToString(), caller);
		CombatManager.Instance.RemoveObserver(new Action<object, object>(this.CompletelyRemove), TriggerCalls.OnBeingDamaged.ToString(), caller);
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x0001F72C File Offset: 0x0001D92C
	public void OnSubActionTrigger(object sender, object args, bool stateCheck)
	{
	}

	public void ReduceDurationDam(IStatusEffector effector, int decrease = 0)
    {
		effector.RemoveStatusEffect(this.EffectType);
    }

	public void CompletelyRemove(object sender, object args)
    {
		this.ReduceDurationDam(sender as IStatusEffector);
    }
	// Token: 0x06000C7E RID: 3198 RVA: 0x0001F74E File Offset: 0x0001D94E
	public void OnStatusTriggered(object sender, object args)
	{
		(args as DamageReceivedValueChangeException).AddModifier(new ScarsValueModifier(this.Duration));
		if ((args as DamageReceivedValueChangeException).amount > 0)
		{
			JustRemoveAllContent();
		}
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x0001F763 File Offset: 0x0001D963
	public void OnStatusTick(object sender, object args)
	{
		this.IncreaseDuration(sender as IStatusEffector);
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x0001F774 File Offset: 0x0001D974
	public void IncreaseDuration(IStatusEffector effector)
	{
		int duration = this.Duration;
		this.Duration = Mathf.Max(0, this.Duration + 1);
		if (!this.TryRemoveStatusEffect(effector) && duration != this.Duration)
		{
			effector.StatusEffectValuesChanged(this.EffectType, this.Duration - duration);
		}
	}

	// Token: 0x06000C81 RID: 3201 RVA: 0x0001F7CC File Offset: 0x0001D9CC
	public void DettachRestrictor(IStatusEffector effector)
	{
		int restrictor = this.Restrictor;
		this.Restrictor = restrictor - 1;
		if (!this.TryRemoveStatusEffect(effector))
		{
			effector.StatusEffectValuesChanged(this.EffectType, 0);
		}
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x0001F7FF File Offset: 0x0001D9FF
	public bool TryRemoveStatusEffect(IStatusEffector effector)
	{
		if (this.Duration <= 0 && this.CanBeRemoved)
		{
			effector.RemoveStatusEffect(this.EffectType);
			return true;
		}
		return false;
	}

	// Token: 0x0400088F RID: 2191
}
