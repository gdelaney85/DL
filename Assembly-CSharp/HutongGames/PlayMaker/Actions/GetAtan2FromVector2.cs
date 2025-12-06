using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000856 RID: 2134
	[Tooltip("Get the Arc Tangent 2 as in atan2(y,x) from a vector 2. You can get the result in degrees, simply check on the RadToDeg conversion")]
	[ActionCategory(ActionCategory.Trigonometry)]
	public class GetAtan2FromVector2 : FsmStateAction
	{
		// Token: 0x06003DB3 RID: 15795 RVA: 0x00105F80 File Offset: 0x00104180
		public override void Reset()
		{
			this.vector2 = null;
			this.RadToDeg = true;
			this.everyFrame = false;
			this.angle = null;
		}

		// Token: 0x06003DB4 RID: 15796 RVA: 0x00105FA4 File Offset: 0x001041A4
		public override void OnEnter()
		{
			this.DoATan();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DB5 RID: 15797 RVA: 0x00105FC0 File Offset: 0x001041C0
		public override void OnUpdate()
		{
			this.DoATan();
		}

		// Token: 0x06003DB6 RID: 15798 RVA: 0x00105FC8 File Offset: 0x001041C8
		private void DoATan()
		{
			float num = Mathf.Atan2(this.vector2.Value.y, this.vector2.Value.x);
			if (this.RadToDeg.Value)
			{
				num *= 57.29578f;
			}
			this.angle.Value = num;
		}

		// Token: 0x04002F6D RID: 12141
		[RequiredField]
		[Tooltip("The vector2 of the tan")]
		public FsmVector2 vector2;

		// Token: 0x04002F6E RID: 12142
		[RequiredField]
		[Tooltip("The resulting angle. Note:If you want degrees, simply check RadToDeg")]
		[UIHint(UIHint.Variable)]
		public FsmFloat angle;

		// Token: 0x04002F6F RID: 12143
		[Tooltip("Check on if you want the angle expressed in degrees.")]
		public FsmBool RadToDeg;

		// Token: 0x04002F70 RID: 12144
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
