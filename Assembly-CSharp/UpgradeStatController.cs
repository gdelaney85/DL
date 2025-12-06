using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D3B RID: 3387
public class UpgradeStatController : MonoBehaviour
{
	// Token: 0x06006487 RID: 25735 RVA: 0x001D8DA0 File Offset: 0x001D6FA0
	public void SetInfo(int aDragonId)
	{
		this.dragonID = aDragonId;
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(this.dragonID);
		this.baseStat = (int)dragonOwnedById.GetMaxStat(this.statType);
		this.baseStatLabel.SetText(PrototypeHelper.FormatValueWithPoints(this.baseStat), false);
		if (this._ed == null)
		{
			this._ed = new EventDelegate(delegate()
			{
				this.VanishUpgradeLabel();
			});
		}
		this.SetButtonAndAmountInfo();
	}

	// Token: 0x06006488 RID: 25736 RVA: 0x001D8E18 File Offset: 0x001D7018
	public void SetButtonAndAmountInfo()
	{
		int num = 1;
		int num2 = 1;
		this.upgradeButton.isEnabled = UserState.Instance.CanStatBeImproved(this.dragonID, this.statType);
		this.amountUpgrade.SetText(num.ToString(), false);
		this.maxUpgrade.SetText(num2.ToString(), false);
	}

	// Token: 0x06006489 RID: 25737 RVA: 0x001D8E70 File Offset: 0x001D7070
	public void Upgrade()
	{
		if (!UserState.Instance.BuyDragonUpgrade(this.dragonID))
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(this.dragonID);
			if (dragonOwnedById != null)
			{
				int boostLevel = dragonOwnedById.BoostLevel;
				ResourceData resourceCostForStat = UserState.Instance.GetResourceCostForStat(boostLevel);
				NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS, OfferData.TransactionType.BOOST_STATS, resourceCostForStat.Value);
			}
		}
		else
		{
			TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
			MasterAudio.PlaySoundAndForget("EFBuyCoins", 1f, null, 0f, null);
			NodemapScenesController.Instance.DragonUpgradeScreenUI.SetButtonAndUpgradeInfoToStats();
		}
	}

	// Token: 0x0600648A RID: 25738 RVA: 0x001D8F10 File Offset: 0x001D7110
	private void SetState(UpgradeStatController.StateLabel state)
	{
		UpgradeStatController.StateLabel stateLabel = this.statLabelState;
		this.statLabelState = state;
		switch (this.statLabelState)
		{
		case UpgradeStatController.StateLabel.OUT:
			this.baseStatLabel.GetComponent<TweenScale>().PlayForward();
			this.numCountController.Init(this.baseStat, (int)UserState.Instance.GetDragonOwnedById(this.dragonID).GetMaxStat(this.statType), delegate()
			{
				this.SetState(UpgradeStatController.StateLabel.FINISHED);
			});
			break;
		case UpgradeStatController.StateLabel.IN:
			if (this.upgradeStatLabel.alpha == 0f || stateLabel == UpgradeStatController.StateLabel.FINISHED)
			{
				this.FadeInLabel();
			}
			this.scaleLabel.GetComponent<TweenScale>().ResetToBeginning();
			this.scaleLabel.GetComponent<TweenScale>().PlayForward();
			this.SetButtonAndAmountInfo();
			this.passedTime = 0f;
			this.SetState(UpgradeStatController.StateLabel.WAITING);
			break;
		case UpgradeStatController.StateLabel.FINISHED:
			this.baseStatLabel.GetComponent<TweenScale>().ResetToBeginning();
			this.SetInfo(this.dragonID);
			this.FadeOutLabel();
			break;
		}
	}

	// Token: 0x0600648B RID: 25739 RVA: 0x001D9028 File Offset: 0x001D7228
	public void SetUpgradeLabel(float upgradeBought)
	{
		this.upgradeStatLabel.SetText("+" + PrototypeHelper.FormatValueWithPoints((int)(upgradeBought - (float)this.baseStat)), false);
		this.SetState(UpgradeStatController.StateLabel.IN);
	}

	// Token: 0x0600648C RID: 25740 RVA: 0x001D9064 File Offset: 0x001D7264
	public void Reset()
	{
		this.SetState(UpgradeStatController.StateLabel.FINISHED);
	}

	// Token: 0x0600648D RID: 25741 RVA: 0x001D9070 File Offset: 0x001D7270
	private void FadeInLabel()
	{
		this.upgradeStatLabel.alpha = 0f;
		this._twa = TweenAlpha.Begin(this.upgradeStatLabel.gameObject, 0.3f, 1f);
		this._twa.from = 0f;
	}

	// Token: 0x0600648E RID: 25742 RVA: 0x001D90C0 File Offset: 0x001D72C0
	private void FadeOutLabel()
	{
		if (this._twa != null)
		{
			this._twa.PlayReverse();
		}
	}

	// Token: 0x0600648F RID: 25743 RVA: 0x001D90E0 File Offset: 0x001D72E0
	private void Update()
	{
		if (this.statLabelState == UpgradeStatController.StateLabel.WAITING)
		{
			this.passedTime += Time.deltaTime;
			if (this.passedTime >= this.waitTime)
			{
				this.SetState(UpgradeStatController.StateLabel.OUT);
			}
		}
	}

	// Token: 0x06006490 RID: 25744 RVA: 0x001D9124 File Offset: 0x001D7324
	private void VanishUpgradeLabel()
	{
		this._twa.PlayReverse();
	}

	// Token: 0x06006491 RID: 25745 RVA: 0x001D9134 File Offset: 0x001D7334
	private float GetUpgradestat(STATS_DRAGON stat)
	{
		if (stat == STATS_DRAGON.HEALTH)
		{
			return GameData.Instance.GetDragonById(this.dragonID).UpgradeStats.Health;
		}
		if (stat != STATS_DRAGON.ATTACK_DMG)
		{
			return 0f;
		}
		return GameData.Instance.GetDragonById(this.dragonID).UpgradeStats.AttackDMG;
	}

	// Token: 0x04005646 RID: 22086
	public STATS_DRAGON statType;

	// Token: 0x04005647 RID: 22087
	public UILabel baseStatLabel;

	// Token: 0x04005648 RID: 22088
	public CountController numCountController;

	// Token: 0x04005649 RID: 22089
	public UILabel upgradeStatLabel;

	// Token: 0x0400564A RID: 22090
	public UIButton upgradeButton;

	// Token: 0x0400564B RID: 22091
	public UISprite crossButton;

	// Token: 0x0400564C RID: 22092
	public UILabel costUpgrade;

	// Token: 0x0400564D RID: 22093
	public UILabel amountUpgrade;

	// Token: 0x0400564E RID: 22094
	public UILabel maxUpgrade;

	// Token: 0x0400564F RID: 22095
	public GameObject scaleLabel;

	// Token: 0x04005650 RID: 22096
	private int dragonID;

	// Token: 0x04005651 RID: 22097
	private int baseStat;

	// Token: 0x04005652 RID: 22098
	private EventDelegate _ed;

	// Token: 0x04005653 RID: 22099
	private TweenAlpha _twa;

	// Token: 0x04005654 RID: 22100
	public float timeAlpha = 0.3f;

	// Token: 0x04005655 RID: 22101
	public float heightPosition = 35f;

	// Token: 0x04005656 RID: 22102
	public float timePosition = 0.4f;

	// Token: 0x04005657 RID: 22103
	private UpgradeStatController.StateLabel statLabelState;

	// Token: 0x04005658 RID: 22104
	public float waitTime = 4.5f;

	// Token: 0x04005659 RID: 22105
	private float passedTime;

	// Token: 0x02000D3C RID: 3388
	public enum StateLabel
	{
		// Token: 0x0400565B RID: 22107
		OUT,
		// Token: 0x0400565C RID: 22108
		IN,
		// Token: 0x0400565D RID: 22109
		WAITING,
		// Token: 0x0400565E RID: 22110
		FINISHED
	}
}
