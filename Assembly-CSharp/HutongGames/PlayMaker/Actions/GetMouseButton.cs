using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006FB RID: 1787
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Gets the pressed state of the specified Mouse Button and stores it in a Bool Variable. See Unity Input Manager doc.")]
	public class GetMouseButton : FsmStateAction
	{
		// Token: 0x060037AE RID: 14254 RVA: 0x000F0A38 File Offset: 0x000EEC38
		public override void Reset()
		{
			this.button = MouseButton.Left;
			this.storeResult = null;
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x000F0A48 File Offset: 0x000EEC48
		public override void OnEnter()
		{
			this.storeResult.Value = Input.GetMouseButton((int)this.button);
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x000F0A60 File Offset: 0x000EEC60
		public override void OnUpdate()
		{
			this.storeResult.Value = Input.GetMouseButton((int)this.button);
		}

		// Token: 0x04002904 RID: 10500
		[Tooltip("The mouse button to test.")]
		[RequiredField]
		public MouseButton button;

		// Token: 0x04002905 RID: 10501
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("Store the pressed state in a Bool Variable.")]
		public FsmBool storeResult;
	}
}
