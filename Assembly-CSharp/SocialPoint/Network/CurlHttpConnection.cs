using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Network
{
	// Token: 0x02000528 RID: 1320
	public class CurlHttpConnection : BaseYieldHttpConnection
	{
		// Token: 0x06002CCA RID: 11466 RVA: 0x000CBDA8 File Offset: 0x000C9FA8
		public CurlHttpConnection(int connectionId, HttpRequest req, HttpResponseDelegate del)
		{
			this._connectionId = connectionId;
			this._request = req;
			this._delegate = del;
			this._dataReceived = false;
			this.Send(this._connectionId, this._request);
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x000CBDEC File Offset: 0x000C9FEC
		public override IEnumerator Update()
		{
			while (!this._dataReceived)
			{
				int isFinished = CurlBridge.SPUnityCurlUpdate(this._connectionId);
				if (isFinished == 1)
				{
					this.ReceiveData();
					break;
				}
				yield return null;
			}
			yield break;
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x000CBE08 File Offset: 0x000CA008
		public override void RemoveEvent()
		{
			this._delegate = null;
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x000CBE14 File Offset: 0x000CA014
		private int GetResponseErrorCode(int code)
		{
			switch (code)
			{
			case 47:
			case 51:
			case 52:
			case 55:
			case 56:
			case 70:
			case 73:
				break;
			default:
				switch (code)
				{
				case 1:
				case 2:
				case 3:
					return 400;
				default:
					if (code != 22)
					{
						if (code == 28)
						{
							return 408;
						}
						if (code != 35)
						{
							if (code == 42)
							{
								return 409;
							}
							if (code != 90)
							{
								return 600 + code;
							}
							return 476;
						}
					}
					break;
				case 5:
				case 6:
				case 7:
				case 9:
					break;
				}
				break;
			case 53:
			case 54:
			case 58:
			case 59:
			case 60:
			case 64:
			case 66:
				return 476;
			}
			return 475;
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x000CBF18 File Offset: 0x000CA118
		public HttpResponse getResponse()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (this._headers != null)
			{
				string[] array = this._headers.Split(new char[]
				{
					'\n'
				});
				for (int i = 1; i < array.Length; i++)
				{
					if (array[i].Length >= 3)
					{
						string[] array2 = array[i].Split(new char[]
						{
							':'
						});
						if (array2.Length >= 2)
						{
							dictionary.Add(array2[0].Trim(), array2[1].Trim());
						}
					}
				}
			}
			HttpResponse httpResponse = new HttpResponse(this._respCode, dictionary);
			if (this._cancelled)
			{
				httpResponse.Error = new Error(409, "Connection was cancelled");
			}
			else if (!Error.IsNullOrEmpty(this._error))
			{
				httpResponse.Error = this._error;
				httpResponse.StatusCode = this._error.Code;
			}
			else if (httpResponse.HasError)
			{
				httpResponse.Error = new Error(httpResponse.StatusCode, "HTTP Server responded with error code.");
			}
			httpResponse.OriginalBody = this._body;
			httpResponse.DownloadSize = this._downloadSize;
			httpResponse.DownloadSpeed = this._downloadSpeed;
			httpResponse.ConnectionDuration = this._connectTime;
			httpResponse.TransferDuration = this._totalTime - this._connectTime;
			return httpResponse;
		}

		// Token: 0x06002CCF RID: 11471 RVA: 0x000CC080 File Offset: 0x000CA280
		public override void Cancel()
		{
			this._cancelled = true;
			this.ReceiveData();
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000CC090 File Offset: 0x000CA290
		private static CurlBridge.RequestStruct CreateRequestStruct(HttpRequest request, int id = 0)
		{
			CurlBridge.RequestStruct result = default(CurlBridge.RequestStruct);
			string text = string.Empty;
			string text2 = string.Empty;
			if (request.Url != null)
			{
				text = request.Url.GetLeftPart(UriPartial.Path);
				text2 = request.Url.Query;
				if (!string.IsNullOrEmpty(text) && text.EndsWith("/"))
				{
					text = text.Substring(0, text.Length - 1);
				}
				if (!string.IsNullOrEmpty(text2) && text2.StartsWith("?"))
				{
					text2 = text2.Substring(1);
				}
			}
			result.Id = id;
			result.Url = text;
			result.Query = text2;
			result.Method = request.Method.ToString();
			result.Timeout = (int)request.Timeout;
			result.ActivityTimeout = (int)request.ActivityTimeout;
			result.Proxy = request.Proxy;
			result.Headers = request.ToStringHeaders();
			result.Body = request.Body;
			result.BodyLength = ((request.Body == null) ? 0 : request.Body.Length);
			return result;
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x000CC1BC File Offset: 0x000CA3BC
		private void Send(int id, HttpRequest req)
		{
			CurlBridge.RequestStruct data = CurlHttpConnection.CreateRequestStruct(req, id);
			if (CurlBridge.SPUnityCurlSend(data) == 0)
			{
				this.ReceiveData();
			}
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000CC1E4 File Offset: 0x000CA3E4
		private void ReceiveData()
		{
			this._dataReceived = true;
			int num = CurlBridge.SPUnityCurlGetBodyLength(this._connectionId);
			int num2 = CurlBridge.SPUnityCurlGetHeadersLength(this._connectionId);
			this._connectTime = CurlBridge.SPUnityCurlGetConnectTime(this._connectionId);
			this._totalTime = CurlBridge.SPUnityCurlGetTotalTime(this._connectionId);
			this._downloadSize = (double)CurlBridge.SPUnityCurlGetDownloadSize(this._connectionId);
			this._downloadSpeed = (double)CurlBridge.SPUnityCurlGetDownloadSpeed(this._connectionId);
			this._respCode = CurlBridge.SPUnityCurlGetResponseCode(this._connectionId);
			this._error = null;
			int num3 = CurlBridge.SPUnityCurlGetErrorCode(this._connectionId);
			if (num3 != 0)
			{
				int num4 = CurlBridge.SPUnityCurlGetErrorLength(this._connectionId);
				byte[] array = new byte[num4];
				CurlBridge.SPUnityCurlGetError(this._connectionId, array);
				this._error = new Error(this.GetResponseErrorCode(num3), Encoding.ASCII.GetString(array));
			}
			this._body = new byte[0];
			if (num > 0)
			{
				this._body = new byte[num];
				CurlBridge.SPUnityCurlGetBody(this._connectionId, this._body);
			}
			this._headers = string.Empty;
			if (num2 > 0)
			{
				byte[] array2 = new byte[num2];
				CurlBridge.SPUnityCurlGetHeaders(this._connectionId, array2);
				this._headers = Encoding.ASCII.GetString(array2);
			}
			CurlBridge.SPUnityCurlDestroyConn(this._connectionId);
			HttpResponse r = null;
			try
			{
				r = this.getResponse();
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.ToString());
				return;
			}
			if (this._delegate != null)
			{
				this._delegate(r);
			}
		}

		// Token: 0x04002012 RID: 8210
		private const char kHeaderEnd = '\n';

		// Token: 0x04002013 RID: 8211
		private const char kHeaderSeparator = ':';

		// Token: 0x04002014 RID: 8212
		private byte[] _body;

		// Token: 0x04002015 RID: 8213
		public string _headers;

		// Token: 0x04002016 RID: 8214
		private int _respCode;

		// Token: 0x04002017 RID: 8215
		private int _connectionId;

		// Token: 0x04002018 RID: 8216
		private bool _dataReceived;

		// Token: 0x04002019 RID: 8217
		private double _downloadSize;

		// Token: 0x0400201A RID: 8218
		private double _downloadSpeed;

		// Token: 0x0400201B RID: 8219
		private double _connectTime;

		// Token: 0x0400201C RID: 8220
		private double _totalTime;

		// Token: 0x0400201D RID: 8221
		private HttpRequest _request;

		// Token: 0x0400201E RID: 8222
		private HttpResponseDelegate _delegate;

		// Token: 0x0400201F RID: 8223
		private Error _error;

		// Token: 0x04002020 RID: 8224
		private bool _cancelled;
	}
}
