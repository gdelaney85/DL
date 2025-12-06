using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000616 RID: 1558
	[Tooltip("Sets all items in an Array to their default value: 0, empty string, false, or null depending on their type. Optionally defines a reset value to use.")]
	[ActionCategory(ActionCategory.Array)]
	public class ArrayClear : FsmStateAction
	{
		// Token: 0x0600341B RID: 13339 RVA: 0x000E3D44 File Offset: 0x000E1F44
		public override void Reset()
		{
			this.array = null;
			this.resetValue = new FsmVar
			{
				useVariable = true
			};
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x000E3D6C File Offset: 0x000E1F6C
		public override void OnEnter()
		{
			int length = this.array.Length;
			this.array.Reset();
			this.array.Resize(length);
			if (!this.resetValue.IsNone)
			{
				object value = this.resetValue.GetValue();
				for (int i = 0; i < length; i++)
				{
					this.array.Set(i, value);
				}
			}
			base.Finish();
		}

		// Token: 0x0400250C RID: 9484
		[Tooltip("The Array Variable to clear.")]
		[UIHint(UIHint.Variable)]
		public FsmArray array;

		// Token: 0x0400250D RID: 9485
		[MatchElementType("array")]
		[Tooltip("Optional reset value. Leave as None for default value.")]
		public FsmVar resetValue;
	}
}
