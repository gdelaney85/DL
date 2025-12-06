using System;
using UnityEngine;

// Token: 0x02000AD2 RID: 2770
public class TournamentRewardCellController : MonoBehaviour
{
	// Token: 0x060051D3 RID: 20947 RVA: 0x0017908C File Offset: 0x0017728C
	public void Init(int aindex, int rankPlayer, PosReward arcd, PopupMPTournamentInfoController amrc, MPCategory categ, bool fake = false)
	{
		this.mrc = amrc;
		this.rcd = arcd;
		this.rankCell = rankPlayer;
		this.index = aindex;
		bool flag = rankPlayer >= this.rcd.From && rankPlayer <= this.rcd.To;
		if (flag)
		{
			this.numCellPlayer = this.index;
		}
		else
		{
			this.numCellPlayer = -2;
		}
		if (this.userFrame != null)
		{
			this.userFrame.spriteName = ((!flag) ? "gr-otherbackground" : "gr-playerbackground");
		}
		bool flag2 = this.rcd.To > 3;
		this.rankGeneric.enabled = flag2;
		this.rankTop3.enabled = !flag2;
		this.medalSprite.enabled = !flag2;
		if (!flag2)
		{
			this.rankTop3.SetKey(DLUtils.GetPositionString(this.rcd.To), false);
			switch (this.rcd.To)
			{
			case 1:
				this.medalSprite.spriteName = "ic-medal1-gold";
				break;
			case 2:
				this.medalSprite.spriteName = "ic-medal2-silver";
				break;
			case 3:
				this.medalSprite.spriteName = "ic-medal3-bronze";
				break;
			}
		}
		else
		{
			this.rankGeneric.SetText(PrototypeHelper.FormatValueWithPoints(this.rcd.From) + "-" + PrototypeHelper.FormatValueWithPoints(this.rcd.To), false);
		}
		this.rewardSprite.spriteName = GameResourcesManager.GetIconResource(this.rcd.rewards[0]);
		this.rewardAmount.SetText(PrototypeHelper.FormatValueWithPoints(this.rcd.rewards[0].Value), false);
		if (fake)
		{
		}
		this.spsciv = base.gameObject.GetComponent<SPScrollItemView>();
		if (this.spsciv == null)
		{
			return;
		}
		this.spsciv.verifyVisibilityDel = new SPScrollItemView.VisibilityDelegate(this.VerifyVisibility);
		this.background = base.gameObject.GetComponent<SPScrollItemView>().backgroundSprite;
	}

	// Token: 0x060051D4 RID: 20948 RVA: 0x001792CC File Offset: 0x001774CC
	public bool VerifyVisibility()
	{
		if (this.spsciv == null || this.spsciv.panel == null)
		{
			return false;
		}
		bool flag = this.spsciv.panel.IsVisible(this.background);
		if (this.numCellPlayer == this.index)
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

	// Token: 0x0400425A RID: 16986
	public TypeRankingCell trc;

	// Token: 0x0400425B RID: 16987
	public UILabel rankGeneric;

	// Token: 0x0400425C RID: 16988
	public UILabel rankTop3;

	// Token: 0x0400425D RID: 16989
	public UISprite medalSprite;

	// Token: 0x0400425E RID: 16990
	public UISprite rewardSprite;

	// Token: 0x0400425F RID: 16991
	public UILabel rewardAmount;

	// Token: 0x04004260 RID: 16992
	public UISprite userFrame;

	// Token: 0x04004261 RID: 16993
	public int rankCell;

	// Token: 0x04004262 RID: 16994
	private UISprite background;

	// Token: 0x04004263 RID: 16995
	private SPScrollItemView spsciv;

	// Token: 0x04004264 RID: 16996
	private PopupMPTournamentInfoController mrc;

	// Token: 0x04004265 RID: 16997
	private PosReward rcd;

	// Token: 0x04004266 RID: 16998
	private int numCellPlayer = -2;

	// Token: 0x04004267 RID: 16999
	private int index;
}
