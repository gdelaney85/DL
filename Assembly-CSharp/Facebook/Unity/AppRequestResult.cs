using System;
using System.Collections.Generic;

namespace Facebook.Unity
{
	// Token: 0x020000A9 RID: 169
	internal class AppRequestResult : ResultBase, IAppRequestResult, IResult
	{
		// Token: 0x060006AE RID: 1710 RVA: 0x00020084 File Offset: 0x0001E284
		public AppRequestResult(string result) : base(result)
		{
			if (this.ResultDictionary != null)
			{
				string requestID;
				if (this.ResultDictionary.TryGetValue("request", out requestID))
				{
					this.RequestID = requestID;
				}
				string text;
				IEnumerable<object> enumerable;
				if (this.ResultDictionary.TryGetValue("to", out text))
				{
					this.To = text.Split(new char[]
					{
						','
					});
				}
				else if (this.ResultDictionary.TryGetValue("to", out enumerable))
				{
					List<string> list = new List<string>();
					foreach (object obj in enumerable)
					{
						string text2 = obj as string;
						if (text2 != null)
						{
							list.Add(text2);
						}
					}
					this.To = list;
				}
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x00020180 File Offset: 0x0001E380
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00020188 File Offset: 0x0001E388
		public string RequestID { get; private set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00020194 File Offset: 0x0001E394
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x0002019C File Offset: 0x0001E39C
		public IEnumerable<string> To { get; private set; }

		// Token: 0x0400060F RID: 1551
		public const string RequestIDKey = "request";

		// Token: 0x04000610 RID: 1552
		public const string ToKey = "to";
	}
}
