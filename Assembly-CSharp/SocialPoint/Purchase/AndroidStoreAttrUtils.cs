using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	// Token: 0x02000544 RID: 1348
	public class AndroidStoreAttrUtils
	{
		// Token: 0x06002DC3 RID: 11715 RVA: 0x000CEE64 File Offset: 0x000CD064
		public static List<T> AndroidStoreListFromJson<T>(string json, AndroidStoreAttrUtils.AndroidStoreObjectFromAttrDic<T> ObjectBuilder)
		{
			List<T> list = new List<T>();
			JsonAttrParser jsonAttrParser = new JsonAttrParser();
			Attr attr = jsonAttrParser.ParseString(json);
			if (attr.AttrType == AttrType.LIST)
			{
				AttrList asList = attr.AsList;
				for (int i = 0; i < asList.Count; i++)
				{
					Attr attr2 = asList[i];
					if (attr2.AttrType == AttrType.DICTIONARY)
					{
						list.Add(ObjectBuilder(attr2.AsDic));
					}
				}
			}
			return list;
		}

		// Token: 0x06002DC4 RID: 11716 RVA: 0x000CEEE0 File Offset: 0x000CD0E0
		public static T AndroidStoreObjectFromJson<T>(string json, AndroidStoreAttrUtils.AndroidStoreObjectFromAttrDic<T> ObjectBuilder)
		{
			JsonAttrParser jsonAttrParser = new JsonAttrParser();
			Attr attr = jsonAttrParser.ParseString(json);
			AttrDic attrDic = null;
			if (attr.AttrType == AttrType.DICTIONARY)
			{
				attrDic = attr.AsDic;
			}
			return (!(attrDic == null)) ? ObjectBuilder(attrDic) : default(T);
		}

		// Token: 0x02000E63 RID: 3683
		// (Invoke) Token: 0x06006F4A RID: 28490
		public delegate T AndroidStoreObjectFromAttrDic<T>(AttrDic dict);
	}
}
