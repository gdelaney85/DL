using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Crash;
using SocialPoint.Hardware;
using SocialPoint.Network;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.Events
{
	// Token: 0x020004E5 RID: 1253
	public class SocialPointEventTracker : IDisposable, IEventTracker
	{
		// Token: 0x0600295D RID: 10589 RVA: 0x000C15A8 File Offset: 0x000BF7A8
		public SocialPointEventTracker(MonoBehaviour behaviour, bool autoStart = true)
		{
			this._behaviour = behaviour;
			this.UnauthorizedEvents = new List<string>(SocialPointEventTracker.DefaultUnauthorizedEvents);
			this._pendingEvents = new List<Event>();
			this.Reset();
			this.SetStartValues();
			if (autoStart)
			{
				this.Start();
			}
		}

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x0600295F RID: 10591 RVA: 0x000C1678 File Offset: 0x000BF878
		// (remove) Token: 0x06002960 RID: 10592 RVA: 0x000C1694 File Offset: 0x000BF894
		public event EventDataSetupDelegate DataSetup;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06002961 RID: 10593 RVA: 0x000C16B0 File Offset: 0x000BF8B0
		// (remove) Token: 0x06002962 RID: 10594 RVA: 0x000C16CC File Offset: 0x000BF8CC
		public event Action SyncChange;

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x06002963 RID: 10595 RVA: 0x000C16E8 File Offset: 0x000BF8E8
		// (remove) Token: 0x06002964 RID: 10596 RVA: 0x000C1704 File Offset: 0x000BF904
		public event EventTrackerErrorDelegate GeneralError;

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06002965 RID: 10597 RVA: 0x000C1720 File Offset: 0x000BF920
		public DateTime SyncTime
		{
			get
			{
				return TimeUtils.GetTime((double)this.SyncTimestamp);
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06002966 RID: 10598 RVA: 0x000C1730 File Offset: 0x000BF930
		public long SyncTimestamp
		{
			get
			{
				return this._syncTimestamp;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06002967 RID: 10599 RVA: 0x000C1738 File Offset: 0x000BF938
		// (set) Token: 0x06002968 RID: 10600 RVA: 0x000C1740 File Offset: 0x000BF940
		public IAppEvents AppEvents
		{
			get
			{
				return this._appEvents;
			}
			set
			{
				if (this._appEvents != null)
				{
					this.DisconnectAppEvents(this._appEvents);
				}
				this._appEvents = value;
				if (this._appEvents != null)
				{
					this.ConnectAppEvents(this._appEvents);
				}
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06002969 RID: 10601 RVA: 0x000C1778 File Offset: 0x000BF978
		// (set) Token: 0x0600296A RID: 10602 RVA: 0x000C1780 File Offset: 0x000BF980
		public BreadcrumbManager BreadcrumbManager { get; set; }

		// Token: 0x0600296B RID: 10603 RVA: 0x000C178C File Offset: 0x000BF98C
		private void ConnectAppEvents(IAppEvents appEvents)
		{
			appEvents.OpenedFromSource += this.OnOpenedFromSource;
			appEvents.RegisterWillGoBackground(0, new Action(this.OnAppWillGoBackground));
			appEvents.RegisterWillGoBackground(-100, new Action(this.OnAppGoBackground));
			appEvents.RegisterGameWasLoaded(0, new Action(this.OnGameWasLoaded));
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x000C17E8 File Offset: 0x000BF9E8
		private void DisconnectAppEvents(IAppEvents appEvents)
		{
			appEvents.OpenedFromSource -= this.OnOpenedFromSource;
			appEvents.UnregisterWillGoBackground(new Action(this.OnAppWillGoBackground));
			appEvents.UnregisterWillGoBackground(new Action(this.OnAppGoBackground));
			appEvents.UnregisterGameWasLoaded(new Action(this.OnGameWasLoaded));
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x000C1840 File Offset: 0x000BFA40
		private void OnGameWillRestart()
		{
			this.TrackGameRestart();
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x000C1848 File Offset: 0x000BFA48
		private void OnGameRestart()
		{
			if (this.Running)
			{
				this.Send();
				this.Stop();
				this.Reset();
			}
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x000C1868 File Offset: 0x000BFA68
		private void OnGameWasLoaded()
		{
			if (!this.Running)
			{
				this.Start();
			}
			this.TrackGameLoaded();
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x000C1884 File Offset: 0x000BFA84
		private void OnOpenedFromSource(AppSource source)
		{
			this.TrackGameOpen(source);
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x000C1890 File Offset: 0x000BFA90
		private void OnAppWillGoBackground()
		{
			this.TrackGameBackground();
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x000C1898 File Offset: 0x000BFA98
		private void OnAppGoBackground()
		{
			this.Send();
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x000C18A4 File Offset: 0x000BFAA4
		public void Reset()
		{
			this._lastEventNum = 1;
			foreach (Event @event in this._pendingEvents)
			{
				@event.Num = -1;
			}
			if (this._httpConn != null)
			{
				this._httpConn.RemoveEvent();
				this._httpConn = null;
			}
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x000C1930 File Offset: 0x000BFB30
		private void SetStartValues()
		{
			this._lastSendTimestamp = this.CurrentTimestamp;
			this._currentTimeout = this.Timeout;
			this._currentSendInterval = (float)this.SendInterval;
			this._syncTimestamp = this.CurrentTimestamp;
			this._synced = true;
			this._sending = false;
			this._sendPending = false;
		}

		// Token: 0x06002975 RID: 10613 RVA: 0x000C1984 File Offset: 0x000BFB84
		public void SetConfigValues(int sendInterval, float timeOut)
		{
			this.SendInterval = sendInterval;
			this.Timeout = timeOut;
			this.SetStartValues();
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x000C199C File Offset: 0x000BFB9C
		private void OnTimeOffsetChanged(TimeSpan diff)
		{
			long num = (long)diff.TotalSeconds;
			this._lastSendTimestamp += num;
			this._syncTimestamp += num;
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x000C19D0 File Offset: 0x000BFBD0
		private void TrackEventByRequest(string eventName, bool isUrgent, AttrDic data, CommandErrorDelegate del = null)
		{
			if (data == null)
			{
				data = new AttrDic(null);
			}
			if (this.DataSetup != null)
			{
				this.DataSetup(data);
			}
			Event @event = new Event(eventName, data, del);
			if (isUrgent)
			{
				@event.Retries = 0;
			}
			this._pendingEvents.Add(@event);
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x000C1A2C File Offset: 0x000BFC2C
		private void TrackEventByCommand(string eventName, AttrDic data, CommandErrorDelegate del = null)
		{
			if (data == null)
			{
				data = new AttrDic(null);
			}
			if (this.DataSetup != null)
			{
				this.DataSetup(data);
			}
			this.AddHardwareData(data);
			EventCommand cmd = new EventCommand(eventName, data);
			this.CommandQueue.Add(cmd, del);
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x000C1A80 File Offset: 0x000BFC80
		public void TrackSystemEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null)
		{
			this.TrackEventByRequest(eventName, false, data, del);
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x000C1A8C File Offset: 0x000BFC8C
		public void TrackUrgentSystemEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null)
		{
			this.TrackEventByRequest(eventName, true, data, del);
			this.Send();
		}

		// Token: 0x0600297B RID: 10619 RVA: 0x000C1AA0 File Offset: 0x000BFCA0
		public void TrackEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null)
		{
			if (this.BreadcrumbManager != null)
			{
				this.BreadcrumbManager.Log(string.Format("{0} {1}", eventName, data));
			}
			if (this.CommandQueue == null || this.IsEventUnauthorized(eventName))
			{
				this.TrackEventByRequest(eventName, false, data, del);
			}
			else
			{
				this.TrackEventByCommand(eventName, data, del);
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x0600297C RID: 10620 RVA: 0x000C1B00 File Offset: 0x000BFD00
		public DateTime CurrentTime
		{
			get
			{
				return TimeUtils.Now;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x0600297D RID: 10621 RVA: 0x000C1B08 File Offset: 0x000BFD08
		public long CurrentTimestamp
		{
			get
			{
				return TimeUtils.Timestamp;
			}
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x000C1B10 File Offset: 0x000BFD10
		public void Start()
		{
			if (this._updateCoroutine == null)
			{
				this.SetStartValues();
				this._updateCoroutine = this._behaviour.StartCoroutine(this.UpdateCoroutine());
			}
			this.TrackGameStart();
		}

		// Token: 0x0600297F RID: 10623 RVA: 0x000C1B4C File Offset: 0x000BFD4C
		public void Stop()
		{
			if (this._updateCoroutine != null)
			{
				this._behaviour.StopCoroutine(this._updateCoroutine);
				this._updateCoroutine = null;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06002980 RID: 10624 RVA: 0x000C1B74 File Offset: 0x000BFD74
		private bool Running
		{
			get
			{
				return this._updateCoroutine != null;
			}
		}

		// Token: 0x06002981 RID: 10625 RVA: 0x000C1B84 File Offset: 0x000BFD84
		public virtual void Dispose()
		{
			this.Stop();
			this.Reset();
			if (this._appEvents != null)
			{
				this.DisconnectAppEvents(this._appEvents);
			}
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x000C1BAC File Offset: 0x000BFDAC
		private IEnumerator UpdateCoroutine()
		{
			for (;;)
			{
				this.Update();
				yield return true;
			}
			yield break;
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x000C1BC8 File Offset: 0x000BFDC8
		private void Update()
		{
			if (this._lastSendTimestamp + (long)this._currentSendInterval < this.CurrentTimestamp)
			{
				this.Send();
			}
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x000C1BF8 File Offset: 0x000BFDF8
		public bool Send()
		{
			if (!this._sending)
			{
				this._sending = true;
				int count = 2;
				Action finish = delegate()
				{
					count--;
					if (count == 0)
					{
						this.AfterSend();
					}
				};
				this.DoSend(false, finish);
				this.DoSend(true, finish);
				return true;
			}
			this._sendPending = true;
			return false;
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x000C1C54 File Offset: 0x000BFE54
		private void AfterSend()
		{
			this._sending = false;
			if (this._sendPending)
			{
				this._sendPending = false;
				this.Send();
			}
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x000C1C84 File Offset: 0x000BFE84
		private void AddHardwareData(AttrDic data)
		{
			AttrDic attrDic = (!data.ContainsKey("client")) ? new AttrDic(null) : data.Get("client").AssertDic;
			data.Set("client", attrDic);
			AttrDic attrDic2 = new AttrDic(null);
			attrDic.Set("mobile", attrDic2);
			attrDic2.SetValue("uid", this.DeviceInfo.Uid);
			attrDic2.SetValue("device", this.DeviceInfo.String);
			attrDic2.SetValue("language", this.DeviceInfo.AppInfo.Language);
			attrDic2.SetValue("country", this.DeviceInfo.AppInfo.Country);
			attrDic2.SetValue("adid", this.DeviceInfo.AdvertisingId);
			attrDic2.SetValue("adid_enabled", this.DeviceInfo.AdvertisingIdEnabled);
			attrDic2.SetValue("rooted", this.DeviceInfo.Rooted);
			attrDic2.SetValue("os", this.DeviceInfo.PlatformVersion);
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x000C1DA0 File Offset: 0x000BFFA0
		private bool IsEventUnauthorized(string evName)
		{
			foreach (string pattern in this.UnauthorizedEvents)
			{
				if (StringUtils.GlobMatch(pattern, evName))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x000C1E18 File Offset: 0x000C0018
		private void DoSend(bool auth, Action finish = null)
		{
			AttrList attrList = new AttrList(null);
			List<Event> list = new List<Event>();
			foreach (Event @event in this._pendingEvents)
			{
				bool flag = !this.IsEventUnauthorized(@event.Name);
				if (auth == flag)
				{
					if (auth && @event.Num == -1)
					{
						@event.Num = this._lastEventNum;
						this._lastEventNum++;
					}
					list.Add(@event);
					@event.OnStart();
					attrList.Add(@event.ToAttr());
				}
			}
			if (list.Count == 0)
			{
				if (finish != null)
				{
					finish();
				}
				return;
			}
			AttrDic attrDic = new AttrDic(null);
			AttrDic attrDic2 = new AttrDic(null);
			attrDic.Set("common", attrDic2);
			attrDic2.SetValue("plat", this.DeviceInfo.Platform);
			string val = this.DeviceInfo.AppInfo.ShortVersion + "-" + this.DeviceInfo.AppInfo.Version;
			attrDic2.SetValue("ver", val);
			attrDic2.SetValue("ts", this.CurrentTimestamp);
			this.AddHardwareData(attrDic2);
			attrDic.Set("events", attrList);
			this.SendData(new JsonAttrSerializer().Serialize(attrDic), auth, list, finish);
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x000C1FAC File Offset: 0x000C01AC
		private void SendData(byte[] data, bool auth, List<Event> sentEvents, Action finish = null)
		{
			HttpRequest httpRequest = new HttpRequest();
			string uri = (!auth) ? "unauthorized/track" : "track";
			if (this.RequestSetup != null)
			{
				try
				{
					this.RequestSetup(httpRequest, uri);
				}
				catch (Exception e)
				{
					this.CatchException(e);
				}
			}
			httpRequest.Body = data;
			if (Math.Abs(httpRequest.Timeout) < Mathf.Epsilon)
			{
				httpRequest.Timeout = this.Timeout;
			}
			httpRequest.AddHeader("Content-Type", "application/json");
			httpRequest.CompressBody = true;
			this._httpConn = this.HttpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				this.OnHttpResponse(resp, sentEvents);
				if (finish != null)
				{
					finish();
				}
			});
			if (!auth)
			{
				this._httpConn = null;
			}
			this._lastSendTimestamp = this.CurrentTimestamp;
		}

		// Token: 0x0600298A RID: 10634 RVA: 0x000C20B0 File Offset: 0x000C02B0
		private bool CheckSync(HttpResponse resp)
		{
			bool synced = this._synced;
			this._synced = !resp.HasRecoverableError;
			if (synced != this._synced)
			{
				this._syncTimestamp = this.CurrentTimestamp;
				if (this.SyncChange != null)
				{
					this.SyncChange();
				}
			}
			if (!this._synced && this.MaxOutOfSyncInterval > 0 && this._syncTimestamp + (long)this.MaxOutOfSyncInterval < this.CurrentTimestamp && this.GeneralError != null)
			{
				this.GeneralError(EventTrackerErrorType.OutOfSync, new Error("Too much time passed without sync."));
			}
			return this._synced;
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x000C2158 File Offset: 0x000C0358
		private void OnHttpResponse(HttpResponse resp, List<Event> sentEvents)
		{
			bool flag = this.CheckSync(resp);
			this.ApplyBackoff(flag);
			Error error = resp.Error;
			if (resp.HasError)
			{
				try
				{
					if (resp.Body != null)
					{
						AttrDic asDic = new JsonAttrParser().Parse(resp.Body).AsDic;
						Error error2 = AttrUtils.GetError(asDic);
						if (error2 != null)
						{
							error = error2;
						}
					}
				}
				catch (Exception e)
				{
					this.CatchException(e);
				}
			}
			foreach (Event @event in sentEvents)
			{
				if (flag || (@event != null && !@event.CanRetry))
				{
					if (@event != null && @event.ResponseDelegate != null)
					{
						try
						{
							@event.ResponseDelegate(null, error, null);
						}
						catch (Exception e2)
						{
							this.CatchException(e2);
						}
					}
					this._pendingEvents.Remove(@event);
				}
			}
			if (flag && error != null && error.HasError && this.GeneralError != null)
			{
				if (error.Code == 482)
				{
					this.GeneralError(EventTrackerErrorType.SessionLost, error);
				}
				else
				{
					this.GeneralError(EventTrackerErrorType.HttpResponse, error);
				}
			}
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x000C22F8 File Offset: 0x000C04F8
		private void ApplyBackoff(bool success)
		{
			if (success)
			{
				long num = this.CurrentTimestamp - this._lastSendTimestamp;
				this._currentTimeout = Mathf.Max((float)num, this.Timeout);
			}
			else
			{
				this._currentTimeout *= this.BackoffMultiplier;
			}
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x000C2344 File Offset: 0x000C0544
		public void TrackFunnel(FunnelOperation op)
		{
			AttrDic attrDic = op.AdditionalData ?? new AttrDic(null);
			AttrDic attrDic2 = new AttrDic(null);
			attrDic.Set("funnel", attrDic2);
			attrDic2.SetValue("step", op.Step);
			attrDic2.SetValue("type", op.Type);
			attrDic2.SetValue("auto_completed", op.AutoCompleted);
			if (op.System)
			{
				this.TrackSystemEvent("game.funnel", attrDic, null);
			}
			else
			{
				this.TrackEvent("game.funnel", attrDic, null);
			}
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x000C23DC File Offset: 0x000C05DC
		public void TrackLevelUp(int lvl, AttrDic data = null)
		{
			if (data == null)
			{
				data = new AttrDic(null);
			}
			AttrDic attrDic = new AttrDic(null);
			data.Set("game", attrDic);
			AttrDic attrDic2 = new AttrDic(null);
			attrDic.Set("basic", attrDic2);
			attrDic2.SetValue("level", lvl);
			this.TrackEvent("game.level_up", data, null);
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x000C2440 File Offset: 0x000C0640
		public void TrackGameStart()
		{
			if (!this._gameStartTracked)
			{
				this._gameStartTracked = true;
				this.TrackSystemEvent("game.start", null, null);
			}
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x000C2464 File Offset: 0x000C0664
		private void TrackGameLoaded()
		{
			if (!this._gameLoadedTracked)
			{
				this._gameLoadedTracked = true;
				this.TrackSystemEvent("game.loaded", null, null);
			}
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x000C2488 File Offset: 0x000C0688
		private void TrackGameRestart()
		{
			this.TrackSystemEvent("game.restart", null, null);
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x000C2498 File Offset: 0x000C0698
		public void TrackGameBackground()
		{
			this.TrackSystemEvent("game.background", null, null);
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x000C24A8 File Offset: 0x000C06A8
		private void TrackGameOpen(AppSource source)
		{
			AttrDic attrDic = new AttrDic(null);
			AttrDic attrDic2 = new AttrDic(null);
			attrDic.Set("origin", attrDic2);
			string val = "app";
			string val2 = string.Empty;
			if (source.IsCustomScheme())
			{
				val = source.Scheme;
				val2 = source.QueryString;
			}
			else if (!source.Empty)
			{
				val = "url";
				val2 = source.Uri;
			}
			attrDic2.SetValue("source", val);
			attrDic2.SetValue("detail", val2);
			this.TrackSystemEvent("game.open", attrDic, null);
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x000C253C File Offset: 0x000C073C
		public void TrackResource(ResourceOperation op)
		{
			string text = (op.Amount < 0) ? "economy.{0}_spending" : "economy.{0}_earning";
			text = string.Format(text, op.Resource);
			AttrDic attrDic = op.AdditionalData ?? new AttrDic(null);
			AttrDic attrDic2 = new AttrDic(null);
			attrDic.Set("operation", attrDic2);
			attrDic2.SetValue("category", op.Category);
			attrDic2.SetValue("subcategory", op.Subcategory);
			attrDic2.SetValue("amount", Mathf.Abs(op.Amount));
			attrDic2.SetValue("potential_amount", Mathf.Abs(op.PotentialAmount));
			attrDic2.SetValue("lost_amount", Mathf.Abs(op.LostAmount));
			attrDic2.SetValue("type", op.Resource);
			this.TrackEvent(text, attrDic, null);
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x000C2620 File Offset: 0x000C0820
		private void CatchException(Exception e)
		{
			Debug.LogException(e);
			if (this.GeneralError != null)
			{
				this.GeneralError(EventTrackerErrorType.Exception, new Error(e.ToString()));
			}
		}

		// Token: 0x04001D98 RID: 7576
		private const string TrackingAuthorizedUri = "track";

		// Token: 0x04001D99 RID: 7577
		private const string TrackingUnautorizedUri = "unauthorized/track";

		// Token: 0x04001D9A RID: 7578
		private const string EventNameFunnel = "game.funnel";

		// Token: 0x04001D9B RID: 7579
		private const string EventNameLoginStep = "login.step";

		// Token: 0x04001D9C RID: 7580
		private const string EventNameLevel = "game.level_up";

		// Token: 0x04001D9D RID: 7581
		private const string EventNameGameStart = "game.start";

		// Token: 0x04001D9E RID: 7582
		private const string EventNameGameOpen = "game.open";

		// Token: 0x04001D9F RID: 7583
		private const string EventNameGameLoading = "game.loading";

		// Token: 0x04001DA0 RID: 7584
		private const string EventNameGameLoaded = "game.loaded";

		// Token: 0x04001DA1 RID: 7585
		private const string EventNameGameBackground = "game.background";

		// Token: 0x04001DA2 RID: 7586
		private const string EventNameGameRestart = "game.restart";

		// Token: 0x04001DA3 RID: 7587
		private const string EventNameGameUpdate = "game.update";

		// Token: 0x04001DA4 RID: 7588
		private const string EventNameResourceEarning = "economy.{0}_earning";

		// Token: 0x04001DA5 RID: 7589
		private const string EventNameResourceSpending = "economy.{0}_spending";

		// Token: 0x04001DA6 RID: 7590
		private const int SessionLostErrorStatusCode = 482;

		// Token: 0x04001DA7 RID: 7591
		private const int StartEventNum = 1;

		// Token: 0x04001DA8 RID: 7592
		public const int DefaultMaxOutOfSyncInterval = 0;

		// Token: 0x04001DA9 RID: 7593
		public const int DefaultSendInterval = 5;

		// Token: 0x04001DAA RID: 7594
		public const float DefaultTimeout = 30f;

		// Token: 0x04001DAB RID: 7595
		public const float DefaultBackoffMultiplier = 1.1f;

		// Token: 0x04001DAC RID: 7596
		private static readonly string[] DefaultUnauthorizedEvents = new string[]
		{
			"game.start",
			"game.open",
			"game.background",
			"game.loading",
			"game.loaded",
			"game.restart",
			"game.update",
			"login.step",
			"errors.*"
		};

		// Token: 0x04001DAD RID: 7597
		public SocialPointEventTracker.RequestSetupDelegate RequestSetup;

		// Token: 0x04001DAE RID: 7598
		public int MaxOutOfSyncInterval;

		// Token: 0x04001DAF RID: 7599
		public int SendInterval = 5;

		// Token: 0x04001DB0 RID: 7600
		public float Timeout = 30f;

		// Token: 0x04001DB1 RID: 7601
		public float BackoffMultiplier = 1.1f;

		// Token: 0x04001DB2 RID: 7602
		public List<string> UnauthorizedEvents;

		// Token: 0x04001DB3 RID: 7603
		public IHttpClient HttpClient;

		// Token: 0x04001DB4 RID: 7604
		public IDeviceInfo DeviceInfo;

		// Token: 0x04001DB5 RID: 7605
		public ICommandQueue CommandQueue;

		// Token: 0x04001DB6 RID: 7606
		private List<Event> _pendingEvents;

		// Token: 0x04001DB7 RID: 7607
		private MonoBehaviour _behaviour;

		// Token: 0x04001DB8 RID: 7608
		private Coroutine _updateCoroutine;

		// Token: 0x04001DB9 RID: 7609
		private bool _sending;

		// Token: 0x04001DBA RID: 7610
		private int _lastEventNum;

		// Token: 0x04001DBB RID: 7611
		private long _lastSendTimestamp;

		// Token: 0x04001DBC RID: 7612
		private bool _synced;

		// Token: 0x04001DBD RID: 7613
		private bool _sendPending;

		// Token: 0x04001DBE RID: 7614
		private long _syncTimestamp;

		// Token: 0x04001DBF RID: 7615
		private float _currentTimeout;

		// Token: 0x04001DC0 RID: 7616
		private float _currentSendInterval;

		// Token: 0x04001DC1 RID: 7617
		private bool _gameStartTracked;

		// Token: 0x04001DC2 RID: 7618
		private bool _gameLoadedTracked;

		// Token: 0x04001DC3 RID: 7619
		private IHttpConnection _httpConn;

		// Token: 0x04001DC4 RID: 7620
		private IAppEvents _appEvents;

		// Token: 0x02000E5F RID: 3679
		// (Invoke) Token: 0x06006F3A RID: 28474
		public delegate void RequestSetupDelegate(HttpRequest req, string Uri);
	}
}
