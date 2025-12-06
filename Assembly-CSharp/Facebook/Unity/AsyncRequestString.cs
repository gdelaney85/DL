using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Facebook.Unity
{
	// Token: 0x020000BD RID: 189
	internal class AsyncRequestString : MonoBehaviour
	{
		// Token: 0x060006E8 RID: 1768 RVA: 0x00020654 File Offset: 0x0001E854
		internal static void Post(Uri url, Dictionary<string, string> formData = null, FacebookDelegate<IGraphResult> callback = null)
		{
			AsyncRequestString.Request(url, HttpMethod.POST, formData, callback);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00020660 File Offset: 0x0001E860
		internal static void Get(Uri url, Dictionary<string, string> formData = null, FacebookDelegate<IGraphResult> callback = null)
		{
			AsyncRequestString.Request(url, HttpMethod.GET, formData, callback);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0002066C File Offset: 0x0001E86C
		internal static void Request(Uri url, HttpMethod method, WWWForm query = null, FacebookDelegate<IGraphResult> callback = null)
		{
			ComponentFactory.AddComponent<AsyncRequestString>().SetUrl(url).SetMethod(method).SetQuery(query).SetCallback(callback);
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00020698 File Offset: 0x0001E898
		internal static void Request(Uri url, HttpMethod method, IDictionary<string, string> formData = null, FacebookDelegate<IGraphResult> callback = null)
		{
			ComponentFactory.AddComponent<AsyncRequestString>().SetUrl(url).SetMethod(method).SetFormData(formData).SetCallback(callback);
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x000206C4 File Offset: 0x0001E8C4
		internal IEnumerator Start()
		{
			WWW www;
			if (this.method == HttpMethod.GET)
			{
				string urlParams = (!this.url.AbsoluteUri.Contains("?")) ? "?" : "&";
				if (this.formData != null)
				{
					foreach (KeyValuePair<string, string> pair in this.formData)
					{
						urlParams += string.Format("{0}={1}&", Uri.EscapeDataString(pair.Key), Uri.EscapeDataString(pair.Value));
					}
				}
				Dictionary<string, string> headers = new Dictionary<string, string>();
				headers["User-Agent"] = Constants.GraphApiUserAgent;
				www = new WWW(this.url + urlParams, null, headers);
			}
			else
			{
				if (this.query == null)
				{
					this.query = new WWWForm();
				}
				if (this.method == HttpMethod.DELETE)
				{
					this.query.AddField("method", "delete");
				}
				if (this.formData != null)
				{
					foreach (KeyValuePair<string, string> pair2 in this.formData)
					{
						this.query.AddField(pair2.Key, pair2.Value);
					}
				}
				this.query.headers["User-Agent"] = Constants.GraphApiUserAgent;
				www = new WWW(this.url.AbsoluteUri, this.query);
			}
			yield return www;
			if (this.callback != null)
			{
				this.callback(new GraphResult(www));
			}
			www.Dispose();
			UnityEngine.Object.Destroy(this);
			yield break;
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x000206E0 File Offset: 0x0001E8E0
		internal AsyncRequestString SetUrl(Uri url)
		{
			this.url = url;
			return this;
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x000206EC File Offset: 0x0001E8EC
		internal AsyncRequestString SetMethod(HttpMethod method)
		{
			this.method = method;
			return this;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x000206F8 File Offset: 0x0001E8F8
		internal AsyncRequestString SetFormData(IDictionary<string, string> formData)
		{
			this.formData = formData;
			return this;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00020704 File Offset: 0x0001E904
		internal AsyncRequestString SetQuery(WWWForm query)
		{
			this.query = query;
			return this;
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00020710 File Offset: 0x0001E910
		internal AsyncRequestString SetCallback(FacebookDelegate<IGraphResult> callback)
		{
			this.callback = callback;
			return this;
		}

		// Token: 0x04000623 RID: 1571
		private Uri url;

		// Token: 0x04000624 RID: 1572
		private HttpMethod method;

		// Token: 0x04000625 RID: 1573
		private IDictionary<string, string> formData;

		// Token: 0x04000626 RID: 1574
		private WWWForm query;

		// Token: 0x04000627 RID: 1575
		private FacebookDelegate<IGraphResult> callback;
	}
}
