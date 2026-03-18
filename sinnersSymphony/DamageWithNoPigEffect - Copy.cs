using System;
using UnityEngine;

namespace sinnersSymphony
{
	// Token: 0x02000026 RID: 38
	public class DamageWithNoPigEffect : EffectSO
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00013410 File Offset: 0x00011610
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			bool usePreviousExitValue = this._usePreviousExitValue;
			if (usePreviousExitValue)
			{
				entryVariable *= base.PreviousExitValue;
			}
			if (_betweenPreviousAndEntry)
			{
				entryVariable = UnityEngine.Random.Range(base.PreviousExitValue, entryVariable);
			}
			exitAmount = 0;
			bool flag = false;
			foreach (TargetSlotInfo targetSlotInfo in targets)
			{
				bool hasUnit = targetSlotInfo.HasUnit;
				if (hasUnit)
				{
					int targetSlotOffset = areTargetSlots ? (targetSlotInfo.SlotID - targetSlotInfo.Unit.SlotID) : -1;
					int amount = entryVariable;
					bool indirect = this._indirect;
					DamageInfo damageInfo;
					if (indirect)
					{
						damageInfo = targetSlotInfo.Unit.Damage(amount, null, this._deathType, targetSlotOffset, false, false, true, DamageType.None);
					}
					else
					{
						amount = caster.WillApplyDamage(amount, targetSlotInfo.Unit);
						damageInfo = targetSlotInfo.Unit.Damage(amount, caster, this._deathType, targetSlotOffset, false, true, this._ignoreShield, DamageType.None);
					}
					flag |= damageInfo.beenKilled;
					exitAmount += damageInfo.damageAmount;
				}
			}
			bool flag2 = !this._indirect && exitAmount > 0;
			if (flag2)
			{
				caster.DidApplyDamage(exitAmount);
			}
			bool flag3 = !this._returnKillAsSuccess;
			bool result;
			if (flag3)
			{
				result = (exitAmount > 0);
			}
			else
			{
				result = flag;
			}
			return result;
		}

		// Token: 0x04000031 RID: 49
		[SerializeField]
		public DeathType _deathType = DeathType.Basic;

		// Token: 0x04000032 RID: 50
		[SerializeField]
		public bool _usePreviousExitValue;

		[SerializeField]
		public bool _betweenPreviousAndEntry;

		// Token: 0x04000033 RID: 51
		[SerializeField]
		public bool _ignoreShield;

		// Token: 0x04000034 RID: 52
		[SerializeField]
		public bool _indirect;

		// Token: 0x04000035 RID: 53
		[SerializeField]
		public bool _returnKillAsSuccess;
	}
}