using System;
using System.Collections.Generic;
using UnityEngine;

namespace sinnersSymphony
{
	// Token: 0x0200001B RID: 27
	public class MoneyIfOverThresholdEffect : EffectSO
	{
		// Token: 0x06000039 RID: 57 RVA: 0x000039A8 File Offset: 0x00001BA8
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			StatusEffectInfoSO effectInformation;
			stats.statusEffectDataBase.TryGetValue(StatusEffectType.Scars, out effectInformation);
			exitAmount = 0;
			bool flag = base.PreviousExitValue >= this._DamageThreshold;
			if (flag)
			{
				List<TargetSlotInfo> list = new List<TargetSlotInfo>(targets);
				for (int i = list.Count - 1; i >= 0; i--)
				{
					bool flag2 = !list[i].HasUnit;
					if (flag2)
					{
						list.RemoveAt(i);
					}
				}
				bool flag3 = list.Count > 0;
				if (flag3)
				{
					for (int j = 0; j < targets.Length; j++)
					{
						exitAmount = stats.TryGainCurrency(entryVariable, this._gainForPlayer);
						bool hasUnit = targets[j].HasUnit;
						if (hasUnit)
						{ 
							exitAmount = entryVariable;
							CombatManager.Instance.AddUIAction(new PlayCurrencyEffectUIAction(caster.ID, caster.IsUnitCharacter, exitAmount, false));
						}
					}
				}
			}
			return exitAmount > 0;
		}

		public bool _gainForPlayer = true;

		// Token: 0x04000027 RID: 39
		[SerializeField]
		public int _DamageThreshold = 8;

		// Token: 0x04000028 RID: 40
		[SerializeField]
		public bool _randomBetweenPrevious;
	}
}
