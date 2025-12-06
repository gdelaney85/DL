using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200081F RID: 2079
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Controls the appearance of Mouse Cursor.")]
	public class SetMouseCursor : FsmStateAction
	{
		// Token: 0x06003CC1 RID: 15553 RVA: 0x00102238 File Offset: 0x00100438
		public override void Reset()
		{
			this.cursorTexture = null;
			this.hideCursor = false;
			this.lockCursor = false;
		}

		// Token: 0x06003CC2 RID: 15554 RVA: 0x0010225C File Offset: 0x0010045C
		public override void OnEnter()
		{
			PlayMakerGUI.LockCursor = this.lockCursor.Value;
			PlayMakerGUI.HideCursor = this.hideCursor.Value;
			PlayMakerGUI.MouseCursor = this.cursorTexture.Value;
			base.Finish();
		}

		// Token: 0x04002E55 RID: 11861
		public FsmTexture cursorTexture;

		// Token: 0x04002E56 RID: 11862
		public FsmBool hideCursor;

		// Token: 0x04002E57 RID: 11863
		public FsmBool lockCursor;
	}
}
