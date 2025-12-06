using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200070A RID: 1802
	[Tooltip("Get the individual fields of a Rect Variable and store them in Float Variables.")]
	[ActionCategory(ActionCategory.Rect)]
	public class GetRectFields : FsmStateAction
	{
		// Token: 0x060037EF RID: 14319 RVA: 0x000F12FC File Offset: 0x000EF4FC
		public override void Reset()
		{
			this.rectVariable = null;
			this.storeX = null;
			this.storeY = null;
			this.storeWidth = null;
			this.storeHeight = null;
			this.everyFrame = false;
		}

		// Token: 0x060037F0 RID: 14320 RVA: 0x000F1334 File Offset: 0x000EF534
		public override void OnEnter()
		{
			this.DoGetRectFields();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037F1 RID: 14321 RVA: 0x000F1350 File Offset: 0x000EF550
		public override void OnUpdate()
		{
			this.DoGetRectFields();
		}

		// Token: 0x060037F2 RID: 14322 RVA: 0x000F1358 File Offset: 0x000EF558
		private void DoGetRectFields()
		{
			if (this.rectVariable.IsNone)
			{
				return;
			}
			this.storeX.Value = this.rectVariable.Value.x;
			this.storeY.Value = this.rectVariable.Value.y;
			this.storeWidth.Value = this.rectVariable.Value.width;
			this.storeHeight.Value = this.rectVariable.Value.height;
		}

		// Token: 0x04002932 RID: 10546
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmRect rectVariable;

		// Token: 0x04002933 RID: 10547
		[UIHint(UIHint.Variable)]
		public FsmFloat storeX;

		// Token: 0x04002934 RID: 10548
		[UIHint(UIHint.Variable)]
		public FsmFloat storeY;

		// Token: 0x04002935 RID: 10549
		[UIHint(UIHint.Variable)]
		public FsmFloat storeWidth;

		// Token: 0x04002936 RID: 10550
		[UIHint(UIHint.Variable)]
		public FsmFloat storeHeight;

		// Token: 0x04002937 RID: 10551
		public bool everyFrame;
	}
}
