using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000862 RID: 2146
	[Tooltip("Sets the value of a Vector2 Variable.")]
	[ActionCategory(ActionCategory.Vector2)]
	public class SetVector2Value : FsmStateAction
	{
		// Token: 0x06003DE4 RID: 15844 RVA: 0x00106670 File Offset: 0x00104870
		public override void Reset()
		{
			this.vector2Variable = null;
			this.vector2Value = null;
			this.everyFrame = false;
		}

		// Token: 0x06003DE5 RID: 15845 RVA: 0x00106688 File Offset: 0x00104888
		public override void OnEnter()
		{
			this.vector2Variable.Value = this.vector2Value.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DE6 RID: 15846 RVA: 0x001066B4 File Offset: 0x001048B4
		public override void OnUpdate()
		{
			this.vector2Variable.Value = this.vector2Value.Value;
		}

		// Token: 0x04002F96 RID: 12182
		[Tooltip("The vector2 target")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector2 vector2Variable;

		// Token: 0x04002F97 RID: 12183
		[RequiredField]
		[Tooltip("The vector2 source")]
		public FsmVector2 vector2Value;

		// Token: 0x04002F98 RID: 12184
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
