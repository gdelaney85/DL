using System;

namespace SocialPoint.Notifications
{
	// Token: 0x02000539 RID: 1337
	public class Notification
	{
		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06002D55 RID: 11605 RVA: 0x000CDDEC File Offset: 0x000CBFEC
		// (set) Token: 0x06002D54 RID: 11604 RVA: 0x000CDDE0 File Offset: 0x000CBFE0
		[Obsolete("Use Title")]
		public string AlertAction
		{
			get
			{
				return this.Title;
			}
			set
			{
				this.Title = value;
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06002D57 RID: 11607 RVA: 0x000CDE00 File Offset: 0x000CC000
		// (set) Token: 0x06002D56 RID: 11606 RVA: 0x000CDDF4 File Offset: 0x000CBFF4
		[Obsolete("Use Message")]
		public string AlertBody
		{
			get
			{
				return this.Message;
			}
			set
			{
				this.Message = value;
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06002D58 RID: 11608 RVA: 0x000CDE08 File Offset: 0x000CC008
		// (set) Token: 0x06002D59 RID: 11609 RVA: 0x000CDE34 File Offset: 0x000CC034
		[Obsolete("Use FireDelay")]
		public DateTime FireDate
		{
			get
			{
				return DateTime.Now.ToLocalTime().AddSeconds((double)this.FireDelay);
			}
			set
			{
				this.FireDelay = (long)value.Subtract(DateTime.Now.ToLocalTime()).TotalSeconds;
			}
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x000CDE64 File Offset: 0x000CC064
		public override string ToString()
		{
			return string.Format("Notification: -- Title: {0}-- Message: {1}  -- FireDelay: {2}", this.Title, this.Message, this.FireDelay);
		}

		// Token: 0x04002086 RID: 8326
		public string Title = string.Empty;

		// Token: 0x04002087 RID: 8327
		public string Message = string.Empty;

		// Token: 0x04002088 RID: 8328
		[Obsolete("Not supported anymore")]
		public int IconBadgeNumber;

		// Token: 0x04002089 RID: 8329
		public long FireDelay;

		// Token: 0x0400208A RID: 8330
		[Obsolete("Not supported anymore")]
		public long RepeatingSeconds;
	}
}
