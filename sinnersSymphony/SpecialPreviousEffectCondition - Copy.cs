using System;
using UnityEngine;

// Token: 0x02000340 RID: 832
[CreateAssetMenu(fileName = "PreviousAmount_EffectCondition", menuName = "ScriptableObjects/Combat/Conditions/EffectConditions/PreviousAmount", order = 1)]
public class SpecialPreviousEffectCondition : EffectConditionSO
{
	// Token: 0x06001710 RID: 5904 RVA: 0x0003AA94 File Offset: 0x00038C94
	public override bool MeetCondition(IUnit caster, EffectInfo[] effects, int currentIndex)
	{
		int num = currentIndex - this.previousAmount;
		if (this.previousAmountHigherThan == true)
		{
			return num > amountcheck;

		}
		if (this.previousAmountLowerThan == true)
		{

			return num < amountcheck;
			
		}
		return num >= 0 && num <= effects.Length && effects[num].EffectSuccess == this.wasSuccessful;
		
	}

	// Token: 0x04000E75 RID: 3701

	public bool wasSuccessful = true;

	// Token: 0x04000E76 RID: 3702
	[Range(1f, 20f)]
	public int previousAmount = 1;

	public bool previousAmountHigherThan = false;
    public bool previousAmountLowerThan = false;
	public int amountcheck = 0;
}
