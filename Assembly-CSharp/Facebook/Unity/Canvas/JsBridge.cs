using System;
using UnityEngine;

namespace Facebook.Unity.Canvas
{
	// Token: 0x02000077 RID: 119
	internal class JsBridge : MonoBehaviour
	{
		// Token: 0x060004DF RID: 1247 RVA: 0x0001D0A0 File Offset: 0x0001B2A0
		public void Start()
		{
			this.facebook = ComponentFactory.GetComponent<CanvasFacebookGameObject>(ComponentFactory.IfNotExist.ReturnNull);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0001D0B0 File Offset: 0x0001B2B0
		public void OnLoginComplete(string responseJsonData = "")
		{
			this.facebook.OnLoginComplete(responseJsonData);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001D0C0 File Offset: 0x0001B2C0
		public void OnFacebookAuthResponseChange(string responseJsonData = "")
		{
			this.facebook.OnFacebookAuthResponseChange(responseJsonData);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0001D0D0 File Offset: 0x0001B2D0
		public void OnPayComplete(string responseJsonData = "")
		{
			this.facebook.OnPayComplete(responseJsonData);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001D0E0 File Offset: 0x0001B2E0
		public void OnAppRequestsComplete(string responseJsonData = "")
		{
			this.facebook.OnAppRequestsComplete(responseJsonData);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001D0F0 File Offset: 0x0001B2F0
		public void OnShareLinkComplete(string responseJsonData = "")
		{
			this.facebook.OnShareLinkComplete(responseJsonData);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001D100 File Offset: 0x0001B300
		public void OnGroupCreateComplete(string responseJsonData = "")
		{
			this.facebook.OnGroupCreateComplete(responseJsonData);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0001D110 File Offset: 0x0001B310
		public void OnJoinGroupComplete(string responseJsonData = "")
		{
			this.facebook.OnGroupJoinComplete(responseJsonData);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001D120 File Offset: 0x0001B320
		public void OnFacebookFocus(string state)
		{
			this.facebook.OnHideUnity(state != "hide");
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001D138 File Offset: 0x0001B338
		public void OnInitComplete(string responseJsonData = "")
		{
			this.facebook.OnInitComplete(responseJsonData);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0001D148 File Offset: 0x0001B348
		public void OnUrlResponse(string url = "")
		{
			this.facebook.OnUrlResponse(url);
		}

		// Token: 0x040005A4 RID: 1444
		private ICanvasFacebookCallbackHandler facebook;
	}
}
