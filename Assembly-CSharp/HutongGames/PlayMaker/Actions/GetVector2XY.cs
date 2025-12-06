using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000860 RID: 2144
	[Tooltip("Get the XY channels of a Vector2 Variable and store them in Float Variables.")]
	[ActionCategory(ActionCategory.Vector2)]
	public class GetVector2XY : FsmStateAction
	{
		// Token: 0x06003DDB RID: 15835 RVA: 0x001064EC File Offset: 0x001046EC
		public override void Reset()
		{
			this.vector2Variable = null;
			this.storeX = null;
			this.storeY = null;
			this.everyFrame = false;
		}

		// Token: 0x06003DDC RID: 15836 RVA: 0x0010650C File Offset: 0x0010470C
		public override void OnEnter()
		{
			this.DoGetVector2XYZ();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DDD RID: 15837 RVA: 0x00106528 File Offset: 0x00104728
		public override void OnUpdate()
		{
			this.DoGetVector2XYZ();
		}

		// Token: 0x06003DDE RID: 15838 RVA: 0x00106530 File Offset: 0x00104730
		private void DoGetVector2XYZ()
		{
			if (this.vector2Variable == null)
			{
				return;
			}
			if (this.storeX != null)
			{
				this.storeX.Value = this.vector2Variable.Value.x;
			}
			if (this.storeY != null)
			{
				this.storeY.Value = this.vector2Variable.Value.y;
			}
		}

		// Token: 0x04002F8F RID: 12175
		[Tooltip("The vector2 source")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector2 vector2Variable;

		// Token: 0x04002F90 RID: 12176
		[Tooltip("The x component")]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeX;

		// Token: 0x04002F91 RID: 12177
		[UIHint(UIHint.Variable)]
		[Tooltip("The y component")]
		public FsmFloat storeY;

		// Token: 0x04002F92 RID: 12178
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
