using System;
using SocialPoint.Attributes;

namespace SocialPoint.Events
{
	// Token: 0x020004E2 RID: 1250
	public class ResourceOperation
	{
		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x0600294B RID: 10571 RVA: 0x000C1550 File Offset: 0x000BF750
		// (set) Token: 0x0600294C RID: 10572 RVA: 0x000C1570 File Offset: 0x000BF770
		public int PotentialAmount
		{
			get
			{
				return (!this._potentialAmountSet) ? this.Amount : this._potentialAmount;
			}
			set
			{
				this._potentialAmountSet = true;
				this._potentialAmount = value;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x0600294D RID: 10573 RVA: 0x000C1580 File Offset: 0x000BF780
		public int LostAmount
		{
			get
			{
				return (!this.IsExcessLost) ? 0 : (this.PotentialAmount - this.Amount);
			}
		}

		// Token: 0x04001D8B RID: 7563
		public string Resource;

		// Token: 0x04001D8C RID: 7564
		public int Amount;

		// Token: 0x04001D8D RID: 7565
		public string Category;

		// Token: 0x04001D8E RID: 7566
		public string Subcategory;

		// Token: 0x04001D8F RID: 7567
		public AttrDic AdditionalData;

		// Token: 0x04001D90 RID: 7568
		private bool _potentialAmountSet;

		// Token: 0x04001D91 RID: 7569
		private int _potentialAmount;

		// Token: 0x04001D92 RID: 7570
		public bool IsExcessLost;
	}
}
