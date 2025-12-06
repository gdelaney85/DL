using System;
using System.Collections.Generic;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Hardware;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.QualityStats
{
	// Token: 0x0200055F RID: 1375
	public class SocialPointQualityStats : IDisposable
	{
		// Token: 0x06002ED3 RID: 11987 RVA: 0x000D14B0 File Offset: 0x000CF6B0
		public SocialPointQualityStats(IDeviceInfo deviceInfo, IAppEvents appEvents)
		{
			if (deviceInfo == null)
			{
				throw new ArgumentNullException("deviceInfo", "deviceInfo cannot be null or empty!");
			}
			this._deviceInfo = deviceInfo;
			this.AppEvents = appEvents;
			this._loadingStarted = default(DateTime);
			this._timeToMapSent = false;
			this._timeToMap = 0.0;
			this._qualityStatsHttpClients = new List<QualityStatsHttpClient>();
			this.OnApplicationDidFinishLaunching();
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06002ED4 RID: 11988 RVA: 0x000D1520 File Offset: 0x000CF720
		// (set) Token: 0x06002ED5 RID: 11989 RVA: 0x000D1528 File Offset: 0x000CF728
		public SocialPointQualityStats.TrackEventDelegate TrackEvent { private get; set; }

		// Token: 0x06002ED6 RID: 11990 RVA: 0x000D1534 File Offset: 0x000CF734
		public void Dispose()
		{
			if (this._appEvents != null)
			{
				this.DisconnectAppEvents(this._appEvents);
			}
		}

		// Token: 0x06002ED7 RID: 11991 RVA: 0x000D1550 File Offset: 0x000CF750
		public void AddQualityStatsHttpClient(QualityStatsHttpClient client)
		{
			this._qualityStatsHttpClients.Add(client);
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06002ED8 RID: 11992 RVA: 0x000D1560 File Offset: 0x000CF760
		// (set) Token: 0x06002ED9 RID: 11993 RVA: 0x000D1568 File Offset: 0x000CF768
		private IAppEvents AppEvents
		{
			get
			{
				return this._appEvents;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("_appEvents", "_appEvents cannot be null or empty!");
				}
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

		// Token: 0x06002EDA RID: 11994 RVA: 0x000D15C0 File Offset: 0x000CF7C0
		private void ConnectAppEvents(IAppEvents appEvents)
		{
			appEvents.RegisterWillGoBackground(100, new Action(this.OnAppWillGoBackground));
			appEvents.RegisterGameWasLoaded(0, new Action(this.OnGameLoaded));
		}

		// Token: 0x06002EDB RID: 11995 RVA: 0x000D15EC File Offset: 0x000CF7EC
		private void DisconnectAppEvents(IAppEvents appEvents)
		{
			appEvents.UnregisterWillGoBackground(new Action(this.OnAppWillGoBackground));
			appEvents.UnregisterGameWasLoaded(new Action(this.OnGameLoaded));
		}

		// Token: 0x06002EDC RID: 11996 RVA: 0x000D1620 File Offset: 0x000CF820
		private void OnApplicationDidFinishLaunching()
		{
			this._loadingStarted = TimeUtils.Now.ToLocalTime();
		}

		// Token: 0x06002EDD RID: 11997 RVA: 0x000D1640 File Offset: 0x000CF840
		private void OnGameLoaded()
		{
			DateTime d = TimeUtils.Now.ToLocalTime();
			this._timeToMap = (d - this._loadingStarted).TotalSeconds;
			if (this._appEvents != null)
			{
				this._appEvents.UnregisterGameWasLoaded(new Action(this.OnGameLoaded));
			}
		}

		// Token: 0x06002EDE RID: 11998 RVA: 0x000D1698 File Offset: 0x000CF898
		private void OnAppWillGoBackground()
		{
			AttrDic stats = this.GetStats();
			this.SendClientPerformance(stats, "client_performance.stats");
			AttrList httpRequests = this.GetHttpRequests();
			foreach (Attr attr in httpRequests)
			{
				AttrDic asDic = attr.AsDic;
				this.SendClientPerformance(asDic, "client_performance.http_request");
			}
		}

		// Token: 0x06002EDF RID: 11999 RVA: 0x000D1720 File Offset: 0x000CF920
		private void ResetQualityStatsHttpClients()
		{
			foreach (QualityStatsHttpClient qualityStatsHttpClient in this._qualityStatsHttpClients)
			{
				qualityStatsHttpClient.Reset();
			}
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x000D1788 File Offset: 0x000CF988
		private void SendClientPerformance(AttrDic data, string eventName)
		{
			if (this.TrackEvent != null)
			{
				this.TrackEvent(eventName, data, null);
			}
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x000D17B0 File Offset: 0x000CF9B0
		private AttrDic GetStats()
		{
			AttrDic attrDic = new AttrDic(null);
			AttrDic attrDic2 = new AttrDic(null);
			attrDic.Set("client", attrDic2);
			attrDic2.Set("memory_stats", this.GetMemoryData());
			attrDic2.Set("storage_stats", this.GetStorageData());
			attrDic2.Set("app_info", this.GetAppData());
			attrDic2.Set("network_stats", this.GetNetworkData());
			attrDic2.Set("performance", this.GetPerformanceData());
			return attrDic;
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x000D1834 File Offset: 0x000CFA34
		private AttrList GetHttpRequests()
		{
			AttrList attrList = new AttrList(null);
			QualityStatsHttpClient.MStats clientStats = this.GetClientStats();
			foreach (KeyValuePair<string, QualityStatsHttpClient.Stats> statsIt in clientStats)
			{
				QualityStatsHttpClient.Stats value = statsIt.Value;
				foreach (KeyValuePair<int, QualityStatsHttpClient.Data> dataIt in value.Requests)
				{
					AttrDic performanceRequest = SocialPointQualityStats.GetPerformanceRequest(statsIt, dataIt);
					attrList.Add(performanceRequest);
				}
			}
			return attrList;
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x000D190C File Offset: 0x000CFB0C
		private QualityStatsHttpClient.MStats GetClientStats()
		{
			QualityStatsHttpClient.MStats mstats = new QualityStatsHttpClient.MStats();
			foreach (QualityStatsHttpClient qualityStatsHttpClient in this._qualityStatsHttpClients)
			{
				QualityStatsHttpClient.MStats stats = qualityStatsHttpClient.getStats();
				foreach (KeyValuePair<string, QualityStatsHttpClient.Stats> keyValuePair in stats)
				{
					QualityStatsHttpClient.Stats stats2;
					if (!mstats.TryGetValue(keyValuePair.Key, out stats2))
					{
						stats2 = new QualityStatsHttpClient.Stats();
						mstats[keyValuePair.Key] = stats2;
					}
					QualityStatsHttpClient.Stats value = keyValuePair.Value;
					stats2.DataDownloaded += value.DataDownloaded;
					stats2.SumDownloadSpeed += value.SumDownloadSpeed;
					foreach (KeyValuePair<int, QualityStatsHttpClient.Data> keyValuePair2 in value.Requests)
					{
						QualityStatsHttpClient.Data data;
						if (!stats2.Requests.TryGetValue(keyValuePair2.Key, out data))
						{
							data = new QualityStatsHttpClient.Data();
							stats2.Requests[keyValuePair2.Key] = data;
						}
						QualityStatsHttpClient.Data value2 = keyValuePair2.Value;
						data.Amount += value2.Amount;
						data.SumSize += value2.SumSize;
						data.SumTimes += value2.SumTimes;
						data.SumWaitTimes += value2.SumWaitTimes;
						data.SumConnectionTimes += value2.SumConnectionTimes;
						data.SumTransferTimes += value2.SumTransferTimes;
					}
				}
			}
			this.ResetQualityStatsHttpClients();
			return mstats;
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x000D1B38 File Offset: 0x000CFD38
		private static AttrDic GetPerformanceRequest(KeyValuePair<string, QualityStatsHttpClient.Stats> statsIt, KeyValuePair<int, QualityStatsHttpClient.Data> dataIt)
		{
			AttrDic attrDic = new AttrDic(null);
			AttrDic attrDic2 = new AttrDic(null);
			AttrDic attrDic3 = new AttrDic(null);
			attrDic.Set("client", attrDic2);
			attrDic2.Set("performance", attrDic3);
			string key = statsIt.Key;
			attrDic3.SetValue("url", key);
			string val = dataIt.Key.ToString();
			attrDic3.SetValue("code", val);
			QualityStatsHttpClient.Data value = dataIt.Value;
			SocialPointQualityStats.GetPerformanceData(attrDic3, value);
			return attrDic;
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x000D1BBC File Offset: 0x000CFDBC
		private static void GetPerformanceData(AttrDic performance, QualityStatsHttpClient.Data requestData)
		{
			double num = (double)requestData.Amount;
			performance.SetValue("number_of_calls", requestData.Amount);
			performance.SetValue("avg_size", requestData.SumSize / num);
			performance.SetValue("avg_time", requestData.SumTimes / num);
			performance.SetValue("avg_wait_time", requestData.SumWaitTimes / num);
			performance.SetValue("avg_conn_time", requestData.SumConnectionTimes / num);
			performance.SetValue("avg_trans_time", requestData.SumTransferTimes / num);
		}

		// Token: 0x06002EE6 RID: 12006 RVA: 0x000D1C48 File Offset: 0x000CFE48
		private AttrDic GetMemoryData()
		{
			return new AttrDic(null);
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x000D1C60 File Offset: 0x000CFE60
		private AttrDic GetStorageData()
		{
			return new AttrDic(null);
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x000D1C78 File Offset: 0x000CFE78
		private AttrDic GetAppData()
		{
			IAppInfo appInfo = this._deviceInfo.AppInfo;
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue("seed_id", appInfo.SeedId);
			attrDic.SetValue("id", appInfo.Id);
			attrDic.SetValue("version", appInfo.Version);
			attrDic.SetValue("short_version", appInfo.ShortVersion);
			attrDic.SetValue("language", appInfo.Language);
			attrDic.SetValue("country", appInfo.Country);
			attrDic.SetValue("stored_id", appInfo.Country);
			return attrDic;
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x000D1D18 File Offset: 0x000CFF18
		private AttrDic GetNetworkData()
		{
			INetworkInfo networkInfo = this._deviceInfo.NetworkInfo;
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue("connectivity", networkInfo.Connectivity.ToString());
			attrDic.SetValue("proxy_host", (!(networkInfo.Proxy != null)) ? string.Empty : networkInfo.Proxy.Host);
			attrDic.SetValue("port_proxy", (!(networkInfo.Proxy != null)) ? -1 : networkInfo.Proxy.Port);
			return attrDic;
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x000D1DB8 File Offset: 0x000CFFB8
		private AttrDic GetPerformanceData()
		{
			AttrDic attrDic = new AttrDic(null);
			SocialPointQualityStats.AddSizeCacheDir(attrDic);
			this.AddTimeToMap(attrDic);
			return attrDic;
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x000D1DDC File Offset: 0x000CFFDC
		private static void AddSizeCacheDir(AttrDic dict)
		{
			dict.SetValue("size_cache_dir", Caching.spaceOccupied);
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x000D1DF0 File Offset: 0x000CFFF0
		private void AddTimeToMap(AttrDic dict)
		{
			if (!this._timeToMapSent && this._timeToMap > 0.0)
			{
				dict.SetValue("time_to_map", this._timeToMap);
				this._timeToMapSent = true;
			}
		}

		// Token: 0x04002134 RID: 8500
		private const string kClientPerformanceStats = "client_performance.stats";

		// Token: 0x04002135 RID: 8501
		private const string kClientPerformanceHttpRequest = "client_performance.http_request";

		// Token: 0x04002136 RID: 8502
		private IDeviceInfo _deviceInfo;

		// Token: 0x04002137 RID: 8503
		private List<QualityStatsHttpClient> _qualityStatsHttpClients;

		// Token: 0x04002138 RID: 8504
		private DateTime _loadingStarted;

		// Token: 0x04002139 RID: 8505
		private double _timeToMap;

		// Token: 0x0400213A RID: 8506
		private bool _timeToMapSent;

		// Token: 0x0400213B RID: 8507
		private IAppEvents _appEvents;

		// Token: 0x02000E67 RID: 3687
		// (Invoke) Token: 0x06006F5A RID: 28506
		public delegate void TrackEventDelegate(string eventName, AttrDic data, CommandErrorDelegate del = null);
	}
}
