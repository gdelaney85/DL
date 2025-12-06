using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000614 RID: 1556
	[Tooltip("Add an item to the end of an Array.")]
	[ActionCategory(ActionCategory.Array)]
	public class ArrayAdd : FsmStateAction
	{
		// Token: 0x06003413 RID: 13331 RVA: 0x000E3C20 File Offset: 0x000E1E20
		public override void Reset()
		{
			this.array = null;
			this.value = null;
		}

		// Token: 0x06003414 RID: 13332 RVA: 0x000E3C30 File Offset: 0x000E1E30
		public override void OnEnter()
		{
			this.DoAddValue();
			base.Finish();
		}

		// Token: 0x06003415 RID: 13333 RVA: 0x000E3C40 File Offset: 0x000E1E40
		private void DoAddValue()
		{
			this.array.Resize(this.array.Length + 1);
			this.value.UpdateValue();
			this.array.Set(this.array.Length - 1, this.value.GetValue());
		}

		// Token: 0x04002508 RID: 9480
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Array Variable to use.")]
		public FsmArray array;

		// Token: 0x04002509 RID: 9481
		[RequiredField]
		[Tooltip("Item to add.")]
		[MatchElementType("array")]
		public FsmVar value;
	}
}
