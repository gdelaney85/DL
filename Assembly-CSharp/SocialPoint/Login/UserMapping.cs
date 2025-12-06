using System;

namespace SocialPoint.Login
{
	// Token: 0x0200051F RID: 1311
	public struct UserMapping
	{
		// Token: 0x06002C68 RID: 11368 RVA: 0x000CB1CC File Offset: 0x000C93CC
		public UserMapping(string id, string provider)
		{
			this.Id = id;
			this.Provider = provider;
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06002C69 RID: 11369 RVA: 0x000CB1DC File Offset: 0x000C93DC
		// (set) Token: 0x06002C6A RID: 11370 RVA: 0x000CB1E4 File Offset: 0x000C93E4
		public string Id { get; set; }

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06002C6B RID: 11371 RVA: 0x000CB1F0 File Offset: 0x000C93F0
		// (set) Token: 0x06002C6C RID: 11372 RVA: 0x000CB1F8 File Offset: 0x000C93F8
		public string Provider { get; set; }
	}
}
