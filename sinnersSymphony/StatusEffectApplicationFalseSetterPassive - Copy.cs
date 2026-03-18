using System;

namespace sinnersSymphony
{
	// Token: 0x02000039 RID: 57
	public class StatusEffectApplicationFalseSetterPassive : BasePassiveAbilitySO
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00014AF8 File Offset: 0x00012CF8
		public override bool IsPassiveImmediate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00014B0C File Offset: 0x00012D0C
		public override bool DoesPassiveTrigger
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00014B20 File Offset: 0x00012D20
		public override void TriggerPassive(object sender, object args)
		{
			StatusEffectApplication statusEffectApplication = args as StatusEffectApplication;
			bool flag = statusEffectApplication != null && !statusEffectApplication.Equals(null);
			if (flag)
			{
				statusEffectApplication.value = false;
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00014B52 File Offset: 0x00012D52
		public override void OnPassiveConnected(IUnit unit)
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00014B55 File Offset: 0x00012D55
		public override void OnPassiveDisconnected(IUnit unit)
		{
		}
	}
}
