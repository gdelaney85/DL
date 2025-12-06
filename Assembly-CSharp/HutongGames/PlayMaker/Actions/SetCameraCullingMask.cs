using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E4 RID: 2020
	[Tooltip("Sets the Culling Mask used by the Camera.")]
	[ActionCategory(ActionCategory.Camera)]
	public class SetCameraCullingMask : ComponentAction<Camera>
	{
		// Token: 0x06003BBC RID: 15292 RVA: 0x000FF250 File Offset: 0x000FD450
		public override void Reset()
		{
			this.gameObject = null;
			this.cullingMask = new FsmInt[0];
			this.invertMask = false;
			this.everyFrame = false;
		}

		// Token: 0x06003BBD RID: 15293 RVA: 0x000FF284 File Offset: 0x000FD484
		public override void OnEnter()
		{
			this.DoSetCameraCullingMask();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x000FF2A0 File Offset: 0x000FD4A0
		public override void OnUpdate()
		{
			this.DoSetCameraCullingMask();
		}

		// Token: 0x06003BBF RID: 15295 RVA: 0x000FF2A8 File Offset: 0x000FD4A8
		private void DoSetCameraCullingMask()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.camera.cullingMask = ActionHelpers.LayerArrayToLayerMask(this.cullingMask, this.invertMask.Value);
			}
		}

		// Token: 0x04002D56 RID: 11606
		[RequiredField]
		[CheckForComponent(typeof(Camera))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D57 RID: 11607
		[UIHint(UIHint.Layer)]
		[Tooltip("Cull these layers.")]
		public FsmInt[] cullingMask;

		// Token: 0x04002D58 RID: 11608
		[Tooltip("Invert the mask, so you cull all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x04002D59 RID: 11609
		public bool everyFrame;
	}
}
