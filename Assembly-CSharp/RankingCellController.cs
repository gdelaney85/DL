using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AC2 RID: 2754
public class RankingCellController : MonoBehaviour
{
	// Token: 0x06005166 RID: 20838 RVA: 0x001769BC File Offset: 0x00174BBC
	public void Init(int rank, RankingCellData arcd, FullScreenRanking afsr, RankingType rType, bool fake = false)
	{
		this.fsr = afsr;
		this.rankingType = rType;
		this.rcd = arcd;
		this.rankCell = rank;
		this.rankLabel.SetText(PrototypeHelper.FormatValueWithPoints(this.rcd.position), false);
		this.nameLabel.SetText(this.rcd.name, false);
		this.scoreLabel.SetText(PrototypeHelper.FormatValueWithPoints(this.rcd.points), false);
		this.playerThumbnail.LoadingObj.SetActive(true);
		this.playerThumbnail.PortraitTexture.mainTexture = null;
		if (!string.IsNullOrEmpty(this.rcd.provider) && !fake)
		{
			this.playerThumbnail.SetFriend(this.rcd.provider, this.rcd.externalID.ToString(), null);
		}
		else if (!fake)
		{
			TextureDownloader textureDownloader = this.playerThumbnail.gameObject.GetComponent<TextureDownloader>();
			if (textureDownloader == null)
			{
				textureDownloader = this.playerThumbnail.gameObject.AddComponent<TextureDownloader>();
			}
			this.playerThumbnail.enabled = false;
			textureDownloader.LoadingSprite = this.playerThumbnail.LoadingObj;
			textureDownloader.TextureObject = this.playerThumbnail.PortraitTexture;
			textureDownloader.SetTexture("dragon_no_thumbnail");
		}
		this.campaignSprite.gameObject.SetActive(this.rankingType == RankingType.CAMPAIGN || this.rankingType == RankingType.CAMPAIGN_FRIENDS);
		this.fastTrackSprite.gameObject.SetActive(this.rankingType == RankingType.FAST_TRACK || this.rankingType == RankingType.FAST_TRACK_FRIENDS);
		this.multiplayerSprite.gameObject.SetActive(this.rankingType == RankingType.MP_GLOBAL || this.rankingType == RankingType.MP_GLOBAL_FRIENDS);
		this.episodeLabel.gameObject.SetActive(this.rankingType == RankingType.CAMPAIGN || this.rankingType == RankingType.CAMPAIGN_FRIENDS || this.rankingType == RankingType.FAST_TRACK || this.rankingType == RankingType.FAST_TRACK_FRIENDS);
		if (this.rankingType == RankingType.CAMPAIGN || this.rankingType == RankingType.CAMPAIGN_FRIENDS)
		{
			KeyValuePair<int, int> episodeLevelFromID = GameData.Instance.GetEpisodeLevelFromID(this.rcd.campaignLastNode);
			this.episodeLabel.SetKey("tid_ranking_level", false, new string[]
			{
				episodeLevelFromID.Key.ToString(),
				episodeLevelFromID.Value.ToString()
			});
		}
		else
		{
			string key = string.Empty;
			if (this.rcd.fastTrackLastScoreTS == 0UL)
			{
				key = "tid_ranking_today";
			}
			else if (this.rcd.fastTrackLastScoreTS == 1UL)
			{
				key = "tid_ranking_x_day_single";
			}
			else
			{
				key = "tid_ranking_x_days";
			}
			this.episodeLabel.SetKey(key, false, new string[]
			{
				this.rcd.fastTrackLastScoreTS.ToString()
			});
		}
		this.rankSprite.gameObject.SetActive(this.rankingType == RankingType.MP_GLOBAL || this.rankingType == RankingType.MP_GLOBAL_FRIENDS);
		if (this.rankingType == RankingType.MP_GLOBAL || this.rankingType == RankingType.MP_GLOBAL_FRIENDS)
		{
			this.rankSprite.spriteName = this.GetCategoryTexture(this.rcd.category);
		}
		this.spsciv = base.gameObject.GetComponent<SPScrollItemView>();
		if (this.spsciv == null)
		{
			return;
		}
		this.spsciv.verifyVisibilityDel = new SPScrollItemView.VisibilityDelegate(this.VerifyVisibility);
		this.background = base.gameObject.GetComponent<SPScrollItemView>().backgroundSprite;
		if (this.userFrame != null || fake)
		{
			this.userFrame.spriteName = ((this.rcd.id != HttpConnectionManager.Instance.UserId && !fake) ? "gr-friendsbackground" : "gr-playerbackground");
		}
	}

	// Token: 0x06005167 RID: 20839 RVA: 0x00176DA4 File Offset: 0x00174FA4
	public void SetThumbnail(Texture thumbText)
	{
		this.playerThumbnail.LoadingObj.SetActive(false);
		this.playerThumbnail.PortraitTexture.mainTexture = thumbText;
	}

	// Token: 0x06005168 RID: 20840 RVA: 0x00176DD4 File Offset: 0x00174FD4
	public string GetCategoryTexture(MPCategory categ)
	{
		switch (categ)
		{
		case MPCategory.BRONZE:
			return "ic-bronze";
		case MPCategory.SILVER:
			return "ic-silver";
		case MPCategory.GOLD:
			return "ic-gold";
		default:
			return null;
		}
	}

	// Token: 0x06005169 RID: 20841 RVA: 0x00176E10 File Offset: 0x00175010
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
				this.fsr.ShownCellHidden(base.gameObject);
			}
			else
			{
				this.fsr.ShownCellHidden(null);
			}
		}
		return flag;
	}

	// Token: 0x040041D3 RID: 16851
	public TypeRankingCell trc;

	// Token: 0x040041D4 RID: 16852
	public UILabel rankLabel;

	// Token: 0x040041D5 RID: 16853
	public UILabel nameLabel;

	// Token: 0x040041D6 RID: 16854
	public UILabel scoreLabel;

	// Token: 0x040041D7 RID: 16855
	public UILabel episodeLabel;

	// Token: 0x040041D8 RID: 16856
	public UISprite campaignSprite;

	// Token: 0x040041D9 RID: 16857
	public UISprite fastTrackSprite;

	// Token: 0x040041DA RID: 16858
	public UISprite multiplayerSprite;

	// Token: 0x040041DB RID: 16859
	public FriendPortrait playerThumbnail;

	// Token: 0x040041DC RID: 16860
	public UISprite rankSprite;

	// Token: 0x040041DD RID: 16861
	public UISprite userFrame;

	// Token: 0x040041DE RID: 16862
	public int rankCell;

	// Token: 0x040041DF RID: 16863
	private RankingType rankingType;

	// Token: 0x040041E0 RID: 16864
	private UISprite background;

	// Token: 0x040041E1 RID: 16865
	private SPScrollItemView spsciv;

	// Token: 0x040041E2 RID: 16866
	private RankingCellData rcd;

	// Token: 0x040041E3 RID: 16867
	private FullScreenRanking fsr;
}
