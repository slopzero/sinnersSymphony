using System;
using System.Collections.Generic;
using System.Text;

namespace sinnersSymphony
{
	// Token: 0x0200000F RID: 15
	public class RupturedDamageEffect : EffectSO
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00002CD4 File Offset: 0x00000ED4
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			exitAmount = 0;
			if (this._addPreviousExitValue)
			{
				entryVariable = entryVariable + base.PreviousExitValue;
			}
			foreach (TargetSlotInfo targetSlotInfo in targets)
			{

				bool hasUnit = targetSlotInfo.HasUnit;
				if (hasUnit)
				{
					int targetSlotOffset2 = areTargetSlots ? (targetSlotInfo.SlotID - targetSlotInfo.Unit.SlotID) : -1;
					DamageInfo damageInfo2 = targetSlotInfo.Unit.Damage(entryVariable, caster, DeathType.Rupture, targetSlotOffset2, false, false, false, DamageType.Ruptured);
					exitAmount += damageInfo2.damageAmount;
				}
				
			}
			bool flag2 = exitAmount > 0;
			if (flag2)
			{
				caster.DidApplyDamage(exitAmount);
			}
			return exitAmount > 0;
		}
		public bool _addPreviousExitValue;
	}

}
