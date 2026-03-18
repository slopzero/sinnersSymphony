using System;
using UnityEngine;

// Token: 0x02000418 RID: 1048
[CreateAssetMenu(fileName = "SpawnEnemyAnywhere_Effect", menuName = "ScriptableObjects/Data/Effects/SpawnEnemyAnywhere_Effect", order = 1)]
public class SpawnScuttleruntEffect : EffectSO
{
	// Token: 0x060019E8 RID: 6632 RVA: 0x00043464 File Offset: 0x00041664
	public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
	{
		for (int i = 0; i < entryVariable; i++)
		{
			enemy = (caster as EnemyCombat).Enemy;
			CombatManager.Instance.AddSubAction(new SpawnEnemyAction(this.enemy, -1, this.givesExperience, false, this._spawnType));
		}
		exitAmount = entryVariable;
		return true;
	}

	// Token: 0x0400102B RID: 4139
	public EnemySO enemy;

	// Token: 0x0400102C RID: 4140
	public bool givesExperience;

	// Token: 0x0400102D RID: 4141
	[SerializeField]
	public SpawnType _spawnType = SpawnType.Basic;
}