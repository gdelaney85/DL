using System;

namespace Spine
{
	// Token: 0x020003EC RID: 1004
	public abstract class Attachment
	{
		// Token: 0x06002073 RID: 8307 RVA: 0x00099FB0 File Offset: 0x000981B0
		public Attachment(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name cannot be null.");
			}
			this.Name = name;
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06002074 RID: 8308 RVA: 0x00099FD0 File Offset: 0x000981D0
		// (set) Token: 0x06002075 RID: 8309 RVA: 0x00099FD8 File Offset: 0x000981D8
		public string Name { get; private set; }

		// Token: 0x06002076 RID: 8310 RVA: 0x00099FE4 File Offset: 0x000981E4
		public override string ToString()
		{
			return this.Name;
		}
	}
}
