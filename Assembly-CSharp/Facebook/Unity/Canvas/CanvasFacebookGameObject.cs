using System;
using UnityEngine;

namespace Facebook.Unity.Canvas
{
	// Token: 0x02000070 RID: 112
	internal class CanvasFacebookGameObject : FacebookGameObject, ICanvasFacebookCallbackHandler, IFacebookCallbackHandler
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0001CF74 File Offset: 0x0001B174
		protected ICanvasFacebookImplementation CanvasFacebookImpl
		{
			get
			{
				return (ICanvasFacebookImplementation)base.Facebook;
			}
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001CF84 File Offset: 0x0001B184
		public void OnPayComplete(string result)
		{
			this.CanvasFacebookImpl.OnPayComplete(result);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0001CF94 File Offset: 0x0001B194
		public void OnFacebookAuthResponseChange(string message)
		{
			this.CanvasFacebookImpl.OnFacebookAuthResponseChange(message);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001CFA4 File Offset: 0x0001B1A4
		public void OnUrlResponse(string message)
		{
			this.CanvasFacebookImpl.OnUrlResponse(message);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001CFB4 File Offset: 0x0001B1B4
		public void OnHideUnity(bool hide)
		{
			this.CanvasFacebookImpl.OnHideUnity(hide);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0001CFC4 File Offset: 0x0001B1C4
		protected override void OnAwake()
		{
			GameObject gameObject = new GameObject("FacebookJsBridge");
			gameObject.AddComponent<JsBridge>();
			gameObject.transform.parent = base.gameObject.transform;
		}
	}
}
