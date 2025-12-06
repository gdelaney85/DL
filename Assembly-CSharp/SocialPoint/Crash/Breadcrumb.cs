using System;
using SocialPoint.Utils;

namespace SocialPoint.Crash
{
	// Token: 0x020004CD RID: 1229
	public struct Breadcrumb
	{
		// Token: 0x06002868 RID: 10344 RVA: 0x000BEE14 File Offset: 0x000BD014
		public Breadcrumb(string info)
		{
			this.timestamp = TimeUtils.Timestamp;
			this.info = info;
		}

		// Token: 0x06002869 RID: 10345 RVA: 0x000BEE28 File Offset: 0x000BD028
		public override string ToString()
		{
			return string.Format("{0} \t{1}", TimeUtils.GetTime((double)this.timestamp).ToString("yyyy/MM/dd HH:mm:ss"), this.info);
		}

		// Token: 0x04001D14 RID: 7444
		private long timestamp;

		// Token: 0x04001D15 RID: 7445
		private string info;
	}
}
