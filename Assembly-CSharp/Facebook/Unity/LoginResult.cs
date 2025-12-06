using System;

namespace Facebook.Unity
{
	// Token: 0x020000B9 RID: 185
	internal class LoginResult : ResultBase, ILoginResult, IResult
	{
		// Token: 0x060006CE RID: 1742 RVA: 0x000202C4 File Offset: 0x0001E4C4
		internal LoginResult(string response) : base(response)
		{
			if (this.ResultDictionary != null && this.ResultDictionary.ContainsKey(LoginResult.AccessTokenKey))
			{
				this.AccessToken = Utilities.ParseAccessTokenFromResult(this.ResultDictionary);
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x00020394 File Offset: 0x0001E594
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x0002039C File Offset: 0x0001E59C
		public AccessToken AccessToken { get; private set; }

		// Token: 0x04000617 RID: 1559
		public const string LastRefreshKey = "last_refresh";

		// Token: 0x04000618 RID: 1560
		public static readonly string UserIdKey = (!Constants.IsWeb) ? "user_id" : "userID";

		// Token: 0x04000619 RID: 1561
		public static readonly string ExpirationTimestampKey = (!Constants.IsWeb) ? "expiration_timestamp" : "expiresIn";

		// Token: 0x0400061A RID: 1562
		public static readonly string PermissionsKey = (!Constants.IsWeb) ? "permissions" : "grantedScopes";

		// Token: 0x0400061B RID: 1563
		public static readonly string AccessTokenKey = (!Constants.IsWeb) ? "access_token" : "accessToken";
	}
}
