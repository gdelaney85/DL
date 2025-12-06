using System;
using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	// Token: 0x020004DA RID: 1242
	public class ICrossPromoCellController : MonoBehaviour
	{
		// Token: 0x0600290C RID: 10508 RVA: 0x000C0B8C File Offset: 0x000BED8C
		public virtual void InitCell(CrossPromotionManager crossPromoManager, IPopupCrossPromoController popupController, int bannerId, int position)
		{
			this._cpm = crossPromoManager;
			this._pc = popupController;
			this._bannerId = bannerId;
			this._position = position;
			CrossPromotionBannerData crossPromotionBannerData = this._cpm.Data.bannerInfo[bannerId];
			this._selfGame = crossPromotionBannerData.currentGame;
			this._isNew = crossPromotionBannerData.showRibbon;
			this.NewGame.SetActive(this._isNew);
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x000C0BF8 File Offset: 0x000BEDF8
		public void OnClickBanner()
		{
			this.OnButtonPressed();
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x000C0C00 File Offset: 0x000BEE00
		public void OnButtonPressed()
		{
			bool flag = !this._selfGame;
			this._pc.SetActivityView(flag);
			this._cpm.SendBannerClickedEvent(this._bannerId, this._position, flag, this._selfGame, delegate
			{
				this._pc.OnClose();
			});
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x000C0C50 File Offset: 0x000BEE50
		private void Update()
		{
			this.CheckVisibilty();
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x000C0C58 File Offset: 0x000BEE58
		protected virtual void CheckVisibilty()
		{
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x000C0C5C File Offset: 0x000BEE5C
		protected void SendVisibilityEvent()
		{
			if (!this._sentTrack)
			{
				this._cpm.SendBannerImpressedEvent(this._bannerId, this._position);
				this._sentTrack = true;
			}
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x000C0C88 File Offset: 0x000BEE88
		public virtual void SetBannerGrey()
		{
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x000C0C8C File Offset: 0x000BEE8C
		public virtual void SetBannerWhite()
		{
		}

		// Token: 0x04001D5D RID: 7517
		public GameObject NewGame;

		// Token: 0x04001D5E RID: 7518
		protected int _bannerId;

		// Token: 0x04001D5F RID: 7519
		protected int _position;

		// Token: 0x04001D60 RID: 7520
		private bool _selfGame;

		// Token: 0x04001D61 RID: 7521
		private bool _isNew;

		// Token: 0x04001D62 RID: 7522
		protected CrossPromotionManager _cpm;

		// Token: 0x04001D63 RID: 7523
		protected IPopupCrossPromoController _pc;

		// Token: 0x04001D64 RID: 7524
		protected bool _sentTrack;
	}
}
