using System;

namespace Facebook.Unity.Canvas
{
	// Token: 0x02000074 RID: 116
	internal interface ICanvasFacebookCallbackHandler : IFacebookCallbackHandler
	{
		// Token: 0x060004D5 RID: 1237
		void OnPayComplete(string message);

		// Token: 0x060004D6 RID: 1238
		void OnFacebookAuthResponseChange(string message);

		// Token: 0x060004D7 RID: 1239
		void OnUrlResponse(string message);

		// Token: 0x060004D8 RID: 1240
		void OnHideUnity(bool hide);
	}
}
