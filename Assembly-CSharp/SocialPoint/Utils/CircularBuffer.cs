using System;

namespace SocialPoint.Utils
{
	// Token: 0x02000590 RID: 1424
	public abstract class CircularBuffer<T>
	{
		// Token: 0x0600312D RID: 12589 RVA: 0x000D7324 File Offset: 0x000D5524
		public CircularBuffer(int size)
		{
			this.buffer = new T[size];
			this.Reset();
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x0600312E RID: 12590 RVA: 0x000D7340 File Offset: 0x000D5540
		public int Count
		{
			get
			{
				return (this.count <= this.buffer.Length) ? this.count : this.buffer.Length;
			}
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x000D7374 File Offset: 0x000D5574
		public void Reset()
		{
			this.count = 0;
		}

		// Token: 0x06003130 RID: 12592 RVA: 0x000D7380 File Offset: 0x000D5580
		public void Add(T item)
		{
			int num = this.count % this.buffer.Length;
			this.buffer[num] = item;
			this.count++;
		}

		// Token: 0x06003131 RID: 12593 RVA: 0x000D73B8 File Offset: 0x000D55B8
		public T GetItemAt(int index)
		{
			int num = index % this.buffer.Length;
			return this.buffer[num];
		}

		// Token: 0x06003132 RID: 12594
		public abstract T Zero();

		// Token: 0x06003133 RID: 12595
		public abstract float Magnitude(T a);

		// Token: 0x06003134 RID: 12596
		public abstract T Add(T a, T b);

		// Token: 0x06003135 RID: 12597
		public abstract T Divide(T a, float b);

		// Token: 0x06003136 RID: 12598 RVA: 0x000D73DC File Offset: 0x000D55DC
		public float GetMagnitude()
		{
			return this.GetMagnitude(this.Count);
		}

		// Token: 0x06003137 RID: 12599 RVA: 0x000D73EC File Offset: 0x000D55EC
		public float GetMagnitude(int nSamples)
		{
			float num = 0f;
			int num2 = Math.Min(this.Count, nSamples);
			if (num2 == 0)
			{
				return num;
			}
			for (int i = 1; i <= num2; i++)
			{
				T a = this.Zero();
				float num3 = 0f;
				int num4 = this.count - i;
				if (num4 >= 0)
				{
					int num5 = num4 % this.buffer.Length;
					a = this.buffer[num5];
					num3 = this.Magnitude(a);
				}
				num += num3;
			}
			return num;
		}

		// Token: 0x06003138 RID: 12600 RVA: 0x000D7470 File Offset: 0x000D5670
		public float GetAverageMagnitude()
		{
			return this.GetAverageMagnitude(this.Count);
		}

		// Token: 0x06003139 RID: 12601 RVA: 0x000D7480 File Offset: 0x000D5680
		public float GetAverageMagnitude(int nSamples)
		{
			float num = 0f;
			int num2 = Math.Min(this.Count, nSamples);
			if (num2 == 0)
			{
				return num;
			}
			for (int i = 1; i <= num2; i++)
			{
				T a = this.Zero();
				float num3 = 0f;
				int num4 = this.count - i;
				if (num4 >= 0)
				{
					int num5 = num4 % this.buffer.Length;
					a = this.buffer[num5];
					num3 = this.Magnitude(a);
				}
				num += num3;
			}
			return num / (float)num2;
		}

		// Token: 0x0600313A RID: 12602 RVA: 0x000D7508 File Offset: 0x000D5708
		public T GetAverage()
		{
			return this.GetAverage(this.Count);
		}

		// Token: 0x0600313B RID: 12603 RVA: 0x000D7518 File Offset: 0x000D5718
		public T GetAverage(int nSamples)
		{
			T t = default(T);
			int num = Math.Min(this.Count, nSamples);
			if (num == 0)
			{
				return t;
			}
			for (int i = 1; i <= num; i++)
			{
				T b = this.Zero();
				int num2 = this.count - i;
				if (num2 >= 0)
				{
					int num3 = num2 % this.buffer.Length;
					b = this.buffer[num3];
				}
				t = this.Add(t, b);
			}
			return this.Divide(t, (float)num);
		}

		// Token: 0x0400226D RID: 8813
		protected T[] buffer;

		// Token: 0x0400226E RID: 8814
		protected int count;
	}
}
