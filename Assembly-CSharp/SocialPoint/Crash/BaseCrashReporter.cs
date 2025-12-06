using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Hardware;
using SocialPoint.IO;
using SocialPoint.Network;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.Crash
{
	// Token: 0x020004C7 RID: 1223
	public class BaseCrashReporter : IDisposable, ICrashReporter
	{
		// Token: 0x0600281E RID: 10270 RVA: 0x000BDE78 File Offset: 0x000BC078
		public BaseCrashReporter(MonoBehaviour behaviour, IHttpClient client, IDeviceInfo deviceInfo, BreadcrumbManager breadcrumbManager = null)
		{
			this._behaviour = behaviour;
			this._httpClient = client;
			this._deviceInfo = deviceInfo;
			this._exceptionStorage = new FileAttrStorage(FileUtils.Combine(PathsManager.PersistentDataPath, "logs/exceptions"));
			this._crashStorage = new FileAttrStorage(FileUtils.Combine(PathsManager.PersistentDataPath, "logs/crashes"));
			this._breadcrumbManager = breadcrumbManager;
			this._uniqueExceptions = new HashSet<string>();
			this._wasActiveInLastSession = (!this.WasOnBackground && this.WasEnabled);
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x0600281F RID: 10271 RVA: 0x000BDF30 File Offset: 0x000BC130
		// (set) Token: 0x06002820 RID: 10272 RVA: 0x000BDF38 File Offset: 0x000BC138
		public float SendInterval
		{
			get
			{
				return this._currentSendInterval;
			}
			set
			{
				this._currentSendInterval = value;
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06002821 RID: 10273 RVA: 0x000BDF44 File Offset: 0x000BC144
		// (set) Token: 0x06002822 RID: 10274 RVA: 0x000BDF4C File Offset: 0x000BC14C
		public bool ExceptionLogActive
		{
			get
			{
				return this._exceptionLogActive;
			}
			set
			{
				this._exceptionLogActive = value;
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06002823 RID: 10275 RVA: 0x000BDF58 File Offset: 0x000BC158
		// (set) Token: 0x06002824 RID: 10276 RVA: 0x000BDF60 File Offset: 0x000BC160
		public bool ErrorLogActive
		{
			get
			{
				return this._errorLogActive;
			}
			set
			{
				this._errorLogActive = value;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x000BDF6C File Offset: 0x000BC16C
		// (set) Token: 0x06002826 RID: 10278 RVA: 0x000BDF74 File Offset: 0x000BC174
		public int ExceptionsBatchSize
		{
			get
			{
				return this._exceptionsBatchSize;
			}
			set
			{
				this._exceptionsBatchSize = value;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06002827 RID: 10279 RVA: 0x000BDF80 File Offset: 0x000BC180
		// (set) Token: 0x06002828 RID: 10280 RVA: 0x000BDF88 File Offset: 0x000BC188
		public int MaxStoredExceptions
		{
			get
			{
				return this._maxStoredExceptions;
			}
			set
			{
				this._maxStoredExceptions = value;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06002829 RID: 10281 RVA: 0x000BDF94 File Offset: 0x000BC194
		// (set) Token: 0x0600282A RID: 10282 RVA: 0x000BDFAC File Offset: 0x000BC1AC
		private long LastMemoryWarningTimestamp
		{
			get
			{
				return Convert.ToInt64(PlayerPrefs.GetString("last_memory_warning", "0"));
			}
			set
			{
				PlayerPrefs.SetString("last_memory_warning", string.Empty + value);
				PlayerPrefs.Save();
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x0600282B RID: 10283 RVA: 0x000BDFD0 File Offset: 0x000BC1D0
		// (set) Token: 0x0600282C RID: 10284 RVA: 0x000BDFE0 File Offset: 0x000BC1E0
		public bool WasEnabled
		{
			get
			{
				return PlayerPrefs.GetInt("crash_reporter_enabled") > 0;
			}
			private set
			{
				PlayerPrefs.SetInt("crash_reporter_enabled", (!value) ? 0 : 1);
				PlayerPrefs.Save();
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x0600282D RID: 10285 RVA: 0x000BE000 File Offset: 0x000BC200
		// (set) Token: 0x0600282E RID: 10286 RVA: 0x000BE010 File Offset: 0x000BC210
		private bool WasOnBackground
		{
			get
			{
				return PlayerPrefs.GetInt("app_gone_background") > 0;
			}
			set
			{
				PlayerPrefs.SetInt("app_gone_background", (!value) ? 0 : 1);
				PlayerPrefs.Save();
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x0600282F RID: 10287 RVA: 0x000BE030 File Offset: 0x000BC230
		// (set) Token: 0x06002830 RID: 10288 RVA: 0x000BE038 File Offset: 0x000BC238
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

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06002831 RID: 10289 RVA: 0x000BE070 File Offset: 0x000BC270
		private ulong UserId
		{
			get
			{
				if (this.GetUserId != null)
				{
					ulong num = this.GetUserId();
					if (num != 0UL)
					{
						this._storedUserId = num;
					}
				}
				return this._storedUserId;
			}
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x000BE0A8 File Offset: 0x000BC2A8
		public void Enable()
		{
			this.WasEnabled = true;
			LogCallbackHandler.RegisterLogCallback(new Application.LogCallback(this.HandleLog));
			this.OnEnable();
			this.Check();
			if (this._updateCoroutine == null)
			{
				this._updateCoroutine = this._behaviour.StartCoroutine(this.UpdateCoroutine());
			}
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x000BE0FC File Offset: 0x000BC2FC
		protected virtual void OnEnable()
		{
		}

		// Token: 0x06002834 RID: 10292 RVA: 0x000BE100 File Offset: 0x000BC300
		public void Disable()
		{
			this.WasEnabled = false;
			if (this._updateCoroutine != null)
			{
				this._behaviour.StopCoroutine(this._updateCoroutine);
				this._updateCoroutine = null;
			}
			LogCallbackHandler.UnregisterLogCallback(new Application.LogCallback(this.HandleLog));
			this.OnDisable();
		}

		// Token: 0x06002835 RID: 10293 RVA: 0x000BE150 File Offset: 0x000BC350
		protected virtual void OnDisable()
		{
		}

		// Token: 0x06002836 RID: 10294 RVA: 0x000BE154 File Offset: 0x000BC354
		[Obsolete("Use Dispose()")]
		public void Destroy()
		{
			this.Dispose();
		}

		// Token: 0x06002837 RID: 10295 RVA: 0x000BE15C File Offset: 0x000BC35C
		public void Dispose()
		{
			LogCallbackHandler.UnregisterLogCallback(new Application.LogCallback(this.HandleLog));
			if (this._appEvents != null)
			{
				this.DisconnectAppEvents(this._appEvents);
			}
			this.OnDestroy();
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x000BE198 File Offset: 0x000BC398
		protected virtual void OnDestroy()
		{
		}

		// Token: 0x06002839 RID: 10297 RVA: 0x000BE19C File Offset: 0x000BC39C
		public void ReportHandledException(Exception e)
		{
			this.TrackException(e.ToString(), e.StackTrace, true);
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x000BE1BC File Offset: 0x000BC3BC
		public void ClearUniqueExceptions()
		{
			this._uniqueExceptions.Clear();
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x000BE1CC File Offset: 0x000BC3CC
		protected virtual List<BaseCrashReporter.Report> GetPendingCrashes()
		{
			return new List<BaseCrashReporter.Report>();
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x000BE1D4 File Offset: 0x000BC3D4
		public virtual void ForceCrash()
		{
			GameObject gameObject = new GameObject();
			gameObject = null;
			gameObject.transform.position = Vector3.zero;
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x000BE1FC File Offset: 0x000BC3FC
		private void Check()
		{
			this.CheckLogs();
			this.CheckPendingCrashes();
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x000BE20C File Offset: 0x000BC40C
		private void SetupCrashHttpRequest(HttpRequest req, string key)
		{
			req.AddHeader("Content-Type", "application/json");
			try
			{
				req.Body = new JsonAttrSerializer().Serialize(this._crashStorage.Load(key));
			}
			catch (SerializationException)
			{
			}
			req.AddQueryParam("platform", new AttrString(this._deviceInfo.Platform));
			req.CompressBody = true;
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x0600283F RID: 10303 RVA: 0x000BE290 File Offset: 0x000BC490
		public bool HasExceptionLogs
		{
			get
			{
				return this._exceptionStorage != null && this._exceptionStorage.StoredKeys.Length > 0;
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06002840 RID: 10304 RVA: 0x000BE2B0 File Offset: 0x000BC4B0
		public bool HasCrashLogs
		{
			get
			{
				return this._crashStorage != null && this._crashStorage.StoredKeys.Length > 0;
			}
		}

		// Token: 0x06002841 RID: 10305 RVA: 0x000BE2D0 File Offset: 0x000BC4D0
		private void CheckPendingCrashes()
		{
			List<BaseCrashReporter.Report> pendingCrashes = this.GetPendingCrashes();
			if (pendingCrashes.Count > 0)
			{
				foreach (BaseCrashReporter.Report report in pendingCrashes)
				{
					this.TrackCrash(report);
				}
			}
			else
			{
				BaseCrashReporter.Report report2 = this.CheckMemoryCrash();
				if (report2 != null)
				{
					this.TrackCrash(report2);
				}
			}
			this.ClearLastSessionInfo();
		}

		// Token: 0x06002842 RID: 10306 RVA: 0x000BE364 File Offset: 0x000BC564
		private void ClearLastSessionInfo()
		{
			this.LastMemoryWarningTimestamp = 0L;
			this.WasOnBackground = false;
		}

		// Token: 0x06002843 RID: 10307 RVA: 0x000BE378 File Offset: 0x000BC578
		private BaseCrashReporter.Report CheckMemoryCrash()
		{
			BaseCrashReporter.Report result = null;
			if (this._breadcrumbManager != null && this._breadcrumbManager.OldBreadcrumb != null && this._wasActiveInLastSession)
			{
				result = new BaseCrashReporter.OutOfMemoryReport(this.LastMemoryWarningTimestamp);
			}
			return result;
		}

		// Token: 0x06002844 RID: 10308 RVA: 0x000BE3BC File Offset: 0x000BC5BC
		private void CheckLogs()
		{
			this.SendExceptionLogs();
			if (this.HasCrashLogs)
			{
				foreach (string key in this._crashStorage.StoredKeys)
				{
					this.SendCrashLog(key);
				}
			}
		}

		// Token: 0x06002845 RID: 10309 RVA: 0x000BE408 File Offset: 0x000BC608
		private void SendExceptionLogs()
		{
			if (this.HasExceptionLogs)
			{
				string[] storedKeys = this._exceptionStorage.StoredKeys;
				int num = Math.Min(storedKeys.Length, this.ExceptionsBatchSize);
				string[] array = new string[num];
				Array.Copy(storedKeys, array, num);
				this.SendExceptions(array);
			}
			this._lastSendTimestamp = TimeUtils.Timestamp;
		}

		// Token: 0x06002846 RID: 10310 RVA: 0x000BE460 File Offset: 0x000BC660
		private bool SendExceptions(string[] storedKeys)
		{
			if (!this._sending)
			{
				this._sending = true;
				this.DoSendExceptions(storedKeys);
				return true;
			}
			return false;
		}

		// Token: 0x06002847 RID: 10311 RVA: 0x000BE480 File Offset: 0x000BC680
		private void DoSendExceptions(string[] storedKeys)
		{
			HttpRequest httpRequest = new HttpRequest();
			if (this.RequestSetup != null)
			{
				this.RequestSetup(httpRequest, "exceptions");
				httpRequest.AddHeader("Content-Type", "application/json");
				AttrList attrList = new AttrList(null);
				foreach (string key in storedKeys)
				{
					try
					{
						attrList.Add(this._exceptionStorage.Load(key));
					}
					catch (SerializationException)
					{
					}
				}
				httpRequest.Body = new JsonAttrSerializer().Serialize(attrList);
				httpRequest.CompressBody = true;
				this._httpClient.Send(httpRequest, delegate(HttpResponse resp)
				{
					this.OnExceptionSend(resp, storedKeys);
				});
				this._lastSendTimestamp = TimeUtils.Timestamp;
			}
		}

		// Token: 0x06002848 RID: 10312 RVA: 0x000BE57C File Offset: 0x000BC77C
		private void SendCrashLog(string key)
		{
			HttpRequest httpRequest = new HttpRequest();
			if (this.RequestSetup != null)
			{
				this.RequestSetup(httpRequest, "crash");
				this.SetupCrashHttpRequest(httpRequest, key);
				this._httpClient.Send(httpRequest, delegate(HttpResponse resp)
				{
					this.OnCrashSend(resp, key);
				});
			}
		}

		// Token: 0x06002849 RID: 10313 RVA: 0x000BE5E8 File Offset: 0x000BC7E8
		private void OnExceptionSend(HttpResponse resp, string[] storedKeys)
		{
			this._sending = false;
			if (!resp.HasError)
			{
				foreach (string key in storedKeys)
				{
					this._exceptionStorage.Remove(key);
				}
			}
		}

		// Token: 0x0600284A RID: 10314 RVA: 0x000BE630 File Offset: 0x000BC830
		private void OnCrashSend(HttpResponse resp, string key)
		{
			if (!resp.HasError)
			{
				this._crashStorage.Remove(key);
			}
		}

		// Token: 0x0600284B RID: 10315 RVA: 0x000BE64C File Offset: 0x000BC84C
		private void HandleLog(string logString, string stackTrace, LogType type)
		{
			bool flag = false;
			if (type == LogType.Exception && this._exceptionLogActive)
			{
				flag = true;
			}
			if (type == LogType.Error && this._errorLogActive)
			{
				flag = true;
			}
			if (flag)
			{
				this.TrackException(logString, stackTrace, false);
			}
		}

		// Token: 0x0600284C RID: 10316 RVA: 0x000BE694 File Offset: 0x000BC894
		private void TrackException(string logString, string stackTrace, bool handled = false)
		{
			string item = logString + stackTrace;
			if (this._uniqueExceptions.Contains(item))
			{
				return;
			}
			string uuid = RandomUtils.GetUuid(null);
			if (this._exceptionStorage.StoredKeys.Length < this.MaxStoredExceptions)
			{
				BaseCrashReporter.SocialPointExceptionLog attr = new BaseCrashReporter.SocialPointExceptionLog(uuid, logString, stackTrace, this._deviceInfo, this.UserId, handled);
				this._exceptionStorage.Save(uuid, attr);
			}
			this._uniqueExceptions.Add(item);
			if (this.TrackEvent != null)
			{
				AttrDic attrDic = new AttrDic(null);
				AttrDic attrDic2 = new AttrDic(null);
				attrDic.Set("error", attrDic2);
				AttrDic attrDic3 = new AttrDic(null);
				attrDic2.Set("unity_exception", attrDic3);
				attrDic3.SetValue("uuid", uuid);
				attrDic3.SetValue("message", logString);
				attrDic3.SetValue("type", (!handled) ? 0 : 1);
				this.TrackEvent("errors.unity_exception", attrDic, null);
			}
		}

		// Token: 0x0600284D RID: 10317 RVA: 0x000BE794 File Offset: 0x000BC994
		private void TrackCrash(BaseCrashReporter.Report report)
		{
			if (this.TrackEvent != null)
			{
				AttrDic attrDic = new AttrDic(null);
				AttrDic attrDic2 = new AttrDic(null);
				attrDic.Set("error", attrDic2);
				AttrDic attrDic3 = new AttrDic(null);
				attrDic2.Set("mobile", attrDic3);
				attrDic3.SetValue("uuid", report.Uuid);
				attrDic3.SetValue("crash_timestamp", report.Timestamp);
				attrDic3.SetValue("type", (!report.OutOfMemory) ? 0 : 1);
				this.TrackEvent("errors.mobile_crash_triggered", attrDic, delegate(Command cmd, Error err, Attr dic)
				{
					this.CreateCrashLog(report);
				});
			}
			else
			{
				this.CreateCrashLog(report);
			}
		}

		// Token: 0x0600284E RID: 10318 RVA: 0x000BE870 File Offset: 0x000BCA70
		private void CreateCrashLog(BaseCrashReporter.Report report)
		{
			string breadcrumb = string.Empty;
			if (this._breadcrumbManager != null)
			{
				breadcrumb = this._breadcrumbManager.OldBreadcrumb;
			}
			BaseCrashReporter.SocialPointCrashLog attr = new BaseCrashReporter.SocialPointCrashLog(report, this._deviceInfo, this.UserId, breadcrumb);
			this._crashStorage.Save(report.Uuid, attr);
			this.SendCrashLog(report.Uuid);
			report.Remove();
		}

		// Token: 0x0600284F RID: 10319 RVA: 0x000BE8D4 File Offset: 0x000BCAD4
		private IEnumerator UpdateCoroutine()
		{
			for (;;)
			{
				this.Update();
				yield return true;
			}
			yield break;
		}

		// Token: 0x06002850 RID: 10320 RVA: 0x000BE8F0 File Offset: 0x000BCAF0
		protected virtual void Update()
		{
			if (this._lastSendTimestamp + (long)this._currentSendInterval < TimeUtils.Timestamp)
			{
				this.SendExceptionLogs();
			}
		}

		// Token: 0x06002851 RID: 10321 RVA: 0x000BE910 File Offset: 0x000BCB10
		private void ConnectAppEvents(IAppEvents appEvents)
		{
			appEvents.ReceivedMemoryWarning += this.OnMemoryWarning;
			appEvents.RegisterWillGoBackground(0, new Action(this.OnWillGoBackground));
			appEvents.WasOnBackground += this.OnWillGoForeground;
			appEvents.LevelWasLoaded += this.OnLevelWasLoaded;
			appEvents.ApplicationQuit += this.OnApplicationQuit;
			appEvents.RegisterGameWasLoaded(0, new Action(this.OnGameWasLoaded));
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x000BE98C File Offset: 0x000BCB8C
		private void DisconnectAppEvents(IAppEvents appEvents)
		{
			appEvents.ReceivedMemoryWarning -= this.OnMemoryWarning;
			appEvents.UnregisterWillGoBackground(new Action(this.OnWillGoBackground));
			appEvents.WasOnBackground -= this.OnWillGoForeground;
			appEvents.LevelWasLoaded -= this.OnLevelWasLoaded;
			appEvents.ApplicationQuit -= this.OnApplicationQuit;
			appEvents.UnregisterGameWasLoaded(new Action(this.OnGameWasLoaded));
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x000BEA08 File Offset: 0x000BCC08
		private void OnMemoryWarning()
		{
			if (this._breadcrumbManager != null)
			{
				this._breadcrumbManager.Log("Memory Warning");
			}
			this.LastMemoryWarningTimestamp = TimeUtils.Timestamp;
		}

		// Token: 0x06002854 RID: 10324 RVA: 0x000BEA3C File Offset: 0x000BCC3C
		private void OnLevelWasLoaded(int level)
		{
			this.ClearUniqueExceptions();
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x000BEA44 File Offset: 0x000BCC44
		private void OnGameWasLoaded()
		{
			if (this._updateCoroutine == null)
			{
				this.Enable();
			}
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x000BEA58 File Offset: 0x000BCC58
		private void OnApplicationQuit()
		{
			if (this._breadcrumbManager != null)
			{
				this._breadcrumbManager.RemoveData();
			}
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x000BEA70 File Offset: 0x000BCC70
		private void OnWillGoBackground()
		{
			this.WasOnBackground = true;
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x000BEA7C File Offset: 0x000BCC7C
		private void OnWillGoForeground()
		{
			this.WasOnBackground = false;
			this.SendExceptionLogs();
		}

		// Token: 0x04001CCC RID: 7372
		private const string UriCrash = "crash";

		// Token: 0x04001CCD RID: 7373
		private const string UriException = "exceptions";

		// Token: 0x04001CCE RID: 7374
		private const string AttrKeyUuid = "uuid";

		// Token: 0x04001CCF RID: 7375
		private const string AttrKeyBuildId = "build_id";

		// Token: 0x04001CD0 RID: 7376
		private const string AttrKeyContent = "content";

		// Token: 0x04001CD1 RID: 7377
		private const string AttrKeyBreadcrumb = "breadcrumb";

		// Token: 0x04001CD2 RID: 7378
		private const string AttrKeyLogcat = "logcat";

		// Token: 0x04001CD3 RID: 7379
		private const string AttrKeyError = "error";

		// Token: 0x04001CD4 RID: 7380
		private const string AttrKeyUnityException = "unity_exception";

		// Token: 0x04001CD5 RID: 7381
		private const string AttrKeyMobile = "mobile";

		// Token: 0x04001CD6 RID: 7382
		private const string AttrKeyMessage = "message";

		// Token: 0x04001CD7 RID: 7383
		private const string AttrKeyType = "type";

		// Token: 0x04001CD8 RID: 7384
		private const string AttrKeyTimestamp = "crash_timestamp";

		// Token: 0x04001CD9 RID: 7385
		private const string WasOnBackgroundPreferencesKey = "app_gone_background";

		// Token: 0x04001CDA RID: 7386
		private const string LastMemoryWarningPreferencesKey = "last_memory_warning";

		// Token: 0x04001CDB RID: 7387
		private const string CrashReporterEnabledPreferencesKey = "crash_reporter_enabled";

		// Token: 0x04001CDC RID: 7388
		private const string ExceptionEventName = "errors.unity_exception";

		// Token: 0x04001CDD RID: 7389
		private const string CrashEventName = "errors.mobile_crash_triggered";

		// Token: 0x04001CDE RID: 7390
		public const float DefaultSendInterval = 20f;

		// Token: 0x04001CDF RID: 7391
		public const bool DefaultExceptionLogActive = true;

		// Token: 0x04001CE0 RID: 7392
		public const bool DefaultErrorLogActive = true;

		// Token: 0x04001CE1 RID: 7393
		public const int DefaultExceptionsBatchSize = 50;

		// Token: 0x04001CE2 RID: 7394
		public const int DefaultMaxStoredExceptions = 200;

		// Token: 0x04001CE3 RID: 7395
		private IHttpClient _httpClient;

		// Token: 0x04001CE4 RID: 7396
		private IDeviceInfo _deviceInfo;

		// Token: 0x04001CE5 RID: 7397
		private FileAttrStorage _exceptionStorage;

		// Token: 0x04001CE6 RID: 7398
		private FileAttrStorage _crashStorage;

		// Token: 0x04001CE7 RID: 7399
		private BreadcrumbManager _breadcrumbManager;

		// Token: 0x04001CE8 RID: 7400
		private HashSet<string> _uniqueExceptions;

		// Token: 0x04001CE9 RID: 7401
		public BaseCrashReporter.RequestSetupDelegate RequestSetup;

		// Token: 0x04001CEA RID: 7402
		public BaseCrashReporter.TrackEventDelegate TrackEvent;

		// Token: 0x04001CEB RID: 7403
		public BaseCrashReporter.GetUserIdDelegate GetUserId;

		// Token: 0x04001CEC RID: 7404
		private bool _wasActiveInLastSession;

		// Token: 0x04001CED RID: 7405
		private bool _exceptionLogActive = true;

		// Token: 0x04001CEE RID: 7406
		private bool _errorLogActive = true;

		// Token: 0x04001CEF RID: 7407
		private MonoBehaviour _behaviour;

		// Token: 0x04001CF0 RID: 7408
		private Coroutine _updateCoroutine;

		// Token: 0x04001CF1 RID: 7409
		private float _currentSendInterval = 20f;

		// Token: 0x04001CF2 RID: 7410
		private long _lastSendTimestamp;

		// Token: 0x04001CF3 RID: 7411
		private bool _sending;

		// Token: 0x04001CF4 RID: 7412
		private int _exceptionsBatchSize = 50;

		// Token: 0x04001CF5 RID: 7413
		private int _maxStoredExceptions = 200;

		// Token: 0x04001CF6 RID: 7414
		private IAppEvents _appEvents;

		// Token: 0x04001CF7 RID: 7415
		private ulong _storedUserId;

		// Token: 0x020004C8 RID: 1224
		protected class SocialPointLog : AttrDic
		{
			// Token: 0x06002859 RID: 10329 RVA: 0x000BEA8C File Offset: 0x000BCC8C
			public SocialPointLog(IDeviceInfo deviceInfo, ulong userId) : base(null)
			{
				base.Set("platform", new AttrString(deviceInfo.Platform));
				base.Set("ts", new AttrLong(TimeUtils.Timestamp));
				base.Set("user_id", new AttrString(userId.ToString()));
				AttrDic attrDic = new AttrDic(null);
				attrDic.Set("os", new AttrString(deviceInfo.PlatformVersion));
				attrDic.Set("model", new AttrString(deviceInfo.Model));
				attrDic.Set("language", new AttrString(deviceInfo.Language));
				base.Set("device", attrDic);
				AttrDic attrDic2 = new AttrDic(null);
				attrDic2.Set("version", new AttrString(deviceInfo.AppInfo.Version));
				attrDic2.Set("bundle_version", new AttrString(deviceInfo.AppInfo.ShortVersion + "-" + deviceInfo.AppInfo.Version));
				attrDic2.Set("language", new AttrString(deviceInfo.AppInfo.Language));
				base.Set("client", attrDic2);
			}

			// Token: 0x04001CF8 RID: 7416
			protected const string AttrKeyPlatform = "platform";

			// Token: 0x04001CF9 RID: 7417
			protected const string AttrKeyTimestamp = "ts";

			// Token: 0x04001CFA RID: 7418
			protected const string AttrKeyDevice = "device";

			// Token: 0x04001CFB RID: 7419
			protected const string AttrKeyOS = "os";

			// Token: 0x04001CFC RID: 7420
			protected const string AttrKeyModel = "model";

			// Token: 0x04001CFD RID: 7421
			protected const string AttrKeyLanguage = "language";

			// Token: 0x04001CFE RID: 7422
			protected const string AttrKeyClient = "client";

			// Token: 0x04001CFF RID: 7423
			protected const string AttrKeyVersion = "version";

			// Token: 0x04001D00 RID: 7424
			protected const string AttrKeyBundle = "bundle_version";

			// Token: 0x04001D01 RID: 7425
			protected const string AttrKeyClientLanguage = "language";

			// Token: 0x04001D02 RID: 7426
			protected const string AttrKeyUserId = "user_id";
		}

		// Token: 0x020004C9 RID: 1225
		protected class SocialPointCrashLog : BaseCrashReporter.SocialPointLog
		{
			// Token: 0x0600285A RID: 10330 RVA: 0x000BEBBC File Offset: 0x000BCDBC
			public SocialPointCrashLog(BaseCrashReporter.Report report, IDeviceInfo deviceInfo, ulong userId, string breadcrumb = null) : base(deviceInfo, userId)
			{
				AttrDic attrDic = new AttrDic(null);
				attrDic.Set("uuid", new AttrString(report.Uuid));
				attrDic.Set("stacktrace", new AttrString(report.StackTrace));
				attrDic.Set("logcat", new AttrString(report.Log));
				attrDic.Set("breadcrumb", new AttrString(breadcrumb));
				if (report.Timestamp > 0L)
				{
					attrDic.Set("real_crash_time", new AttrLong(report.Timestamp));
				}
				if (report.CrashVersion.Length > 0)
				{
					attrDic.Set("crash_build_id", new AttrString(report.CrashVersion));
				}
				base.Set("crash", attrDic);
			}

			// Token: 0x04001D03 RID: 7427
			private const string AttrKeyCrash = "crash";

			// Token: 0x04001D04 RID: 7428
			private const string AttrKeyUuid = "uuid";

			// Token: 0x04001D05 RID: 7429
			private const string AttrKeyStacktrace = "stacktrace";

			// Token: 0x04001D06 RID: 7430
			private const string AttrKeyBreadcrumb = "breadcrumb";

			// Token: 0x04001D07 RID: 7431
			private const string AttrKeyLogcat = "logcat";

			// Token: 0x04001D08 RID: 7432
			private const string AttrKeyCrashBuildId = "crash_build_id";

			// Token: 0x04001D09 RID: 7433
			private const string AttrKeyRealCrashTime = "real_crash_time";
		}

		// Token: 0x020004CA RID: 1226
		protected class SocialPointExceptionLog : BaseCrashReporter.SocialPointLog
		{
			// Token: 0x0600285B RID: 10331 RVA: 0x000BEC8C File Offset: 0x000BCE8C
			public SocialPointExceptionLog(string uuid, string log, string stacktrace, IDeviceInfo deviceInfo, ulong userId, bool handled) : base(deviceInfo, userId)
			{
				AttrDic attrDic = new AttrDic(null);
				attrDic.Set("uuid", new AttrString(uuid));
				attrDic.Set("log", new AttrString(log));
				attrDic.Set("stacktrace", new AttrString(stacktrace));
				attrDic.Set("loadedlevel", new AttrString(Application.loadedLevelName));
				attrDic.Set("handled", new AttrBool(handled));
				base.Set("exception", attrDic);
			}

			// Token: 0x04001D0A RID: 7434
			private const string AttrKeyException = "exception";

			// Token: 0x04001D0B RID: 7435
			private const string AttrKeyUuid = "uuid";

			// Token: 0x04001D0C RID: 7436
			private const string AttrKeyLog = "log";

			// Token: 0x04001D0D RID: 7437
			private const string AttrKeyStacktrace = "stacktrace";

			// Token: 0x04001D0E RID: 7438
			private const string AttrKeyLoadedLevelName = "loadedlevel";

			// Token: 0x04001D0F RID: 7439
			private const string AttrKeyHandled = "handled";
		}

		// Token: 0x020004CB RID: 1227
		protected class Report
		{
			// Token: 0x0600285C RID: 10332 RVA: 0x000BED18 File Offset: 0x000BCF18
			public Report()
			{
				this.Uuid = RandomUtils.GetUuid(null);
			}

			// Token: 0x170005EF RID: 1519
			// (get) Token: 0x0600285D RID: 10333 RVA: 0x000BED2C File Offset: 0x000BCF2C
			// (set) Token: 0x0600285E RID: 10334 RVA: 0x000BED34 File Offset: 0x000BCF34
			public string Uuid { get; set; }

			// Token: 0x170005F0 RID: 1520
			// (get) Token: 0x0600285F RID: 10335 RVA: 0x000BED40 File Offset: 0x000BCF40
			public bool OutOfMemory
			{
				get
				{
					return this._outOfMemory;
				}
			}

			// Token: 0x06002860 RID: 10336 RVA: 0x000BED48 File Offset: 0x000BCF48
			public virtual void Remove()
			{
			}

			// Token: 0x170005F1 RID: 1521
			// (get) Token: 0x06002861 RID: 10337 RVA: 0x000BED4C File Offset: 0x000BCF4C
			public virtual long Timestamp
			{
				get
				{
					return 0L;
				}
			}

			// Token: 0x170005F2 RID: 1522
			// (get) Token: 0x06002862 RID: 10338 RVA: 0x000BED50 File Offset: 0x000BCF50
			public virtual string CrashVersion
			{
				get
				{
					return string.Empty;
				}
			}

			// Token: 0x170005F3 RID: 1523
			// (get) Token: 0x06002863 RID: 10339 RVA: 0x000BED58 File Offset: 0x000BCF58
			public virtual string StackTrace
			{
				get
				{
					return string.Empty;
				}
			}

			// Token: 0x170005F4 RID: 1524
			// (get) Token: 0x06002864 RID: 10340 RVA: 0x000BED60 File Offset: 0x000BCF60
			public virtual string Log
			{
				get
				{
					return string.Empty;
				}
			}

			// Token: 0x04001D10 RID: 7440
			protected bool _outOfMemory;
		}

		// Token: 0x020004CC RID: 1228
		protected class OutOfMemoryReport : BaseCrashReporter.Report
		{
			// Token: 0x06002865 RID: 10341 RVA: 0x000BED68 File Offset: 0x000BCF68
			public OutOfMemoryReport(long timestamp)
			{
				this._timestamp = timestamp;
				if (this._timestamp != 0L)
				{
					this._message += string.Format(" RECEIVED MEMORY WARNING AT {0} ts: {1}", TimeUtils.GetDateTime(this._timestamp).ToUniversalTime(), this._timestamp);
				}
				else
				{
					this._message += " NO MEMORY WARNING TIMESTAMP";
					this._timestamp = TimeUtils.Timestamp;
				}
				this._outOfMemory = true;
			}

			// Token: 0x170005F5 RID: 1525
			// (get) Token: 0x06002866 RID: 10342 RVA: 0x000BEE04 File Offset: 0x000BD004
			public override long Timestamp
			{
				get
				{
					return this._timestamp;
				}
			}

			// Token: 0x170005F6 RID: 1526
			// (get) Token: 0x06002867 RID: 10343 RVA: 0x000BEE0C File Offset: 0x000BD00C
			public override string StackTrace
			{
				get
				{
					return this._message;
				}
			}

			// Token: 0x04001D12 RID: 7442
			private long _timestamp;

			// Token: 0x04001D13 RID: 7443
			private string _message = "APP KILLED IN FOREGROUND BECAUSE OF LOW MEMORY.";
		}

		// Token: 0x02000E59 RID: 3673
		// (Invoke) Token: 0x06006F22 RID: 28450
		public delegate void RequestSetupDelegate(HttpRequest req, string Uri);

		// Token: 0x02000E5A RID: 3674
		// (Invoke) Token: 0x06006F26 RID: 28454
		public delegate void TrackEventDelegate(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		// Token: 0x02000E5B RID: 3675
		// (Invoke) Token: 0x06006F2A RID: 28458
		public delegate ulong GetUserIdDelegate();
	}
}
