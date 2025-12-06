using System;
using UnityEngine;

// Token: 0x02000D9B RID: 3483
public class TutorialStepTapSkip : TutorialStep
{
	// Token: 0x060068A9 RID: 26793 RVA: 0x001EA3B8 File Offset: 0x001E85B8
	public TutorialStepTapSkip(TutorialStepData step) : base(step)
	{
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(new char[]
			{
				','
			});
			this._levelToTriggered = array[0].ToInt(0);
			this._minLevelDragonCap = array[0].ToInt(0);
			this._typeTutorial = (TutorialManager.TypeTutorial)((int)Enum.Parse(typeof(TutorialManager.TypeTutorial), array[1]));
			if (array.Length > 2)
			{
				this._alternativeTutorialBuyDragonStep = array[2].ToInt(0);
				this._tutorialWaitInStep = array[2].ToInt(0);
			}
		}
	}

	// Token: 0x060068AA RID: 26794 RVA: 0x001EA46C File Offset: 0x001E866C
	public override void OnBegin()
	{
		if (this.TriggerByUnlockPremiumEpisode(this._stepData.TypeTutorial) || this.TriggerByChangeEpisode(this._stepData.TypeTutorial) || this.TriggerByEvolve(this._stepData.TypeTutorial))
		{
			ServiceLocator.Instance.AllowSync(false);
		}
		if (this._stepData.TypeTutorial == TutorialManager.Tutorials.DRAGON_BUY && !UnityEngine.Object.FindObjectOfType<GUIUnlockEPISODE>() && this._stepData.TutorialId == this._stepData.RootTutorial)
		{
			TutorialManager.Instance.InitTutorial(this._alternativeTutorialBuyDragonStep, this._callbackEndTutorialEvent);
			return;
		}
		this._tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		this._tutorialScreen.ReloadInfoScene(this._stepData, false, this.SwitchInfoMentor(), this._stepData.NameElementToPoint, this._stepData.AppearMentor, 1f, true, null);
	}

	// Token: 0x060068AB RID: 26795 RVA: 0x001EA560 File Offset: 0x001E8760
	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		bool flag = this.TriggerByBooster(typeTutorial) || this.TriggerByFirstSession(typeTutorial) || this.TriggerByDragonUpdate(typeTutorial) || this.TriggerByBuyDragon(typeTutorial) || this.TriggerByChangeDragonToEarth(typeTutorial) || this.TriggerByChangeDragonToFire(typeTutorial) || this.TriggerByChangeDragonToEarthSecond(typeTutorial) || this.TriggerByChangeDragonToFireSecond(typeTutorial) || this.TriggerByFastTrackInGame(typeTutorial) || this.TriggerByUnlockPremiumEpisode(typeTutorial) || this.TriggerByEvolve(typeTutorial);
		bool flag2 = typeTutorial == this._stepData.TypeTutorial;
		bool flag3 = !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL);
		return flag && flag2 && flag3;
	}

	// Token: 0x060068AC RID: 26796 RVA: 0x001EA620 File Offset: 0x001E8820
	private bool TriggerByEvolve(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.EVOLVE && UserState.Instance.CheckDragonFirstDragonCap(this._minLevelDragonCap, SharedDataDragon.Instance.dragonToUpgrade);
	}

	// Token: 0x060068AD RID: 26797 RVA: 0x001EA648 File Offset: 0x001E8848
	private bool TriggerByRecommended(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.RECOMMENDED_LIFE;
	}

	// Token: 0x060068AE RID: 26798 RVA: 0x001EA650 File Offset: 0x001E8850
	private bool TriggerByBooster(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.BOOSTER_CHEST;
	}

	// Token: 0x060068AF RID: 26799 RVA: 0x001EA658 File Offset: 0x001E8858
	private bool TriggerByFirstSession(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.FIRST_SESSION;
	}

	// Token: 0x060068B0 RID: 26800 RVA: 0x001EA660 File Offset: 0x001E8860
	private bool TriggerByDragonUpdate(TutorialManager.Tutorials typeTutorial)
	{
		return this.IsTutorialUpgrade(typeTutorial) && this.IsCorrectLevelUpgrade() && this.IsDragonRequirementLow();
	}

	// Token: 0x060068B1 RID: 26801 RVA: 0x001EA698 File Offset: 0x001E8898
	private bool TriggerByFastTrackInGame(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.FAST_TRACK_INGAME;
	}

	// Token: 0x060068B2 RID: 26802 RVA: 0x001EA6A0 File Offset: 0x001E88A0
	private bool TriggerByUnlockPremiumEpisode(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.UNLOCK_PREMIUM_EPISODE;
	}

	// Token: 0x060068B3 RID: 26803 RVA: 0x001EA6A8 File Offset: 0x001E88A8
	private bool TriggerByChangeEpisode(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.CHANGE_EPISODE;
	}

	// Token: 0x060068B4 RID: 26804 RVA: 0x001EA6B0 File Offset: 0x001E88B0
	private bool IsTutorialUpgrade(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.DRAGON_UPGRADE;
	}

	// Token: 0x060068B5 RID: 26805 RVA: 0x001EA6B8 File Offset: 0x001E88B8
	private bool IsCorrectLevelUpgrade()
	{
		return this._levelToTriggered == TutorialManager.Instance.NodeOpened && this._levelToTriggered == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value);
	}

	// Token: 0x060068B6 RID: 26806 RVA: 0x001EA70C File Offset: 0x001E890C
	private bool IsDragonRequirementLow()
	{
		return TutorialManager.Instance.NodeOpened > 0 && GameData.Instance.GetLevelById(TutorialManager.Instance.NodeOpened) != null && !PrototypeHelper.DoesDragonComplishRequirement(UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID), GameData.Instance.GetLevelById(TutorialManager.Instance.NodeOpened).DragonRequirements);
	}

	// Token: 0x060068B7 RID: 26807 RVA: 0x001EA77C File Offset: 0x001E897C
	private bool TriggerByBuyDragon(TutorialManager.Tutorials typeTutorial)
	{
		if (typeTutorial != TutorialManager.Tutorials.DRAGON_BUY)
		{
			return false;
		}
		GUIUnlockEPISODE guiunlockEPISODE = UnityEngine.Object.FindObjectOfType<GUIUnlockEPISODE>();
		bool flag = guiunlockEPISODE && guiunlockEPISODE.GetCurrentCampaign().DragonUnlocked == 1;
		return this._levelToTriggered == UserState.Instance.EpisodeMaxLevelReached || flag;
	}

	// Token: 0x060068B8 RID: 26808 RVA: 0x001EA7D4 File Offset: 0x001E89D4
	private bool TriggerByChangeDragonToEarth(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH && this._levelToTriggered == UserState.Instance.EpisodeMaxLevelReached && GameController.instance != null;
	}

	// Token: 0x060068B9 RID: 26809 RVA: 0x001EA804 File Offset: 0x001E8A04
	private bool TriggerByChangeDragonToFire(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE && this._levelToTriggered == UserState.Instance.EpisodeMaxLevelReached && GameController.instance != null;
	}

	// Token: 0x060068BA RID: 26810 RVA: 0x001EA834 File Offset: 0x001E8A34
	private bool TriggerByChangeDragonToFireSecond(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE_SECOND && this._levelToTriggered == UserState.Instance.EpisodeMaxLevelReached && GameController.instance != null;
	}

	// Token: 0x060068BB RID: 26811 RVA: 0x001EA864 File Offset: 0x001E8A64
	private bool TriggerByChangeDragonToEarthSecond(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND && this._levelToTriggered == UserState.Instance.EpisodeMaxLevelReached && GameController.instance != null;
	}

	// Token: 0x060068BC RID: 26812 RVA: 0x001EA894 File Offset: 0x001E8A94
	public override bool CanSkipTutorial()
	{
		return this.CheckSkipTutorialFirstSession() || this.CheckSkipTutorialEvolve();
	}

	// Token: 0x060068BD RID: 26813 RVA: 0x001EA8AC File Offset: 0x001E8AAC
	private bool CheckSkipTutorialEvolve()
	{
		return this._stepData.TypeTutorial == TutorialManager.Tutorials.EVOLVE && this._stepData.RootTutorial == this._stepData.TutorialId && UserState.Instance.SkipDragonEvolve(this._minLevelDragonCap);
	}

	// Token: 0x060068BE RID: 26814 RVA: 0x001EA8FC File Offset: 0x001E8AFC
	private bool CheckSkipTutorialFirstSession()
	{
		return this._stepData.TypeTutorial == TutorialManager.Tutorials.FIRST_SESSION && this._stepData.RootTutorial == this._stepData.TutorialId && GameData.Instance.GetGlobalByKey("first_level_tutorial", "0").Value.ToInt(0) < UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial", "0").Value);
	}

	// Token: 0x060068BF RID: 26815 RVA: 0x001EA980 File Offset: 0x001E8B80
	public override void OnThrowEvent()
	{
		if ((this._stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH || this._stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND) && this._tutorialWaitInStep == this._stepData.TutorialId)
		{
			this.OnFinishStep();
		}
		else
		{
			this.OnEnd();
		}
	}

	// Token: 0x060068C0 RID: 26816 RVA: 0x001EA9D8 File Offset: 0x001E8BD8
	private void OnFinishStep()
	{
		this._tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(false);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._ignoreMovement = false;
		this._tutorialScreen = null;
	}

	// Token: 0x060068C1 RID: 26817 RVA: 0x001EAA38 File Offset: 0x001E8C38
	public override void OnLevelCompleteEvent()
	{
		this.OnEnd();
	}

	// Token: 0x060068C2 RID: 26818 RVA: 0x001EAA40 File Offset: 0x001E8C40
	public override void OnEnd()
	{
		if (this._stepData.TypeTutorial == TutorialManager.Tutorials.RECOMMENDED_LIFE)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetCollisionController().InfiniteInmune(false);
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInputInAction = false;
			GameController.instance.JoystickControllerRef.ActivateCurrentJoystick(false);
		}
		if (this._tutorialScreen)
		{
			this._tutorialScreen.RestorePreviousStateLayers();
			TutorialManager.Instance.DestroyTutorialScreen(true);
			ProxyPadController.Instance.PadNavigation.UnlockPress();
			ProxyPadController.Instance.PadNavigation.UnlockMovement();
		}
		base.finish();
		TutorialManager.Instance.InitTutorial(this._stepData.NextStepId, this._callbackEndTutorialEvent);
	}

	// Token: 0x060068C3 RID: 26819 RVA: 0x001EAB0C File Offset: 0x001E8D0C
	protected string SwitchInfoMentor()
	{
		string text = ServiceLocator.Instance.LocalizationManager.GetWord(this._stepData.TextInfo, null);
		string newValue = string.Empty;
		int tutorialId = this._stepData.TutorialId;
		switch (tutorialId)
		{
		case 35:
		case 38:
		case 39:
		case 40:
			break;
		default:
			switch (tutorialId)
			{
			case 76:
			case 78:
				break;
			default:
				switch (tutorialId)
				{
				case 70:
					break;
				default:
					switch (tutorialId)
					{
					case 1:
					case 3:
					{
						newValue = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).Name, null);
						int dragonLevel = UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID);
						text = text.Replace("{0}", newValue);
						return text.Replace("{1}", dragonLevel.ToString());
					}
					default:
						switch (tutorialId)
						{
						case 88:
							break;
						default:
							switch (tutorialId)
							{
							case 95:
							case 97:
								goto IL_1E2;
							default:
								if (tutorialId == 14)
								{
									goto IL_215;
								}
								if (tutorialId == 22)
								{
									double num = 0.0;
									string text2 = PrototypeHelper.FormatTimeHourMinSec((float)num);
									string[] array = text2.Split(new char[]
									{
										':'
									});
									return text.Replace("@", array[0].ToInt(0).ToString());
								}
								if (tutorialId != 51 && tutorialId != 57)
								{
									return text;
								}
								goto IL_1A6;
							}
							break;
						case 90:
							goto IL_215;
						}
						break;
					}
					break;
				case 73:
					TutorialManager.Instance.CreateScreenBlocked();
					return text;
				}
				if (TutorialManager.Instance.skipTutorialChangeDragon)
				{
					text = text + "\n" + ServiceLocator.Instance.LocalizationManager.GetWord("tid_tutorial_wall", null);
				}
				else
				{
					text = text + "\n" + ServiceLocator.Instance.LocalizationManager.GetWord("tid_tutorial_climb_equip", null);
					newValue = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(1).Name, null);
					text = text.Replace("{0}", newValue);
				}
				return text;
			case 81:
				goto IL_215;
			}
			IL_1E2:
			newValue = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(0).Name, null);
			return text.Replace("{0}", newValue);
			IL_215:
			newValue = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(1).Name, null);
			return text.Replace("{0}", newValue);
		}
		IL_1A6:
		newValue = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).Name, null);
		text = text.Replace("{0}", newValue);
		return text;
	}

	// Token: 0x040059A3 RID: 22947
	private int _alternativeTutorialBuyDragonStep = -1;

	// Token: 0x040059A4 RID: 22948
	private int _tutorialWaitInStep = -1;

	// Token: 0x040059A5 RID: 22949
	private int _minLevelDragonCap = 5;
}
