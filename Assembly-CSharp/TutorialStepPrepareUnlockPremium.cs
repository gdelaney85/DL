using System;
using UnityEngine;

// Token: 0x02000D85 RID: 3461
public class TutorialStepPrepareUnlockPremium : TutorialStep
{
	// Token: 0x0600683B RID: 26683 RVA: 0x001E8620 File Offset: 0x001E6820
	public TutorialStepPrepareUnlockPremium(TutorialStepData step) : base(step)
	{
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(new char[]
			{
				','
			});
			this._maxEpisodeByUnlock = array[0];
		}
	}

	// Token: 0x0600683C RID: 26684 RVA: 0x001E8674 File Offset: 0x001E6874
	public override void OnBegin()
	{
		CampaignPhaseData episodePremiumToUnlock = TutorialManager.Instance.GetEpisodePremiumToUnlock();
		string name = this._stepData.NameElementToPoint + episodePremiumToUnlock.Order;
		GameObject gameObject = GameObject.Find(name);
		if (gameObject != null)
		{
			UICenterOnChild componentInParentRecursive = PrototypeHelper.GetComponentInParentRecursive<UICenterOnChild>(gameObject.transform);
			if (componentInParentRecursive != null)
			{
				componentInParentRecursive.CenterOnDragonLandMenu(gameObject.transform, false);
			}
			this.OnEnd();
		}
		else
		{
			TutorialManager.Instance.CancelTutorial();
		}
	}

	// Token: 0x0600683D RID: 26685 RVA: 0x001E86F8 File Offset: 0x001E68F8
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		bool flag = typeTutorial == this._stepData.TypeTutorial;
		bool flag2 = !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL);
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(UserState.Instance.GetMaxAvailableCampaignIdForMode(GAMEMODE.EPISODE));
		CampaignPhaseData campaign2 = GameData.Instance.GetCampaign(this._maxEpisodeByUnlock);
		bool flag3 = campaign2 != null && campaign != null && campaign.Order <= campaign2.Order;
		return flag && flag2 && flag3;
	}

	// Token: 0x0600683E RID: 26686 RVA: 0x001E8780 File Offset: 0x001E6980
	public override bool CanSkipTutorial()
	{
		return this.CheckSkipTutorialUnlockPremium();
	}

	// Token: 0x0600683F RID: 26687 RVA: 0x001E8788 File Offset: 0x001E6988
	private bool CheckSkipTutorialUnlockPremium()
	{
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(UserState.Instance.GetMaxAvailableCampaignIdForMode(GAMEMODE.EPISODE));
		CampaignPhaseData campaign2 = GameData.Instance.GetCampaign(this._maxEpisodeByUnlock);
		return campaign != null && campaign2 != null && this._stepData != null && this._stepData.TypeTutorial == TutorialManager.Tutorials.UNLOCK_PREMIUM_EPISODE && this._stepData.RootTutorial == this._stepData.TutorialId && campaign2.Order < campaign.Order;
	}

	// Token: 0x06006840 RID: 26688 RVA: 0x001E8814 File Offset: 0x001E6A14
	public override void OnEnd()
	{
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}

	// Token: 0x04005994 RID: 22932
	private string _maxEpisodeByUnlock = "episode_5";
}
