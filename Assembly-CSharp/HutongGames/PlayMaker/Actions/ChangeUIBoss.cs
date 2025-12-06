using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000646 RID: 1606
	[Tooltip("Sets the icon boss")]
	[ActionCategory(ActionCategory.GUI)]
	public class ChangeUIBoss : FsmStateAction
	{
		// Token: 0x060034E0 RID: 13536 RVA: 0x000E7200 File Offset: 0x000E5400
		public override void Reset()
		{
			this.objectValue = null;
			this.nameIcon = null;
		}

		// Token: 0x060034E1 RID: 13537 RVA: 0x000E7210 File Offset: 0x000E5410
		public override void OnEnter()
		{
			GameObject gameObject = this.objectValue.Value as GameObject;
			if (GUIMain.Instance != null && this.objectValue != null && gameObject != null && this.nameIcon != null && this.nameIcon.Value != string.Empty)
			{
				IEnemy component = gameObject.GetComponent<IEnemy>();
				if (component != null && component.Tier == IEnemy.EnemyTier.TBOSS)
				{
					GUIMain.Instance.ActivateBoss(component, this.nameIcon.Value);
				}
			}
			base.Finish();
		}

		// Token: 0x040025EE RID: 9710
		[RequiredField]
		public FsmObject objectValue;

		// Token: 0x040025EF RID: 9711
		public FsmString nameIcon;
	}
}
