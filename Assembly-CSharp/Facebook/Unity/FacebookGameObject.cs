using System;
using UnityEngine;

namespace Facebook.Unity
{
	// Token: 0x02000081 RID: 129
	internal abstract class FacebookGameObject : MonoBehaviour, IFacebookCallbackHandler
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x0001DCB8 File Offset: 0x0001BEB8
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x0001DCC0 File Offset: 0x0001BEC0
		public IFacebookImplementation Facebook { get; set; }

		// Token: 0x06000556 RID: 1366 RVA: 0x0001DCCC File Offset: 0x0001BECC
		public void Awake()
		{
			UnityEngine.Object.DontDestroyOnLoad(this);
			AccessToken.CurrentAccessToken = null;
			this.OnAwake();
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0001DCE0 File Offset: 0x0001BEE0
		public void OnInitComplete(string message)
		{
			this.Facebook.OnInitComplete(message);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001DCF0 File Offset: 0x0001BEF0
		public void OnLoginComplete(string message)
		{
			this.Facebook.OnLoginComplete(message);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0001DD00 File Offset: 0x0001BF00
		public void OnLogoutComplete(string message)
		{
			this.Facebook.OnLogoutComplete(message);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0001DD10 File Offset: 0x0001BF10
		public void OnGetAppLinkComplete(string message)
		{
			this.Facebook.OnGetAppLinkComplete(message);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0001DD20 File Offset: 0x0001BF20
		public void OnGroupCreateComplete(string message)
		{
			this.Facebook.OnGroupCreateComplete(message);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0001DD30 File Offset: 0x0001BF30
		public void OnGroupJoinComplete(string message)
		{
			this.Facebook.OnGroupJoinComplete(message);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001DD40 File Offset: 0x0001BF40
		public void OnAppRequestsComplete(string message)
		{
			this.Facebook.OnAppRequestsComplete(message);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0001DD50 File Offset: 0x0001BF50
		public void OnShareLinkComplete(string message)
		{
			this.Facebook.OnShareLinkComplete(message);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0001DD60 File Offset: 0x0001BF60
		protected virtual void OnAwake()
		{
		}
	}
}
