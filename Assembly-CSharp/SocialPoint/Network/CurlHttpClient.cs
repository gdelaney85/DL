using System;
using System.Collections;
using SocialPoint.AppEvents;
using UnityEngine;

namespace SocialPoint.Network
{
	// Token: 0x02000526 RID: 1318
	public class CurlHttpClient : BaseYieldHttpClient
	{
		// Token: 0x06002CC0 RID: 11456 RVA: 0x000CBC38 File Offset: 0x000C9E38
		public CurlHttpClient(MonoBehaviour mono) : base(mono)
		{
			this.Init();
		}

		// Token: 0x17000721 RID: 1825
		// (set) Token: 0x06002CC2 RID: 11458 RVA: 0x000CBC4C File Offset: 0x000C9E4C
		public IAppEvents AppEvents
		{
			set
			{
				this.DisconnectAppEvents();
				this._appEvents = value;
				if (this._appEvents != null)
				{
					this._appEvents.RegisterWillGoBackground(-1000, new Action(this.OnWillGoBackground));
					this._appEvents.WasOnBackground += this.WasOnBackground;
				}
			}
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x000CBCA4 File Offset: 0x000C9EA4
		private void DisconnectAppEvents()
		{
			if (this._appEvents != null)
			{
				this._appEvents.UnregisterWillGoBackground(new Action(this.OnWillGoBackground));
				this._appEvents.WasOnBackground -= this.WasOnBackground;
			}
		}

		// Token: 0x17000722 RID: 1826
		// (set) Token: 0x06002CC4 RID: 11460 RVA: 0x000CBCE0 File Offset: 0x000C9EE0
		public string Config
		{
			set
			{
				CurlBridge.SPUnityCurlSetConfig(value);
			}
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000CBCE8 File Offset: 0x000C9EE8
		private void Init()
		{
			if (CurlHttpClient._initCount == 0)
			{
				CurlBridge.SPUnityCurlInit();
			}
			CurlHttpClient._initCount++;
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x000CBD08 File Offset: 0x000C9F08
		public override void Dispose()
		{
			base.Dispose();
			this.DisconnectAppEvents();
			CurlHttpClient._initCount--;
			if (CurlHttpClient._initCount <= 0)
			{
				CurlBridge.SPUnityCurlDestroy();
			}
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000CBD40 File Offset: 0x000C9F40
		private void OnWillGoBackground()
		{
			if (this.Current != null)
			{
				IEnumerator enumerator = this.Current.Update();
				enumerator.MoveNext();
			}
			CurlBridge.SPUnityCurlOnApplicationPause(true);
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000CBD74 File Offset: 0x000C9F74
		private void WasOnBackground()
		{
			CurlBridge.SPUnityCurlOnApplicationPause(false);
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x000CBD7C File Offset: 0x000C9F7C
		protected override BaseYieldHttpConnection CreateConnection(HttpRequest req, HttpResponseDelegate del)
		{
			if (CurlHttpClient._initCount == 0)
			{
				this.Init();
			}
			int connectionId = CurlBridge.SPUnityCurlCreateConn();
			return new CurlHttpConnection(connectionId, req, del);
		}

		// Token: 0x04001FB2 RID: 8114
		private static int _initCount;

		// Token: 0x04001FB3 RID: 8115
		private IAppEvents _appEvents;
	}
}
