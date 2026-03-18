using System;
using UnityEngine;

// Token: 0x020003C5 RID: 965
[CreateAssetMenu(fileName = "new_Damage_Effect", menuName = "ScriptableObjects/Data/Effects/DamageEffect", order = 1)]
public class SpecialDamageEffect : EffectSO
{
	// Token: 0x06001918 RID: 6424 RVA: 0x000405B0 File Offset: 0x0003E7B0
	public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
	{
		if (this._usePreviousExitValue)
		{
			entryVariable *= base.PreviousExitValue;
		}
		if (this._addPreviousExitValue)
		{
			entryVariable = entryVariable + base.PreviousExitValue;
		}
		if (this._onlyIfPreviousExitValue)
		{
			if (base.PreviousExitValue == 0)
			{
				entryVariable = 0;
			}
		}
		exitAmount = 0;
		bool flag = false;
		foreach (TargetSlotInfo targetSlotInfo in targets)
		{
			if (targetSlotInfo.HasUnit)
			{
				int targetSlotOffset = areTargetSlots ? (targetSlotInfo.SlotID - targetSlotInfo.Unit.SlotID) : -1;
				int amount = entryVariable;
				DamageInfo damageInfo;
				if (this._indirect)
				{
					damageInfo = targetSlotInfo.Unit.Damage(amount, null, this._deathType, targetSlotOffset, false, false, true, DamageType.None);
				}
				else
				{
					amount = caster.WillApplyDamage(amount, targetSlotInfo.Unit);
					damageInfo = targetSlotInfo.Unit.Damage(amount, caster, this._deathType, targetSlotOffset, true, true, this._ignoreShield, DamageType.None);
				}
				flag |= damageInfo.beenKilled;
				exitAmount += damageInfo.damageAmount;
			}
		}
		if (!this._indirect && exitAmount > 0)
		{
			caster.DidApplyDamage(exitAmount);
		}
		if (!this._returnKillAsSuccess)
		{
			return exitAmount > 0;
		}
		return flag;
	}

	// Token: 0x04000F98 RID: 3992
	[SerializeField]
	public DeathType _deathType = DeathType.Basic;

	// Token: 0x04000F99 RID: 3993
	[SerializeField]
	public bool _usePreviousExitValue;

	[SerializeField]
	public bool _addPreviousExitValue;

	[SerializeField]
	public bool _onlyIfPreviousExitValue;

	// Token: 0x04000F9A RID: 3994
	[SerializeField]
	public bool _ignoreShield;

	// Token: 0x04000F9B RID: 3995
	[SerializeField]
	public bool _indirect;

	// Token: 0x04000F9C RID: 3996
	[SerializeField]
	public bool _returnKillAsSuccess;


}
