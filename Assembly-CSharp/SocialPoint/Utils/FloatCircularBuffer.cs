using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x02000591 RID: 1425
	public class FloatCircularBuffer : CircularBuffer<float>
	{
		// Token: 0x0600313C RID: 12604 RVA: 0x000D75A0 File Offset: 0x000D57A0
		public FloatCircularBuffer(int size) : base(size)
		{
		}

		// Token: 0x0600313D RID: 12605 RVA: 0x000D75AC File Offset: 0x000D57AC
		public override float Zero()
		{
			return 0f;
		}

		// Token: 0x0600313E RID: 12606 RVA: 0x000D75B4 File Offset: 0x000D57B4
		public override float Magnitude(float a)
		{
			return Mathf.Abs(a);
		}

		// Token: 0x0600313F RID: 12607 RVA: 0x000D75BC File Offset: 0x000D57BC
		public override float Add(float a, float b)
		{
			return a + b;
		}

		// Token: 0x06003140 RID: 12608 RVA: 0x000D75C4 File Offset: 0x000D57C4
		public override float Divide(float a, float b)
		{
			return a / b;
		}
	}
}
