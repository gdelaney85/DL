using System;
using SocialPoint.Attributes;
using SocialPoint.ServerSync;
using SocialPoint.Utils;

namespace SocialPoint.Events
{
	// Token: 0x020004E0 RID: 1248
	public class Event
	{
		// Token: 0x06002945 RID: 10565 RVA: 0x000C13E8 File Offset: 0x000BF5E8
		public Event(string name, AttrDic data, CommandErrorDelegate responseDelegate = null)
		{
			this.Name = name;
			this.Data = data;
			this.Timestamp = TimeUtils.Timestamp;
			this.ResponseDelegate = responseDelegate;
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x000C142C File Offset: 0x000BF62C
		public void FromAttr(Attr data)
		{
			AttrDic assertDic = data.AssertDic;
			this.Name = assertDic.GetValue("type").ToString();
			this.Timestamp = assertDic.GetValue("ts").ToLong();
			this.Num = ((!assertDic.ContainsKey("num")) ? -1 : assertDic.GetValue("num").ToInt());
			this.Data = assertDic.Get("data").AsDic;
		}

		// Token: 0x06002947 RID: 10567 RVA: 0x000C14B0 File Offset: 0x000BF6B0
		public void OnStart()
		{
			if (this.Retries > 0)
			{
				this.Retries--;
			}
		}

		// Token: 0x06002948 RID: 10568 RVA: 0x000C14CC File Offset: 0x000BF6CC
		public Attr ToAttr()
		{
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue("type", this.Name);
			attrDic.SetValue("ts", this.Timestamp);
			attrDic.Set("data", this.Data);
			if (this.Num != -1)
			{
				attrDic.SetValue("num", this.Num);
			}
			return attrDic;
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06002949 RID: 10569 RVA: 0x000C1538 File Offset: 0x000BF738
		public bool CanRetry
		{
			get
			{
				return this.Retries != 0;
			}
		}

		// Token: 0x04001D7B RID: 7547
		private const string AttrKeyType = "type";

		// Token: 0x04001D7C RID: 7548
		private const string AttrKeyTimestamp = "ts";

		// Token: 0x04001D7D RID: 7549
		private const string AttrKeyData = "data";

		// Token: 0x04001D7E RID: 7550
		private const string AttrKeyNum = "num";

		// Token: 0x04001D7F RID: 7551
		public const int NoNum = -1;

		// Token: 0x04001D80 RID: 7552
		public CommandErrorDelegate ResponseDelegate;

		// Token: 0x04001D81 RID: 7553
		public string Name;

		// Token: 0x04001D82 RID: 7554
		public long Timestamp;

		// Token: 0x04001D83 RID: 7555
		public AttrDic Data;

		// Token: 0x04001D84 RID: 7556
		public int Num = -1;

		// Token: 0x04001D85 RID: 7557
		public int Retries = -1;
	}
}
