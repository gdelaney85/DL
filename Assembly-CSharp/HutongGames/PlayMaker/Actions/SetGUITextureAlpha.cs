using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000807 RID: 2055
	[Tooltip("Sets the Alpha of the GUITexture attached to a Game Object. Useful for fading GUI elements in/out.")]
	[ActionCategory(ActionCategory.GUIElement)]
	public class SetGUITextureAlpha : ComponentAction<GUITexture>
	{
		// Token: 0x06003C59 RID: 15449 RVA: 0x00101274 File Offset: 0x000FF474
		public override void Reset()
		{
			this.gameObject = null;
			this.alpha = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003C5A RID: 15450 RVA: 0x00101294 File Offset: 0x000FF494
		public override void OnEnter()
		{
			this.DoGUITextureAlpha();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C5B RID: 15451 RVA: 0x001012B0 File Offset: 0x000FF4B0
		public override void OnUpdate()
		{
			this.DoGUITextureAlpha();
		}

		// Token: 0x06003C5C RID: 15452 RVA: 0x001012B8 File Offset: 0x000FF4B8
		private void DoGUITextureAlpha()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				Color color = base.guiTexture.color;
				base.guiTexture.color = new Color(color.r, color.g, color.b, this.alpha.Value);
			}
		}

		// Token: 0x04002E0E RID: 11790
		[RequiredField]
		[CheckForComponent(typeof(GUITexture))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E0F RID: 11791
		[RequiredField]
		public FsmFloat alpha;

		// Token: 0x04002E10 RID: 11792
		public bool everyFrame;
	}
}
