using System;
using SocialPoint.Attributes;

namespace SocialPoint.CrossPromotion
{
	// Token: 0x020004D5 RID: 1237
	public class CrossPromotionBannerData
	{
		// Token: 0x060028A5 RID: 10405 RVA: 0x000BF594 File Offset: 0x000BD794
		public CrossPromotionBannerData(AttrDic config)
		{
			this.uid = config.GetValue("id").ToInt();
			this.storeId = config.GetValue("app_id").ToString();
			this.appId = config.GetValue("app_id").ToString();
			this.buttonTextImage = config.GetValue("button").ToString();
			this.bgImage = config.GetValue("background").ToString();
			this.iconImage = config.GetValue("icon").ToString();
			this.game = config.GetValue("game").ToString();
			this.showRibbon = config.GetValue("ribbon").ToBool();
			this.currentGame = (config.ContainsKey("current") && config.GetValue("current").ToBool());
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x060028A6 RID: 10406 RVA: 0x000BF684 File Offset: 0x000BD884
		// (set) Token: 0x060028A7 RID: 10407 RVA: 0x000BF68C File Offset: 0x000BD88C
		public int uid { get; private set; }

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x060028A8 RID: 10408 RVA: 0x000BF698 File Offset: 0x000BD898
		// (set) Token: 0x060028A9 RID: 10409 RVA: 0x000BF6A0 File Offset: 0x000BD8A0
		public string storeId { get; private set; }

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x060028AA RID: 10410 RVA: 0x000BF6AC File Offset: 0x000BD8AC
		// (set) Token: 0x060028AB RID: 10411 RVA: 0x000BF6B4 File Offset: 0x000BD8B4
		public string appId { get; private set; }

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x060028AC RID: 10412 RVA: 0x000BF6C0 File Offset: 0x000BD8C0
		// (set) Token: 0x060028AD RID: 10413 RVA: 0x000BF6C8 File Offset: 0x000BD8C8
		public string buttonTextImage { get; private set; }

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x060028AE RID: 10414 RVA: 0x000BF6D4 File Offset: 0x000BD8D4
		// (set) Token: 0x060028AF RID: 10415 RVA: 0x000BF6DC File Offset: 0x000BD8DC
		public string bgImage { get; private set; }

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x060028B0 RID: 10416 RVA: 0x000BF6E8 File Offset: 0x000BD8E8
		// (set) Token: 0x060028B1 RID: 10417 RVA: 0x000BF6F0 File Offset: 0x000BD8F0
		public string iconImage { get; private set; }

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x060028B2 RID: 10418 RVA: 0x000BF6FC File Offset: 0x000BD8FC
		// (set) Token: 0x060028B3 RID: 10419 RVA: 0x000BF704 File Offset: 0x000BD904
		public string game { get; private set; }

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x060028B4 RID: 10420 RVA: 0x000BF710 File Offset: 0x000BD910
		// (set) Token: 0x060028B5 RID: 10421 RVA: 0x000BF718 File Offset: 0x000BD918
		public bool currentGame { get; private set; }

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x060028B6 RID: 10422 RVA: 0x000BF724 File Offset: 0x000BD924
		// (set) Token: 0x060028B7 RID: 10423 RVA: 0x000BF72C File Offset: 0x000BD92C
		public bool showRibbon { get; private set; }
	}
}
