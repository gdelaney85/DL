using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000863 RID: 2147
	[ActionCategory(ActionCategory.Vector2)]
	[Tooltip("Sets the XY channels of a Vector2 Variable. To leave any channel unchanged, set variable to 'None'.")]
	public class SetVector2XY : FsmStateAction
	{
		// Token: 0x06003DE8 RID: 15848 RVA: 0x001066D4 File Offset: 0x001048D4
		public override void Reset()
		{
			this.vector2Variable = null;
			this.vector2Value = null;
			this.x = new FsmFloat
			{
				UseVariable = true
			};
			this.y = new FsmFloat
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x06003DE9 RID: 15849 RVA: 0x00106720 File Offset: 0x00104920
		public override void OnEnter()
		{
			this.DoSetVector2XYZ();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DEA RID: 15850 RVA: 0x0010673C File Offset: 0x0010493C
		public override void OnUpdate()
		{
			this.DoSetVector2XYZ();
		}

		// Token: 0x06003DEB RID: 15851 RVA: 0x00106744 File Offset: 0x00104944
		private void DoSetVector2XYZ()
		{
			if (this.vector2Variable == null)
			{
				return;
			}
			Vector2 value = this.vector2Variable.Value;
			if (!this.vector2Value.IsNone)
			{
				value = this.vector2Value.Value;
			}
			if (!this.x.IsNone)
			{
				value.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				value.y = this.y.Value;
			}
			this.vector2Variable.Value = value;
		}

		// Token: 0x04002F99 RID: 12185
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The vector2 target")]
		public FsmVector2 vector2Variable;

		// Token: 0x04002F9A RID: 12186
		[Tooltip("The vector2 source")]
		[UIHint(UIHint.Variable)]
		public FsmVector2 vector2Value;

		// Token: 0x04002F9B RID: 12187
		[Tooltip("The x component. Override vector2Value if set")]
		public FsmFloat x;

		// Token: 0x04002F9C RID: 12188
		[Tooltip("The y component.Override vector2Value if set")]
		public FsmFloat y;

		// Token: 0x04002F9D RID: 12189
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
