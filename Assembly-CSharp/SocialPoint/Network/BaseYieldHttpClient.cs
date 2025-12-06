using System;
using System.Collections;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.Network
{
	// Token: 0x02000523 RID: 1315
	public abstract class BaseYieldHttpClient : IDisposable, IHttpClient
	{
		// Token: 0x06002CA2 RID: 11426 RVA: 0x000CBAC0 File Offset: 0x000C9CC0
		public BaseYieldHttpClient(MonoBehaviour behaviour)
		{
			this._behaviour = behaviour;
			this.Pending = new PriorityQueue<HttpRequestPriority, BaseYieldHttpConnection>(null);
		}

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06002CA3 RID: 11427 RVA: 0x000CBADC File Offset: 0x000C9CDC
		// (remove) Token: 0x06002CA4 RID: 11428 RVA: 0x000CBAF8 File Offset: 0x000C9CF8
		public event HttpRequestDelegate RequestSetup;

		// Token: 0x06002CA5 RID: 11429
		protected abstract BaseYieldHttpConnection CreateConnection(HttpRequest req, HttpResponseDelegate del);

		// Token: 0x17000720 RID: 1824
		// (set) Token: 0x06002CA6 RID: 11430 RVA: 0x000CBB14 File Offset: 0x000C9D14
		[Obsolete("Please use the RequestSetup event to set default request values")]
		public string DefaultProxy
		{
			set
			{
				this._defaultProxy = value;
			}
		}

		// Token: 0x06002CA7 RID: 11431 RVA: 0x000CBB20 File Offset: 0x000C9D20
		protected virtual void SetupHttpRequest(HttpRequest req)
		{
			if (string.IsNullOrEmpty(req.Proxy))
			{
				req.Proxy = this._defaultProxy;
			}
			if (this.RequestSetup != null)
			{
				this.RequestSetup(req);
			}
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x000CBB58 File Offset: 0x000C9D58
		public virtual void Dispose()
		{
			foreach (BaseYieldHttpConnection baseYieldHttpConnection in this.Pending)
			{
				baseYieldHttpConnection.Cancel();
			}
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x000CBBBC File Offset: 0x000C9DBC
		public virtual IHttpConnection Send(HttpRequest req, HttpResponseDelegate del = null)
		{
			this.SetupHttpRequest(req);
			req.BeforeSend();
			BaseYieldHttpConnection baseYieldHttpConnection = this.CreateConnection(req, del);
			this.Pending.Add(req.Priority, baseYieldHttpConnection);
			if (this._update == null)
			{
				this._update = this._behaviour.StartCoroutine(this.Update());
			}
			return baseYieldHttpConnection;
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x000CBC14 File Offset: 0x000C9E14
		public virtual IEnumerator Update()
		{
			while (this.Pending.Count > 0)
			{
				this.Current = this.Pending.Remove();
				IEnumerator e = this.Current.Update();
				while (e != null && e.MoveNext() && this.Current != null)
				{
					yield return e.Current;
				}
				this.Current = null;
			}
			this._update = null;
			yield break;
		}

		// Token: 0x04001FA1 RID: 8097
		protected BaseYieldHttpConnection Current;

		// Token: 0x04001FA2 RID: 8098
		protected PriorityQueue<HttpRequestPriority, BaseYieldHttpConnection> Pending;

		// Token: 0x04001FA3 RID: 8099
		private MonoBehaviour _behaviour;

		// Token: 0x04001FA4 RID: 8100
		private Coroutine _update;

		// Token: 0x04001FA5 RID: 8101
		private string _defaultProxy;
	}
}
