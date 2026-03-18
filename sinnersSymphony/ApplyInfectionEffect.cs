using System;
using System.Reflection;

namespace sinnersSymphony
{
	// Token: 0x0200000E RID: 14
	internal class ApplyInfectionEffect : EffectSO
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00003044 File Offset: 0x00001244
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			exitAmount = 0;
			bool flag = entryVariable <= 0;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				StatusEffectInfoSO effectInformation;
				stats.statusEffectDataBase.TryGetValue((StatusEffectType)82364, out effectInformation);
				for (int i = 0; i < targets.Length; i++)
				{
					bool hasUnit = targets[i].HasUnit;
					if (hasUnit)
					{
						IStatusEffect statusEffect = new InfectionStatusEffect(entryVariable, 0);
						IStatusEffector statusEffector = targets[i].Unit as IStatusEffector;
						bool flag2 = false;
						int index = 999;
						for (int j = 0; j < statusEffector.StatusEffects.Count; j++)
						{
							bool flag3 = statusEffector.StatusEffects[j].EffectType == statusEffect.EffectType;
							if (flag3)
							{
								index = j;
								flag2 = true;
							}
						}
						bool flag4 = flag2 && statusEffect.GetType() != statusEffector.StatusEffects[index].GetType();
						if (flag4)
						{
							ConstructorInfo[] constructors = statusEffector.StatusEffects[index].GetType().GetConstructors();
							foreach (ConstructorInfo constructorInfo in constructors)
							{
								bool flag5 = constructorInfo.GetParameters().Length == 2;
								if (flag5)
								{
									statusEffect = (IStatusEffect)Activator.CreateInstance(statusEffector.StatusEffects[index].GetType(), new object[]
									{
										entryVariable,
										0
									});
								}
							}
						}
						statusEffect.SetEffectInformation(effectInformation);
						bool flag6 = targets[i].Unit.ApplyStatusEffect(statusEffect, entryVariable);
						if (flag6)
						{
							exitAmount++;
						}
					}
				}
				result = (exitAmount > 0);
			}
			return result;
		}
	}
}
