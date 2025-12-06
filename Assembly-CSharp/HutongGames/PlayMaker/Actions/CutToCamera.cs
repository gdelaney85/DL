using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200065F RID: 1631
	[ActionCategory(ActionCategory.Camera)]
	[Tooltip("Activates a Camera in the scene.")]
	public class CutToCamera : FsmStateAction
	{
		// Token: 0x06003558 RID: 13656 RVA: 0x000E8AE0 File Offset: 0x000E6CE0
		public override void Reset()
		{
			this.camera = null;
			this.makeMainCamera = true;
			this.cutBackOnExit = false;
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x000E8AF8 File Offset: 0x000E6CF8
		public override void OnEnter()
		{
			if (this.camera == null)
			{
				this.LogError("Missing camera!");
				return;
			}
			this.oldCamera = Camera.main;
			CutToCamera.SwitchCamera(Camera.main, this.camera);
			if (this.makeMainCamera)
			{
				this.camera.tag = "MainCamera";
			}
			base.Finish();
		}

		// Token: 0x0600355A RID: 13658 RVA: 0x000E8B60 File Offset: 0x000E6D60
		public override void OnExit()
		{
			if (this.cutBackOnExit)
			{
				CutToCamera.SwitchCamera(this.camera, this.oldCamera);
			}
		}

		// Token: 0x0600355B RID: 13659 RVA: 0x000E8B80 File Offset: 0x000E6D80
		private static void SwitchCamera(Camera camera1, Camera camera2)
		{
			if (camera1 != null)
			{
				camera1.enabled = false;
			}
			if (camera2 != null)
			{
				camera2.enabled = true;
			}
		}

		// Token: 0x04002660 RID: 9824
		[RequiredField]
		public Camera camera;

		// Token: 0x04002661 RID: 9825
		public bool makeMainCamera;

		// Token: 0x04002662 RID: 9826
		public bool cutBackOnExit;

		// Token: 0x04002663 RID: 9827
		private Camera oldCamera;
	}
}
