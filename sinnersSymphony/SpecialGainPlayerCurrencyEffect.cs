using System;
using UnityEngine;

// Token: 0x020003DA RID: 986
[CreateAssetMenu(fileName = "GainPlayerCurrency_new_Effect", menuName = "ScriptableObjects/Data/Effects/Gain Player Currency", order = 1)]
public class SpecialGainPlayerCurrencyEffect : EffectSO
{
	// Token: 0x06001942 RID: 6466 RVA: 0x0004171C File Offset: 0x0003F91C
	public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
	{
		if (this._usePreviousExitValue)
		{
			entryVariable *= base.PreviousExitValue;
		}
		if (this._betweenEntyAndPrevious)
		{
			entryVariable = UnityEngine.Random.Range( entryVariable, base.PreviousExitValue);
		}
		exitAmount = stats.TryGainCurrency(entryVariable, this._gainForPlayer);
		if (exitAmount > 0)
		{
			CombatManager.Instance.AddUIAction(new PlayCurrencyEffectUIAction(caster.ID, caster.IsUnitCharacter, exitAmount, false));
		}
		return exitAmount > 0;
	}

	// Token: 0x04000FC8 RID: 4040
	[SerializeField]
	public bool _gainForPlayer = true;

	// Token: 0x04000FC9 RID: 4041
	[SerializeField]
	public bool _usePreviousExitValue;

	// Token: 0x04000FC9 RID: 4041
	[SerializeField]
	public bool _betweenEntyAndPrevious;
}
