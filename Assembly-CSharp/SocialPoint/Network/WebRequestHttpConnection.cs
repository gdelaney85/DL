using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using SocialPoint.Base;

namespace SocialPoint.Network
{
	// Token: 0x02000533 RID: 1331
	public class WebRequestHttpConnection : BaseYieldHttpConnection
	{
		// Token: 0x06002D2D RID: 11565 RVA: 0x000CD9A8 File Offset: 0x000CBBA8
		public WebRequestHttpConnection(HttpWebRequest request, HttpResponseDelegate rdelegate, byte[] reqBody)
		{
			this._request = request;
			this._requestBody = reqBody;
			this._delegate = rdelegate;
		}

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x06002D2E RID: 11566 RVA: 0x000CD9C8 File Offset: 0x000CBBC8
		// (remove) Token: 0x06002D2F RID: 11567 RVA: 0x000CD9E4 File Offset: 0x000CBBE4
		private event HttpResponseDelegate _delegate;

		// Token: 0x06002D30 RID: 11568 RVA: 0x000CDA00 File Offset: 0x000CBC00
		public override void RemoveEvent()
		{
			this._delegate = null;
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x000CDA0C File Offset: 0x000CBC0C
		public override void Cancel()
		{
			this._request.Abort();
		}

		// Token: 0x06002D32 RID: 11570 RVA: 0x000CDA1C File Offset: 0x000CBC1C
		public override IEnumerator Update()
		{
			int timeout = this._request.Timeout;
			if (timeout == 0)
			{
				timeout = this._request.ReadWriteTimeout;
			}
			WebAsync webAsync = new WebAsync((float)timeout / 1000f);
			if (this._requestBody != null && this._requestBody.Length > 0)
			{
				IEnumerator enumeratorPostData = webAsync.SetPostData(this._request, this._requestBody);
				while (enumeratorPostData.MoveNext())
				{
					object obj = enumeratorPostData.Current;
					yield return obj;
				}
				if (webAsync.ErrorMessage != null)
				{
					this.NotifyError(HttpResponse.StatusCodeType.ConnectionFailedError, webAsync.ErrorMessage);
					yield break;
				}
			}
			IEnumerator enumeratorResponse = webAsync.GetResponse(this._request);
			while (enumeratorResponse.MoveNext())
			{
				object obj2 = enumeratorResponse.Current;
				yield return obj2;
			}
			if (webAsync.IsResponseTimeOut)
			{
				this.NotifyError(HttpResponse.StatusCodeType.TimeOutError, webAsync.ErrorMessage);
				yield break;
			}
			HttpWebResponse response = (HttpWebResponse)webAsync.WebResponse;
			if (response == null)
			{
				this.NotifyError(600, webAsync.ErrorMessage);
				yield break;
			}
			IEnumerator enumeratorText = webAsync.GetResponseText(response);
			while (enumeratorText.MoveNext())
			{
				object obj3 = enumeratorText.Current;
				yield return obj3;
			}
			if (this._delegate != null)
			{
				HttpResponse resp = this.ConvertResponse(response, webAsync.ResponseBody.ToArray());
				this._delegate(resp);
			}
			yield break;
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x000CDA38 File Offset: 0x000CBC38
		private void NotifyError(HttpResponse.StatusCodeType statusCode, string errorMessage)
		{
			this.NotifyError((int)statusCode, errorMessage);
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x000CDA44 File Offset: 0x000CBC44
		private void NotifyError(int statusCode, string errorMessage)
		{
			if (this._delegate != null)
			{
				HttpResponse httpResponse = new HttpResponse(statusCode);
				httpResponse.Error = new Error(statusCode, errorMessage);
				this._delegate(httpResponse);
			}
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x000CDA7C File Offset: 0x000CBC7C
		private HttpResponse ConvertResponse(HttpWebResponse wresp, byte[] responseBody)
		{
			if (wresp == null)
			{
				return null;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			for (int i = 0; i < wresp.Headers.Count; i++)
			{
				dictionary.Add(wresp.Headers.GetKey(i), wresp.Headers.Get(i));
			}
			int statusCode = (int)wresp.StatusCode;
			HttpResponse httpResponse = new HttpResponse(statusCode, dictionary);
			if (httpResponse.HasError)
			{
				httpResponse.Error = new Error(statusCode, wresp.StatusDescription);
			}
			httpResponse.OriginalBody = responseBody;
			return httpResponse;
		}

		// Token: 0x0400207A RID: 8314
		private byte[] _requestBody;

		// Token: 0x0400207B RID: 8315
		private HttpWebRequest _request;
	}
}
