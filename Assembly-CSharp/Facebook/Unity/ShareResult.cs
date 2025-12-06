using System;

namespace Facebook.Unity
{
	// Token: 0x020000BC RID: 188
	internal class ShareResult : ResultBase, IResult, IShareResult
	{
		// Token: 0x060006E4 RID: 1764 RVA: 0x000205F4 File Offset: 0x0001E7F4
		internal ShareResult(string result) : base(result)
		{
			object obj;
			if (this.ResultDictionary != null && this.ResultDictionary.TryGetValue("id", out obj))
			{
				this.PostId = (obj as string);
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00020638 File Offset: 0x0001E838
		// (set) Token: 0x060006E6 RID: 1766 RVA: 0x00020640 File Offset: 0x0001E840
		public string PostId { get; private set; }
	}
}
