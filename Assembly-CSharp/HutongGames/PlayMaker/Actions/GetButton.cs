using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006CF RID: 1743
	[Tooltip("Gets the pressed state of the specified Button and stores it in a Bool Variable. See Unity Input Manager docs.")]
	[ActionCategory(ActionCategory.Input)]
	public class GetButton : FsmStateAction
	{
		// Token: 0x060036EE RID: 14062 RVA: 0x000EE1E8 File Offset: 0x000EC3E8
		public override void Reset()
		{
			this.buttonName = "Fire1";
			this.storeResult = null;
			this.everyFrame = true;
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x000EE208 File Offset: 0x000EC408
		public override void OnEnter()
		{
			this.DoGetButton();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060036F0 RID: 14064 RVA: 0x000EE224 File Offset: 0x000EC424
		public override void OnUpdate()
		{
			this.DoGetButton();
		}

		// Token: 0x060036F1 RID: 14065 RVA: 0x000EE22C File Offset: 0x000EC42C
		private void DoGetButton()
		{
			this.storeResult.Value = Input.GetButton(this.buttonName.Value);
		}

		// Token: 0x04002814 RID: 10260
		[RequiredField]
		[Tooltip("The name of the button. Set in the Unity Input Manager.")]
		public FsmString buttonName;

		// Token: 0x04002815 RID: 10261
		[Tooltip("Store the result in a bool variable.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmBool storeResult;

		// Token: 0x04002816 RID: 10262
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
