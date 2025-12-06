using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000615 RID: 1557
	[ActionCategory(ActionCategory.Array)]
	[Tooltip("Add values to an array.")]
	public class ArrayAddRange : FsmStateAction
	{
		// Token: 0x06003417 RID: 13335 RVA: 0x000E3C9C File Offset: 0x000E1E9C
		public override void Reset()
		{
			this.array = null;
			this.variables = new FsmVar[2];
		}

		// Token: 0x06003418 RID: 13336 RVA: 0x000E3CB4 File Offset: 0x000E1EB4
		public override void OnEnter()
		{
			this.DoAddRange();
			base.Finish();
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x000E3CC4 File Offset: 0x000E1EC4
		private void DoAddRange()
		{
			int num = this.variables.Length;
			if (num > 0)
			{
				this.array.Resize(this.array.Length + num);
				foreach (FsmVar fsmVar in this.variables)
				{
					this.array.Set(this.array.Length - num, fsmVar.GetValue());
					num--;
				}
			}
		}

		// Token: 0x0400250A RID: 9482
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The Array Variable to use.")]
		public FsmArray array;

		// Token: 0x0400250B RID: 9483
		[MatchElementType("array")]
		[RequiredField]
		[Tooltip("The variables to add.")]
		public FsmVar[] variables;
	}
}
