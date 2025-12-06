using System;

namespace Spine
{
	// Token: 0x02000403 RID: 1027
	public class Polygon
	{
		// Token: 0x06002239 RID: 8761 RVA: 0x0009FDF4 File Offset: 0x0009DFF4
		public Polygon()
		{
			this.Vertices = new float[16];
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x0600223A RID: 8762 RVA: 0x0009FE0C File Offset: 0x0009E00C
		// (set) Token: 0x0600223B RID: 8763 RVA: 0x0009FE14 File Offset: 0x0009E014
		public float[] Vertices { get; set; }

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x0600223C RID: 8764 RVA: 0x0009FE20 File Offset: 0x0009E020
		// (set) Token: 0x0600223D RID: 8765 RVA: 0x0009FE28 File Offset: 0x0009E028
		public int Count { get; set; }
	}
}
