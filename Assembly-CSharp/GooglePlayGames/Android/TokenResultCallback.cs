using System;
using Com.Google.Android.Gms.Common.Api;

namespace GooglePlayGames.Android
{
	// Token: 0x0200011C RID: 284
	internal class TokenResultCallback : ResultCallbackProxy<TokenResult>
	{
		// Token: 0x060009B8 RID: 2488 RVA: 0x00025ABC File Offset: 0x00023CBC
		public TokenResultCallback(Action<int, string, string, string> callback)
		{
			this.callback = callback;
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00025ACC File Offset: 0x00023CCC
		public override void OnResult(TokenResult arg_Result_1)
		{
			this.callback(arg_Result_1.getStatus().getStatusCode(), arg_Result_1.getAccessToken(), arg_Result_1.getIdToken(), arg_Result_1.getEmail());
		}

		// Token: 0x040007E0 RID: 2016
		private Action<int, string, string, string> callback;
	}
}
