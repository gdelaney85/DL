using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D0E RID: 3342
public class PopUpEffectGacha : ScreenController
{
	// Token: 0x060062DA RID: 25306 RVA: 0x001CE2D4 File Offset: 0x001CC4D4
	private void Start()
	{
		this.SetGachaUI();
	}

	// Token: 0x060062DB RID: 25307 RVA: 0x001CE2DC File Offset: 0x001CC4DC
	public override bool CanBeClosed()
	{
		return this._canBeClosed;
	}

	// Token: 0x060062DC RID: 25308 RVA: 0x001CE2E4 File Offset: 0x001CC4E4
	public override void ReloadData()
	{
		base.ReloadData();
		this.SetGachaUI();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kGachaScreen);
	}

	// Token: 0x060062DD RID: 25309 RVA: 0x001CE314 File Offset: 0x001CC514
	public void ShowFreeGachaRewards()
	{
		if (this._fadeGUI)
		{
			return;
		}
		PopUpGachaRewardList popUpGachaRewardList = (PopUpGachaRewardList)UIController.Instance.Push(POPUP_TYPE.GACHA_REWARD_LIST, true);
		popUpGachaRewardList.SetRewardType();
	}

	// Token: 0x060062DE RID: 25310 RVA: 0x001CE348 File Offset: 0x001CC548
	public override void Show(bool show)
	{
		bool activeSelf = base.gameObject.activeSelf;
		base.Show(show);
		if (!activeSelf && base.gameObject.activeSelf)
		{
			base.StartCoroutine(this.EnableGatchaMusic());
		}
		else if (activeSelf && !base.gameObject.activeSelf)
		{
			this.DisableGatchaMusic();
		}
	}

	// Token: 0x060062DF RID: 25311 RVA: 0x001CE3AC File Offset: 0x001CC5AC
	private IEnumerator EnableGatchaMusic()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		yield return new WaitForSeconds(0.5f);
		MasterAudio.StopAllPlaylists();
		MasterAudio.StartPlaylist("GatchaPlaylist");
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
		yield break;
	}

	// Token: 0x060062E0 RID: 25312 RVA: 0x001CE3C0 File Offset: 0x001CC5C0
	private void DisableGatchaMusic()
	{
		MasterAudio.StopAllPlaylists();
		MasterAudio.StartPlaylist("NodeMapPlaylist");
	}

	// Token: 0x060062E1 RID: 25313 RVA: 0x001CE3D4 File Offset: 0x001CC5D4
	private bool FreeGachaAvailable()
	{
		return UserState.Instance.FreeGachaIsUnlocked && UserState.Instance.FreeGachaAvailable;
	}

	// Token: 0x060062E2 RID: 25314 RVA: 0x001CE3F4 File Offset: 0x001CC5F4
	private void SetGachaUI()
	{
		bool flag = this.FreeGachaAvailable();
		this.FreeWishButtonEnabled.SetActive(flag);
		this.FreeWishButtonDisabled.SetActive(!flag);
		this.LabelNextIn.SetActive(!flag);
		if (!flag)
		{
			this.LabelFreeCooldown.SetText(PrototypeHelper.FormatTimeHourMinSec(UserState.Instance.FreeGachaAvailableTimeLeft), false);
		}
		if (flag && !this.ParticleEnabledGacha.gameObject.activeSelf)
		{
			this.ParticleEnabledGacha.gameObject.SetActive(true);
			this.ParticleEnabledGacha.Play();
		}
		bool viralGachaAvailable = UserState.Instance.ViralGachaAvailable;
		bool flag2 = UserState.Instance.ViralGachaAvailableTimeLeft <= 0f;
		this.ViralFacebookButtonEnabled.SetActive(flag2 && !viralGachaAvailable);
		this.ViralFreeWishButtonEnabled.SetActive(viralGachaAvailable);
		this.ViralFreeWishButtonDisabled.SetActive(!flag2 && !viralGachaAvailable);
		this.ViralLabelNextIn.SetActive(!flag2 && !viralGachaAvailable);
		if (!flag2 && !viralGachaAvailable)
		{
			this.ViralLabelFreeCooldown.SetText(PrototypeHelper.FormatTimeHourMinSec(UserState.Instance.ViralGachaAvailableTimeLeft), false);
		}
		if (viralGachaAvailable && !this.ViralParticleEnabledGacha.gameObject.activeSelf)
		{
			this.ViralParticleEnabledGacha.gameObject.SetActive(true);
			this.ViralParticleEnabledGacha.Play();
		}
		bool isFacebookEnabled = ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled;
		this.ViralObject.SetActive(isFacebookEnabled && GameData.Instance.GetViralityGlobalByKey("enable_gift_for_invited_player", "false").AsBool);
		this.Grid.Reposition();
	}

	// Token: 0x060062E3 RID: 25315 RVA: 0x001CE5B0 File Offset: 0x001CC7B0
	public void LogAndInviteFacebook()
	{
		if (!ServiceLocator.Instance.HttpManager.FacebookIsConnected())
		{
			NodemapScenesController.Instance.commonElementsObj.settings.connectToFacebook(new Action(this.OnSuccesInvite));
		}
		else
		{
			NodemapScenesController.Instance.commonElementsObj.settings.InviteFriends("Gacha", new Action(this.SetGachaUI));
		}
	}

	// Token: 0x060062E4 RID: 25316 RVA: 0x001CE61C File Offset: 0x001CC81C
	private void OnSuccesInvite()
	{
		if (NodemapScenesController.Instance != null)
		{
			NodemapScenesController.Instance.commonElementsObj.settings.InviteFriends("Gacha", null);
		}
	}

	// Token: 0x060062E5 RID: 25317 RVA: 0x001CE654 File Offset: 0x001CC854
	public void ViralFreeWish()
	{
		if (!this._fadeGUI)
		{
			this.GachaGiveReward();
			this.SaveViralRewardToUserState();
		}
	}

	// Token: 0x060062E6 RID: 25318 RVA: 0x001CE670 File Offset: 0x001CC870
	private void SaveViralRewardToUserState()
	{
		UserState.Instance.UseViralGachaTries();
		EventTrackerHelper.GenerateGachaSession();
		this.NormalGachaUserState("SocialInvite", "SGacha", "SGacha");
	}

	// Token: 0x060062E7 RID: 25319 RVA: 0x001CE6A4 File Offset: 0x001CC8A4
	public void MakeOneFreeWish()
	{
		if (!this._fadeGUI)
		{
			this.GachaGiveReward();
			this.SaveRewardsToUserState();
		}
	}

	// Token: 0x060062E8 RID: 25320 RVA: 0x001CE6C0 File Offset: 0x001CC8C0
	private void SaveRewardsToUserState()
	{
		UserState.Instance.UseFreeSofGachaTries();
		EventTrackerHelper.GenerateGachaSession();
		this.NormalGachaUserState("Gacha", "FREE", "Gacha");
	}

	// Token: 0x060062E9 RID: 25321 RVA: 0x001CE6F4 File Offset: 0x001CC8F4
	private void GachaGiveReward()
	{
		if (!ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
		{
			ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		}
		this._canBeClosed = false;
		NodemapScenesController.Instance.commonElementsObj.updateGui = false;
		this.ParticleEnabledGacha.Stop();
		this.ParticleEnabledGacha.gameObject.SetActive(false);
		this.ViralParticleEnabledGacha.Stop();
		this.ViralParticleEnabledGacha.gameObject.SetActive(false);
		this._rewardIndex = 0;
		this._gachaList.Clear();
		this._gachaList = GameData.Instance.GetGachaReward();
		this.ActualAnimStep = PopUpEffectGacha.GachaSteps.GiftEffectsStart;
	}

	// Token: 0x060062EA RID: 25322 RVA: 0x001CE79C File Offset: 0x001CC99C
	public void DoubleGachaUserState()
	{
		this.SaveGachaUserState(this.eventCategory, this.eventSubcategory, this.eventType, true);
	}

	// Token: 0x060062EB RID: 25323 RVA: 0x001CE7B8 File Offset: 0x001CC9B8
	private void NormalGachaUserState(string category, string subcategory, string type)
	{
		this.eventCategory = category;
		this.eventSubcategory = subcategory;
		this.eventType = type;
		this.SaveGachaUserState(this.eventCategory, this.eventSubcategory, this.eventType, false);
	}

	// Token: 0x060062EC RID: 25324 RVA: 0x001CE7F4 File Offset: 0x001CC9F4
	private void SaveGachaUserState(string category, string subcategory, string type, bool doubled)
	{
		for (int i = 0; i < this._gachaList.Count; i++)
		{
			UserState.Instance.AddResource(this._gachaList[i].Reward, category, subcategory, false, false);
			EventTrackerHelper.Gacha(this._gachaList[i].Reward, type, NodemapScenesController.Instance.OpenGachaFrom, doubled);
		}
		UserState.Instance.SaveState(true);
	}

	// Token: 0x060062ED RID: 25325 RVA: 0x001CE86C File Offset: 0x001CCA6C
	private void GiftEffectsStart()
	{
		this._fadeGUI = true;
		NodemapScenesController.Instance.ShowTopBar(false);
		UIController.Instance.EnableBlockScreen(true, false);
		TweenAlpha tweenAlpha = TweenAlpha.Begin(this.ParentPanel.gameObject, 0.5f, 0f);
		tweenAlpha.ignoreTimeScale = true;
		this._time = 0f;
		this.ActualAnimStep = PopUpEffectGacha.GachaSteps.GiftEffectsUpdate;
	}

	// Token: 0x060062EE RID: 25326 RVA: 0x001CE8CC File Offset: 0x001CCACC
	private void GiftEffectsUpdate()
	{
		this._time += Time.deltaTime;
		if (this._time > 0.5f)
		{
			this.StartResourcesAnim();
			this._time = 0f;
			this.ActualAnimStep = PopUpEffectGacha.GachaSteps.CrystalEffect;
		}
	}

	// Token: 0x060062EF RID: 25327 RVA: 0x001CE914 File Offset: 0x001CCB14
	private void CrystalEffect()
	{
		this._time += Time.deltaTime;
		if (this._time > 1f)
		{
			this.ActualAnimStep = PopUpEffectGacha.GachaSteps.GivingRewardStart;
		}
	}

	// Token: 0x060062F0 RID: 25328 RVA: 0x001CE940 File Offset: 0x001CCB40
	private void GivingRewardStart()
	{
		if (this._rewardIndex < this._gachaList.Count)
		{
			this._time = 0f;
			this.ActualAnimStep = PopUpEffectGacha.GachaSteps.GivingRewardWait;
			this.SpawnNewResource();
		}
		else
		{
			this.ActualAnimStep = PopUpEffectGacha.GachaSteps.FinishClaim;
		}
	}

	// Token: 0x060062F1 RID: 25329 RVA: 0x001CE988 File Offset: 0x001CCB88
	private void SpawnNewResource()
	{
		if (this._gachaList[this._rewardIndex] != null)
		{
			this.PopupContinue.SpawnResources(this._gachaList[this._rewardIndex].Reward, this._rewardIndex, 0.5f);
		}
		this._rewardIndex++;
	}

	// Token: 0x060062F2 RID: 25330 RVA: 0x001CE9E8 File Offset: 0x001CCBE8
	public void ContinueShowingRewards()
	{
		this.ActualAnimStep = PopUpEffectGacha.GachaSteps.GivingRewardStart;
	}

	// Token: 0x060062F3 RID: 25331 RVA: 0x001CE9F4 File Offset: 0x001CCBF4
	public void FinishGivingGifts()
	{
		this.ActualAnimStep = PopUpEffectGacha.GachaSteps.Finish;
	}

	// Token: 0x060062F4 RID: 25332 RVA: 0x001CEA00 File Offset: 0x001CCC00
	private void FinishClaim()
	{
		this.PopupContinue.EnableButtons(false);
		this._canBeClosed = true;
		UIController.Instance.EnableBlockScreen(false, true);
		this.ActualAnimStep = PopUpEffectGacha.GachaSteps.None;
	}

	// Token: 0x060062F5 RID: 25333 RVA: 0x001CEA34 File Offset: 0x001CCC34
	private void Finish()
	{
		this.OnBack();
	}

	// Token: 0x060062F6 RID: 25334 RVA: 0x001CEA3C File Offset: 0x001CCC3C
	public void Update()
	{
		switch (this.ActualAnimStep)
		{
		case PopUpEffectGacha.GachaSteps.GiftEffectsStart:
			this.GiftEffectsStart();
			break;
		case PopUpEffectGacha.GachaSteps.GiftEffectsUpdate:
			this.GiftEffectsUpdate();
			break;
		case PopUpEffectGacha.GachaSteps.CrystalEffect:
			this.CrystalEffect();
			break;
		case PopUpEffectGacha.GachaSteps.GivingRewardStart:
			this.GivingRewardStart();
			break;
		case PopUpEffectGacha.GachaSteps.FinishClaim:
			this.FinishClaim();
			break;
		case PopUpEffectGacha.GachaSteps.Finish:
			this.Finish();
			break;
		}
		if (NodemapScenesController.Instance.commonElementsObj.updateGui)
		{
			this.SetGachaUI();
		}
	}

	// Token: 0x060062F7 RID: 25335 RVA: 0x001CEADC File Offset: 0x001CCCDC
	private void StartResourcesAnim()
	{
		if (NodemapScenesController.Instance.Gachascene != null)
		{
			NodemapScenesController.Instance.Gachascene.StartWellEffects();
		}
		this.PopupContinue.gameObject.SetActive(true);
		this.PopupContinue.StartGivingRewards();
	}

	// Token: 0x060062F8 RID: 25336 RVA: 0x001CEB2C File Offset: 0x001CCD2C
	private void ShowRadialRays(GachaRewardData gachaReward, Vector3 DestPos)
	{
		if (gachaReward.Premium)
		{
			this._rays = (UnityEngine.Object.Instantiate(Resources.Load("PFX_Radialrays_v2"), DestPos + Vector3.forward * 2f, Quaternion.identity) as GameObject);
			this._rays.transform.ChangeLayerAndChildrens(DLUIController.GUILayer5);
		}
	}

	// Token: 0x060062F9 RID: 25337 RVA: 0x001CEB90 File Offset: 0x001CCD90
	public override void OnBack()
	{
		if (this.PopupContinue.gameObject.activeSelf)
		{
			this.PopupContinue.ClosePopup();
			this.PopupContinue.gameObject.SetActive(false);
		}
		NodemapScenesController.Instance.commonElementsObj.updateGui = true;
		NodemapScenesController.Instance.Gachascene.StopWellEffects();
		this._fadeGUI = false;
		this.ParentPanel.alpha = 1f;
		NodemapScenesController.Instance.ShowTopBar(true);
		this.ActualAnimStep = PopUpEffectGacha.GachaSteps.None;
		NodemapScenesController.Instance.OnBack(null);
	}

	// Token: 0x04005465 RID: 21605
	private const float kTimeToStartEndAnimation = 0.5f;

	// Token: 0x04005466 RID: 21606
	private const float kTimeToWaitForFreeGacha = 1f;

	// Token: 0x04005467 RID: 21607
	private const float kTimeToGiveRewards = 0.5f;

	// Token: 0x04005468 RID: 21608
	public UIGrid Grid;

	// Token: 0x04005469 RID: 21609
	public GameObject ViralObject;

	// Token: 0x0400546A RID: 21610
	public UIPanel ParentPanel;

	// Token: 0x0400546B RID: 21611
	public GameObject FreeWishButtonEnabled;

	// Token: 0x0400546C RID: 21612
	public GameObject FreeWishButtonDisabled;

	// Token: 0x0400546D RID: 21613
	public GameObject LabelNextIn;

	// Token: 0x0400546E RID: 21614
	public UILabel LabelFreeCooldown;

	// Token: 0x0400546F RID: 21615
	public ParticleSystem ParticleEnabledGacha;

	// Token: 0x04005470 RID: 21616
	public ContainerGachaTouch PopupContinue;

	// Token: 0x04005471 RID: 21617
	public GameObject ViralFacebookButtonEnabled;

	// Token: 0x04005472 RID: 21618
	public GameObject ViralFreeWishButtonEnabled;

	// Token: 0x04005473 RID: 21619
	public GameObject ViralFreeWishButtonDisabled;

	// Token: 0x04005474 RID: 21620
	public GameObject ViralLabelNextIn;

	// Token: 0x04005475 RID: 21621
	public UILabel ViralLabelFreeCooldown;

	// Token: 0x04005476 RID: 21622
	public ParticleSystem ViralParticleEnabledGacha;

	// Token: 0x04005477 RID: 21623
	private PopUpEffectGacha.GachaSteps ActualAnimStep;

	// Token: 0x04005478 RID: 21624
	private float _time;

	// Token: 0x04005479 RID: 21625
	private int _rewardIndex;

	// Token: 0x0400547A RID: 21626
	private List<GachaRewardData> _gachaList = new List<GachaRewardData>();

	// Token: 0x0400547B RID: 21627
	private GameObject _rays;

	// Token: 0x0400547C RID: 21628
	private bool _fadeGUI;

	// Token: 0x0400547D RID: 21629
	private bool _canBeClosed = true;

	// Token: 0x0400547E RID: 21630
	private string eventCategory = string.Empty;

	// Token: 0x0400547F RID: 21631
	private string eventSubcategory = string.Empty;

	// Token: 0x04005480 RID: 21632
	private string eventType = string.Empty;

	// Token: 0x02000D0F RID: 3343
	public enum GachaSteps
	{
		// Token: 0x04005482 RID: 21634
		None,
		// Token: 0x04005483 RID: 21635
		GiftEffectsStart,
		// Token: 0x04005484 RID: 21636
		GiftEffectsUpdate,
		// Token: 0x04005485 RID: 21637
		CrystalEffect,
		// Token: 0x04005486 RID: 21638
		GivingRewardStart,
		// Token: 0x04005487 RID: 21639
		GivingRewardWait,
		// Token: 0x04005488 RID: 21640
		FinishClaim,
		// Token: 0x04005489 RID: 21641
		Finish
	}
}
