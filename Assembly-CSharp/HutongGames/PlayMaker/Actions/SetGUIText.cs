using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000805 RID: 2053
	[Tooltip("Sets the Text used by the GUIText Component attached to a Game Object.")]
	[ActionCategory(ActionCategory.GUIElement)]
	public class SetGUIText : ComponentAction<GUIText>
	{
		// Token: 0x06003C51 RID: 15441 RVA: 0x00101188 File Offset: 0x000FF388
		public override void Reset()
		{
			this.gameObject = null;
			this.text = string.Empty;
		}

		// Token: 0x06003C52 RID: 15442 RVA: 0x001011A4 File Offset: 0x000FF3A4
		public override void OnEnter()
		{
			this.DoSetGUIText();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C53 RID: 15443 RVA: 0x001011C0 File Offset: 0x000FF3C0
		public override void OnUpdate()
		{
			this.DoSetGUIText();
		}

		// Token: 0x06003C54 RID: 15444 RVA: 0x001011C8 File Offset: 0x000FF3C8
		private void DoSetGUIText()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.guiText.text = this.text.Value;
			}
		}

		// Token: 0x04002E09 RID: 11785
		[RequiredField]
		[CheckForComponent(typeof(GUIText))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E0A RID: 11786
		[UIHint(UIHint.TextArea)]
		public FsmString text;

		// Token: 0x04002E0B RID: 11787
		public bool everyFrame;
	}
}
