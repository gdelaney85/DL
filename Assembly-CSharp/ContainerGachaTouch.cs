using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000CDE RID: 3294
public class ContainerGachaTouch : MonoBehaviour
{
	// Token: 0x17000B36 RID: 2870
	// (get) Token: 0x0600611F RID: 24863 RVA: 0x001C378C File Offset: 0x001C198C
	// (set) Token: 0x06006120 RID: 24864 RVA: 0x001C3794 File Offset: 0x001C1994
	public bool RewardsAreGiven { get; set; }

	// Token: 0x06006121 RID: 24865 RVA: 0x001C37A0 File Offset: 0x001C19A0
	public void StartGivingRewards()
	{
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdFinished(new Action<bool>(this.DoubleGachaPrizes));
		this.HideAllClaimButtons();
		this.EnableCourtain(true);
		this.GetRewardsTransform();
		this.CongratzLabel.SetKey("tid_free_wishing_well", true);
	}

	// Token: 0x06006122 RID: 24866 RVA: 0x001C37EC File Offset: 0x001C19EC
	private void GetRewardsTransform()
	{
		int asInt = GameData.Instance.GetGlobalGachaByKey("free_gacha_reward_number", "0").AsInt;
		if (asInt == 1)
		{
			this._rewardsTransform = this.DummyPositions1Rewards;
		}
		else if (asInt == 2)
		{
			this._rewardsTransform = this.DummyPositions2Rewards;
		}
		else if (asInt == 3)
		{
			this._rewardsTransform = this.DummyPositions3Rewards;
		}
	}

	// Token: 0x06006123 RID: 24867 RVA: 0x001C3858 File Offset: 0x001C1A58
	public void OnVideoAdPressed()
	{
		if (ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
		{
			this.ShowVideoAd();
		}
		else
		{
			this.ShowPrepareVideoAd();
		}
	}

	// Token: 0x06006124 RID: 24868 RVA: 0x001C388C File Offset: 0x001C1A8C
	public void OnClaimRewards()
	{
		this.PopupGachaBase.FinishGivingGifts();
	}

	// Token: 0x06006125 RID: 24869 RVA: 0x001C389C File Offset: 0x001C1A9C
	private void DoubleGachaPrizes(bool result)
	{
		if (result)
		{
			this.EnableButtons(true);
			this.PopupGachaBase.DoubleGachaUserState();
			base.StartCoroutine(this.DoubleRewardTimed());
		}
		else
		{
			this.EnableButtons(false);
		}
	}

	// Token: 0x06006126 RID: 24870 RVA: 0x001C38DC File Offset: 0x001C1ADC
	private IEnumerator DoubleRewardTimed()
	{
		for (int i = 0; i < this.rewardsList.Count; i++)
		{
			yield return new WaitForSeconds(0.2f);
			this.rewardsList[i].DoubleReward();
		}
		yield break;
	}

	// Token: 0x06006127 RID: 24871 RVA: 0x001C38F8 File Offset: 0x001C1AF8
	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowGachaDoubleRewardVideoResource("FGachaDouble");
		this.UnlockElement(true);
	}

	// Token: 0x06006128 RID: 24872 RVA: 0x001C3918 File Offset: 0x001C1B18
	private void ShowPrepareVideoAd()
	{
		this.UnlockElement(false);
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(new Action(this.ShowVideoAd));
	}

	// Token: 0x06006129 RID: 24873 RVA: 0x001C3958 File Offset: 0x001C1B58
	public void updateColliders(bool enable, Transform t = null)
	{
		if (t == null)
		{
			t = base.transform;
		}
		BoxCollider component = t.gameObject.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = enable;
		}
		for (int i = 0; i < t.childCount; i++)
		{
			this.updateColliders(enable, t.GetChild(i));
		}
	}

	// Token: 0x0600612A RID: 24874 RVA: 0x001C39C0 File Offset: 0x001C1BC0
	private void UnlockElement(bool enabled)
	{
		this.updateColliders(enabled, this.ClaimAndDoubleButton.transform);
		this.VideoAdsLoadingObj.SetActive(!enabled);
	}

	// Token: 0x0600612B RID: 24875 RVA: 0x001C39E4 File Offset: 0x001C1BE4
	public void HideAllClaimButtons()
	{
		this.UnlockElement(true);
		this.ClaimButton.SetActive(false);
		this.ClaimAndDoubleButton.SetActive(false);
		this.ClaimButtonCenter.SetActive(false);
	}

	// Token: 0x0600612C RID: 24876 RVA: 0x001C3A1C File Offset: 0x001C1C1C
	private bool CanDoublePrizeEnabled()
	{
		return GameData.Instance.GetGlobalGachaByKey("can_double_prize", "false").AsBool;
	}

	// Token: 0x0600612D RID: 24877 RVA: 0x001C3A38 File Offset: 0x001C1C38
	public void EnableButtons(bool forceClaim = false)
	{
		UIController.Instance.UnLockBackButton();
		if (!forceClaim && this.CanDoublePrizeEnabled() && ServiceLocator.Instance.VideoAdMgr.IsVideoGachaDoubleRewardAvaliable())
		{
			this.ClaimButton.SetActive(true);
			this.ClaimAndDoubleButton.SetActive(true);
			this.ClaimButtonCenter.SetActive(false);
		}
		else
		{
			this.ClaimButton.SetActive(false);
			this.ClaimAndDoubleButton.SetActive(false);
			this.ClaimButtonCenter.SetActive(true);
		}
	}

	// Token: 0x0600612E RID: 24878 RVA: 0x001C3AC4 File Offset: 0x001C1CC4
	public void SpawnResources(ResourceData rewardData, int i, float timeToMove)
	{
		if (this._rewardsTransform[i] != null)
		{
			GameObject gameObject = NGUITools.AddChild(this._rewardsTransform[i].gameObject, Resources.Load("RewardCellContainer") as GameObject);
			if (gameObject != null)
			{
				gameObject.transform.ChangeLayerAndChildrens(this._rewardsTransform[i].gameObject.layer);
				RewardCellContainer component = gameObject.GetComponent<RewardCellContainer>();
				if (component != null)
				{
					this.rewardsList.Add(component);
					this.FlareWindow.Show(0.1f);
					component.Init(rewardData, timeToMove, Color.white, new Vector3(225f, 225f, 225f), "EFGatchaPrize", false, new Action(this.OnFinishMovingReward));
				}
			}
		}
	}

	// Token: 0x0600612F RID: 24879 RVA: 0x001C3B98 File Offset: 0x001C1D98
	public void OnFinishMovingReward()
	{
		if (this != null)
		{
			this.PopupGachaBase.ContinueShowingRewards();
		}
	}

	// Token: 0x06006130 RID: 24880 RVA: 0x001C3BB4 File Offset: 0x001C1DB4
	public void ClosePopup()
	{
		this.EnableCourtain(false);
		this.HideAllClaimButtons();
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		ServiceLocator.Instance.VideoAdMgr.UnRegisterOnAdFinished(new Action<bool>(this.DoubleGachaPrizes));
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(new Action(this.ShowVideoAd));
		this.DestroyRewards();
	}

	// Token: 0x06006131 RID: 24881 RVA: 0x001C3C1C File Offset: 0x001C1E1C
	private void EnableCourtain(bool enabled)
	{
		TweenAlpha.Begin(this.BlackCourtain.gameObject, 0.25f, (!enabled) ? 0f : 0.5f);
	}

	// Token: 0x06006132 RID: 24882 RVA: 0x001C3C4C File Offset: 0x001C1E4C
	private void DestroyRewards()
	{
		for (int i = 0; i < this.rewardsList.Count; i++)
		{
			if (this.rewardsList[i] != null)
			{
				UnityEngine.Object.Destroy(this.rewardsList[i].gameObject);
			}
		}
		this.rewardsList.Clear();
	}

	// Token: 0x040052CA RID: 21194
	public UILabel CongratzLabel;

	// Token: 0x040052CB RID: 21195
	public Transform SpawnPosition;

	// Token: 0x040052CC RID: 21196
	public Transform[] DummyPositions1Rewards;

	// Token: 0x040052CD RID: 21197
	public Transform[] DummyPositions2Rewards;

	// Token: 0x040052CE RID: 21198
	public Transform[] DummyPositions3Rewards;

	// Token: 0x040052CF RID: 21199
	public GameObject ClaimButton;

	// Token: 0x040052D0 RID: 21200
	public GameObject ClaimButtonCenter;

	// Token: 0x040052D1 RID: 21201
	public GameObject ClaimAndDoubleButton;

	// Token: 0x040052D2 RID: 21202
	public UIFlare FlareWindow;

	// Token: 0x040052D3 RID: 21203
	public UISprite BlackCourtain;

	// Token: 0x040052D4 RID: 21204
	public GameObject VideoAdsLoadingObj;

	// Token: 0x040052D5 RID: 21205
	public PopUpEffectGacha PopupGachaBase;

	// Token: 0x040052D6 RID: 21206
	private Transform[] _rewardsTransform;

	// Token: 0x040052D7 RID: 21207
	private List<RewardCellContainer> rewardsList = new List<RewardCellContainer>();
}
