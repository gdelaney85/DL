using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000819 RID: 2073
	[ActionCategory(ActionCategory.Camera)]
	[Tooltip("Sets the Main Camera.")]
	public class SetMainCamera : FsmStateAction
	{
		// Token: 0x06003CA8 RID: 15528 RVA: 0x00101BA8 File Offset: 0x000FFDA8
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x06003CA9 RID: 15529 RVA: 0x00101BB4 File Offset: 0x000FFDB4
		public override void OnEnter()
		{
			if (this.gameObject.Value != null)
			{
				if (Camera.main != null)
				{
					Camera.main.gameObject.tag = "Untagged";
				}
				this.gameObject.Value.tag = "MainCamera";
			}
			base.Finish();
		}

		// Token: 0x04002E3E RID: 11838
		[CheckForComponent(typeof(Camera))]
		[Tooltip("The GameObject to set as the main camera (should have a Camera component).")]
		[RequiredField]
		public FsmGameObject gameObject;
	}
}
