using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	// Token: 0x020004D6 RID: 1238
	public class CrossPromotionData
	{
		// Token: 0x060028B8 RID: 10424 RVA: 0x000BF738 File Offset: 0x000BD938
		public CrossPromotionData(AttrDic config)
		{
			this.id = config.GetValue("id").ToString();
			this.iconImage = config.GetValue("icon_src").ToString();
			this.popupTitleImage = config.GetValue("popup_title").ToString();
			this.aspectRatio = config.GetValue("aspect_ratio").ToFloat();
			this.popupHeightFactor = config.GetValue("popup_height_factor").ToFloat();
			this.popupFrequency = config.GetValue("popup_freq").ToInt();
			this.popupTimeout = config.GetValue("popup_timeout").ToInt();
			this.trackTimeout = config.GetValue("track_timeout").ToInt();
			this.iconId = config.GetValue("icon_id").ToInt();
			this.showPopup = config.GetValue("show_popup").ToBool();
			this.showIcon = config.GetValue("show_icon").ToBool();
			this.appsToCheck = new List<string>();
			AttrDic asDic = config.Get("check_apps").AsDic;
			foreach (KeyValuePair<string, Attr> keyValuePair in asDic)
			{
				this.appsToCheck.Add(keyValuePair.Value.AsValue.ToString());
			}
			this.bannerInfo = new Dictionary<int, CrossPromotionBannerData>();
			AttrDic asDic2 = config.Get("banners").AsDic;
			foreach (KeyValuePair<string, Attr> keyValuePair2 in asDic2)
			{
				CrossPromotionBannerData crossPromotionBannerData = new CrossPromotionBannerData(keyValuePair2.Value.AsDic);
				if (!this.bannerInfo.ContainsKey(crossPromotionBannerData.uid))
				{
					this.bannerInfo.Add(crossPromotionBannerData.uid, crossPromotionBannerData);
				}
				else
				{
					Debug.LogWarning("CrossPromo UID is not unique: " + crossPromotionBannerData.uid);
				}
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x060028B9 RID: 10425 RVA: 0x000BF988 File Offset: 0x000BDB88
		// (set) Token: 0x060028BA RID: 10426 RVA: 0x000BF990 File Offset: 0x000BDB90
		public string id { get; private set; }

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x060028BB RID: 10427 RVA: 0x000BF99C File Offset: 0x000BDB9C
		// (set) Token: 0x060028BC RID: 10428 RVA: 0x000BF9A4 File Offset: 0x000BDBA4
		public string iconImage { get; private set; }

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x060028BD RID: 10429 RVA: 0x000BF9B0 File Offset: 0x000BDBB0
		// (set) Token: 0x060028BE RID: 10430 RVA: 0x000BF9B8 File Offset: 0x000BDBB8
		public string popupTitleImage { get; private set; }

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x060028BF RID: 10431 RVA: 0x000BF9C4 File Offset: 0x000BDBC4
		// (set) Token: 0x060028C0 RID: 10432 RVA: 0x000BF9CC File Offset: 0x000BDBCC
		public float aspectRatio { get; private set; }

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x060028C1 RID: 10433 RVA: 0x000BF9D8 File Offset: 0x000BDBD8
		// (set) Token: 0x060028C2 RID: 10434 RVA: 0x000BF9E0 File Offset: 0x000BDBE0
		public float popupHeightFactor { get; private set; }

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x060028C3 RID: 10435 RVA: 0x000BF9EC File Offset: 0x000BDBEC
		// (set) Token: 0x060028C4 RID: 10436 RVA: 0x000BF9F4 File Offset: 0x000BDBF4
		public int popupFrequency { get; private set; }

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x060028C5 RID: 10437 RVA: 0x000BFA00 File Offset: 0x000BDC00
		// (set) Token: 0x060028C6 RID: 10438 RVA: 0x000BFA08 File Offset: 0x000BDC08
		public int popupTimeout { get; private set; }

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x060028C7 RID: 10439 RVA: 0x000BFA14 File Offset: 0x000BDC14
		// (set) Token: 0x060028C8 RID: 10440 RVA: 0x000BFA1C File Offset: 0x000BDC1C
		public int trackTimeout { get; private set; }

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x060028C9 RID: 10441 RVA: 0x000BFA28 File Offset: 0x000BDC28
		// (set) Token: 0x060028CA RID: 10442 RVA: 0x000BFA30 File Offset: 0x000BDC30
		public int iconId { get; private set; }

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x060028CB RID: 10443 RVA: 0x000BFA3C File Offset: 0x000BDC3C
		// (set) Token: 0x060028CC RID: 10444 RVA: 0x000BFA44 File Offset: 0x000BDC44
		public List<string> appsToCheck { get; private set; }

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x060028CD RID: 10445 RVA: 0x000BFA50 File Offset: 0x000BDC50
		// (set) Token: 0x060028CE RID: 10446 RVA: 0x000BFA58 File Offset: 0x000BDC58
		public Dictionary<int, CrossPromotionBannerData> bannerInfo { get; private set; }

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x060028CF RID: 10447 RVA: 0x000BFA64 File Offset: 0x000BDC64
		// (set) Token: 0x060028D0 RID: 10448 RVA: 0x000BFA6C File Offset: 0x000BDC6C
		public bool showPopup { get; private set; }

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x060028D1 RID: 10449 RVA: 0x000BFA78 File Offset: 0x000BDC78
		// (set) Token: 0x060028D2 RID: 10450 RVA: 0x000BFA80 File Offset: 0x000BDC80
		public bool showIcon { get; private set; }
	}
}
