using System;

namespace SocialPoint.Social
{
	// Token: 0x0200056F RID: 1391
	public struct FacebookWallPostAction
	{
		// Token: 0x06002FBA RID: 12218 RVA: 0x000D42C0 File Offset: 0x000D24C0
		public FacebookWallPostAction(string name, string link)
		{
			this.name = name;
			this.link = link;
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06002FBB RID: 12219 RVA: 0x000D42D0 File Offset: 0x000D24D0
		// (set) Token: 0x06002FBC RID: 12220 RVA: 0x000D42D8 File Offset: 0x000D24D8
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002FBD RID: 12221 RVA: 0x000D42E4 File Offset: 0x000D24E4
		// (set) Token: 0x06002FBE RID: 12222 RVA: 0x000D42EC File Offset: 0x000D24EC
		public string Link
		{
			get
			{
				return this.link;
			}
			set
			{
				this.link = value;
			}
		}

		// Token: 0x040021C5 RID: 8645
		private string name;

		// Token: 0x040021C6 RID: 8646
		private string link;
	}
}
