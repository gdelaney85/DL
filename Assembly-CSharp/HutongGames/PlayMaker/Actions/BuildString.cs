using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000640 RID: 1600
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Builds a String from other Strings.")]
	public class BuildString : FsmStateAction
	{
		// Token: 0x060034BA RID: 13498 RVA: 0x000E6218 File Offset: 0x000E4418
		public override void Reset()
		{
			this.stringParts = new FsmString[3];
			this.separator = null;
			this.addToEnd = true;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060034BB RID: 13499 RVA: 0x000E6248 File Offset: 0x000E4448
		public override void OnEnter()
		{
			this.DoBuildString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034BC RID: 13500 RVA: 0x000E6264 File Offset: 0x000E4464
		public override void OnUpdate()
		{
			this.DoBuildString();
		}

		// Token: 0x060034BD RID: 13501 RVA: 0x000E626C File Offset: 0x000E446C
		private void DoBuildString()
		{
			if (this.storeResult == null)
			{
				return;
			}
			this.result = string.Empty;
			for (int i = 0; i < this.stringParts.Length - 1; i++)
			{
				this.result += this.stringParts[i];
				this.result += this.separator.Value;
			}
			this.result += this.stringParts[this.stringParts.Length - 1];
			if (this.addToEnd.Value)
			{
				this.result += this.separator.Value;
			}
			this.storeResult.Value = this.result;
		}

		// Token: 0x040025BD RID: 9661
		[Tooltip("Array of Strings to combine.")]
		[RequiredField]
		public FsmString[] stringParts;

		// Token: 0x040025BE RID: 9662
		[Tooltip("Separator to insert between each String. E.g. space character.")]
		public FsmString separator;

		// Token: 0x040025BF RID: 9663
		[Tooltip("Add Separator to end of built string.")]
		public FsmBool addToEnd;

		// Token: 0x040025C0 RID: 9664
		[RequiredField]
		[Tooltip("Store the final String in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmString storeResult;

		// Token: 0x040025C1 RID: 9665
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x040025C2 RID: 9666
		private string result;
	}
}
