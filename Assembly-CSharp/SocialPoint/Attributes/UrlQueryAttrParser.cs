using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SocialPoint.Attributes
{
	// Token: 0x02000493 RID: 1171
	public class UrlQueryAttrParser : IAttrParser
	{
		// Token: 0x0600265C RID: 9820 RVA: 0x000B43EC File Offset: 0x000B25EC
		private List<string> SplitName(string name)
		{
			List<string> list = name.Split("[".ToCharArray()).ToList<string>();
			List<string> list2 = new List<string>();
			foreach (string stringToUnescape in list)
			{
				list2.Add(Uri.UnescapeDataString(stringToUnescape).Trim("]".ToCharArray()));
			}
			return list2;
		}

		// Token: 0x0600265D RID: 9821 RVA: 0x000B4450 File Offset: 0x000B2650
		private Attr CreateAttr(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return new AttrList(null);
			}
			return new AttrDic(null);
		}

		// Token: 0x0600265E RID: 9822 RVA: 0x000B446C File Offset: 0x000B266C
		private bool SetAttr(ref Attr root, List<string> name, Attr value)
		{
			Attr attr = null;
			List<string> list = new List<string>(name);
			if (list.Count == 0)
			{
				return false;
			}
			string text = list.Last<string>();
			list.RemoveAt(list.Count - 1);
			if (list.Count == 0)
			{
				if (string.IsNullOrEmpty(text))
				{
					root.AsList.Add(value);
				}
				else
				{
					root.AsDic.Set(text, value);
				}
				return true;
			}
			string name2 = list.Last<string>();
			if (string.IsNullOrEmpty(text))
			{
				AttrList asList = root.AsList;
				int count = asList.Count;
				if (count > 0)
				{
					attr = asList.Get(count - 1);
				}
				else
				{
					attr = this.CreateAttr(name2);
					asList.Add(attr);
				}
				return this.SetAttr(ref attr, list, value);
			}
			AttrDic asDic = root.AsDic;
			if (asDic.ContainsKey(text))
			{
				attr = asDic.Get(text);
			}
			else
			{
				attr = this.CreateAttr(name2);
				asDic.Set(text, attr);
			}
			return this.SetAttr(ref attr, list, value);
		}

		// Token: 0x0600265F RID: 9823 RVA: 0x000B4578 File Offset: 0x000B2778
		public Attr Parse(byte[] data)
		{
			return this.ParseString(Encoding.UTF8.GetString(data));
		}

		// Token: 0x06002660 RID: 9824 RVA: 0x000B458C File Offset: 0x000B278C
		public Attr ParseString(string data)
		{
			Attr attr = new AttrDic(null);
			string text = data.TrimStart("?".ToCharArray());
			List<string> list = text.Split("&".ToCharArray()).ToList<string>();
			foreach (string text2 in list)
			{
				string text3 = text2.Trim();
				if (text3.Length > 0)
				{
					List<string> list2 = text3.Split("=".ToCharArray()).ToList<string>();
					if (list2.Count < 2)
					{
						AttrDic asDic = attr.AsDic;
						if (!asDic.ContainsKey(string.Empty))
						{
							asDic.Set(string.Empty, new AttrList(null));
						}
						asDic.Get(string.Empty).AsList.AddValue(Uri.UnescapeDataString(list2[0]));
					}
					else
					{
						List<string> name = this.SplitName(list2[0]);
						this.SetAttr(ref attr, name, new AttrString(Uri.UnescapeDataString(list2[1])));
					}
				}
			}
			return attr;
		}

		// Token: 0x04001BB8 RID: 7096
		private const string TokenStart = "?";

		// Token: 0x04001BB9 RID: 7097
		private const string TokenSeparator = "&";

		// Token: 0x04001BBA RID: 7098
		private const string TokenAssign = "=";

		// Token: 0x04001BBB RID: 7099
		private const string TokenGroupStart = "[";

		// Token: 0x04001BBC RID: 7100
		private const string TokenGroupEnd = "]";
	}
}
