using System;
using System.Text;
using LitJson;

namespace SocialPoint.Json
{
	// Token: 0x0200059E RID: 1438
	public class LitJsonStreamReader : JsonStreamReader
	{
		// Token: 0x06003173 RID: 12659 RVA: 0x000D7ACC File Offset: 0x000D5CCC
		public LitJsonStreamReader(byte[] data) : this(Encoding.UTF8.GetString(data))
		{
		}

		// Token: 0x06003174 RID: 12660 RVA: 0x000D7AE0 File Offset: 0x000D5CE0
		public LitJsonStreamReader(string data)
		{
			this._reader = new JsonReader(data);
		}

		// Token: 0x06003175 RID: 12661 RVA: 0x000D7AF4 File Offset: 0x000D5CF4
		public override bool Read()
		{
			return this._reader.Read();
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06003176 RID: 12662 RVA: 0x000D7B04 File Offset: 0x000D5D04
		public override JsonToken Token
		{
			get
			{
				return (JsonToken)this._reader.Token;
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06003177 RID: 12663 RVA: 0x000D7B14 File Offset: 0x000D5D14
		public override object Value
		{
			get
			{
				return this._reader.Value;
			}
		}

		// Token: 0x0400227C RID: 8828
		private JsonReader _reader;
	}
}
