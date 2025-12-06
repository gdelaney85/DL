using System;
using System.Collections.Generic;
using System.Linq;
using Facebook.MiniJSON;

namespace Facebook.Unity
{
	// Token: 0x0200006A RID: 106
	public class AccessToken
	{
		// Token: 0x0600048E RID: 1166 RVA: 0x0001C290 File Offset: 0x0001A490
		internal AccessToken(string tokenString, string userId, DateTime expirationTime, IEnumerable<string> permissions, DateTime? lastRefresh)
		{
			if (string.IsNullOrEmpty(tokenString))
			{
				throw new ArgumentNullException("tokenString");
			}
			if (string.IsNullOrEmpty(userId))
			{
				throw new ArgumentNullException("userId");
			}
			if (expirationTime == DateTime.MinValue)
			{
				throw new ArgumentException("Expiration time is unassigned");
			}
			if (permissions == null)
			{
				throw new ArgumentNullException("permissions");
			}
			this.TokenString = tokenString;
			this.ExpirationTime = expirationTime;
			this.Permissions = permissions;
			this.UserId = userId;
			this.LastRefresh = lastRefresh;
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x0001C324 File Offset: 0x0001A524
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x0001C32C File Offset: 0x0001A52C
		public static AccessToken CurrentAccessToken { get; internal set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0001C334 File Offset: 0x0001A534
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x0001C33C File Offset: 0x0001A53C
		public string TokenString { get; private set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x0001C348 File Offset: 0x0001A548
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x0001C350 File Offset: 0x0001A550
		public DateTime ExpirationTime { get; private set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x0001C35C File Offset: 0x0001A55C
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x0001C364 File Offset: 0x0001A564
		public IEnumerable<string> Permissions { get; private set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0001C370 File Offset: 0x0001A570
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x0001C378 File Offset: 0x0001A578
		public string UserId { get; private set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x0001C384 File Offset: 0x0001A584
		// (set) Token: 0x0600049A RID: 1178 RVA: 0x0001C38C File Offset: 0x0001A58C
		public DateTime? LastRefresh { get; private set; }

		// Token: 0x0600049B RID: 1179 RVA: 0x0001C398 File Offset: 0x0001A598
		internal string ToJson()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary[LoginResult.PermissionsKey] = string.Join(",", this.Permissions.ToArray<string>());
			dictionary[LoginResult.ExpirationTimestampKey] = this.ExpirationTime.TotalSeconds().ToString();
			dictionary[LoginResult.AccessTokenKey] = this.TokenString;
			dictionary[LoginResult.UserIdKey] = this.UserId;
			if (this.LastRefresh != null)
			{
				dictionary["last_refresh"] = this.LastRefresh.Value.TotalSeconds().ToString();
			}
			return Json.Serialize(dictionary);
		}
	}
}
