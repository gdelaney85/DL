using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AD1 RID: 2769
public class TournamentGlobalCellController : MonoBehaviour
{
	// Token: 0x060051D0 RID: 20944 RVA: 0x00178EA0 File Offset: 0x001770A0
	public void Init(int rank, RankingCellData arcd, PopupMPTournamentInfoController amrc, string categ, bool fake = false)
	{
		this.mrc = amrc;
		this.rcd = arcd;
		this.rankCell = rank;
		this.rankLabel.SetText(PrototypeHelper.FormatValueWithPoints(arcd.position), false);
		this.nameLabel.SetText(arcd.name, false);
		this.scoreLabel.SetText(PrototypeHelper.FormatValueWithPoints(arcd.points), false);
		this.levelDragonLabel.SetText(arcd.levelDragon.ToString(), false);
		this.categoryTexture.spriteName = categ;
		if (this.userFrame != null)
		{
			this.userFrame.spriteName = ((this.rcd.id != HttpConnectionManager.Instance.UserId) ? "gr-otherbackground" : "gr-playerbackground");
		}
		SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(arcd.dragonID, arcd.skinID);
		if (dragonSkinByDragonIdAndSkinId != null)
		{
			this.dragonFace.SetThumbDragon(dragonSkinByDragonIdAndSkinId.Thumb);
		}
		this.spsciv = base.gameObject.GetComponent<SPScrollItemView>();
		if (this.spsciv == null)
		{
			return;
		}
		this.spsciv.verifyVisibilityDel = new SPScrollItemView.VisibilityDelegate(this.VerifyVisibility);
		this.background = base.gameObject.GetComponent<SPScrollItemView>().backgroundSprite;
	}

	// Token: 0x060051D1 RID: 20945 RVA: 0x00178FEC File Offset: 0x001771EC
	public bool VerifyVisibility()
	{
		if (this.spsciv == null || this.spsciv.panel == null)
		{
			return false;
		}
		bool flag = this.spsciv.panel.IsVisible(this.background);
		if (this.rcd.id == HttpConnectionManager.Instance.UserId)
		{
			if (flag)
			{
				this.mrc.ShownCellHidden(base.gameObject);
			}
			else
			{
				this.mrc.ShownCellHidden(null);
			}
		}
		return flag;
	}

	// Token: 0x0400424C RID: 16972
	public TypeRankingCell trc;

	// Token: 0x0400424D RID: 16973
	public UILabel rankLabel;

	// Token: 0x0400424E RID: 16974
	public UILabel nameLabel;

	// Token: 0x0400424F RID: 16975
	public UILabel scoreLabel;

	// Token: 0x04004250 RID: 16976
	public UISprite categoryTexture;

	// Token: 0x04004251 RID: 16977
	public UILabel levelDragonLabel;

	// Token: 0x04004252 RID: 16978
	public DragonFaceRace dragonFace;

	// Token: 0x04004253 RID: 16979
	public List<Texture2D> categories;

	// Token: 0x04004254 RID: 16980
	public UISprite userFrame;

	// Token: 0x04004255 RID: 16981
	public int rankCell;

	// Token: 0x04004256 RID: 16982
	private UISprite background;

	// Token: 0x04004257 RID: 16983
	private SPScrollItemView spsciv;

	// Token: 0x04004258 RID: 16984
	private RankingCellData rcd;

	// Token: 0x04004259 RID: 16985
	private PopupMPTournamentInfoController mrc;
}
