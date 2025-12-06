using System;

namespace SocialPoint.Social
{
	// Token: 0x0200056C RID: 1388
	public class FacebookUser
	{
		// Token: 0x06002F84 RID: 12164 RVA: 0x000D3E54 File Offset: 0x000D2054
		public FacebookUser(string id = "", string name = "", bool usesApp = false)
		{
			this.UserId = id;
			this.Name = name;
			this.UsesApp = usesApp;
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06002F85 RID: 12165 RVA: 0x000D3E7C File Offset: 0x000D207C
		// (set) Token: 0x06002F86 RID: 12166 RVA: 0x000D3E84 File Offset: 0x000D2084
		public string UserId { get; private set; }

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06002F87 RID: 12167 RVA: 0x000D3E90 File Offset: 0x000D2090
		// (set) Token: 0x06002F88 RID: 12168 RVA: 0x000D3E98 File Offset: 0x000D2098
		public string Name { get; private set; }

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06002F89 RID: 12169 RVA: 0x000D3EA4 File Offset: 0x000D20A4
		// (set) Token: 0x06002F8A RID: 12170 RVA: 0x000D3EAC File Offset: 0x000D20AC
		public string AccessToken { get; set; }

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06002F8B RID: 12171 RVA: 0x000D3EB8 File Offset: 0x000D20B8
		// (set) Token: 0x06002F8C RID: 12172 RVA: 0x000D3EC0 File Offset: 0x000D20C0
		public string PhotoUrl { get; set; }

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06002F8D RID: 12173 RVA: 0x000D3ECC File Offset: 0x000D20CC
		// (set) Token: 0x06002F8E RID: 12174 RVA: 0x000D3ED4 File Offset: 0x000D20D4
		public bool UsesApp { get; private set; }

		// Token: 0x06002F8F RID: 12175 RVA: 0x000D3EE0 File Offset: 0x000D20E0
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			FacebookUser facebookUser = obj as FacebookUser;
			return facebookUser != null && this == facebookUser;
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x000D3F0C File Offset: 0x000D210C
		public override int GetHashCode()
		{
			int result = 0;
			int.TryParse(this.UserId, out result);
			return result;
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x000D3F2C File Offset: 0x000D212C
		public override string ToString()
		{
			return string.Format("[FacebookUser: UserId={0}, Name={1}, AccessToken={2}, UsesApp={3}]", new object[]
			{
				this.UserId,
				this.Name,
				this.AccessToken,
				this.UsesApp
			});
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x000D3F74 File Offset: 0x000D2174
		public static bool operator ==(FacebookUser lu, FacebookUser ru)
		{
			if (object.ReferenceEquals(lu, null))
			{
				return object.ReferenceEquals(ru, null);
			}
			return !object.ReferenceEquals(ru, null) && lu.UserId == ru.UserId;
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x000D3FBC File Offset: 0x000D21BC
		public static bool operator !=(FacebookUser lu, FacebookUser ru)
		{
			return !(lu == ru);
		}
	}
}
