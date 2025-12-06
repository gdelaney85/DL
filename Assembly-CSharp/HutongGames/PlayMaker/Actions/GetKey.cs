using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F1 RID: 1777
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Gets the pressed state of a Key.")]
	public class GetKey : FsmStateAction
	{
		// Token: 0x06003788 RID: 14216 RVA: 0x000F03BC File Offset: 0x000EE5BC
		public override void Reset()
		{
			this.key = KeyCode.None;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003789 RID: 14217 RVA: 0x000F03D4 File Offset: 0x000EE5D4
		public override void OnEnter()
		{
			this.DoGetKey();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600378A RID: 14218 RVA: 0x000F03F0 File Offset: 0x000EE5F0
		public override void OnUpdate()
		{
			this.DoGetKey();
		}

		// Token: 0x0600378B RID: 14219 RVA: 0x000F03F8 File Offset: 0x000EE5F8
		private void DoGetKey()
		{
			this.storeResult.Value = Input.GetKey(this.key);
		}

		// Token: 0x040028E4 RID: 10468
		[RequiredField]
		[Tooltip("The key to test.")]
		public KeyCode key;

		// Token: 0x040028E5 RID: 10469
		[RequiredField]
		[Tooltip("Store if the key is down (True) or up (False).")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040028E6 RID: 10470
		[Tooltip("Repeat every frame. Useful if you're waiting for a key press/release.")]
		public bool everyFrame;
	}
}
