using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A8D RID: 2701
public class GUIUnlockEPISODE : MonoBehaviour
{
	// Token: 0x06004FDB RID: 20443 RVA: 0x0016B15C File Offset: 0x0016935C
	private void Start()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.Exit), false);
		}
		this._cpd = GameData.Instance.GetCampaign(UserState.Instance.CampaignComplete.CampaignId);
		UserState.Instance.CampaignComplete.Process();
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE && this._cpd.Order == 0)
		{
			this.SendFunnel();
		}
		this.WhiteFlare.gameObject.SetActive(true);
		this.CardTexture.transform.localScale = Vector3.zero;
		this.CardTexture2.transform.localScale = Vector3.zero;
		this.ChapterEndedLabel.SetKey("tid_episode_chapter_completed", false, new string[]
		{
			this._cpd.Name
		});
		UnityEngine.Object.Instantiate(Resources.Load("PFX_GiftControllerConstantStars"), this.ParticlesSpawn.transform.position, Quaternion.identity);
		base.StartCoroutine(this.WaitAndDoAction(0.5f, delegate
		{
			this.ChapterEndedLabel.gameObject.SetActive(true);
			this.ChapterEndedLabel.transform.localScale = Vector3.one * 10f;
			TweenScale.Begin(this.ChapterEndedLabel.gameObject, 0.3f, Vector3.one * 1.7f).method = UITweener.Method.EaseInOut;
			this.DoAction();
		}));
		MasterAudio.PlaySoundAndForget("EpisodeComplete", 1f, null, 0f, null);
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
		MasterAudio.StartPlaylist("UnlockEpisodePlaylist");
		ProxyPadController.Instance.PadNavigation.LooseFocus();
		ProxyPadController.Instance.PadNavigation.DisableFocus();
	}

	// Token: 0x06004FDC RID: 20444 RVA: 0x0016B2E4 File Offset: 0x001694E4
	private void SendFunnel()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventUnlockEpisode);
	}

	// Token: 0x06004FDD RID: 20445 RVA: 0x0016B2F8 File Offset: 0x001694F8
	public void DoAction()
	{
		if (this._waitingEffect)
		{
			return;
		}
		if (this._step == GUIUnlockEPISODE.GiftsStep.Preparation)
		{
			base.StartCoroutine(this.WaitAndDoAction(1.5f, delegate
			{
				this._step = GUIUnlockEPISODE.GiftsStep.TitleUp;
				this.DoAction();
			}));
		}
		if (this._step == GUIUnlockEPISODE.GiftsStep.TitleUp)
		{
			iTween.MoveTo(this.ChapterEndedLabel.gameObject, iTween.Hash(new object[]
			{
				"position",
				this.TitleDest.transform.position,
				"time",
				0.75f,
				"easetype",
				"easeOutCubic"
			}));
			TweenScale.Begin(this.ChapterEndedLabel.gameObject, 0.75f, Vector3.one).method = UITweener.Method.EaseOut;
			base.StartCoroutine(this.WaitAndDoAction(0.5f, delegate
			{
				this._step = GUIUnlockEPISODE.GiftsStep.RewardIn;
				this.DoAction();
			}));
		}
		if (this._step == GUIUnlockEPISODE.GiftsStep.RewardIn)
		{
			this._reward = (UnityEngine.Object.Instantiate(Resources.Load(GameResourcesManager.GetGachaPrefab(this._cpd.Reward.TypeResource, 0)), this.RewardSpawn.position, this.RewardSpawn.rotation) as GameObject);
			this._reward.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel3"));
			UnityEngine.Object.Instantiate(Resources.Load("PFX_Stars"), this.RewardSpawn.position - Vector3.forward, Quaternion.identity);
			GiftAppearEffect giftAppearEffect = this._reward.AddComponent<GiftAppearEffect>();
			this.WhiteFlare.Show(0.15f);
			giftAppearEffect.OnFinishAction = delegate()
			{
				this.ExplanationLabel.gameObject.SetActive(true);
				this.ExplanationLabel.SetKey("tid_have_won", false);
				this.RewardRecievedLabel.gameObject.SetActive(true);
				this.RewardRecievedLabel.SetText(PrototypeHelper.FormatValueWithPoints(this._cpd.Reward.Value), false);
				this._waitingEffect = false;
				this._step = GUIUnlockEPISODE.GiftsStep.RewardOut;
				MasterAudio.PlaySoundAndForget("EpisodeReward", 1f, null, 0f, null);
				base.StartCoroutine(this.WaitAndDoAction(1f, delegate
				{
					this.DoAction();
				}));
			};
			this._waitingEffect = true;
		}
		else if (this._step == GUIUnlockEPISODE.GiftsStep.RewardOut)
		{
			this.ExplanationLabel.gameObject.SetActive(false);
			iTween.MoveTo(this.RewardRecievedLabel.gameObject, iTween.Hash(new object[]
			{
				"position",
				this.RewardRecievedPivot.transform,
				"time",
				1f,
				"easetype",
				"easeOutCubic"
			}));
			UnityEngine.Object.Destroy(this._reward.GetComponent<GiftAppearEffect>());
			PlaceEpisodeRewardEffect placeEpisodeRewardEffect = this._reward.AddComponent<PlaceEpisodeRewardEffect>();
			placeEpisodeRewardEffect.Init(this.RewardDest, 1f, 10);
			placeEpisodeRewardEffect.OnFinishAction = delegate()
			{
				this._waitingEffect = false;
				iTween.MoveBy(this._reward, iTween.Hash(new object[]
				{
					"amount",
					Vector3.up * 0.05f,
					"time",
					2f,
					"easetype",
					"easeInOutQuad",
					"looptype",
					"pingpong"
				}));
				this._step = GUIUnlockEPISODE.GiftsStep.CardIn;
				base.StartCoroutine(this.WaitAndDoAction(0.5f, delegate
				{
					this.DoAction();
				}));
			};
			this._waitingEffect = true;
		}
		else if (this._step == GUIUnlockEPISODE.GiftsStep.RewardExtraIn)
		{
			this._extraReward = (UnityEngine.Object.Instantiate(Resources.Load(GameResourcesManager.GetGachaPrefab(this._cpd.ExtraReward.TypeResource, 0)), this.RewardSpawn.position - Vector3.up * 0.1f, this.RewardSpawn.rotation) as GameObject);
			this._extraReward.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel3"));
			UnityEngine.Object.Instantiate(Resources.Load("PFX_Stars"), this.RewardSpawn.position - Vector3.forward, Quaternion.identity);
			GiftAppearEffect giftAppearEffect2 = this._extraReward.AddComponent<GiftAppearEffect>();
			giftAppearEffect2.DefaultScale *= 0.75f;
			this.WhiteFlare.Show(0.15f);
			giftAppearEffect2.OnFinishAction = delegate()
			{
				this.ExplanationLabel.gameObject.SetActive(true);
				this.ExplanationLabel.SetKey("tid_have_won", false);
				this.ExtraRewardRecievedLabel.gameObject.SetActive(true);
				this.ExtraRewardRecievedLabel.SetText(PrototypeHelper.FormatValueWithPoints(this._cpd.ExtraReward.Value), false);
				this._waitingEffect = false;
				this._step = GUIUnlockEPISODE.GiftsStep.RewardExtraOut;
				MasterAudio.PlaySoundAndForget("EpisodeReward", 1f, null, 0f, null);
				base.StartCoroutine(this.WaitAndDoAction(1f, delegate
				{
					this.DoAction();
				}));
			};
			this._waitingEffect = true;
		}
		else if (this._step == GUIUnlockEPISODE.GiftsStep.RewardExtraOut)
		{
			if (this._cpd.DragonUnlocked == -1)
			{
				iTween.MoveBy(this._extraReward, iTween.Hash(new object[]
				{
					"amount",
					Vector3.up * 0.05f,
					"time",
					2f,
					"easetype",
					"easeInOutQuad",
					"looptype",
					"pingpong"
				}));
				UnityEngine.Object.Destroy(this._extraReward.GetComponent<GiftAppearEffect>());
				this._waitingEffect = false;
				this._step = GUIUnlockEPISODE.GiftsStep.Done;
				this.ShowFinalButtons(1.5f);
				this.DoAction();
			}
			else
			{
				this.RewardRecievedLabel.gameObject.SetActive(false);
				iTween.MoveTo(this._reward.gameObject, iTween.Hash(new object[]
				{
					"position",
					this.ExtraRewardDest.transform,
					"time",
					1f,
					"easetype",
					"easeOutCubic"
				}));
				this.ExplanationLabel.gameObject.SetActive(false);
				iTween.MoveTo(this.ExtraRewardRecievedLabel.gameObject, iTween.Hash(new object[]
				{
					"position",
					this.RewardRecievedPivot.transform,
					"time",
					1f,
					"easetype",
					"easeOutCubic"
				}));
				UnityEngine.Object.Destroy(this._extraReward.GetComponent<GiftAppearEffect>());
				PlaceEpisodeRewardEffect placeEpisodeRewardEffect2 = this._extraReward.AddComponent<PlaceEpisodeRewardEffect>();
				placeEpisodeRewardEffect2.Init(this.RewardDest, 1f, 10);
				placeEpisodeRewardEffect2.OnFinishAction = delegate()
				{
					this._waitingEffect = false;
					iTween.MoveBy(this._extraReward, iTween.Hash(new object[]
					{
						"amount",
						Vector3.up * 0.05f,
						"time",
						2f,
						"easetype",
						"easeInOutQuad",
						"looptype",
						"pingpong"
					}));
					this._step = GUIUnlockEPISODE.GiftsStep.DragonIn;
					base.StartCoroutine(this.WaitAndDoAction(0.5f, delegate
					{
						this.DoAction();
					}));
				};
				this._waitingEffect = true;
			}
		}
		else if (this._step == GUIUnlockEPISODE.GiftsStep.CardIn)
		{
			CampaignPhaseData campaignNext = GameData.Instance.GetCampaign(this._cpd.CampaingNext);
			string text = campaignNext.CardName;
			bool flag = false;
			if (NodeMapHelper.IsPremiumEpisodeLock(this._cpd.CampaingNext, UserState.Instance.GetCampaign(GAMEMODE.EPISODE, this._cpd.CampaingNext)))
			{
				text = NodeMapHelper.SetupPremiumEpisodeCardName(text);
				flag = true;
			}
			UILabel[] componentsInChildren = this.CardTexture.gameObject.GetComponentsInChildren<UILabel>();
			UILabel uilabel = null;
			bool flag2 = false;
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.SetActive(false);
			}
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				if (componentsInChildren[j].name.Contains("Premium") && flag && !flag2)
				{
					uilabel = componentsInChildren[j];
					flag2 = true;
				}
				else if (!flag2)
				{
					uilabel = componentsInChildren[j];
					flag2 = true;
				}
			}
			uilabel.gameObject.SetActive(campaignNext.IsAvailable);
			uilabel.SetKey(GameData.Instance.GetCampaign(this._cpd.CampaingNext).Name, true);
			this.CardTexture.GetComponent<CardAssetReferenceComponent>().SetupCardTexture(text, "card_little_coming_soon", true);
			this.ExplanationLabel.gameObject.SetActive(false);
			this.WhiteFlare.Show(0.15f);
			UnlockChapterCardEffect unlockChapterCardEffect = this.CardTexture.gameObject.AddComponent<UnlockChapterCardEffect>();
			unlockChapterCardEffect.InitCardIn(1f, 5);
			UnityEngine.Object.Instantiate(Resources.Load("PFX_Stars"), this.RewardSpawn.position - Vector3.forward, Quaternion.identity);
			unlockChapterCardEffect.OnCardInFinished = delegate()
			{
				this.ExplanationLabel.gameObject.SetActive(true);
				this.ExplanationLabel.SetKey("tid_have_unlocked_episode", false);
				this.ChapterUnlockedLabel.gameObject.SetActive(campaignNext.IsAvailable);
				this.ChapterUnlockedLabel.SetKey(GameData.Instance.GetCampaign(this._cpd.CampaingNext).Name, false);
				this._waitingEffect = false;
				this._step = GUIUnlockEPISODE.GiftsStep.CardOut;
				MasterAudio.PlaySoundAndForget("EpisodeReward", 1f, null, 0f, null);
				this.StartCoroutine(this.WaitAndDoAction(1f, delegate
				{
					this.DoAction();
				}));
			};
			this._waitingEffect = true;
		}
		else if (this._step == GUIUnlockEPISODE.GiftsStep.CardOut)
		{
			this.ExplanationLabel.gameObject.SetActive(false);
			iTween.MoveTo(this.ChapterUnlockedLabel.gameObject, iTween.Hash(new object[]
			{
				"position",
				this.ChapterUnlockedPivot.transform,
				"time",
				0.5f,
				"easetype",
				"easeOutQuad"
			}));
			UnlockChapterCardEffect component = this.CardTexture.gameObject.GetComponent<UnlockChapterCardEffect>();
			component.InitCardOut(0.5f, this.CardDest);
			component.OnCardOutFinished = delegate()
			{
				this._waitingEffect = false;
				if (this._cpd.GameModesToUnlock.Count == 0)
				{
					if (this._cpd.ExtraReward != null)
					{
						this._step = GUIUnlockEPISODE.GiftsStep.RewardExtraIn;
					}
					else if (this._cpd.DragonUnlocked != -1)
					{
						this._step = GUIUnlockEPISODE.GiftsStep.DragonIn;
					}
					else
					{
						this._step = GUIUnlockEPISODE.GiftsStep.Done;
						this.ShowFinalButtons(1.5f);
					}
				}
				else
				{
					this._step = GUIUnlockEPISODE.GiftsStep.Card2In;
				}
				iTween.MoveBy(this.CardTexture.gameObject, iTween.Hash(new object[]
				{
					"amount",
					Vector3.up * 0.05f,
					"time",
					2f,
					"easetype",
					"easeInOutQuad",
					"looptype",
					"pingpong"
				}));
				base.StartCoroutine(this.WaitAndDoAction(0.5f, delegate
				{
					this.DoAction();
				}));
			};
			this._waitingEffect = true;
		}
		else if (this._step == GUIUnlockEPISODE.GiftsStep.Card2In)
		{
			UnlockChapterCardEffect unlockChapterCardEffect2 = this.CardTexture.gameObject.AddComponent<UnlockChapterCardEffect>();
			unlockChapterCardEffect2.InitCardOut(1f, this.CardDest2);
			this.CardTexture2.GetComponent<CardAssetReferenceComponent>().SetupCardTexture(GameData.Instance.GetGameMode((GAMEMODE)((int)Enum.Parse(typeof(GAMEMODE), this._cpd.GameModesToUnlock[0]))).Card, "card_coming_soon", true);
			this.CardTexture2.gameObject.GetComponentInChildren<UILabel>().SetKey("tid_initScreen_title_" + this._cpd.GameModesToUnlock[0], true);
			this.ExplanationLabel.gameObject.SetActive(false);
			this.WhiteFlare.Show(0.15f);
			UnlockChapterCardEffect unlockChapterCardEffect3 = this.CardTexture2.gameObject.AddComponent<UnlockChapterCardEffect>();
			unlockChapterCardEffect3.InitCardIn(1f, 5);
			UnityEngine.Object.Instantiate(Resources.Load("PFX_Stars"), this.RewardSpawn.position - Vector3.forward, Quaternion.identity);
			unlockChapterCardEffect3.OnCardInFinished = delegate()
			{
				this.ExplanationLabel.gameObject.SetActive(true);
				this.ExplanationLabel.SetKey("tid_have_unlocked_episode", false);
				this.GameModeUnlockedLabel.gameObject.SetActive(true);
				this.GameModeUnlockedLabel.SetKey("tid_initScreen_title_" + this._cpd.GameModesToUnlock[0], true);
				this._waitingEffect = false;
				this._step = GUIUnlockEPISODE.GiftsStep.Card2Out;
				MasterAudio.PlaySoundAndForget("EpisodeReward", 1f, null, 0f, null);
				base.StartCoroutine(this.WaitAndDoAction(1f, delegate
				{
					this.DoAction();
				}));
			};
			this._waitingEffect = true;
		}
		else if (this._step == GUIUnlockEPISODE.GiftsStep.Card2Out)
		{
			this.ExplanationLabel.gameObject.SetActive(false);
			this.ChapterUnlockedLabel.gameObject.SetActive(false);
			iTween.MoveTo(this.GameModeUnlockedLabel.gameObject, iTween.Hash(new object[]
			{
				"position",
				this.ChapterUnlockedPivot.transform,
				"time",
				0.5f,
				"easetype",
				"easeOutQuad"
			}));
			UnlockChapterCardEffect component2 = this.CardTexture2.gameObject.GetComponent<UnlockChapterCardEffect>();
			component2.InitCardOut(0.5f, this.CardDest);
			component2.OnCardOutFinished = delegate()
			{
				this._waitingEffect = false;
				if (this._cpd.ExtraReward != null)
				{
					this._step = GUIUnlockEPISODE.GiftsStep.RewardExtraIn;
				}
				else if (this._cpd.DragonUnlocked != -1)
				{
					this._step = GUIUnlockEPISODE.GiftsStep.DragonIn;
				}
				else
				{
					this._step = GUIUnlockEPISODE.GiftsStep.Done;
					this.ShowFinalButtons(1.5f);
				}
				iTween.MoveBy(this.CardTexture2.gameObject, iTween.Hash(new object[]
				{
					"amount",
					Vector3.up * 0.05f,
					"time",
					2f,
					"easetype",
					"easeInOutQuad",
					"looptype",
					"pingpong"
				}));
				base.StartCoroutine(this.WaitAndDoAction(0.5f, delegate
				{
					this.DoAction();
				}));
			};
			this._waitingEffect = true;
		}
		else if (this._step == GUIUnlockEPISODE.GiftsStep.DragonIn)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn_small"), this.DragonSpawn.transform.position, Quaternion.LookRotation(Vector3.up)) as GameObject;
			gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2"));
			gameObject.transform.position -= Vector3.up * 0.5f;
			gameObject.transform.position -= Vector3.forward * 0.2f;
			UnityEngine.Object.Instantiate(Resources.Load("PFX_Stars"), this.RewardSpawn.position - Vector3.forward, Quaternion.identity);
			DragonData dragonById = GameData.Instance.GetDragonById(this._cpd.DragonUnlocked);
			GameObject gameObject2 = UnityEngine.Object.Instantiate(Resources.Load(dragonById.PrefabGUIName), this.DragonSpawn.transform.position, this.DragonSpawn.transform.rotation) as GameObject;
			gameObject2.transform.localScale = Vector3.zero;
			gameObject2.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel3"));
			iTween.ScaleTo(gameObject2, iTween.Hash(new object[]
			{
				"scale",
				this.DragonDest.localScale,
				"time",
				2f
			}));
			AnimatorTriggerEvent animatorTriggerEvent = gameObject2.AddComponent<AnimatorTriggerEvent>();
			animatorTriggerEvent.TriggerName = "LevelUp";
			this._step = GUIUnlockEPISODE.GiftsStep.Done;
			base.StartCoroutine(this.WaitAndDoAction(2f, delegate
			{
				MasterAudio.PlaySoundAndForget("EpisodeReward", 1f, null, 0f, null);
				this.ExplanationLabel.gameObject.SetActive(true);
				this.ExplanationLabel.SetKey("tid_have_unlocked_dragon", false);
			}));
			this.ShowFinalButtons(3f);
		}
	}

	// Token: 0x06004FDE RID: 20446 RVA: 0x0016BEB4 File Offset: 0x0016A0B4
	private void ShowFinalButtons(float time)
	{
		base.StartCoroutine(this.WaitAndDoAction(time, delegate
		{
			TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.DRAGON_BUY, null);
			this.BuyDragonButton.gameObject.SetActive(true);
			if (TutorialManager.Instance != null && !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
			{
				UIController.Instance.UnLockBackButton();
			}
			ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kRewardEndScreen);
		}));
	}

	// Token: 0x06004FDF RID: 20447 RVA: 0x0016BED0 File Offset: 0x0016A0D0
	public CampaignPhaseData GetCurrentCampaign()
	{
		return this._cpd;
	}

	// Token: 0x06004FE0 RID: 20448 RVA: 0x0016BED8 File Offset: 0x0016A0D8
	public void Exit()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ExitButton = true;
		bool asBool = GameData.Instance.GetGlobalByKey("tutorial_fast_track_direct_lobby", "0").AsBool;
		if (TutorialManager.Instance != null && (!TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL) || asBool))
		{
			if (TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.DRAGON_BUY) && asBool)
			{
				GameData.Instance.GameMode = GAMEMODE.NONE;
				TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
			}
			GameData.Instance.CurrentEpisodeId = string.Empty;
		}
		base.StartCoroutine(this.WaitAndDoAction(0.2f, delegate
		{
			ServiceLocator.Instance.LoadInitScreen(false);
		}));
	}

	// Token: 0x06004FE1 RID: 20449 RVA: 0x0016BFA0 File Offset: 0x0016A1A0
	private IEnumerator WaitAndDoAction(float seconds, Action action)
	{
		yield return new WaitForSeconds(seconds);
		action();
		yield break;
	}

	// Token: 0x04003F8C RID: 16268
	private const int firstEpisodeOrder = 0;

	// Token: 0x04003F8D RID: 16269
	public Transform RewardSpawn;

	// Token: 0x04003F8E RID: 16270
	public UITexture CardTexture;

	// Token: 0x04003F8F RID: 16271
	public UITexture CardTexture2;

	// Token: 0x04003F90 RID: 16272
	public Transform DragonSpawn;

	// Token: 0x04003F91 RID: 16273
	public Transform TitleDest;

	// Token: 0x04003F92 RID: 16274
	public Transform RewardDest;

	// Token: 0x04003F93 RID: 16275
	public Transform ExtraRewardDest;

	// Token: 0x04003F94 RID: 16276
	public Transform CardDest;

	// Token: 0x04003F95 RID: 16277
	public Transform CardDest2;

	// Token: 0x04003F96 RID: 16278
	public Transform DragonDest;

	// Token: 0x04003F97 RID: 16279
	public Transform ParticlesSpawn;

	// Token: 0x04003F98 RID: 16280
	public UILabel ChapterEndedLabel;

	// Token: 0x04003F99 RID: 16281
	public UILabel ExplanationLabel;

	// Token: 0x04003F9A RID: 16282
	public UILabel RewardRecievedLabel;

	// Token: 0x04003F9B RID: 16283
	public UILabel ExtraRewardRecievedLabel;

	// Token: 0x04003F9C RID: 16284
	public UILabel ChapterUnlockedLabel;

	// Token: 0x04003F9D RID: 16285
	public UILabel GameModeUnlockedLabel;

	// Token: 0x04003F9E RID: 16286
	public UIButton BuyDragonButton;

	// Token: 0x04003F9F RID: 16287
	public UIWidget RewardRecievedPivot;

	// Token: 0x04003FA0 RID: 16288
	public UIWidget ChapterUnlockedPivot;

	// Token: 0x04003FA1 RID: 16289
	public UIFlare WhiteFlare;

	// Token: 0x04003FA2 RID: 16290
	private CampaignPhaseData _cpd;

	// Token: 0x04003FA3 RID: 16291
	private GUIUnlockEPISODE.GiftsStep _step;

	// Token: 0x04003FA4 RID: 16292
	private bool _waitingEffect;

	// Token: 0x04003FA5 RID: 16293
	private GameObject _reward;

	// Token: 0x04003FA6 RID: 16294
	private GameObject _extraReward;

	// Token: 0x02000A8E RID: 2702
	private enum GiftsStep
	{
		// Token: 0x04003FA9 RID: 16297
		Preparation,
		// Token: 0x04003FAA RID: 16298
		TitleUp,
		// Token: 0x04003FAB RID: 16299
		HeaderUp,
		// Token: 0x04003FAC RID: 16300
		RewardIn,
		// Token: 0x04003FAD RID: 16301
		RewardOut,
		// Token: 0x04003FAE RID: 16302
		RewardExtraIn,
		// Token: 0x04003FAF RID: 16303
		RewardExtraOut,
		// Token: 0x04003FB0 RID: 16304
		CardIn,
		// Token: 0x04003FB1 RID: 16305
		CardOut,
		// Token: 0x04003FB2 RID: 16306
		Card2In,
		// Token: 0x04003FB3 RID: 16307
		Card2Out,
		// Token: 0x04003FB4 RID: 16308
		DragonIn,
		// Token: 0x04003FB5 RID: 16309
		Done
	}
}
