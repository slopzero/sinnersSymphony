using System;
using System.Collections.Generic;
using UnityEngine;

namespace sinnersSymphony
{
	// Token: 0x02000015 RID: 21
	[CreateAssetMenu(fileName = "DamageTargetRandom_new_Effect", menuName = "ScriptableObjects/Data/Effects/Damage Target Random", order = 1)]
	public class DamageTargetRandomWithRupturedEffect : EffectSO
	{
		// Token: 0x06000027 RID: 39 RVA: 0x0000CF94 File Offset: 0x0000B194
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			bool usePreviousExitValue = this._usePreviousExitValue;
			if (usePreviousExitValue)
			{
				entryVariable *= base.PreviousExitValue;
			}
			exitAmount = 0;
			List<TargetSlotInfo> list = new List<TargetSlotInfo>();
			foreach (TargetSlotInfo targetSlotInfo in targets)
			{
				bool hasUnit = targetSlotInfo.HasUnit;
				if (hasUnit)
				{
					list.Add(targetSlotInfo);
				}
			}
			bool flag = list.Count <= 0;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				TargetSlotInfo targetSlotInfo2 = list[index];
				int targetSlotOffset = areTargetSlots ? (targetSlotInfo2.SlotID - targetSlotInfo2.Unit.SlotID) : -1;
				int amount = entryVariable;
				StatusEffectInfoSO effectInformation;
				stats.statusEffectDataBase.TryGetValue(StatusEffectType.Ruptured, out effectInformation);
				bool indirect = this._indirect;
				DamageInfo damageInfo;
				if (indirect)
				{
					damageInfo = targetSlotInfo2.Unit.Damage(amount, null, DeathType.Basic, targetSlotOffset, false, false, true, DamageType.None);
				}
				else
				{
					amount = caster.WillApplyDamage(amount, targetSlotInfo2.Unit);
					damageInfo = targetSlotInfo2.Unit.Damage(amount, caster, DeathType.Basic, targetSlotOffset, true, true, this._ignoreShield, DamageType.None);
				}
				exitAmount = damageInfo.damageAmount;
				bool flag3 = !this._indirect && exitAmount > 0;
				if (flag3)
				{
					caster.DidApplyDamage(exitAmount);
				}
				result = (exitAmount > 0);
			}
			return result;
		}

		// Token: 0x04000015 RID: 21
		[SerializeField]
		public bool _usePreviousExitValue;

		// Token: 0x04000016 RID: 22
		[SerializeField]
		public bool _ignoreShield;

		// Token: 0x04000017 RID: 23
		[SerializeField]
		public bool _indirect;

		// Token: 0x04000018 RID: 24
		public int _scars;
	}
}

