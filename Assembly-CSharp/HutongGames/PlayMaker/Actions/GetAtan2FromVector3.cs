using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000857 RID: 2135
	[ActionCategory(ActionCategory.Trigonometry)]
	[Tooltip("Get the Arc Tangent 2 as in atan2(y,x) from a vector 3, where you pick which is x and y from the vector 3. You can get the result in degrees, simply check on the RadToDeg conversion")]
	public class GetAtan2FromVector3 : FsmStateAction
	{
		// Token: 0x06003DB8 RID: 15800 RVA: 0x00106030 File Offset: 0x00104230
		public override void Reset()
		{
			this.vector3 = null;
			this.xAxis = GetAtan2FromVector3.aTan2EnumAxis.x;
			this.yAxis = GetAtan2FromVector3.aTan2EnumAxis.y;
			this.RadToDeg = true;
			this.everyFrame = false;
			this.angle = null;
		}

		// Token: 0x06003DB9 RID: 15801 RVA: 0x00106064 File Offset: 0x00104264
		public override void OnEnter()
		{
			this.DoATan();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003DBA RID: 15802 RVA: 0x00106080 File Offset: 0x00104280
		public override void OnUpdate()
		{
			this.DoATan();
		}

		// Token: 0x06003DBB RID: 15803 RVA: 0x00106088 File Offset: 0x00104288
		private void DoATan()
		{
			float x = this.vector3.Value.x;
			if (this.xAxis == GetAtan2FromVector3.aTan2EnumAxis.y)
			{
				x = this.vector3.Value.y;
			}
			else if (this.xAxis == GetAtan2FromVector3.aTan2EnumAxis.z)
			{
				x = this.vector3.Value.z;
			}
			float y = this.vector3.Value.y;
			if (this.yAxis == GetAtan2FromVector3.aTan2EnumAxis.x)
			{
				y = this.vector3.Value.x;
			}
			else if (this.yAxis == GetAtan2FromVector3.aTan2EnumAxis.z)
			{
				y = this.vector3.Value.z;
			}
			float num = Mathf.Atan2(y, x);
			if (this.RadToDeg.Value)
			{
				num *= 57.29578f;
			}
			this.angle.Value = num;
		}

		// Token: 0x04002F71 RID: 12145
		[Tooltip("The vector3 definition of the tan")]
		[RequiredField]
		public FsmVector3 vector3;

		// Token: 0x04002F72 RID: 12146
		[Tooltip("which axis in the vector3 to use as the x value of the tan")]
		[RequiredField]
		public GetAtan2FromVector3.aTan2EnumAxis xAxis;

		// Token: 0x04002F73 RID: 12147
		[Tooltip("which axis in the vector3 to use as the y value of the tan")]
		[RequiredField]
		public GetAtan2FromVector3.aTan2EnumAxis yAxis;

		// Token: 0x04002F74 RID: 12148
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The resulting angle. Note:If you want degrees, simply check RadToDeg")]
		public FsmFloat angle;

		// Token: 0x04002F75 RID: 12149
		[Tooltip("Check on if you want the angle expressed in degrees.")]
		public FsmBool RadToDeg;

		// Token: 0x04002F76 RID: 12150
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x02000858 RID: 2136
		public enum aTan2EnumAxis
		{
			// Token: 0x04002F78 RID: 12152
			x,
			// Token: 0x04002F79 RID: 12153
			y,
			// Token: 0x04002F7A RID: 12154
			z
		}
	}
}
