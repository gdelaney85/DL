using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

namespace SocialPoint.Login
{
	// Token: 0x0200050C RID: 1292
	public class AppRequest
	{
		// Token: 0x06002B20 RID: 11040 RVA: 0x000C671C File Offset: 0x000C491C
		public AppRequest()
		{
			this.Data = new AttrDic(null);
			this.Recipients = new List<User>();
		}

		// Token: 0x06002B21 RID: 11041 RVA: 0x000C673C File Offset: 0x000C493C
		public AppRequest(string type, AttrDic data = null) : this()
		{
			this.Type = type;
			if (data != null)
			{
				this.Data = data;
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06002B22 RID: 11042 RVA: 0x000C676C File Offset: 0x000C496C
		// (set) Token: 0x06002B23 RID: 11043 RVA: 0x000C6774 File Offset: 0x000C4974
		public List<User> Recipients { get; set; }

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06002B24 RID: 11044 RVA: 0x000C6780 File Offset: 0x000C4980
		// (set) Token: 0x06002B25 RID: 11045 RVA: 0x000C6788 File Offset: 0x000C4988
		public AttrDic Data { get; set; }

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06002B26 RID: 11046 RVA: 0x000C6794 File Offset: 0x000C4994
		// (set) Token: 0x06002B27 RID: 11047 RVA: 0x000C679C File Offset: 0x000C499C
		public string Type { get; set; }

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06002B28 RID: 11048 RVA: 0x000C67A8 File Offset: 0x000C49A8
		// (set) Token: 0x06002B29 RID: 11049 RVA: 0x000C67B0 File Offset: 0x000C49B0
		public string Title { get; set; }

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06002B2A RID: 11050 RVA: 0x000C67BC File Offset: 0x000C49BC
		// (set) Token: 0x06002B2B RID: 11051 RVA: 0x000C67C4 File Offset: 0x000C49C4
		public string Description { get; set; }

		// Token: 0x06002B2C RID: 11052 RVA: 0x000C67D0 File Offset: 0x000C49D0
		public void AddRecipient(User user)
		{
			this.Recipients.Add(user);
		}
	}
}
