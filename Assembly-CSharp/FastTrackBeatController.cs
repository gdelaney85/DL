using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A6A RID: 2666
public class FastTrackBeatController : MonoBehaviour
{
	// Token: 0x06004E65 RID: 20069 RVA: 0x00161B54 File Offset: 0x0015FD54
	private void Start()
	{
		this.rankingList = new List<RankingCellData>(GameData.Instance.GetRankingData().GetRanking(RankingType.FAST_TRACK_FRIENDS));
		this.RemoveRecursivePlayer();
		this.SetNewInfo();
	}

	// Token: 0x06004E66 RID: 20070 RVA: 0x00161B8C File Offset: 0x0015FD8C
	private void SetNewInfo()
	{
		if (this.rankingList.Count > 0)
		{
			this.thumbnail.SetFriend(this.rankingList[this.rankingList.Count - 1].provider, this.rankingList[this.rankingList.Count - 1].externalID.ToString(), null);
			int num = UserState.Instance.MicroSeriesMaxCoinsPerSession;
			if (UserState.Instance.IsMicroSerieActive())
			{
				num += UserState.Instance.GetCurrentMicroSerie().CoinsCollected;
			}
			num += GameController.instance.GetCoins();
			this.UpdateScore(num);
		}
		else
		{
			this.pointsLabel.gameObject.SetActive(false);
			if (HttpConnectionManager.Instance.FacebookIsConnected())
			{
				this.thumbnail.SetFriend("fb", HttpConnectionManager.Instance.GetExternalIDGivenProvider("fb"), null);
			}
			else if (HttpConnectionManager.Instance.GameCenterIsConnected())
			{
				this.thumbnail.SetFriend("gc", HttpConnectionManager.Instance.GetExternalIDGivenProvider("gc"), null);
			}
			else if (HttpConnectionManager.Instance.GooglePlayIsConnected())
			{
				this.thumbnail.SetFriend("gp", HttpConnectionManager.Instance.GetExternalIDGivenProvider("gp"), null);
			}
			else
			{
				TextureDownloader textureDownloader = this.thumbnail.gameObject.AddComponent<TextureDownloader>();
				this.thumbnail.enabled = false;
				textureDownloader.LoadingSprite = this.thumbnail.LoadingObj;
				textureDownloader.TextureObject = this.thumbnail.PortraitTexture;
				textureDownloader.SetTexture("dragon_no_thumbnail");
			}
		}
		this.ChangeState(FastTrackBeatController.FTBC_STATE.IN);
	}

	// Token: 0x06004E67 RID: 20071 RVA: 0x00161D38 File Offset: 0x0015FF38
	public void UpdateScore(int score)
	{
		if (this.rankingList != null && this.rankingList.Count > 0 && this.state != FastTrackBeatController.FTBC_STATE.OUT)
		{
			int num = this.rankingList[this.rankingList.Count - 1].points - score;
			this.pointsLabel.SetText(num.ToString(), false);
			if (num <= 0)
			{
				this.ChangeState(FastTrackBeatController.FTBC_STATE.OUT);
			}
		}
	}

	// Token: 0x06004E68 RID: 20072 RVA: 0x00161DB0 File Offset: 0x0015FFB0
	private void OnFinishIn()
	{
		this.ChangeState(FastTrackBeatController.FTBC_STATE.SHOW);
	}

	// Token: 0x06004E69 RID: 20073 RVA: 0x00161DBC File Offset: 0x0015FFBC
	private static bool HasLessPointsThanPlayer(RankingCellData rcd)
	{
		return FastTrackBeatController.playerPoints >= rcd.points;
	}

	// Token: 0x06004E6A RID: 20074 RVA: 0x00161DD0 File Offset: 0x0015FFD0
	private void RemoveRecursivePlayer()
	{
		int num = UserState.Instance.MicroSeriesMaxCoinsPerSession;
		if (UserState.Instance.IsMicroSerieActive())
		{
			num += UserState.Instance.GetCurrentMicroSerie().CoinsCollected;
		}
		num += GameController.instance.GetCoins();
		FastTrackBeatController.playerPoints = num;
		this.rankingList.RemoveAll(new Predicate<RankingCellData>(FastTrackBeatController.HasLessPointsThanPlayer));
	}

	// Token: 0x06004E6B RID: 20075 RVA: 0x00161E34 File Offset: 0x00160034
	private void OnFinishOut()
	{
		this.RemoveRecursivePlayer();
		this.SetNewInfo();
		this.ChangeState(FastTrackBeatController.FTBC_STATE.IN);
	}

	// Token: 0x06004E6C RID: 20076 RVA: 0x00161E4C File Offset: 0x0016004C
	private void ChangeState(FastTrackBeatController.FTBC_STATE aState)
	{
		this.state = aState;
		switch (this.state)
		{
		case FastTrackBeatController.FTBC_STATE.IN:
			if (this._twp != null)
			{
				UnityEngine.Object.DestroyImmediate(this._twp);
				this._twp = null;
			}
			this._twp = TweenPosition.Begin(this.thumbnail.gameObject, 0.1f, this.inPos.transform.localPosition);
			this._twp.from = this.outPos.transform.localPosition;
			this._twp.AddOnFinished(new EventDelegate.Callback(this.OnFinishIn));
			break;
		case FastTrackBeatController.FTBC_STATE.OUT:
			if (this._twp != null)
			{
				UnityEngine.Object.DestroyImmediate(this._twp);
				this._twp = null;
			}
			this._twp = TweenPosition.Begin(this.thumbnail.gameObject, 0.1f, this.outPos.transform.localPosition);
			this._twp.from = this.inPos.transform.localPosition;
			this._twp.AddOnFinished(new EventDelegate.Callback(this.OnFinishOut));
			break;
		}
	}

	// Token: 0x04003DD8 RID: 15832
	public UILabel pointsLabel;

	// Token: 0x04003DD9 RID: 15833
	public FriendPortrait thumbnail;

	// Token: 0x04003DDA RID: 15834
	public GameObject inPos;

	// Token: 0x04003DDB RID: 15835
	public GameObject outPos;

	// Token: 0x04003DDC RID: 15836
	private List<RankingCellData> rankingList;

	// Token: 0x04003DDD RID: 15837
	private TweenPosition _twp;

	// Token: 0x04003DDE RID: 15838
	private FastTrackBeatController.FTBC_STATE state = FastTrackBeatController.FTBC_STATE.SHOW;

	// Token: 0x04003DDF RID: 15839
	private static int playerPoints;

	// Token: 0x02000A6B RID: 2667
	public enum FTBC_STATE
	{
		// Token: 0x04003DE1 RID: 15841
		IN,
		// Token: 0x04003DE2 RID: 15842
		SHOW,
		// Token: 0x04003DE3 RID: 15843
		OUT
	}
}
