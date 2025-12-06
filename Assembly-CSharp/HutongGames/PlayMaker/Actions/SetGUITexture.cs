using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000806 RID: 2054
	[Tooltip("Sets the Texture used by the GUITexture attached to a Game Object.")]
	[ActionCategory(ActionCategory.GUIElement)]
	public class SetGUITexture : ComponentAction<GUITexture>
	{
		// Token: 0x06003C56 RID: 15446 RVA: 0x00101214 File Offset: 0x000FF414
		public override void Reset()
		{
			this.gameObject = null;
			this.texture = null;
		}

		// Token: 0x06003C57 RID: 15447 RVA: 0x00101224 File Offset: 0x000FF424
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.guiTexture.texture = this.texture.Value;
			}
			base.Finish();
		}

		// Token: 0x04002E0C RID: 11788
		[CheckForComponent(typeof(GUITexture))]
		[RequiredField]
		[Tooltip("The GameObject that owns the GUITexture.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E0D RID: 11789
		[Tooltip("Texture to apply.")]
		public FsmTexture texture;
	}
}
