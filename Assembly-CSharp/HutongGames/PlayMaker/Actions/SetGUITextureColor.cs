using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000808 RID: 2056
	[Tooltip("Sets the Color of the GUITexture attached to a Game Object.")]
	[ActionCategory(ActionCategory.GUIElement)]
	public class SetGUITextureColor : ComponentAction<GUITexture>
	{
		// Token: 0x06003C5E RID: 15454 RVA: 0x00101328 File Offset: 0x000FF528
		public override void Reset()
		{
			this.gameObject = null;
			this.color = Color.white;
			this.everyFrame = false;
		}

		// Token: 0x06003C5F RID: 15455 RVA: 0x00101348 File Offset: 0x000FF548
		public override void OnEnter()
		{
			this.DoSetGUITextureColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C60 RID: 15456 RVA: 0x00101364 File Offset: 0x000FF564
		public override void OnUpdate()
		{
			this.DoSetGUITextureColor();
		}

		// Token: 0x06003C61 RID: 15457 RVA: 0x0010136C File Offset: 0x000FF56C
		private void DoSetGUITextureColor()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.guiTexture.color = this.color.Value;
			}
		}

		// Token: 0x04002E11 RID: 11793
		[RequiredField]
		[CheckForComponent(typeof(GUITexture))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E12 RID: 11794
		[RequiredField]
		public FsmColor color;

		// Token: 0x04002E13 RID: 11795
		public bool everyFrame;
	}
}
