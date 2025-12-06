using System;
using System.Collections.Generic;
using System.Text;

namespace SocialPoint.Attributes
{
	// Token: 0x02000494 RID: 1172
	public class UrlQueryAttrSerializer
	{
		// Token: 0x06002662 RID: 9826 RVA: 0x000B46AC File Offset: 0x000B28AC
		private string Convert(Attr data, string prefix)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (data == null)
			{
				data = new AttrEmpty();
			}
			switch (data.AttrType)
			{
			case AttrType.EMPTY:
				if (!string.IsNullOrEmpty(prefix))
				{
					stringBuilder.Append(prefix);
					stringBuilder.Append("=");
				}
				break;
			case AttrType.VALUE:
				if (!string.IsNullOrEmpty(prefix))
				{
					stringBuilder.Append(prefix);
					stringBuilder.Append("=");
				}
				stringBuilder.Append(Uri.EscapeDataString(data.AsValue.ToString()));
				break;
			case AttrType.DICTIONARY:
			{
				bool flag = true;
				foreach (KeyValuePair<string, Attr> keyValuePair in data.AsDic)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append("&");
					}
					string text = Uri.EscapeDataString(keyValuePair.Key);
					if (!string.IsNullOrEmpty(prefix))
					{
						text = prefix + "[" + text + "]";
					}
					stringBuilder.Append(this.Convert(keyValuePair.Value, text));
				}
				break;
			}
			case AttrType.LIST:
			{
				bool flag = true;
				foreach (Attr data2 in data.AsList)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append("&");
					}
					stringBuilder.Append(this.Convert(data2, (!string.IsNullOrEmpty(prefix)) ? (prefix + "[]") : prefix));
				}
				break;
			}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x000B485C File Offset: 0x000B2A5C
		public byte[] Serialize(Attr attr)
		{
			return Encoding.UTF8.GetBytes(this.SerializeString(attr));
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x000B4870 File Offset: 0x000B2A70
		public string SerializeString(Attr attr)
		{
			return this.Convert(attr, string.Empty);
		}

		// Token: 0x04001BBD RID: 7101
		private const string TokenSeparator = "&";

		// Token: 0x04001BBE RID: 7102
		private const string TokenAssign = "=";

		// Token: 0x04001BBF RID: 7103
		private const string TokenGroupStart = "[";

		// Token: 0x04001BC0 RID: 7104
		private const string TokenGroupEnd = "]";
	}
}
