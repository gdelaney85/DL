using System;
using System.Collections.Generic;
using System.Text;
using SocialPoint.Base;

namespace SocialPoint.Network
{
	// Token: 0x0200052D RID: 1325
	public class HttpResponse
	{
		// Token: 0x06002CFE RID: 11518 RVA: 0x000CCFD4 File Offset: 0x000CB1D4
		public HttpResponse(int code = 0)
		{
			this.Error = new Error();
			this.Headers = new Dictionary<string, string>();
			this.StatusCode = code;
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x000CD004 File Offset: 0x000CB204
		public HttpResponse(int code, Dictionary<string, string> headers) : this(code)
		{
			this.Headers = headers;
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06002D00 RID: 11520 RVA: 0x000CD014 File Offset: 0x000CB214
		// (set) Token: 0x06002D01 RID: 11521 RVA: 0x000CD01C File Offset: 0x000CB21C
		public int StatusCode { get; set; }

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06002D02 RID: 11522 RVA: 0x000CD028 File Offset: 0x000CB228
		// (set) Token: 0x06002D03 RID: 11523 RVA: 0x000CD030 File Offset: 0x000CB230
		public Error Error { get; set; }

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06002D04 RID: 11524 RVA: 0x000CD03C File Offset: 0x000CB23C
		// (set) Token: 0x06002D05 RID: 11525 RVA: 0x000CD044 File Offset: 0x000CB244
		public Dictionary<string, string> Headers { get; set; }

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06002D06 RID: 11526 RVA: 0x000CD050 File Offset: 0x000CB250
		public byte[] Body
		{
			get
			{
				if (!this._bodyLoaded)
				{
					if (!this.HasHeader("Content-Encoding"))
					{
						this._body = this.OriginalBody;
					}
					else
					{
						string enc = this.Headers["Content-Encoding"];
						this._body = HttpEncoding.Decode(this.OriginalBody, enc);
					}
					this._bodyLoaded = true;
				}
				return this._body;
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06002D07 RID: 11527 RVA: 0x000CD0BC File Offset: 0x000CB2BC
		public bool HasError
		{
			get
			{
				return this.StatusCode < 200 || this.StatusCode >= 400;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06002D08 RID: 11528 RVA: 0x000CD0E4 File Offset: 0x000CB2E4
		public bool HasUnknownError
		{
			get
			{
				return this.StatusCode >= 600;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06002D09 RID: 11529 RVA: 0x000CD0F8 File Offset: 0x000CB2F8
		public bool HasConnectionError
		{
			get
			{
				return this.StatusCode == 408 || this.StatusCode == 475 || this.StatusCode == 477;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06002D0A RID: 11530 RVA: 0x000CD138 File Offset: 0x000CB338
		public bool HasRecoverableError
		{
			get
			{
				return this.HasConnectionError || (!this.HasUnknownError && this.StatusCode >= 500);
			}
		}

		// Token: 0x06002D0B RID: 11531 RVA: 0x000CD174 File Offset: 0x000CB374
		public void AddHeader(string key, string value)
		{
			this.Headers.Add(key, value);
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x000CD184 File Offset: 0x000CB384
		public bool HasHeader(string key)
		{
			return this.Headers.ContainsKey(key) && this.Headers[key] != null;
		}

		// Token: 0x06002D0D RID: 11533 RVA: 0x000CD1B8 File Offset: 0x000CB3B8
		public void RemoveHeader(string key)
		{
			this.Headers.Remove(key);
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06002D0E RID: 11534 RVA: 0x000CD1C8 File Offset: 0x000CB3C8
		public string LastModified
		{
			get
			{
				if (!this.HasHeader("Last-Modified"))
				{
					return null;
				}
				string value = this.Headers["Last-Modified"];
				return Convert.ToDateTime(value).ToString("dddd, dd MMMM yyyy HH:mm:ss tt");
			}
		}

		// Token: 0x06002D0F RID: 11535 RVA: 0x000CD20C File Offset: 0x000CB40C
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

		// Token: 0x06002D10 RID: 11536 RVA: 0x000CD2AC File Offset: 0x000CB4AC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.StatusCode);
			stringBuilder.Append("\n");
			if (this.Headers.Count > 0)
			{
				stringBuilder.Append(this.ToStringHeaders());
				stringBuilder.Append("\n");
			}
			if (this.Body != null && this.Body.Length > 0)
			{
				stringBuilder.Append(new ArraySegment<byte>(this.Body, 0, 100));
				stringBuilder.Append("\n");
			}
			stringBuilder.Append("\n");
			if (this.Error != null && this.Error.HasError)
			{
				stringBuilder.Append(this.Error);
				stringBuilder.Append("\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06002D11 RID: 11537 RVA: 0x000CD388 File Offset: 0x000CB588
		// (set) Token: 0x06002D12 RID: 11538 RVA: 0x000CD390 File Offset: 0x000CB590
		public double DownloadSize { get; set; }

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06002D13 RID: 11539 RVA: 0x000CD39C File Offset: 0x000CB59C
		// (set) Token: 0x06002D14 RID: 11540 RVA: 0x000CD3A4 File Offset: 0x000CB5A4
		public double DownloadSpeed { get; set; }

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06002D15 RID: 11541 RVA: 0x000CD3B0 File Offset: 0x000CB5B0
		// (set) Token: 0x06002D16 RID: 11542 RVA: 0x000CD3C0 File Offset: 0x000CB5C0
		public double Duration
		{
			get
			{
				return this.ConnectionDuration + this.TransferDuration;
			}
			set
			{
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06002D17 RID: 11543 RVA: 0x000CD3C4 File Offset: 0x000CB5C4
		// (set) Token: 0x06002D18 RID: 11544 RVA: 0x000CD3CC File Offset: 0x000CB5CC
		public double ConnectionDuration { get; set; }

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06002D19 RID: 11545 RVA: 0x000CD3D8 File Offset: 0x000CB5D8
		// (set) Token: 0x06002D1A RID: 11546 RVA: 0x000CD3E0 File Offset: 0x000CB5E0
		public double TransferDuration { get; set; }

		// Token: 0x0400204A RID: 8266
		private const string ContentLengthHeader = "Content-Length";

		// Token: 0x0400204B RID: 8267
		private const string ContentEncodingHeader = "Content-Encoding";

		// Token: 0x0400204C RID: 8268
		private const string CompressGzipContentEncoding = "gzip";

		// Token: 0x0400204D RID: 8269
		private const string CompressDeflateContentEncoding = "deflate";

		// Token: 0x0400204E RID: 8270
		private const string LastModifiedHeader = "Last-Modified";

		// Token: 0x0400204F RID: 8271
		private const string LastModifiedHeaderFormat = "dddd, dd MMMM yyyy HH:mm:ss tt";

		// Token: 0x04002050 RID: 8272
		private const int MinServerRecoverableErrorStatusCode = 500;

		// Token: 0x04002051 RID: 8273
		public const int MinClientUnknownErrorStatusCode = 600;

		// Token: 0x04002052 RID: 8274
		private const string kHeaderSeparator = ": ";

		// Token: 0x04002053 RID: 8275
		private const string kNewline = "\n";

		// Token: 0x04002054 RID: 8276
		public byte[] OriginalBody;

		// Token: 0x04002055 RID: 8277
		private byte[] _body;

		// Token: 0x04002056 RID: 8278
		private bool _bodyLoaded;

		// Token: 0x0200052E RID: 1326
		public enum StatusCodeType
		{
			// Token: 0x0400205F RID: 8287
			Success = 200,
			// Token: 0x04002060 RID: 8288
			NotModified = 304,
			// Token: 0x04002061 RID: 8289
			BadRequestError = 400,
			// Token: 0x04002062 RID: 8290
			UnauthorizedError,
			// Token: 0x04002063 RID: 8291
			PaymentRequiredError,
			// Token: 0x04002064 RID: 8292
			ForbiddenError,
			// Token: 0x04002065 RID: 8293
			NotFound,
			// Token: 0x04002066 RID: 8294
			TimeOutError = 408,
			// Token: 0x04002067 RID: 8295
			CancelledError,
			// Token: 0x04002068 RID: 8296
			[Obsolete("Use HasUnknownError instead")]
			UnknownError = 470,
			// Token: 0x04002069 RID: 8297
			ValidationError,
			// Token: 0x0400206A RID: 8298
			BadResponseError = 474,
			// Token: 0x0400206B RID: 8299
			ConnectionFailedError,
			// Token: 0x0400206C RID: 8300
			SSLError,
			// Token: 0x0400206D RID: 8301
			NotAvailableError
		}
	}
}
