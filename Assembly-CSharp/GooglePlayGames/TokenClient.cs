using System;

namespace GooglePlayGames
{
	// Token: 0x020001F2 RID: 498
	internal interface TokenClient
	{
		// Token: 0x0600104D RID: 4173
		string GetEmail();

		// Token: 0x0600104E RID: 4174
		string GetAccessToken();

		// Token: 0x0600104F RID: 4175
		string GetAuthorizationCode(string serverClientId);

		// Token: 0x06001050 RID: 4176
		string GetIdToken(string serverClientId);

		// Token: 0x06001051 RID: 4177
		void SetRationale(string rationale);
	}
}
