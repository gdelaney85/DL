using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E2 RID: 2018
	[Tooltip("Sets the Background Color used by the Camera.")]
	[ActionCategory(ActionCategory.Camera)]
	public class SetBackgroundColor : ComponentAction<Camera>
	{
		// Token: 0x06003BB3 RID: 15283 RVA: 0x000FF15C File Offset: 0x000FD35C
		public override void Reset()
		{
			this.gameObject = null;
			this.backgroundColor = Color.black;
			this.everyFrame = false;
		}

		// Token: 0x06003BB4 RID: 15284 RVA: 0x000FF17C File Offset: 0x000FD37C
		public override void OnEnter()
		{
			this.DoSetBackgroundColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BB5 RID: 15285 RVA: 0x000FF198 File Offset: 0x000FD398
		public override void OnUpdate()
		{
			this.DoSetBackgroundColor();
		}

		// Token: 0x06003BB6 RID: 15286 RVA: 0x000FF1A0 File Offset: 0x000FD3A0
		private void DoSetBackgroundColor()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.camera.backgroundColor = this.backgroundColor.Value;
			}
		}

		// Token: 0x04002D50 RID: 11600
		[CheckForComponent(typeof(Camera))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D51 RID: 11601
		[RequiredField]
		public FsmColor backgroundColor;

		// Token: 0x04002D52 RID: 11602
		public bool everyFrame;
	}
}
