using System;
using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	// Token: 0x020004DD RID: 1245
	public class NGUICrossPromoCellController : ICrossPromoCellController
	{
		// Token: 0x06002929 RID: 10537 RVA: 0x000C0FFC File Offset: 0x000BF1FC
		public override void InitCell(CrossPromotionManager crossPromoManager, IPopupCrossPromoController popupController, int bannerId, int position)
		{
			base.InitCell(crossPromoManager, popupController, bannerId, position);
			base.gameObject.GetComponent<UIWidget>().width = Mathf.CeilToInt(popupController.CellWidth);
			base.gameObject.GetComponent<UIWidget>().height = Mathf.CeilToInt(popupController.CellHeight);
			CrossPromotionBannerData crossPromotionBannerData = this._cpm.Data.bannerInfo[bannerId];
			this.BannerObject.mainTexture = this._cpm.GetTexture2DForPopupImage(crossPromotionBannerData.bgImage);
			this.IconObject.mainTexture = this._cpm.GetTexture2DForPopupImage(crossPromotionBannerData.iconImage);
			this.ButtonTexture.mainTexture = this._cpm.GetTexture2DForPopupImage(crossPromotionBannerData.buttonTextImage);
			this._panel = base.GetComponent<UIDragScrollView>().scrollView.panel;
		}

		// Token: 0x0600292A RID: 10538 RVA: 0x000C10CC File Offset: 0x000BF2CC
		protected override void CheckVisibilty()
		{
			if (this._panel == null)
			{
				this._panel = base.GetComponent<UIDragScrollView>().scrollView.panel;
				return;
			}
			float percentageVisibility = this._panel.GetPercentageVisibility(this.BannerObject);
			if (percentageVisibility >= 0.5f)
			{
				base.SendVisibilityEvent();
			}
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x000C112C File Offset: 0x000BF32C
		public override void SetBannerGrey()
		{
			this.BannerObject.color = Color.grey;
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x000C1140 File Offset: 0x000BF340
		public override void SetBannerWhite()
		{
			this.BannerObject.color = Color.white;
		}

		// Token: 0x04001D74 RID: 7540
		public UITexture BannerObject;

		// Token: 0x04001D75 RID: 7541
		public UITexture IconObject;

		// Token: 0x04001D76 RID: 7542
		public UITexture ButtonTexture;

		// Token: 0x04001D77 RID: 7543
		private UIPanel _panel;
	}
}
