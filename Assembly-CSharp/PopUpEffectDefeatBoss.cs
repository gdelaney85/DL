using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D0B RID: 3339
public class PopUpEffectDefeatBoss : ViewController
{
	// Token: 0x060062B9 RID: 25273 RVA: 0x001CD594 File Offset: 0x001CB794
	public static PopUpEffectDefeatBoss Create()
	{
		GameObject original = Resources.Load("Popups/PopupDefeatBoss") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectDefeatBoss component = gameObject.GetComponent<PopUpEffectDefeatBoss>();
		component.Init();
		return component;
	}

	// Token: 0x060062BA RID: 25274 RVA: 0x001CD5C8 File Offset: 0x001CB7C8
	public void Initialize(int levelID)
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventShowPopUpDefeatBoss);
		this._currentLevel = levelID;
		this._levelData = GameData.Instance.GetLevelById(this._currentLevel);
		this.SetupCrystalNumber();
		this.SetupFoundOrNotFoundCrystals();
		this.SetupTitle();
		this.SetupFoundOrNotFoundContainers();
		this.InstantiateBoss();
	}

	// Token: 0x060062BB RID: 25275 RVA: 0x001CD620 File Offset: 0x001CB820
	private void SetupCrystalNumber()
	{
		Dictionary<GameResourcesManager.ResourceType, int> allPickedSpawnResourcesByEpisode = UserState.Instance.GetAllPickedSpawnResourcesByEpisode();
		this._crystalsCollected = allPickedSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL];
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(GAMEMODE.EPISODE, this._levelData.CampaignId);
		if (campaign != null)
		{
			this._crystalsNeeded = campaign.DefeatBossCrystals;
		}
		this._crystalsRest = this._crystalsNeeded - this._crystalsCollected;
	}

	// Token: 0x060062BC RID: 25276 RVA: 0x001CD684 File Offset: 0x001CB884
	private void SetupFoundOrNotFoundCrystals()
	{
		this.ContainerFound.gameObject.SetActive(this.CanDefeatBoss());
		this.ContainerNotFound.gameObject.SetActive(!this.CanDefeatBoss());
	}

	// Token: 0x060062BD RID: 25277 RVA: 0x001CD6C0 File Offset: 0x001CB8C0
	private void SetupTitle()
	{
		if (this._currentLevel >= 0)
		{
			if (this._levelData != null)
			{
				this.levelTitleLabel.SetKey("tid_nodeinfo_level__title", false, new string[]
				{
					this._levelData.lvlworld.ToString(),
					this._levelData.NodeId.ToString(),
					this._levelData.Name
				});
			}
			this.labelInfoBasic.SetKey("tid_defeat_boss_popup_info_basic", false, new string[]
			{
				this._crystalsNeeded.ToString(),
				this._levelData.lvlworld.ToString()
			});
		}
	}

	// Token: 0x060062BE RID: 25278 RVA: 0x001CD770 File Offset: 0x001CB970
	private bool CanDefeatBoss()
	{
		return this._crystalsRest <= 0;
	}

	// Token: 0x060062BF RID: 25279 RVA: 0x001CD780 File Offset: 0x001CB980
	private void SetupFoundOrNotFoundContainers()
	{
		if (this.CanDefeatBoss())
		{
			this.ContainerFoundCrystalsLabel.SetKey("tid_powerup_remaining_uses", false, new string[]
			{
				this._crystalsNeeded.ToString(),
				this._crystalsNeeded.ToString()
			});
		}
		else
		{
			this.labelInfoLeft.SetKey("tid_defeat_boss_popup_info_crystals_rest", false, new string[]
			{
				this._crystalsRest.ToString()
			});
			this.ContainerNotFoundCrystalsLabel.SetKey("tid_powerup_remaining_uses", false, new string[]
			{
				this._crystalsCollected.ToString(),
				this._crystalsNeeded.ToString()
			});
		}
	}

	// Token: 0x060062C0 RID: 25280 RVA: 0x001CD828 File Offset: 0x001CBA28
	private void InstantiateBoss()
	{
		if (this._levelData == null || this._levelData.Elements3D.Count == 0)
		{
			return;
		}
		if (this.BossInstantiatePoint != null)
		{
			string text = this._levelData.Elements3D[0];
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			this.Instantiate3DBoss(this.BossInstantiatePoint.transform, text);
		}
	}

	// Token: 0x060062C1 RID: 25281 RVA: 0x001CD898 File Offset: 0x001CBA98
	private GameObject Instantiate3DBoss(Transform parentTransform, string prefabName)
	{
		prefabName = ResourcesFolderPathHelper.GetFullPath(prefabName, ResourcesFolderPathHelper.ENEMY);
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(prefabName)) as GameObject;
		if (gameObject != null)
		{
			gameObject.transform.parent = parentTransform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = new Vector3(150f, 150f, 150f);
			gameObject.transform.ChangeLayerAndChildrens(parentTransform.gameObject.layer);
		}
		return gameObject;
	}

	// Token: 0x060062C2 RID: 25282 RVA: 0x001CD934 File Offset: 0x001CBB34
	public void PlayLevel()
	{
		this._closeByDefeating = true;
		if (UIController.Instance != null)
		{
			UIController.Instance.ShowTopBlockScreen();
		}
		this.SpwanEffectsUnlockDefeatButton();
	}

	// Token: 0x060062C3 RID: 25283 RVA: 0x001CD960 File Offset: 0x001CBB60
	private void Update()
	{
		if (this._closeByDefeating)
		{
			this._actualTime += Time.deltaTime;
			if (this._actualTime >= this._timeToClose)
			{
				this.FinishEffectsAndClose();
			}
		}
	}

	// Token: 0x060062C4 RID: 25284 RVA: 0x001CD9A4 File Offset: 0x001CBBA4
	private void FinishEffectsAndClose()
	{
		UserState.Instance.UnlockDefeatBosscurrentCampaign();
		SharedDataDragon.Instance.nodeMapController.RefreshBossTip();
		if (UIController.Instance != null)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		SharedDataDragon.Instance.nodeMapPopUpController.OpenPlay(this._currentLevel);
	}

	// Token: 0x060062C5 RID: 25285 RVA: 0x001CD9FC File Offset: 0x001CBBFC
	private void SpwanEffectsUnlockDefeatButton()
	{
		MasterAudio.PlaySoundAndForget("UIUnlockBoss", 1f, null, 0f, null);
		this.Flare.Show(0.16f);
		this.CenterContainer.SetRecursiveActive(true);
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("GUI/Particle Item_take_GUI")) as GameObject;
		gameObject.transform.parent = this.CenterContainer.transform;
		gameObject.transform.ChangeLayerAndChildrens(this.CenterContainer.layer);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
	}

	// Token: 0x060062C6 RID: 25286 RVA: 0x001CDAB4 File Offset: 0x001CBCB4
	public override void Close()
	{
		if (!this._closeByDefeating)
		{
			NodeMapHelper.OverrideCurrentLevel = -1;
		}
		EventTrackerHelper.UnlockBoss(this._closeByDefeating, this._crystalsCollected, this._crystalsNeeded, this._levelData.Name, (long)this._levelData.Id, this._levelData.lvlworld, this._levelData.NodeId, GameData.Instance.GameModeString, this._levelData.CampaignId);
		base.Close();
	}

	// Token: 0x04005441 RID: 21569
	public UILabel levelTitleLabel;

	// Token: 0x04005442 RID: 21570
	public UILabel labelInfoBasic;

	// Token: 0x04005443 RID: 21571
	public UILabel labelInfoLeft;

	// Token: 0x04005444 RID: 21572
	public UIWidget BossInstantiatePoint;

	// Token: 0x04005445 RID: 21573
	public UIWidget ContainerFound;

	// Token: 0x04005446 RID: 21574
	public UILabel ContainerFoundCrystalsLabel;

	// Token: 0x04005447 RID: 21575
	public UIWidget ContainerNotFound;

	// Token: 0x04005448 RID: 21576
	public UILabel ContainerNotFoundCrystalsLabel;

	// Token: 0x04005449 RID: 21577
	public GameObject ButtonDefeat;

	// Token: 0x0400544A RID: 21578
	public GameObject CenterContainer;

	// Token: 0x0400544B RID: 21579
	public UIFlare Flare;

	// Token: 0x0400544C RID: 21580
	private int _currentLevel;

	// Token: 0x0400544D RID: 21581
	private int _crystalsCollected;

	// Token: 0x0400544E RID: 21582
	private int _crystalsNeeded;

	// Token: 0x0400544F RID: 21583
	private int _crystalsRest;

	// Token: 0x04005450 RID: 21584
	private LevelData _levelData;

	// Token: 0x04005451 RID: 21585
	private bool _closeByDefeating;

	// Token: 0x04005452 RID: 21586
	private float _timeToClose = 1f;

	// Token: 0x04005453 RID: 21587
	private float _actualTime;
}
