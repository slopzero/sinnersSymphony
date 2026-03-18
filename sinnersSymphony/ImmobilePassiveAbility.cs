using System;
using UnityEngine;

// Token: 0x02000237 RID: 567
namespace sinnersSymphony
{
    public class ImmobilePassiveAbility : BasePassiveAbilitySO
    {
        // Token: 0x17000285 RID: 645
        // (get) Token: 0x06000B4F RID: 2895 RVA: 0x0000716C File Offset: 0x0000536C
        public override bool IsPassiveImmediate
        {
            get
            {
                return true;
            }
        }

        // Token: 0x17000286 RID: 646
        // (get) Token: 0x06000B50 RID: 2896 RVA: 0x0000716C File Offset: 0x0000536C
        public override bool DoesPassiveTrigger
        {
            get
            {
                return true;
            }
        }

        // Token: 0x06000B51 RID: 2897 RVA: 0x0001D964 File Offset: 0x0001BB64
        public override void TriggerPassive(object sender, object args)
        {
            IUnit unit = sender as IUnit;
            BooleanWithTriggerReference booleanWithTriggerReference = args as BooleanWithTriggerReference;
            if (booleanWithTriggerReference != null)
            {
                if (booleanWithTriggerReference.shouldTrigger)
                {
                    CombatManager.Instance.AddUIAction(new ShowPassiveInformationUIAction(unit.ID, unit.IsUnitCharacter, base.GetPassiveLocData().text));
                }
                booleanWithTriggerReference.value = false;
                return;
            }
            CanHealReference canHealReference = args as CanHealReference;
            if (canHealReference != null)
            {
                CombatManager.Instance.AddUIAction(new ShowPassiveInformationUIAction(unit.ID, unit.IsUnitCharacter, base.GetPassiveLocData().text));
                canHealReference.value = true;
                return;
            }
            StatusEffectApplication statusEffectApplication = args as StatusEffectApplication;
            if (statusEffectApplication != null)
            {
                if (statusEffectApplication.statusEffectType == StatusEffectType.Gutted || statusEffectApplication.statusEffectType == StatusEffectType.Ruptured)
                {
                    CombatManager.Instance.AddUIAction(new ShowPassiveInformationUIAction(unit.ID, unit.IsUnitCharacter, base.GetPassiveLocData().text));
                    statusEffectApplication.value = true;
                }
                return;
            }
        }

        // Token: 0x06000B52 RID: 2898 RVA: 0x000025B4 File Offset: 0x000007B4
        public override void OnPassiveConnected(IUnit unit)
        {
        }

        // Token: 0x06000B53 RID: 2899 RVA: 0x000025B4 File Offset: 0x000007B4
        public override void OnPassiveDisconnected(IUnit unit)
        {
        }
    }
}
