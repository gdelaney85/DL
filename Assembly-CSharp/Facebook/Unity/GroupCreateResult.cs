using System;

namespace Facebook.Unity
{
	// Token: 0x020000AB RID: 171
	internal class GroupCreateResult : ResultBase, IGroupCreateResult, IResult
	{
		// Token: 0x060006B9 RID: 1721 RVA: 0x00020264 File Offset: 0x0001E464
		public GroupCreateResult(string result) : base(result)
		{
			string groupId;
			if (this.ResultDictionary != null && this.ResultDictionary.TryGetValue("id", out groupId))
			{
				this.GroupId = groupId;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x000202A4 File Offset: 0x0001E4A4
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x000202AC File Offset: 0x0001E4AC
		public string GroupId { get; private set; }

		// Token: 0x04000615 RID: 1557
		public const string IDKey = "id";
	}
}
