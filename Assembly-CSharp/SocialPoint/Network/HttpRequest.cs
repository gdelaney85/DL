using System;
using System.Collections.Generic;
using System.Text;
using SocialPoint.Attributes;
using SocialPoint.Utils;

namespace SocialPoint.Network
{
	// Token: 0x0200052B RID: 1323
	public class HttpRequest
	{
		// Token: 0x06002CD7 RID: 11479 RVA: 0x000CC480 File Offset: 0x000CA680
		public HttpRequest()
		{
			this.Priority = HttpRequestPriority.Normal;
			this.Headers = new Dictionary<string, string>();
			this.Timeout = 0f;
			this.ActivityTimeout = 0f;
			this.AcceptCompressed = true;
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x000CC4B8 File Offset: 0x000CA6B8
		public HttpRequest(Attr data) : this()
		{
			this.FromAttr(data);
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x000CC4C8 File Offset: 0x000CA6C8
		public HttpRequest(HttpRequest other) : this()
		{
			this.FromAttr(other.ToAttr());
			this.Priority = other.Priority;
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x000CC4F4 File Offset: 0x000CA6F4
		public HttpRequest(Uri url, HttpRequest.MethodType method = HttpRequest.MethodType.GET) : this()
		{
			this.Url = url;
			this.Method = method;
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x000CC50C File Offset: 0x000CA70C
		public HttpRequest(string url, HttpRequest.MethodType method = HttpRequest.MethodType.GET) : this(new Uri(url), method)
		{
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06002CDC RID: 11484 RVA: 0x000CC51C File Offset: 0x000CA71C
		public bool ParamsInBody
		{
			get
			{
				return this.Method == HttpRequest.MethodType.POST && (this.Body == null || this.Body.Length == 0 || (this.HasHeader("Content-Type") && this.Headers["Content-Type"] == "application/x-www-form-urlencoded"));
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06002CDD RID: 11485 RVA: 0x000CC580 File Offset: 0x000CA780
		// (set) Token: 0x06002CDE RID: 11486 RVA: 0x000CC59C File Offset: 0x000CA79C
		public AttrDic Params
		{
			get
			{
				if (this.ParamsInBody)
				{
					return this.BodyParams;
				}
				return this.QueryParams;
			}
			set
			{
				if (this.ParamsInBody)
				{
					this.BodyParams = value;
				}
				else
				{
					this.QueryParams = value;
				}
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06002CDF RID: 11487 RVA: 0x000CC5BC File Offset: 0x000CA7BC
		// (set) Token: 0x06002CE0 RID: 11488 RVA: 0x000CC608 File Offset: 0x000CA808
		public AttrDic QueryParams
		{
			get
			{
				if (this.Url == null || this.Url.Query == null)
				{
					return null;
				}
				return new UrlQueryAttrParser().ParseString(this.Url.Query).AsDic;
			}
			set
			{
				if (this.Url == null)
				{
					this.Url = new Uri("///");
				}
				this.Url = new UriBuilder(this.Url)
				{
					Query = new UrlQueryAttrSerializer().SerializeString(value)
				}.Uri;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06002CE1 RID: 11489 RVA: 0x000CC660 File Offset: 0x000CA860
		// (set) Token: 0x06002CE2 RID: 11490 RVA: 0x000CC690 File Offset: 0x000CA890
		public AttrDic BodyParams
		{
			get
			{
				if (this.Body == null)
				{
					return null;
				}
				return new UrlQueryAttrParser().Parse(this.Body).AsDic;
			}
			set
			{
				if (value == null)
				{
					this.Body = null;
				}
				else
				{
					this.Body = new UrlQueryAttrSerializer().Serialize(value);
				}
				if (!this.HasHeader("Content-Type"))
				{
					this.AddHeader("Content-Type", "application/x-www-form-urlencoded");
				}
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06002CE3 RID: 11491 RVA: 0x000CC6E8 File Offset: 0x000CA8E8
		public Dictionary<string, string> FlatParams
		{
			get
			{
				if (this.Url == null || this.Url.Query == null)
				{
					return null;
				}
				return StringUtils.QueryToDictionary(this.Url.Query);
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06002CE4 RID: 11492 RVA: 0x000CC720 File Offset: 0x000CA920
		public List<string> AcceptEncodings
		{
			get
			{
				if (!this.HasHeader("Accept-Encoding"))
				{
					return null;
				}
				return new List<string>(this.Headers["Accept-Encoding"].Split(new char[]
				{
					','
				}));
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06002CE6 RID: 11494 RVA: 0x000CC784 File Offset: 0x000CA984
		// (set) Token: 0x06002CE5 RID: 11493 RVA: 0x000CC764 File Offset: 0x000CA964
		public bool CompressBody
		{
			get
			{
				return HttpEncoding.IsCompressed(this.BodyEncoding);
			}
			set
			{
				if (value)
				{
					this.BodyEncoding = HttpEncoding.DefaultBodyCompression;
				}
				else
				{
					this.BodyEncoding = null;
				}
			}
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x000CC794 File Offset: 0x000CA994
		public void BeforeSend()
		{
			this.Body = HttpEncoding.Encode(this.Body, this.BodyEncoding);
			if (!string.IsNullOrEmpty(this.BodyEncoding) && !this.HasHeader("Content-Encoding"))
			{
				this.AddHeader("Content-Encoding", this.BodyEncoding);
			}
			if (this.Timeout == 0f)
			{
				this.Timeout = 60f;
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06002CE9 RID: 11497 RVA: 0x000CC8D0 File Offset: 0x000CAAD0
		// (set) Token: 0x06002CE8 RID: 11496 RVA: 0x000CC804 File Offset: 0x000CAA04
		public bool AcceptCompressed
		{
			get
			{
				List<string> acceptEncodings = this.AcceptEncodings;
				if (acceptEncodings == null)
				{
					return false;
				}
				foreach (string item in HttpEncoding.CompressedEncodings)
				{
					if (acceptEncodings.Contains(item))
					{
						return true;
					}
				}
				return false;
			}
			set
			{
				List<string> list = this.AcceptEncodings;
				if (list == null)
				{
					list = new List<string>();
				}
				foreach (string item in HttpEncoding.CompressedEncodings)
				{
					if (value)
					{
						if (!list.Contains(item))
						{
							list.Add(item);
						}
					}
					else
					{
						list.Remove(item);
					}
				}
				list.RemoveAll((string str) => str == null || str.Trim().Length == 0);
				if (list.Count == 0)
				{
					this.RemoveHeader("Accept-Encoding");
				}
				else
				{
					this.Headers["Accept-Encoding"] = string.Join(','.ToString(), list.ToArray());
				}
			}
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x000CC91C File Offset: 0x000CAB1C
		public void AddHeader(string key, string value)
		{
			this.Headers.Add(key, value);
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x000CC92C File Offset: 0x000CAB2C
		public bool HasHeader(string key)
		{
			return this.Headers.ContainsKey(key) && this.Headers[key] != null;
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x000CC960 File Offset: 0x000CAB60
		public void RemoveHeader(string key)
		{
			this.Headers.Remove(key);
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x000CC970 File Offset: 0x000CAB70
		public void AddParam(string key, Attr value)
		{
			AttrDic attrDic = this.Params;
			if (attrDic == null)
			{
				attrDic = new AttrDic(null);
			}
			attrDic[key] = value;
			this.Params = attrDic;
		}

		// Token: 0x06002CEE RID: 11502 RVA: 0x000CC9A8 File Offset: 0x000CABA8
		public void AddParam(string key, string value)
		{
			AttrDic attrDic = this.Params;
			if (attrDic == null)
			{
				attrDic = new AttrDic(null);
			}
			attrDic.SetValue(key, value);
			this.Params = attrDic;
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x000CC9E0 File Offset: 0x000CABE0
		public bool HasParam(string key)
		{
			AttrDic @params = this.Params;
			return !(@params == null) && @params.ContainsKey(key);
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x000CCA0C File Offset: 0x000CAC0C
		public void RemoveParam(string key)
		{
			AttrDic @params = this.Params;
			if (@params != null)
			{
				@params.Remove(key);
				this.Params = @params;
			}
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x000CCA3C File Offset: 0x000CAC3C
		public void RemoveQueryParam(string key)
		{
			AttrDic queryParams = this.QueryParams;
			if (queryParams != null)
			{
				queryParams.Remove(key);
				this.QueryParams = queryParams;
			}
		}

		// Token: 0x06002CF2 RID: 11506 RVA: 0x000CCA6C File Offset: 0x000CAC6C
		public void AddQueryParam(string key, Attr value)
		{
			AttrDic attrDic = this.QueryParams;
			if (attrDic == null)
			{
				attrDic = new AttrDic(null);
			}
			attrDic[key] = value;
			this.QueryParams = attrDic;
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x000CCAA4 File Offset: 0x000CACA4
		public void AddQueryParam(string key, string value)
		{
			AttrDic attrDic = this.QueryParams;
			if (attrDic == null)
			{
				attrDic = new AttrDic(null);
			}
			attrDic.SetValue(key, value);
			this.QueryParams = attrDic;
		}

		// Token: 0x06002CF4 RID: 11508 RVA: 0x000CCADC File Offset: 0x000CACDC
		public bool HasQueryParam(string key)
		{
			AttrDic queryParams = this.QueryParams;
			return !(queryParams == null) && queryParams.ContainsKey(key);
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x000CCB08 File Offset: 0x000CAD08
		public void AddBodyParam(string key, Attr value)
		{
			AttrDic attrDic = this.BodyParams;
			if (attrDic == null)
			{
				attrDic = new AttrDic(null);
			}
			attrDic[key] = value;
			this.BodyParams = attrDic;
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x000CCB40 File Offset: 0x000CAD40
		public void AddBodyParam(string key, string value)
		{
			AttrDic attrDic = this.BodyParams;
			if (attrDic == null)
			{
				attrDic = new AttrDic(null);
			}
			attrDic.SetValue(key, value);
			this.BodyParams = attrDic;
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x000CCB78 File Offset: 0x000CAD78
		public bool HasBodyParam(string key)
		{
			AttrDic bodyParams = this.BodyParams;
			return !(bodyParams == null) && bodyParams.ContainsKey(key);
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x000CCBA4 File Offset: 0x000CADA4
		public void RemoveBodyParam(string key)
		{
			AttrDic bodyParams = this.BodyParams;
			if (bodyParams != null)
			{
				bodyParams.Remove(key);
				this.BodyParams = bodyParams;
			}
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x000CCBD4 File Offset: 0x000CADD4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.Method);
			stringBuilder.Append(" ");
			stringBuilder.Append(this.Url);
			stringBuilder.Append("\n");
			if (this.Headers.Count > 0)
			{
				stringBuilder.Append(this.ToStringHeaders());
				stringBuilder.Append("\n");
			}
			if (this.Body.Length > 0)
			{
				stringBuilder.Append(this.Body);
				stringBuilder.Append("\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x000CCC78 File Offset: 0x000CAE78
		public string ToStringHeaders()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, string> keyValuePair in this.Headers)
			{
				stringBuilder.Append(keyValuePair.Key);
				stringBuilder.Append(": ");
				stringBuilder.Append(keyValuePair.Value);
				stringBuilder.Append("\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x000CCD18 File Offset: 0x000CAF18
		public Attr ToAttr()
		{
			AttrDic attrDic = new AttrDic(null);
			if (this.Url != null)
			{
				attrDic.SetValue("url", this.Url.ToString());
			}
			attrDic.SetValue("method", this.Method.ToString());
			AttrDic attrDic2 = new AttrDic(null);
			attrDic.Set("headers", attrDic2);
			Dictionary<string, string>.Enumerator enumerator = this.Headers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				AttrDic attrDic3 = attrDic2;
				KeyValuePair<string, string> keyValuePair = enumerator.Current;
				string key = keyValuePair.Key;
				KeyValuePair<string, string> keyValuePair2 = enumerator.Current;
				attrDic3.SetValue(key, keyValuePair2.Value);
			}
			if (this.Body != null)
			{
				attrDic.SetValue("body", Convert.ToBase64String(this.Body));
			}
			attrDic.SetValue("timeout", this.Timeout);
			attrDic.SetValue("activity_timeout", this.ActivityTimeout);
			if (this.Proxy != null)
			{
				attrDic.SetValue("proxy", this.Proxy);
			}
			return attrDic;
		}

		// Token: 0x06002CFC RID: 11516 RVA: 0x000CCE2C File Offset: 0x000CB02C
		public void FromAttr(Attr data)
		{
			AttrDic asDic = data.AsDic;
			this.Url = null;
			if (asDic.ContainsKey("url"))
			{
				this.Url = new Uri(asDic.Get("url").AsValue.ToString());
			}
			this.Method = (HttpRequest.MethodType)((int)Enum.Parse(typeof(HttpRequest.MethodType), asDic.Get("method").AsValue.ToString()));
			foreach (KeyValuePair<string, Attr> keyValuePair in asDic.Get("headers").AsDic)
			{
				this.AddHeader(keyValuePair.Key, keyValuePair.Value.AsValue.ToString());
			}
			this.Body = null;
			if (asDic.ContainsKey("body"))
			{
				this.Body = Convert.FromBase64String(asDic.Get("body").AsValue.ToString());
			}
			this.Timeout = (float)asDic.Get("timeout").AsValue.ToInt();
			this.ActivityTimeout = (float)asDic.Get("activity_timeout").AsValue.ToInt();
			if (asDic.ContainsKey("proxy"))
			{
				this.Proxy = asDic.Get("proxy").AsValue.ToString();
			}
		}

		// Token: 0x04002029 RID: 8233
		private const char AcceptEncodingSeparator = ',';

		// Token: 0x0400202A RID: 8234
		public const string AcceptHeader = "Accept";

		// Token: 0x0400202B RID: 8235
		public const string AcceptEncodingHeader = "Accept-Encoding";

		// Token: 0x0400202C RID: 8236
		public const string ContentTypeHeader = "Content-Type";

		// Token: 0x0400202D RID: 8237
		public const string ContentEncodingHeader = "Content-Encoding";

		// Token: 0x0400202E RID: 8238
		public const string ContentTypeUrlencoded = "application/x-www-form-urlencoded";

		// Token: 0x0400202F RID: 8239
		public const string ContentTypeJson = "application/json";

		// Token: 0x04002030 RID: 8240
		private const string kHeaderSeparator = ": ";

		// Token: 0x04002031 RID: 8241
		private const string kLineSeparator = " ";

		// Token: 0x04002032 RID: 8242
		private const string kNewline = "\n";

		// Token: 0x04002033 RID: 8243
		private const string AttrKeyUrl = "url";

		// Token: 0x04002034 RID: 8244
		private const string AttrKeyMethod = "method";

		// Token: 0x04002035 RID: 8245
		private const string AttrKeyHeaders = "headers";

		// Token: 0x04002036 RID: 8246
		private const string AttrKeyBody = "body";

		// Token: 0x04002037 RID: 8247
		private const string AttrKeyTimeout = "timeout";

		// Token: 0x04002038 RID: 8248
		private const string AttrKeyActivityTimeout = "activity_timeout";

		// Token: 0x04002039 RID: 8249
		private const string AttrKeyProxy = "proxy";

		// Token: 0x0400203A RID: 8250
		public string BodyEncoding;

		// Token: 0x0400203B RID: 8251
		public HttpRequestPriority Priority;

		// Token: 0x0400203C RID: 8252
		public Uri Url;

		// Token: 0x0400203D RID: 8253
		public HttpRequest.MethodType Method;

		// Token: 0x0400203E RID: 8254
		public Dictionary<string, string> Headers;

		// Token: 0x0400203F RID: 8255
		public byte[] Body;

		// Token: 0x04002040 RID: 8256
		public float Timeout;

		// Token: 0x04002041 RID: 8257
		public float ActivityTimeout;

		// Token: 0x04002042 RID: 8258
		public string Proxy;

		// Token: 0x0200052C RID: 1324
		public enum MethodType
		{
			// Token: 0x04002045 RID: 8261
			GET,
			// Token: 0x04002046 RID: 8262
			POST,
			// Token: 0x04002047 RID: 8263
			PUT,
			// Token: 0x04002048 RID: 8264
			HEAD,
			// Token: 0x04002049 RID: 8265
			DELETE
		}
	}
}
