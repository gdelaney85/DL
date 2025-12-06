using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x02000594 RID: 1428
	public class Vector3CircularBuffer : CircularBuffer<Vector3>
	{
		// Token: 0x0600314B RID: 12619 RVA: 0x000D7630 File Offset: 0x000D5830
		public Vector3CircularBuffer(int size) : base(size)
		{
		}

		// Token: 0x0600314C RID: 12620 RVA: 0x000D763C File Offset: 0x000D583C
		public override Vector3 Zero()
		{
			return Vector3.zero;
		}

		// Token: 0x0600314D RID: 12621 RVA: 0x000D7644 File Offset: 0x000D5844
		public override float Magnitude(Vector3 a)
		{
			return a.magnitude;
		}

		// Token: 0x0600314E RID: 12622 RVA: 0x000D7650 File Offset: 0x000D5850
		public override Vector3 Add(Vector3 a, Vector3 b)
		{
			return a + b;
		}

		// Token: 0x0600314F RID: 12623 RVA: 0x000D765C File Offset: 0x000D585C
		public override Vector3 Divide(Vector3 a, float b)
		{
			return a / b;
		}
	}
}
