using System;
using UnityEngine;

namespace Facebook.Unity.Canvas
{
	// Token: 0x02000072 RID: 114
	internal class CanvasJSWrapper : ICanvasJSWrapper
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x0001D038 File Offset: 0x0001B238
		public string IntegrationMethodJs
		{
			get
			{
				TextAsset textAsset = Resources.Load("JSSDKBindings") as TextAsset;
				if (textAsset)
				{
					return textAsset.text;
				}
				return null;
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001D068 File Offset: 0x0001B268
		public string GetSDKVersion()
		{
			return "v2.5";
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001D070 File Offset: 0x0001B270
		public void ExternalCall(string functionName, params object[] args)
		{
			Application.ExternalCall(functionName, args);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0001D07C File Offset: 0x0001B27C
		public void ExternalEval(string script)
		{
			Application.ExternalEval(script);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001D084 File Offset: 0x0001B284
		public void DisableFullScreen()
		{
			if (Screen.fullScreen)
			{
				Screen.fullScreen = false;
			}
		}

		// Token: 0x040005A3 RID: 1443
		private const string JSSDKBindingFileName = "JSSDKBindings";
	}
}
