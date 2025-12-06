using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E5 RID: 2021
	[ActionCategory(ActionCategory.Camera)]
	[Tooltip("Sets Field of View used by the Camera.")]
	public class SetCameraFOV : ComponentAction<Camera>
	{
		// Token: 0x06003BC1 RID: 15297 RVA: 0x000FF2FC File Offset: 0x000FD4FC
		public override void Reset()
		{
			this.gameObject = null;
			this.fieldOfView = 50f;
			this.everyFrame = false;
		}

		// Token: 0x06003BC2 RID: 15298 RVA: 0x000FF31C File Offset: 0x000FD51C
		public override void OnEnter()
		{
			this.DoSetCameraFOV();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BC3 RID: 15299 RVA: 0x000FF338 File Offset: 0x000FD538
		public override void OnUpdate()
		{
			this.DoSetCameraFOV();
		}

		// Token: 0x06003BC4 RID: 15300 RVA: 0x000FF340 File Offset: 0x000FD540
		private void DoSetCameraFOV()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.camera.fieldOfView = this.fieldOfView.Value;
			}
		}

		// Token: 0x04002D5A RID: 11610
		[CheckForComponent(typeof(Camera))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D5B RID: 11611
		[RequiredField]
		public FsmFloat fieldOfView;

		// Token: 0x04002D5C RID: 11612
		public bool everyFrame;
	}
}
