using System;
using System.Collections.Generic;
using UnityEngine;

namespace sinnersSymphony
{
	// Token: 0x02000014 RID: 20
	[CreateAssetMenu(fileName = "DamageTargetRandom_new_Effect", menuName = "ScriptableObjects/Data/Effects/Damage Target Random", order = 1)]
	public class DamageTargetRandomLowestEffect : EffectSO
	{
		// Token: 0x06000025 RID: 37 RVA: 0x0000CD9C File Offset: 0x0000AF9C
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			exitAmount = 0;
			List<TargetSlotInfo> list = new List<TargetSlotInfo>();
			int num = -1;
			foreach (TargetSlotInfo targetSlotInfo in targets)
			{
				bool flag = targetSlotInfo.HasUnit && targetSlotInfo.Unit.IsAlive;
				if (flag)
				{
					bool flag2 = num < 0;
					if (flag2)
					{
						list.Add(targetSlotInfo);
						num = targetSlotInfo.Unit.CurrentHealth;
					}
					else
					{
						bool flag3 = targetSlotInfo.Unit.CurrentHealth < num;
						if (flag3)
						{
							list.Clear();
							list.Add(targetSlotInfo);
							num = targetSlotInfo.Unit.CurrentHealth;
						}
						else
						{
							bool flag4 = targetSlotInfo.Unit.CurrentHealth == num;
							if (flag4)
							{
								list.Add(targetSlotInfo);
							}
						}
					}
				}
			}
			int index = UnityEngine.Random.Range(0, list.Count);
			StatusEffectInfoSO effectInformation;
			stats.statusEffectDataBase.TryGetValue(StatusEffectType.Scars, out effectInformation);
			TargetSlotInfo targetSlotInfo2 = list[index];
			int targetSlotOffset = areTargetSlots ? (targetSlotInfo2.SlotID - targetSlotInfo2.Unit.SlotID) : -1;
			bool indirect = this._indirect;
			DamageInfo damageInfo;
			if (indirect)
			{
				damageInfo = targetSlotInfo2.Unit.Damage(entryVariable, null, DeathType.Basic, targetSlotOffset, false, false, true, DamageType.None);
			}
			else
			{
				int num2 = caster.WillApplyDamage(entryVariable, targetSlotInfo2.Unit);
				damageInfo = targetSlotInfo2.Unit.Damage(num2, caster, DeathType.Basic, targetSlotOffset, true, true, this._ignoreShield, DamageType.None);
				Scars_StatusEffect scars_StatusEffect = new Scars_StatusEffect(this._frail, 0);
				scars_StatusEffect.SetEffectInformation(effectInformation);
				targetSlotInfo2.Unit.ApplyStatusEffect(scars_StatusEffect, this._frail);
			}
			exitAmount = damageInfo.damageAmount;
			bool flag6 = !this._indirect && exitAmount > 0;
			if (flag6)
			{
				caster.DidApplyDamage(exitAmount);
			}
			return exitAmount > 0;
		}

		// Token: 0x04000011 RID: 17
		[SerializeField]
		public bool _usePreviousExitValue;

		// Token: 0x04000012 RID: 18
		[SerializeField]
		public bool _ignoreShield;

		// Token: 0x04000013 RID: 19
		[SerializeField]
		public bool _indirect;

		// Token: 0x04000014 RID: 20
		public int _frail;
	}
}

