using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x02000592 RID: 1426
	public class IntCircularBuffer : CircularBuffer<int>
	{
		// Token: 0x06003141 RID: 12609 RVA: 0x000D75CC File Offset: 0x000D57CC
		public IntCircularBuffer(int size) : base(size)
		{
		}

		// Token: 0x06003142 RID: 12610 RVA: 0x000D75D8 File Offset: 0x000D57D8
		public override int Zero()
		{
			return 0;
		}

		// Token: 0x06003143 RID: 12611 RVA: 0x000D75DC File Offset: 0x000D57DC
		public override float Magnitude(int a)
		{
			return (float)Mathf.Abs(a);
		}

		// Token: 0x06003144 RID: 12612 RVA: 0x000D75E8 File Offset: 0x000D57E8
		public override int Add(int a, int b)
		{
			return a + b;
		}

		// Token: 0x06003145 RID: 12613 RVA: 0x000D75F0 File Offset: 0x000D57F0
		public override int Divide(int a, float b)
		{
			return a / (int)b;
		}
	}
}
