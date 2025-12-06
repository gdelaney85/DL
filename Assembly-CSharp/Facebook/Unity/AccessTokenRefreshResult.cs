using System;

namespace Facebook.Unity
{
	// Token: 0x020000A6 RID: 166
	internal class AccessTokenRefreshResult : ResultBase, IAccessTokenRefreshResult, IResult
	{
		// Token: 0x060006A1 RID: 1697 RVA: 0x0001FF34 File Offset: 0x0001E134
		public AccessTokenRefreshResult(string result) : base(result)
		{
			if (this.ResultDictionary != null && this.ResultDictionary.ContainsKey(LoginResult.AccessTokenKey))
			{
				this.AccessToken = Utilities.ParseAccessTokenFromResult(this.ResultDictionary);
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0001FF7C File Offset: 0x0001E17C
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x0001FF84 File Offset: 0x0001E184
		public AccessToken AccessToken { get; private set; }
	}
}
