using System;

namespace Spine
{
	// Token: 0x020003F7 RID: 1015
	public class EventData
	{
		// Token: 0x06002160 RID: 8544 RVA: 0x0009B5B4 File Offset: 0x000997B4
		public EventData(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name cannot be null.");
			}
			this.name = name;
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x0009B5D4 File Offset: 0x000997D4
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06002162 RID: 8546 RVA: 0x0009B5DC File Offset: 0x000997DC
		// (set) Token: 0x06002163 RID: 8547 RVA: 0x0009B5E4 File Offset: 0x000997E4
		public int Int { get; set; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x0009B5F0 File Offset: 0x000997F0
		// (set) Token: 0x06002165 RID: 8549 RVA: 0x0009B5F8 File Offset: 0x000997F8
		public float Float { get; set; }

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06002166 RID: 8550 RVA: 0x0009B604 File Offset: 0x00099804
		// (set) Token: 0x06002167 RID: 8551 RVA: 0x0009B60C File Offset: 0x0009980C
		public string String { get; set; }

		// Token: 0x06002168 RID: 8552 RVA: 0x0009B618 File Offset: 0x00099818
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x04001952 RID: 6482
		internal string name;
	}
}
