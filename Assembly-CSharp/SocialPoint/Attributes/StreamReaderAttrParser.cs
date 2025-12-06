using System;
using System.Runtime.Serialization;
using System.Text;

namespace SocialPoint.Attributes
{
	// Token: 0x02000491 RID: 1169
	public abstract class StreamReaderAttrParser : IAttrParser
	{
		// Token: 0x06002652 RID: 9810
		protected abstract IStreamReader CreateStreamReader(string data);

		// Token: 0x06002653 RID: 9811 RVA: 0x000B412C File Offset: 0x000B232C
		public Attr Parse(byte[] data)
		{
			return this.ParseString(Encoding.UTF8.GetString(data));
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x000B4140 File Offset: 0x000B2340
		private static bool IsEmptyString(string data)
		{
			foreach (char c in data)
			{
				if (c > ' ')
				{
					return false;
				}
				if (c != ' ' && c != '\t' && c != '\n' && c != '\r' && c != '\0')
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x000B41A0 File Offset: 0x000B23A0
		public Attr ParseString(string data)
		{
			try
			{
				IStreamReader streamReader = this.CreateStreamReader(data);
				if (data == null || StreamReaderAttrParser.IsEmptyString(data))
				{
					return new AttrEmpty();
				}
				streamReader.Read();
				Attr attr = streamReader.ParseElement();
				if (attr == null)
				{
					attr = new AttrEmpty();
				}
				if (!streamReader.Read())
				{
					return attr;
				}
			}
			catch
			{
			}
			throw new SerializationException(string.Format("Error reading data: {0}", data));
		}
	}
}
