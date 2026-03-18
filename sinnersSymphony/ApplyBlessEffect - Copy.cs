using System;
using UnityEngine;

// To
public class ApplyBlessEffect : EffectSO
{
	// Token: 0x0600188F RID: 6287 RVA: 0x0003E3BC File Offset: 0x0003C5BC
	public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
	{
		exitAmount = 0;
		StatusEffectInfoSO effectInformation;
		stats.statusEffectDataBase.TryGetValue((StatusEffectType)71953, out effectInformation);
		for (int i = 0; i < targets.Length; i++)
		{
			if (targets[i].HasUnit)
			{
				BlessStatusEffect focused_StatusEffect = new BlessStatusEffect(0);
				focused_StatusEffect.SetEffectInformation(effectInformation);
				if (targets[i].Unit.ApplyStatusEffect(focused_StatusEffect, 0))
				{
					exitAmount++;
				}
			}
		}
		return exitAmount > 0;
	}
}
