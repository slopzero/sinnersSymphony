using System;
using UnityEngine;

// Token: 0x0200039C RID: 924
[CreateAssetMenu(fileName = "CasterStoredValueChange_new_Effect", menuName = "ScriptableObjects/Data/Effects/Caster Stored Value Change", order = 1)]
public class SpecialCasterStoredValueChangeEffect : EffectSO
{
	// Token: 0x060018D8 RID: 6360 RVA: 0x0003F660 File Offset: 0x0003D860
	public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
	{
		exitAmount = caster.GetStoredValue(this._valueName);
		if (this._usePrevious)
		{
			entryVariable = base.PreviousExitValue;
		}
		if (this._randomBetweenPrevious)
		{
			entryVariable = UnityEngine.Random.Range(base.PreviousExitValue, entryVariable + 1);
		}
		exitAmount += (this._increase ? entryVariable : (-entryVariable));
		exitAmount = Mathf.Max(this._minimumValue, exitAmount);
		caster.SetStoredValue(this._valueName, exitAmount);
		return true;
	}

	// Token: 0x04000F68 RID: 3944
	[SerializeField]
	public bool _increase = true;

	// Token: 0x04000F69 RID: 3945
	[SerializeField]
	public int _minimumValue = 1;

	// Token: 0x04000F6A RID: 3946
	[SerializeField]
	public UnitStoredValueNames _valueName = UnitStoredValueNames.PunchA;

	// Token: 0x04000F6B RID: 3947
	[SerializeField]
	public bool _randomBetweenPrevious;

	[SerializeField]
	public bool _usePrevious;
}
