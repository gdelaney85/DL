using System;
using UnityEngine;

// Token: 0x02000AD0 RID: 2768
public class TournamentCellController : MonoBehaviour
{
	// Token: 0x060051CD RID: 20941 RVA: 0x00178AA8 File Offset: 0x00176CA8
	public void Init(int rank, RankingCellData arcd, PopupMPTournamentInfoController amrc, bool previous, bool fake = false)
	{
		this.mrc = amrc;
		this.rcd = arcd;
		this.rankCell = rank;
		this.rankLabel.SetText(PrototypeHelper.FormatValueWithPoints(this.rcd.position), false);
		this.nameLabel.SetText(this.rcd.name, false);
		this.scoreLabel.SetText(PrototypeHelper.FormatValueWithPoints(this.rcd.points), false);
		this.levelDragonLabel.SetText(this.rcd.levelDragon.ToString(), false);
		SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(arcd.dragonID, arcd.skinID);
		if (dragonSkinByDragonIdAndSkinId != null)
		{
			this.dragonFace.SetThumbDragon(dragonSkinByDragonIdAndSkinId.Thumb);
		}
		PosReward posReward = (!previous) ? GameData.Instance.GetCurrentTournamentCategory(this.rcd.category).GetPosReward(this.rcd.position) : GameData.Instance.GetPreviousTournament().Categories[this.rcd.category].GetPosReward(this.rcd.position);
		if (posReward != null && posReward.rewards.Count > 0)
		{
			this.rewardLabel.SetText(PrototypeHelper.FormatValueWithPoints(posReward.rewards[0].Value), false);
			this.rewardSprite.spriteName = GameResourcesManager.GetIconResource(posReward.rewards[0]);
		}
		else
		{
			this.rewardLabel.Clear();
			this.rewardSprite.spriteName = string.Empty;
		}
		RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(PopupMPTournamentInfoController.GetRankingType(this.rcd.category, (!previous) ? MPTournamentStates.TOURNAMENT : MPTournamentStates.LAST));
		if (userRankingData != null)
		{
			this.promoteSprite.gameObject.SetActive(this.rcd.id == userRankingData.id && this.rcd.promotion == 0 && this.rcd.category != MPCategory.GOLD);
			this.demoteSprite.gameObject.SetActive(this.rcd.id == userRankingData.id && this.rcd.promotion == 2 && this.rcd.category != MPCategory.BRONZE);
			this.equalSprite.gameObject.SetActive(this.rcd.id == userRankingData.id && this.rcd.promotion == 1);
		}
		else
		{
			this.promoteSprite.gameObject.SetActive(false);
			this.demoteSprite.gameObject.SetActive(false);
			this.equalSprite.gameObject.SetActive(false);
		}
		this.spsciv = base.gameObject.GetComponent<SPScrollItemView>();
		if (this.spsciv == null)
		{
			return;
		}
		this.spsciv.verifyVisibilityDel = new SPScrollItemView.VisibilityDelegate(this.VerifyVisibility);
		this.background = base.gameObject.GetComponent<SPScrollItemView>().backgroundSprite;
		if (this.userFrame != null)
		{
			this.userFrame.spriteName = ((this.rcd.id != HttpConnectionManager.Instance.UserId) ? "gr-otherbackground" : "gr-playerbackground");
		}
	}

	// Token: 0x060051CE RID: 20942 RVA: 0x00178E08 File Offset: 0x00177008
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

	// Token: 0x0400423B RID: 16955
	public TypeRankingCell trc;

	// Token: 0x0400423C RID: 16956
	public UILabel rankLabel;

	// Token: 0x0400423D RID: 16957
	public UILabel nameLabel;

	// Token: 0x0400423E RID: 16958
	public UILabel scoreLabel;

	// Token: 0x0400423F RID: 16959
	public UILabel rewardLabel;

	// Token: 0x04004240 RID: 16960
	public UISprite rewardSprite;

	// Token: 0x04004241 RID: 16961
	public UILabel levelDragonLabel;

	// Token: 0x04004242 RID: 16962
	public DragonFaceRace dragonFace;

	// Token: 0x04004243 RID: 16963
	public UISprite promoteSprite;

	// Token: 0x04004244 RID: 16964
	public UISprite demoteSprite;

	// Token: 0x04004245 RID: 16965
	public UISprite equalSprite;

	// Token: 0x04004246 RID: 16966
	public UISprite userFrame;

	// Token: 0x04004247 RID: 16967
	public int rankCell;

	// Token: 0x04004248 RID: 16968
	private UISprite background;

	// Token: 0x04004249 RID: 16969
	private SPScrollItemView spsciv;

	// Token: 0x0400424A RID: 16970
	private RankingCellData rcd;

	// Token: 0x0400424B RID: 16971
	private PopupMPTournamentInfoController mrc;
}
