using System;
using Tools;
using UnityEngine;

namespace sinnersSymphony
{
	// Token: 0x02000003 RID: 3
	public class SpawnEucliEffect : EffectSO
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000020E4 File Offset: 0x000002E4
		public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
		{
			exitAmount = 0;
			if (_isChild == false)
            {
                if (_isTM == false)
                {
                    this._characterCopy = "Eucli_CH";
                }
				else if (_isBounce == true)
				{
						this._characterCopy = "Bounce_CH";
				}
					else
                {
					this._characterCopy = "Testman_CH";
				}
                }

            else
			{
				this._characterCopy = "Child_CH";
			}
			bool flag6 = entryVariable == 0;
			if (flag6)
			{
				this._permanentSpawn = false;
			}
			else
			{
				this._permanentSpawn = true;
			}
			this._rank = 0;
			this._extraModifiers = new WearableStaticModifierSetterSO[0];
			this._nameAddition = NameAdditionLocID.NameAdditionNone;
			CharacterSO charcater = LoadedAssetsHandler.GetCharcater(this._characterCopy);
			bool flag7 = charcater == null || charcater.Equals(null);
			bool result;
			if (flag7)
			{
				result = false;
			}
			else
			{
				int currentHealth = this._usePreviousAsHealth ? Mathf.Max(1, base.PreviousExitValue) : charcater.GetMaxHealth(this._rank);
				int firstAbility;
				int secondAbility;
				charcater.GenerateAbilities(out firstAbility, out secondAbility);
				WearableStaticModifiers modifiers = new WearableStaticModifiers();
				WearableStaticModifierSetterSO[] extraModifiers = this._extraModifiers;
				for (int i = 0; i < extraModifiers.Length; i++)
				{
					extraModifiers[i].OnAttachedToCharacter(modifiers, charcater, this._rank);
				}
				string nameAdditionData = LocUtils.LocDB.GetNameAdditionData(this._nameAddition);
				CombatManager.Instance.AddSubAction(new SpawnCharacterAction(charcater, -1, false, nameAdditionData, this._permanentSpawn, this._rank, firstAbility, secondAbility, currentHealth, modifiers));
				exitAmount = entryVariable;
				result = true;
			}
			return result;
		}

		// Token: 0x04000001 RID: 1
		[Header("Rank Data")]
		[CharacterRef]
		[SerializeField]
		public string _characterCopy = "";

		// Token: 0x04000002 RID: 2
		[SerializeField]
		public int _rank;

		// Token: 0x04000003 RID: 3
		[SerializeField]
		public NameAdditionLocID _nameAddition;

		// Token: 0x04000004 RID: 4
		[SerializeField]
		public bool _permanentSpawn;

		// Token: 0x04000005 RID: 5
		[SerializeField]
		public bool _usePreviousAsHealth;

		// Token: 0x04000005 RID: 5
		[SerializeField]
		public bool _isChild = false;

		[SerializeField]
		public bool _isTM = false;

		[SerializeField]
		public bool _isBounce = false;

		// Token: 0x04000006 RID: 6
		[SerializeField]
		public WearableStaticModifierSetterSO[] _extraModifiers;
	}
}
