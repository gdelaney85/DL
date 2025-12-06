using System;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

namespace SocialPoint.Network
{
	// Token: 0x02000532 RID: 1330
	public class WebRequestHttpClient : BaseYieldHttpClient
	{
		// Token: 0x06002D29 RID: 11561 RVA: 0x000CD638 File Offset: 0x000CB838
		public WebRequestHttpClient(MonoBehaviour behaviour) : base(behaviour)
		{
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x000CD644 File Offset: 0x000CB844
		private HttpWebRequest ConvertRequest(HttpRequest req)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(req.Url);
			httpWebRequest.Timeout = (int)req.Timeout * 1000;
			httpWebRequest.ReadWriteTimeout = (int)req.ActivityTimeout * 1000;
			if (req.Headers != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in req.Headers)
				{
					string key = keyValuePair.Key;
					switch (key)
					{
					case "Accept":
						httpWebRequest.Accept = keyValuePair.Value;
						continue;
					case "Connection":
						httpWebRequest.Connection = keyValuePair.Value;
						continue;
					case "Content-Length":
					{
						long contentLength = 0L;
						long.TryParse(keyValuePair.Value, out contentLength);
						httpWebRequest.ContentLength = contentLength;
						continue;
					}
					case "Content-Type":
						httpWebRequest.ContentType = keyValuePair.Value;
						continue;
					case "Expect":
						httpWebRequest.Expect = keyValuePair.Value;
						continue;
					case "If-Modified-Since":
					{
						DateTime ifModifiedSince = default(DateTime);
						DateTime.TryParse(keyValuePair.Value, out ifModifiedSince);
						httpWebRequest.IfModifiedSince = ifModifiedSince;
						continue;
					}
					case "Referer":
						httpWebRequest.Referer = keyValuePair.Value;
						continue;
					case "Transfer-Encoding":
						httpWebRequest.TransferEncoding = keyValuePair.Value;
						continue;
					case "User-Agent":
						httpWebRequest.UserAgent = keyValuePair.Value;
						continue;
					case "Date":
					case "Host":
					case "Range":
					case "Proxy-Connection":
						this.LogUnsupportedHeader(keyValuePair.Key);
						continue;
					}
					if (WebHeaderCollection.IsRestricted(keyValuePair.Key))
					{
						this.LogUnsupportedHeader(keyValuePair.Key);
					}
					else
					{
						httpWebRequest.Headers.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
			}
			if (string.IsNullOrEmpty(httpWebRequest.ContentType))
			{
				httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			}
			httpWebRequest.Method = req.Method.ToString();
			if (!string.IsNullOrEmpty(req.Proxy))
			{
				httpWebRequest.Proxy = new WebProxy(req.Proxy);
			}
			else
			{
				httpWebRequest.Proxy = WebRequest.DefaultWebProxy;
			}
			return httpWebRequest;
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x000CD97C File Offset: 0x000CBB7C
		private void LogUnsupportedHeader(string name)
		{
			Debug.Log(string.Format("HttpWebRequest does not support the '{0}' header", name));
		}

		// Token: 0x06002D2C RID: 11564 RVA: 0x000CD990 File Offset: 0x000CBB90
		protected override BaseYieldHttpConnection CreateConnection(HttpRequest req, HttpResponseDelegate del)
		{
			return new WebRequestHttpConnection(this.ConvertRequest(req), del, req.Body);
		}
	}
}
