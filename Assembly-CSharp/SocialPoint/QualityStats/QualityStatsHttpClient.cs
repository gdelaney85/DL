using System;
using System.Collections.Generic;
using System.Text;
using SocialPoint.Network;
using SocialPoint.Utils;

namespace SocialPoint.QualityStats
{
	// Token: 0x0200055A RID: 1370
	public class QualityStatsHttpClient : IDisposable, IHttpClient
	{
		// Token: 0x06002EC2 RID: 11970 RVA: 0x000D1004 File Offset: 0x000CF204
		public QualityStatsHttpClient(IHttpClient client)
		{
			this._client = client;
			if (this._client == null)
			{
				throw new ArgumentNullException("_client", "_client cannot be null or empty!");
			}
			this._data = new QualityStatsHttpClient.MStats();
		}

		// Token: 0x14000076 RID: 118
		// (add) Token: 0x06002EC3 RID: 11971 RVA: 0x000D103C File Offset: 0x000CF23C
		// (remove) Token: 0x06002EC4 RID: 11972 RVA: 0x000D1058 File Offset: 0x000CF258
		public event HttpRequestDelegate RequestSetup;

		// Token: 0x06002EC5 RID: 11973 RVA: 0x000D1074 File Offset: 0x000CF274
		public IHttpConnection Send(HttpRequest request, HttpResponseDelegate del = null)
		{
			if (this.RequestSetup != null)
			{
				this.RequestSetup(request);
			}
			DateTime start = TimeUtils.Now;
			Uri url = request.Url;
			return this._client.Send(request, delegate(HttpResponse response)
			{
				this.NewTrace(url, start, response);
				if (del != null)
				{
					del(response);
				}
			});
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x000D10DC File Offset: 0x000CF2DC
		public virtual void Dispose()
		{
			this._client.Dispose();
		}

		// Token: 0x1700077A RID: 1914
		// (set) Token: 0x06002EC7 RID: 11975 RVA: 0x000D10EC File Offset: 0x000CF2EC
		[Obsolete]
		public string DefaultProxy
		{
			set
			{
				this._client.DefaultProxy = value;
			}
		}

		// Token: 0x06002EC8 RID: 11976 RVA: 0x000D10FC File Offset: 0x000CF2FC
		public QualityStatsHttpClient.MStats getStats()
		{
			return this._data;
		}

		// Token: 0x06002EC9 RID: 11977 RVA: 0x000D1104 File Offset: 0x000CF304
		public void Reset()
		{
			this._data.Clear();
		}

		// Token: 0x06002ECA RID: 11978 RVA: 0x000D1114 File Offset: 0x000CF314
		private void NewTrace(Uri url, DateTime start, HttpResponse response)
		{
			if (url == null)
			{
				return;
			}
			QualityStatsHttpClient.Stats stats;
			if (!this._data.TryGetValue(url.ToString(), out stats))
			{
				stats = new QualityStatsHttpClient.Stats();
				this._data[url.ToString()] = stats;
			}
			stats.DataDownloaded += response.DownloadSize / 1024.0;
			stats.SumDownloadSpeed += response.DownloadSpeed / 1024.0;
			QualityStatsHttpClient.Data data;
			if (!stats.Requests.TryGetValue(response.StatusCode, out data))
			{
				data = new QualityStatsHttpClient.Data();
				stats.Requests[response.StatusCode] = data;
			}
			data.Amount++;
			data.SumTimes += response.Duration;
			data.SumSize += response.DownloadSize / 1024.0;
			DateTime now = TimeUtils.Now;
			data.SumWaitTimes += (now - start).TotalSeconds - response.Duration;
			data.SumConnectionTimes += response.ConnectionDuration;
			data.SumTransferTimes += response.TransferDuration;
		}

		// Token: 0x04002128 RID: 8488
		private IHttpClient _client;

		// Token: 0x04002129 RID: 8489
		private QualityStatsHttpClient.MStats _data;

		// Token: 0x0200055B RID: 1371
		public class Data
		{
			// Token: 0x06002ECB RID: 11979 RVA: 0x000D1258 File Offset: 0x000CF458
			public Data()
			{
				this.Amount = 0;
				this.SumSize = 0.0;
				this.SumTimes = 0.0;
				this.SumWaitTimes = 0.0;
				this.SumConnectionTimes = 0.0;
				this.SumTransferTimes = 0.0;
			}

			// Token: 0x06002ECC RID: 11980 RVA: 0x000D12C0 File Offset: 0x000CF4C0
			public override string ToString()
			{
				return string.Format("[Data: Amount={0}, SumSize={1} SumTimes={2}, SumWaitTimes={3}, SumConnectionTimes={4}, SumTransferTimes={5}]", new object[]
				{
					this.Amount,
					this.SumTimes,
					this.SumWaitTimes,
					this.SumConnectionTimes,
					this.SumTransferTimes
				});
			}

			// Token: 0x0400212B RID: 8491
			public int Amount;

			// Token: 0x0400212C RID: 8492
			public double SumSize;

			// Token: 0x0400212D RID: 8493
			public double SumTimes;

			// Token: 0x0400212E RID: 8494
			public double SumWaitTimes;

			// Token: 0x0400212F RID: 8495
			public double SumConnectionTimes;

			// Token: 0x04002130 RID: 8496
			public double SumTransferTimes;
		}

		// Token: 0x0200055C RID: 1372
		public class MRequests : Dictionary<int, QualityStatsHttpClient.Data>
		{
			// Token: 0x06002ECE RID: 11982 RVA: 0x000D132C File Offset: 0x000CF52C
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<int, QualityStatsHttpClient.Data> keyValuePair in this)
				{
					string value = string.Format("[Request: key={0}, Value={1}]", keyValuePair.Key, keyValuePair.Value);
					stringBuilder.Append(value);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0200055D RID: 1373
		public class Stats
		{
			// Token: 0x06002ECF RID: 11983 RVA: 0x000D13B8 File Offset: 0x000CF5B8
			public Stats()
			{
				this.DataDownloaded = 0.0;
				this.SumDownloadSpeed = 0.0;
				this.Requests = new QualityStatsHttpClient.MRequests();
			}

			// Token: 0x06002ED0 RID: 11984 RVA: 0x000D13EC File Offset: 0x000CF5EC
			public override string ToString()
			{
				return string.Format("[Stats: DataDownloaded={0}, SumDownloadSpeed={1}, Requests={2}]", this.DataDownloaded, this.SumDownloadSpeed, this.Requests);
			}

			// Token: 0x04002131 RID: 8497
			public double DataDownloaded;

			// Token: 0x04002132 RID: 8498
			public double SumDownloadSpeed;

			// Token: 0x04002133 RID: 8499
			public QualityStatsHttpClient.MRequests Requests;
		}

		// Token: 0x0200055E RID: 1374
		public class MStats : Dictionary<string, QualityStatsHttpClient.Stats>
		{
			// Token: 0x06002ED2 RID: 11986 RVA: 0x000D1428 File Offset: 0x000CF628
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<string, QualityStatsHttpClient.Stats> keyValuePair in this)
				{
					string value = string.Format("[Request: key={0}, Value={1}]", keyValuePair.Key, keyValuePair.Value);
					stringBuilder.Append(value);
				}
				return stringBuilder.ToString();
			}
		}
	}
}
