using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
/// <summary>
/// CombatManager.Instance.AddUIAction(new PlayStatusEffectSoundAndWaitUIAction("event:/Stanley/Stanley_PositionAny", 4f));
/// </summary>
namespace sinnersSymphony
{
    class PlaySoundEffect : EffectSO
	{
		// Token: 0x06001918 RID: 6424 RVA: 0x000405B0 File Offset: 0x0003E7B0
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			exitAmount = 1;
			CombatManager.Instance.AddUIAction(new PlayStatusEffectSoundAndWaitUIAction(_soundPath, _waitTime));
			return true;
		}

		// Token: 0x04000F98 RID: 3992
		[SerializeField]
		public string _soundPath = "event:/ImAwesome";

		public float _waitTime = 1f;
		
	}
}
