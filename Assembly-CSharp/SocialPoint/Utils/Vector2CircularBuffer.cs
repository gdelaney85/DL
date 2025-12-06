using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x02000593 RID: 1427
	public class Vector2CircularBuffer : CircularBuffer<Vector2>
	{
		// Token: 0x06003146 RID: 12614 RVA: 0x000D75F8 File Offset: 0x000D57F8
		public Vector2CircularBuffer(int size) : base(size)
		{
		}

		// Token: 0x06003147 RID: 12615 RVA: 0x000D7604 File Offset: 0x000D5804
		public override Vector2 Zero()
		{
			return Vector2.zero;
		}

		// Token: 0x06003148 RID: 12616 RVA: 0x000D760C File Offset: 0x000D580C
		public override float Magnitude(Vector2 a)
		{
			return a.magnitude;
		}

		// Token: 0x06003149 RID: 12617 RVA: 0x000D7618 File Offset: 0x000D5818
		public override Vector2 Add(Vector2 a, Vector2 b)
		{
			return a + b;
		}

		// Token: 0x0600314A RID: 12618 RVA: 0x000D7624 File Offset: 0x000D5824
		public override Vector2 Divide(Vector2 a, float b)
		{
			return a / b;
		}
	}
}
