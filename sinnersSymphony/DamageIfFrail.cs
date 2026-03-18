using System;
using UnityEngine;

namespace sinnersSymphony
{
	// Token: 0x02000015 RID: 21
	public class DamageIfFrail : EffectSO
	{
		// Token: 0x0600002D RID: 45 RVA: 0x000033FC File Offset: 0x000015FC
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			bool usePreviousExitValue = this._usePreviousExitValue;
			if (usePreviousExitValue)
			{
				entryVariable *= base.PreviousExitValue;
			}
			exitAmount = 0;
			bool flag = false;
			foreach (TargetSlotInfo targetSlotInfo in targets)
			{
				bool flag2 = targetSlotInfo.HasUnit && targetSlotInfo.Unit.ContainsStatusEffect(StatusEffectType.Frail, 0);
				if (flag2)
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
						damageInfo = targetSlotInfo.Unit.Damage(amount, caster, this._deathType, targetSlotOffset, this._producePig, true, this._ignoreShield, DamageType.None);
					}
					flag |= damageInfo.beenKilled;
					exitAmount += damageInfo.damageAmount;
				}
			}
			bool flag3 = !this._indirect && exitAmount > 0;
			if (flag3)
			{
				caster.DidApplyDamage(exitAmount);
			}
			bool flag4 = !this._returnKillAsSuccess;
			bool result;
			if (flag4)
			{
				result = (exitAmount > 0);
			}
			else
			{
				result = flag;
			}
			return result;
		}

		// Token: 0x0400001F RID: 31
		[SerializeField]
		public DeathType _deathType = DeathType.Basic;

		// Token: 0x04000020 RID: 32
		[SerializeField]
		public bool _usePreviousExitValue;

		// Token: 0x04000021 RID: 33
		[SerializeField]
		public bool _ignoreShield;

		// Token: 0x04000022 RID: 34
		[SerializeField]
		public bool _indirect = false;

		// Token: 0x04000023 RID: 35
		[SerializeField]
		public bool _producePig = false;

		// Token: 0x04000024 RID: 36
		[SerializeField]
		public bool _returnKillAsSuccess;
	}
}
