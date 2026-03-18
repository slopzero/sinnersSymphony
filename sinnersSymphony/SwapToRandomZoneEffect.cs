using System;


namespace sinnersSymphony
{
	using UnityEngine;
	public class SwapToRandomZoneEffect : EffectSO
	{
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			exitAmount = 0;
			foreach (TargetSlotInfo targetSlotInfo in targets)
			{
				int num = Random.Range(0, 5);
				if (num != caster.SlotID)
				{
					stats.combatSlots.SwapCharacters(caster.SlotID, num, true, SwapType.CharacterSwap);
				}
			}
			return exitAmount > 0;
		}
	}
}
