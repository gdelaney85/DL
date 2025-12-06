using System;
using UnityEngine;

// Token: 0x02000A98 RID: 2712
public class HighScoreInGameController : MonoBehaviour
{
	// Token: 0x0600501A RID: 20506 RVA: 0x0016D2D0 File Offset: 0x0016B4D0
	private void Start()
	{
		this.SetCoins(UserState.Instance.MicroSeriesMaxCoinsPerSession);
		this.SetCoinRemaining();
	}

	// Token: 0x0600501B RID: 20507 RVA: 0x0016D2E8 File Offset: 0x0016B4E8
	public void SetCoins(int coins)
	{
		this.CoinLabel.SetKey("tid_high_score_score_card", false, new string[]
		{
			PrototypeHelper.FormatValueWithPoints(coins)
		});
		this.FTBeatController.UpdateScore(coins);
	}

	// Token: 0x0600501C RID: 20508 RVA: 0x0016D324 File Offset: 0x0016B524
	public void SetCoinRemaining()
	{
		bool flag = UserState.Instance.AllMicroLevelWaypointsAreCleared();
		this.CoinToGemSprite.spriteName = UserState.Instance.GetNextWayPointSprite();
		this.CoinToGemLabel.gameObject.SetActive(!flag);
		this.CoinToGemSprite.gameObject.SetActive(!flag);
		this.CoinToGemLabelAt.gameObject.SetActive(!flag);
		this.CoinToGemAllCleared.gameObject.SetActive(flag);
		if (!flag)
		{
			this.CoinToGemLabelAt.SetKey("tid_at_points", false, new string[]
			{
				PrototypeHelper.FormatValueWithPoints(UserState.Instance.GetCoinsToNextWaypointInGame())
			});
		}
	}

	// Token: 0x04003FE8 RID: 16360
	public UILabel CoinLabel;

	// Token: 0x04003FE9 RID: 16361
	public UILabel CoinToGemLabel;

	// Token: 0x04003FEA RID: 16362
	public UISprite CoinToGemSprite;

	// Token: 0x04003FEB RID: 16363
	public UILabel CoinToGemLabelAt;

	// Token: 0x04003FEC RID: 16364
	public UILabel CoinToGemAllCleared;

	// Token: 0x04003FED RID: 16365
	public FastTrackBeatController FTBeatController;
}
