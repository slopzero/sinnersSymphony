using System;
using System.Collections.Generic;
using System.Text;

namespace sinnersSymphony
{
	using UnityEngine;
	public class ExitValueSetterEffect : EffectSO
	{
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			exitAmount = entryVariable;
			return exitAmount > 0;
		}
	}

}
