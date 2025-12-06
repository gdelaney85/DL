using System;
using UnityEngine;

namespace SocialPoint.Animation
{
	// Token: 0x02000438 RID: 1080
	public class BezierProjectile : MonoBehaviour
	{
		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x060023B4 RID: 9140 RVA: 0x000AB9C8 File Offset: 0x000A9BC8
		public float Length
		{
			get
			{
				return this.m_fLength;
			}
		}

		// Token: 0x060023B5 RID: 9141 RVA: 0x000AB9D0 File Offset: 0x000A9BD0
		public void Bezier(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3)
		{
			this.p0 = v0;
			this.p1 = v1;
			this.p2 = v2;
			this.p3 = v3;
		}

		// Token: 0x060023B6 RID: 9142 RVA: 0x000AB9F0 File Offset: 0x000A9BF0
		public Vector3 GetPointAtTime(float t)
		{
			this.CheckConstant();
			float num = t * t;
			float num2 = t * t * t;
			float x = this.Ax * num2 + this.Bx * num + this.Cx * t + this.p0.x;
			float y = this.Ay * num2 + this.By * num + this.Cy * t + this.p0.y;
			float z = this.Az * num2 + this.Bz * num + this.Cz * t + this.p0.z;
			return new Vector3(x, y, z);
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x000ABA8C File Offset: 0x000A9C8C
		private void SetConstant()
		{
			this.Cx = 3f * (this.p0.x + this.p1.x - this.p0.x);
			this.Bx = 3f * (this.p3.x + this.p2.x - (this.p0.x + this.p1.x)) - this.Cx;
			this.Ax = this.p3.x - this.p0.x - this.Cx - this.Bx;
			this.Cy = 3f * (this.p0.y + this.p1.y - this.p0.y);
			this.By = 3f * (this.p3.y + this.p2.y - (this.p0.y + this.p1.y)) - this.Cy;
			this.Ay = this.p3.y - this.p0.y - this.Cy - this.By;
			this.Cz = 3f * (this.p0.z + this.p1.z - this.p0.z);
			this.Bz = 3f * (this.p3.z + this.p2.z - (this.p0.z + this.p1.z)) - this.Cz;
			this.Az = this.p3.z - this.p0.z - this.Cz - this.Bz;
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x000ABC70 File Offset: 0x000A9E70
		private void CheckConstant()
		{
			if (this.p0 != this.b0 || this.p1 != this.b1 || this.p2 != this.b2 || this.p3 != this.b3)
			{
				this.SetConstant();
				this.b0 = this.p0;
				this.b1 = this.p1;
				this.b2 = this.p2;
				this.b3 = this.p3;
			}
		}

		// Token: 0x04001AD2 RID: 6866
		private Vector3 p0;

		// Token: 0x04001AD3 RID: 6867
		private Vector3 p1;

		// Token: 0x04001AD4 RID: 6868
		private Vector3 p2;

		// Token: 0x04001AD5 RID: 6869
		private Vector3 p3;

		// Token: 0x04001AD6 RID: 6870
		private Vector3 b0 = Vector3.zero;

		// Token: 0x04001AD7 RID: 6871
		private Vector3 b1 = Vector3.zero;

		// Token: 0x04001AD8 RID: 6872
		private Vector3 b2 = Vector3.zero;

		// Token: 0x04001AD9 RID: 6873
		private Vector3 b3 = Vector3.zero;

		// Token: 0x04001ADA RID: 6874
		private float Ax;

		// Token: 0x04001ADB RID: 6875
		private float Ay;

		// Token: 0x04001ADC RID: 6876
		private float Az;

		// Token: 0x04001ADD RID: 6877
		private float Bx;

		// Token: 0x04001ADE RID: 6878
		private float By;

		// Token: 0x04001ADF RID: 6879
		private float Bz;

		// Token: 0x04001AE0 RID: 6880
		private float Cx;

		// Token: 0x04001AE1 RID: 6881
		private float Cy;

		// Token: 0x04001AE2 RID: 6882
		private float Cz;

		// Token: 0x04001AE3 RID: 6883
		public int m_iLengthNumSteps = 50;

		// Token: 0x04001AE4 RID: 6884
		protected float m_fLength;
	}
}
