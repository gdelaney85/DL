using System;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	// Token: 0x020004DB RID: 1243
	public class IPopupCrossPromoController : MonoBehaviour
	{
		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06002917 RID: 10519 RVA: 0x000C0CE4 File Offset: 0x000BEEE4
		// (set) Token: 0x06002918 RID: 10520 RVA: 0x000C0CEC File Offset: 0x000BEEEC
		public float CellWidth { get; protected set; }

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06002919 RID: 10521 RVA: 0x000C0CF8 File Offset: 0x000BEEF8
		// (set) Token: 0x0600291A RID: 10522 RVA: 0x000C0D00 File Offset: 0x000BEF00
		public float CellHeight { get; protected set; }

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x0600291B RID: 10523 RVA: 0x000C0D0C File Offset: 0x000BEF0C
		// (set) Token: 0x0600291C RID: 10524 RVA: 0x000C0D14 File Offset: 0x000BEF14
		public float Margin { get; protected set; }

		// Token: 0x0600291D RID: 10525 RVA: 0x000C0D20 File Offset: 0x000BEF20
		public virtual void Init(CrossPromotionManager crossPromoManager, Action closeCallback)
		{
			this._cpm = crossPromoManager;
			this._closeCallback = closeCallback;
			this._timeOpened = TimeUtils.Timestamp;
			this.ActivityView.SetActive(false);
			Vector2 screenSize = this.GetScreenSize();
			Vector2 popupSize = this.GetPopupSize();
			float num = 1.5f;
			float num2 = screenSize.x / screenSize.y;
			this.Margin = (float)((num != num2) ? IPopupCrossPromoController._defaultMargin : IPopupCrossPromoController._iphone4Margin);
			this.SetSize();
			this.SetPopupSize();
			if (!this.CheckIfFits(screenSize.x, screenSize.y, popupSize.x, popupSize.y))
			{
				this.SetPopupSize();
			}
			this.CreateCells();
			this._cpm.SendPopupImpressedEvent();
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x000C0DE0 File Offset: 0x000BEFE0
		public virtual void SetSize()
		{
			this.CellWidth = IPopupCrossPromoController._originalCellWidth - this.Margin;
			this.CellHeight = IPopupCrossPromoController._originalCellWidth / this._cpm.Data.aspectRatio;
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x000C0E1C File Offset: 0x000BF01C
		public virtual void SetPopupSize()
		{
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x000C0E20 File Offset: 0x000BF020
		public virtual Vector2 GetScreenSize()
		{
			return Vector2.zero;
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x000C0E28 File Offset: 0x000BF028
		public virtual Vector2 GetPopupSize()
		{
			return Vector2.zero;
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x000C0E30 File Offset: 0x000BF030
		public bool CheckIfFits(float screenWidth, float screenHeight, float finalWidth, float finalHeight)
		{
			float num = screenWidth - finalWidth;
			float num2 = screenHeight - finalHeight;
			if (num < 0f || num2 < 0f)
			{
				if (num < num2)
				{
					this.CellWidth = IPopupCrossPromoController._originalCellWidth + num - this.Margin;
					this.CellHeight = (IPopupCrossPromoController._originalCellWidth - this.Margin + num) / this._cpm.Data.aspectRatio;
				}
				else
				{
					this.CellHeight = (IPopupCrossPromoController._originalCellWidth - this.Margin) / this._cpm.Data.aspectRatio + num2;
					this.CellWidth = this.CellHeight * this._cpm.Data.aspectRatio;
				}
				return false;
			}
			return true;
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x000C0EE8 File Offset: 0x000BF0E8
		protected virtual void CreateCells()
		{
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x000C0EEC File Offset: 0x000BF0EC
		public void OnClose()
		{
			this._cpm.SendPopupClosedEvent(TimeUtils.Timestamp - this._timeOpened);
			if (this._closeCallback != null)
			{
				this._closeCallback();
			}
			this._cpm.DisposePopupTextures();
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x000C0F34 File Offset: 0x000BF134
		public void SetActivityView(bool active)
		{
			this.ActivityView.SetActive(active);
		}

		// Token: 0x04001D65 RID: 7525
		protected CrossPromotionManager _cpm;

		// Token: 0x04001D66 RID: 7526
		public GameObject CellPrefab;

		// Token: 0x04001D67 RID: 7527
		public GameObject ActivityView;

		// Token: 0x04001D68 RID: 7528
		protected static int _iphone4Margin = 47;

		// Token: 0x04001D69 RID: 7529
		protected static int _defaultMargin = 135;

		// Token: 0x04001D6A RID: 7530
		protected static float _originalPopupWidth = 866f;

		// Token: 0x04001D6B RID: 7531
		protected static float _originalPopupHeight = 584f;

		// Token: 0x04001D6C RID: 7532
		protected static float _originalCellWidth = 804f;

		// Token: 0x04001D6D RID: 7533
		protected static float _originalCellHeight = 296f;

		// Token: 0x04001D6E RID: 7534
		private Action _closeCallback;

		// Token: 0x04001D6F RID: 7535
		private long _timeOpened;
	}
}
