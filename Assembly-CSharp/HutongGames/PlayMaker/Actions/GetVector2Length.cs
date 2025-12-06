using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200085F RID: 2143
	[Tooltip("Get Vector2 Length.")]
	[ActionCategory(ActionCategory.Vector2)]
	public class GetVector2Length : FsmStateAction
	{
		// Token: 0x06003DD6 RID: 15830 RVA: 0x00106464 File Offset: 0x00104664
		public override void Reset()
		{
			this.vector2 = null;
			this.storeLength = null;
			this.everyFrame = false;
		}

		// Token: 0x06003DD7 RID: 15831 RVA: 0x0010647C File Offset: 0x0010467C
		public override void OnEnter()
		{
			this.DoVectorLength();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DD8 RID: 15832 RVA: 0x00106498 File Offset: 0x00104698
		public override void OnUpdate()
		{
			this.DoVectorLength();
		}

		// Token: 0x06003DD9 RID: 15833 RVA: 0x001064A0 File Offset: 0x001046A0
		private void DoVectorLength()
		{
			if (this.vector2 == null)
			{
				return;
			}
			if (this.storeLength == null)
			{
				return;
			}
			this.storeLength.Value = this.vector2.Value.magnitude;
		}

		// Token: 0x04002F8C RID: 12172
		[Tooltip("The Vector2 to get the length from")]
		public FsmVector2 vector2;

		// Token: 0x04002F8D RID: 12173
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Vector2 the length")]
		public FsmFloat storeLength;

		// Token: 0x04002F8E RID: 12174
		[Tooltip("Repeat every frame")]
		public bool everyFrame;
	}
}
