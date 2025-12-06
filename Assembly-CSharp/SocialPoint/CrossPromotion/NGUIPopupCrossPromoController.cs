using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	// Token: 0x020004DE RID: 1246
	public class NGUIPopupCrossPromoController : IPopupCrossPromoController
	{
		// Token: 0x0600292E RID: 10542 RVA: 0x000C115C File Offset: 0x000BF35C
		public override void Init(CrossPromotionManager crossPromoManager, Action closeCallback)
		{
			base.Init(crossPromoManager, closeCallback);
			this.TitleTexture.mainTexture = this._cpm.GetTexture2DForPopupImage(this._cpm.Data.popupTitleImage);
			base.StartCoroutine(this.WaitAndReset());
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x000C11A4 File Offset: 0x000BF3A4
		public IEnumerator WaitAndReset()
		{
			yield return 0;
			this.GridObj.transform.parent.GetComponent<UIScrollView>().ResetPosition();
			yield break;
		}

		// Token: 0x06002930 RID: 10544 RVA: 0x000C11C0 File Offset: 0x000BF3C0
		public override void SetPopupSize()
		{
			UIWidget component = this.GridObj.transform.parent.parent.GetComponent<UIWidget>();
			component.width = Mathf.CeilToInt(base.CellWidth);
			component.height = Mathf.CeilToInt(base.CellHeight * this._cpm.Data.popupHeightFactor);
			this.PopupSprite.ResetAndUpdateAnchors();
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x000C1228 File Offset: 0x000BF428
		public override Vector2 GetPopupSize()
		{
			return new Vector2((float)this.PopupSprite.width, (float)this.PopupSprite.height);
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x000C1248 File Offset: 0x000BF448
		public override Vector2 GetScreenSize()
		{
			UIWidget component = this.PopupSprite.transform.parent.GetComponent<UIWidget>();
			return new Vector2((float)component.width, (float)component.height);
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x000C1280 File Offset: 0x000BF480
		protected override void CreateCells()
		{
			this.CellPrefab.SetActive(false);
			this.GridObj.GetComponent<UIGrid>().cellHeight = base.CellHeight;
			this.GridObj.GetComponent<UIGrid>().cellWidth = base.CellWidth;
			int num = 0;
			foreach (KeyValuePair<int, CrossPromotionBannerData> keyValuePair in this._cpm.Data.bannerInfo)
			{
				GameObject gameObject = NGUITools.AddChild(this.GridObj, this.CellPrefab);
				gameObject.SetActive(true);
				NGUICrossPromoCellController component = gameObject.GetComponent<NGUICrossPromoCellController>();
				component.InitCell(this._cpm, this, keyValuePair.Value.uid, num);
				GameObject anchor = null;
				gameObject.GetComponent<UIWidget>().SetAnchor(anchor);
				this.GridObj.GetComponent<UIGrid>().Reposition();
				this.GridObj.transform.parent.GetComponent<UIScrollView>().ResetPosition();
				num++;
			}
		}

		// Token: 0x04001D78 RID: 7544
		public GameObject GridObj;

		// Token: 0x04001D79 RID: 7545
		public UIWidget PopupSprite;

		// Token: 0x04001D7A RID: 7546
		public UITexture TitleTexture;
	}
}
