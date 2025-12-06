using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D06 RID: 3334
public class PopUpDailyBonus : ViewController
{
	// Token: 0x060062A0 RID: 25248 RVA: 0x001CCD4C File Offset: 0x001CAF4C
	public static PopUpDailyBonus Create()
	{
		GameObject original = Resources.Load("Popups/PopUpDailyBonus") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpDailyBonus component = gameObject.GetComponent<PopUpDailyBonus>();
		component.Init();
		return component;
	}

	// Token: 0x060062A1 RID: 25249 RVA: 0x001CCD80 File Offset: 0x001CAF80
	public override void Init()
	{
		base.Init();
		UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.CollectReward), true);
		this._dailyBonusRewards = ServiceLocator.Instance.HttpManager.DailyRewards;
		this.ShowCorrectPopupWidth();
		this.ShowListOfRewards();
		this.ShowCurrentReward();
	}

	// Token: 0x060062A2 RID: 25250 RVA: 0x001CCDD4 File Offset: 0x001CAFD4
	private void ShowCorrectPopupWidth()
	{
		if (this._dailyBonusRewards.Count <= 5)
		{
			this.baseTexture.width = 730;
			this.grid.cellWidth = 190f;
		}
		else
		{
			this.baseTexture.width = 800;
			this.grid.cellWidth = 160f;
		}
	}

	// Token: 0x060062A3 RID: 25251 RVA: 0x001CCE38 File Offset: 0x001CB038
	private void ShowListOfRewards()
	{
		for (int i = 0; i < this._dailyBonusRewards.Count; i++)
		{
			GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, Resources.Load("DailyBonusContainer") as GameObject);
			if (gameObject != null)
			{
				gameObject.transform.ChangeLayerAndChildrens(this.grid.gameObject.layer);
				DailyBonusContainer component = gameObject.GetComponent<DailyBonusContainer>();
				if (component != null)
				{
					component.Init(this._dailyBonusRewards[i]);
				}
				this._rewardsGO.Add(gameObject);
			}
			if (this._dailyBonusRewards[i].IsCurrent)
			{
				this._currentReward = this._dailyBonusRewards[i];
			}
		}
		this.grid.Reposition();
	}

	// Token: 0x060062A4 RID: 25252 RVA: 0x001CCF0C File Offset: 0x001CB10C
	private void ShowCurrentReward()
	{
		this.LabelCurrentReward.SetKey("tid_powerup_uses", false, new string[]
		{
			PrototypeHelper.FormatValueWithPoints(this._currentReward.Reward.Value)
		});
		this.LabelCurrentDay.SetKey("tid_dailybonus_day_format1", true, new string[]
		{
			this._currentReward.Day.ToString()
		});
		this.SpriteCurrentReward.spriteName = GameResourcesManager.GetIconResource(this._currentReward.Reward);
		GameResourcesManager.ResourceType typeResource = this._currentReward.Reward.TypeResource;
		if (typeResource != GameResourcesManager.ResourceType.GOLD)
		{
			if (typeResource == GameResourcesManager.ResourceType.GEMS)
			{
				this.TextureRewardType.mainTexture = (Resources.Load("IAP/iap_gems_icon_3") as Texture);
			}
		}
		else
		{
			this.TextureRewardType.mainTexture = (Resources.Load("IAP/iap_gold_icon_3") as Texture);
		}
	}

	// Token: 0x060062A5 RID: 25253 RVA: 0x001CCFF4 File Offset: 0x001CB1F4
	public void CollectReward()
	{
		UIController.Instance.ShowTopBlockScreen();
		EventTrackerHelper.DailyBonusPopupClose("DailyBonus", this._currentReward.Day, this._currentReward.Reward.Value, this._currentReward.Reward.TypeResource.ToString());
		CommandHelper.ProcessingDailyRewardCommand(this._currentReward.Uuid);
		UserState.Instance.AddResource(this._currentReward.Reward, "DailyBonus", string.Empty, true, true);
		base.StartCoroutine(this.ShowCollectEffects());
	}

	// Token: 0x060062A6 RID: 25254 RVA: 0x001CD088 File Offset: 0x001CB288
	private IEnumerator ShowCollectEffects()
	{
		MasterAudio.PlaySoundAndForget("UIUnlockBoss", 1f, null, 0f, null);
		DLPrefabHelper.InstantiatePanelFeedRewardExtended(this.LabelCurrentReward.gameObject, this._currentReward.Reward, 0f);
		yield return new WaitForSeconds(1f);
		UIController.Instance.RegisterBackButtonToUIController();
		UIController.Instance.HideTopBlockScreen();
		this.OnClose();
		yield break;
	}

	// Token: 0x060062A7 RID: 25255 RVA: 0x001CD0A4 File Offset: 0x001CB2A4
	private void OnDestroy()
	{
		for (int i = 0; i < this._rewardsGO.Count; i++)
		{
			if (this._rewardsGO[i] != null)
			{
				UnityEngine.Object.Destroy(this._rewardsGO[i]);
			}
		}
		this._rewardsGO.Clear();
	}

	// Token: 0x04005423 RID: 21539
	private const int FiveRewardsPopupWidth = 730;

	// Token: 0x04005424 RID: 21540
	private const float FiveRewardsGridWidth = 190f;

	// Token: 0x04005425 RID: 21541
	private const int SevenRewardsPopupWidth = 800;

	// Token: 0x04005426 RID: 21542
	private const float SevenRewardsGridWidth = 160f;

	// Token: 0x04005427 RID: 21543
	private const float kTimeToClose = 1f;

	// Token: 0x04005428 RID: 21544
	private const int kNumberOfRewardsToChangeWidth = 5;

	// Token: 0x04005429 RID: 21545
	public UISprite baseTexture;

	// Token: 0x0400542A RID: 21546
	public UIGrid grid;

	// Token: 0x0400542B RID: 21547
	public UISprite SpriteCurrentReward;

	// Token: 0x0400542C RID: 21548
	public UILabel LabelCurrentReward;

	// Token: 0x0400542D RID: 21549
	public UITexture TextureRewardType;

	// Token: 0x0400542E RID: 21550
	public UILabel LabelCurrentDay;

	// Token: 0x0400542F RID: 21551
	private List<GameObject> _rewardsGO = new List<GameObject>();

	// Token: 0x04005430 RID: 21552
	private List<DailybonusData> _dailyBonusRewards;

	// Token: 0x04005431 RID: 21553
	private DailybonusData _currentReward;
}
