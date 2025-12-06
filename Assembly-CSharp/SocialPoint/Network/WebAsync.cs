using System;
using System.Collections;
using System.IO;
using System.Net;
using System.Threading;
using UnityEngine;

namespace SocialPoint.Network
{
	// Token: 0x02000531 RID: 1329
	public class WebAsync
	{
		// Token: 0x06002D21 RID: 11553 RVA: 0x000CD3EC File Offset: 0x000CB5EC
		public WebAsync(float timeout = 10f)
		{
			this._timeout = timeout;
		}

		// Token: 0x06002D22 RID: 11554 RVA: 0x000CD424 File Offset: 0x000CB624
		public IEnumerator SetPostData(HttpWebRequest webRequest, byte[] postData)
		{
			IAsyncResult asyncResult = null;
			try
			{
				asyncResult = webRequest.BeginGetRequestStream(new AsyncCallback(WebAsync.GetRequestStreamCallback), webRequest);
			}
			catch (WebException ex)
			{
				WebException webException = ex;
				Debug.Log("[WebAsync] Error message while getting stream from request '" + webRequest.RequestUri.ToString() + "': " + webException.Message);
				this.ErrorMessage = webException.Message;
				yield break;
			}
			if (this._timeout > 0f)
			{
				ThreadPool.RegisterWaitForSingleObject(asyncResult.AsyncWaitHandle, new WaitOrTimerCallback(this.ScanTimeoutCallback), webRequest, (int)(this._timeout * 1000f), true);
			}
			while (!asyncResult.IsCompleted)
			{
				yield return null;
			}
			try
			{
				Stream stream = webRequest.EndGetRequestStream(asyncResult);
				stream.Write(postData, 0, postData.Length);
				stream.Close();
			}
			catch (WebException ex2)
			{
				WebException webException2 = ex2;
				Debug.Log("[WebAsync] Error message while getting stream from request '" + webRequest.RequestUri.ToString() + "': " + webException2.Message);
				this.ErrorMessage = webException2.Message;
			}
			yield break;
		}

		// Token: 0x06002D23 RID: 11555 RVA: 0x000CD45C File Offset: 0x000CB65C
		public IEnumerator GetResponseText(HttpWebResponse webRequest)
		{
			this._readingResponse = true;
			Stream stream = null;
			while (stream == null)
			{
				stream = webRequest.GetResponseStream();
				yield return null;
			}
			stream.BeginRead(this.BufferRead, 0, 1024, new AsyncCallback(this.ReadCallBack), webRequest);
			while (this._readingResponse)
			{
				yield return null;
			}
			yield break;
		}

		// Token: 0x06002D24 RID: 11556 RVA: 0x000CD488 File Offset: 0x000CB688
		private static void GetRequestStreamCallback(IAsyncResult asyncResult)
		{
		}

		// Token: 0x06002D25 RID: 11557 RVA: 0x000CD48C File Offset: 0x000CB68C
		private void ReadCallBack(IAsyncResult asyncResult)
		{
			HttpWebResponse httpWebResponse = (HttpWebResponse)asyncResult.AsyncState;
			Stream responseStream = httpWebResponse.GetResponseStream();
			int num = responseStream.EndRead(asyncResult);
			try
			{
				if (num > 0)
				{
					this.ResponseBody.Write(this.BufferRead, 0, num);
					responseStream.BeginRead(this.BufferRead, 0, this.BufferRead.Length, new AsyncCallback(this.ReadCallBack), httpWebResponse);
				}
				else
				{
					this._readingResponse = false;
					responseStream.Close();
				}
			}
			catch (Exception ex)
			{
				Debug.Log("[WebAsync] Error message while readingResponse '" + httpWebResponse.ResponseUri.ToString() + "': " + ex.Message);
				this._readingResponse = false;
			}
		}

		// Token: 0x06002D26 RID: 11558 RVA: 0x000CD558 File Offset: 0x000CB758
		public IEnumerator GetResponse(HttpWebRequest webRequest)
		{
			this.IsResponseCompleted = false;
			this.WebRequest = webRequest;
			IAsyncResult asyncResult = webRequest.BeginGetResponse(new AsyncCallback(this.GetResponseCallback), this);
			ThreadPool.RegisterWaitForSingleObject(asyncResult.AsyncWaitHandle, new WaitOrTimerCallback(this.ScanTimeoutCallback), this, (int)(this._timeout * 1000f), true);
			while (!asyncResult.IsCompleted)
			{
				yield return null;
			}
			this.IsResponseCompleted = true;
			yield break;
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x000CD584 File Offset: 0x000CB784
		private void GetResponseCallback(IAsyncResult asyncResult)
		{
			try
			{
				this.WebResponse = this.WebRequest.EndGetResponse(asyncResult);
			}
			catch (WebException ex)
			{
				this.WebResponse = ex.Response;
				this.ErrorMessage = "From callback, " + ex.Message;
			}
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x000CD5EC File Offset: 0x000CB7EC
		private void ScanTimeoutCallback(object obj, bool timedOut)
		{
			if (timedOut)
			{
				WebAsync webAsync = (WebAsync)obj;
				if (webAsync != null)
				{
					this.IsResponseTimeOut = true;
					webAsync.WebRequest.Abort();
				}
			}
			else
			{
				RegisteredWaitHandle registeredWaitHandle = (RegisteredWaitHandle)obj;
				if (registeredWaitHandle != null)
				{
					registeredWaitHandle.Unregister(null);
				}
			}
		}

		// Token: 0x0400206E RID: 8302
		private float _timeout;

		// Token: 0x0400206F RID: 8303
		private bool _readingResponse;

		// Token: 0x04002070 RID: 8304
		public bool IsResponseTimeOut;

		// Token: 0x04002071 RID: 8305
		public bool IsResponseCompleted;

		// Token: 0x04002072 RID: 8306
		public WebRequest WebRequest;

		// Token: 0x04002073 RID: 8307
		public WebResponse WebResponse;

		// Token: 0x04002074 RID: 8308
		public byte[] BufferRead = new byte[1024];

		// Token: 0x04002075 RID: 8309
		public string ErrorMessage;

		// Token: 0x04002076 RID: 8310
		public MemoryStream ResponseBody = new MemoryStream();

		// Token: 0x04002077 RID: 8311
		public bool IsUrlcheckingCompleted;

		// Token: 0x04002078 RID: 8312
		public bool IsUrlMissing;
	}
}
