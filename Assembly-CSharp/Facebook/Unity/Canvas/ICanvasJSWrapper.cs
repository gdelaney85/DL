using System;

namespace Facebook.Unity.Canvas
{
	// Token: 0x02000076 RID: 118
	internal interface ICanvasJSWrapper
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060004D9 RID: 1241
		string IntegrationMethodJs { get; }

		// Token: 0x060004DA RID: 1242
		string GetSDKVersion();

		// Token: 0x060004DB RID: 1243
		void ExternalCall(string functionName, params object[] args);

		// Token: 0x060004DC RID: 1244
		void DisableFullScreen();

		// Token: 0x060004DD RID: 1245
		void ExternalEval(string script);
	}
}
