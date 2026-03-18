using System;
using BrutalAPI;
using UnityEngine;

namespace sinnersSymphony
{
	// Token: 0x02000004 RID: 4
	public class AscendantPassiveAbility : BasePassiveAbilitySO
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000032D8 File Offset: 0x000014D8
		public override bool IsPassiveImmediate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000032DB File Offset: 0x000014DB
		public override bool DoesPassiveTrigger
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000032E0 File Offset: 0x000014E0
		public override void TriggerPassive(object sender, object args)
		{
			IUnit unit = sender as IUnit;
			IPassiveEffector passiveEffector = sender as IPassiveEffector;

			args = args as CanHealReference;

			if (args is CanHealReference healing)
			{
				
				if (healing.directHeal == true)
				{
					CombatManager.Instance.AddUIAction(new ShowPassiveInformationUIAction(passiveEffector.ID, passiveEffector.IsUnitCharacter, base.GetPassiveLocData().text));
					healing.value = false;
				}
				
			}
		}



        // Token: 0x0600000D RID: 13 RVA: 0x0000356B File Offset: 0x0000176B
        public override void OnPassiveConnected(IUnit unit)
		{
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000356E File Offset: 0x0000176E
		public override void OnPassiveDisconnected(IUnit unit)
		{
		}

		// Token: 0x04000002 RID: 2
		[Header("Multiplier Data")]
		[SerializeField]
		[Min(0f)]
		private int _modifyVal = 1;
	}
}
