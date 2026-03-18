using System;
using System.Collections.Generic;
using UnityEngine;

namespace sinnersSymphony
{
	// Token: 0x02000013 RID: 19
	[CreateAssetMenu(fileName = "DamageTargetRandom_new_Effect", menuName = "ScriptableObjects/Data/Effects/Damage Target Random", order = 1)]
	public class DamageToHighestEffect : EffectSO
	{
		// Token: 0x06000023 RID: 35 RVA: 0x0000CB88 File Offset: 0x0000AD88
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
						bool flag3 = targetSlotInfo.Unit.CurrentHealth > num;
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
			TargetSlotInfo targetSlotInfo2 = list[index];
			int targetSlotOffset = areTargetSlots ? (targetSlotInfo2.SlotID - targetSlotInfo2.Unit.SlotID) : -1;
			StatusEffectInfoSO effectInformation;
			stats.statusEffectDataBase.TryGetValue((StatusEffectType)82364, out effectInformation);
			bool indirect = this._indirect;
			DamageInfo damageInfo;
			if (indirect)
			{
				damageInfo = targetSlotInfo2.Unit.Damage(entryVariable, null, DeathType.Basic, targetSlotOffset, false, false, true, DamageType.None);
			}
			else
			{
				int amount = caster.WillApplyDamage(entryVariable, targetSlotInfo2.Unit);
				damageInfo = targetSlotInfo2.Unit.Damage(amount, caster, DeathType.Basic, targetSlotOffset, true, true, this._ignoreShield, DamageType.None);
				InfectionStatusEffect scars_StatusEffect = new InfectionStatusEffect(this._infection, 0);
				if (_usesInfect == true)
				{
					scars_StatusEffect.SetEffectInformation(effectInformation);
					targetSlotInfo2.Unit.ApplyStatusEffect(scars_StatusEffect, this._infection);
				}

                else
                {

                }
                }
                exitAmount = damageInfo.damageAmount;
			bool flag7 = !this._indirect && exitAmount > 0;
			if (flag7)
			{
				caster.DidApplyDamage(exitAmount);
			}
			return exitAmount > 0;
		}

		// Token: 0x0400000D RID: 13
		[SerializeField]
		public bool _usePreviousExitValue;

		// Token: 0x0400000E RID: 14
		[SerializeField]
		public bool _ignoreShield;

		// Token: 0x0400000F RID: 15
		[SerializeField]
		public bool _indirect;

		// Token: 0x04000010 RID: 16
		public int _infection;

		public bool _usesInfect;
	}
}
