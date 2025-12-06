using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A79 RID: 2681
public class GUIGoals : MonoBehaviour
{
	// Token: 0x06004EBE RID: 20158 RVA: 0x00163DE4 File Offset: 0x00161FE4
	public void EnableTweenPositionPrincipal()
	{
		this.PrincipalGO.SetActive(true);
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById == null || levelById.LevelGameType == LevelData.GameType.MICRO)
		{
			this.TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-goal-flag");
			return;
		}
		this.TextureGoal.gameObject.SetActive(true);
		switch (levelById.LevelGameType)
		{
		case LevelData.GameType.NORMAL:
			this.TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-goal-3d");
			break;
		case LevelData.GameType.LATERAL:
			this.TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-goal-2d");
			break;
		case LevelData.GameType.RACE:
			this.TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-goal-flag");
			break;
		case LevelData.GameType.BONUS:
			this.TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-goal-bonus");
			break;
		case LevelData.GameType.AUTOSCROLL:
			this.TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-autoscroll");
			break;
		case LevelData.GameType.BOSS:
			this.TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-boss");
			break;
		case LevelData.GameType.MULTIPLAYER_GRINDING:
			this.TextureGoal.mainTexture = (Texture)Resources.Load("GameTypes/ic-podium");
			break;
		}
	}

	// Token: 0x06004EBF RID: 20159 RVA: 0x00163F68 File Offset: 0x00162168
	public void EnableTweenPosition1()
	{
		this.TweenPosition1.enabled = true;
	}

	// Token: 0x06004EC0 RID: 20160 RVA: 0x00163F78 File Offset: 0x00162178
	public void EnableTweenPosition2()
	{
		this.TweenPosition2.enabled = true;
	}

	// Token: 0x06004EC1 RID: 20161 RVA: 0x00163F88 File Offset: 0x00162188
	public void EnableTweenPosition3()
	{
		this.TweenPosition3.enabled = true;
	}

	// Token: 0x06004EC2 RID: 20162 RVA: 0x00163F98 File Offset: 0x00162198
	private IEnumerator WaitAndDoAction(float seconds, Action action)
	{
		yield return new WaitForSeconds(seconds);
		action();
		yield break;
	}

	// Token: 0x06004EC3 RID: 20163 RVA: 0x00163FC8 File Offset: 0x001621C8
	private void SetPanelValues(UISprite sprite, TweenPosition tweenPos, UILabel label, GoalsData goalsData, int idPanel)
	{
		sprite.width = this._screenWidth + 20;
		if (this.PanelDirection1 == GUIGoals.Direction.LEFT_TO_RIGHT)
		{
			tweenPos.from.x = (float)(-(float)this._screenHalfWidth);
			tweenPos.to.x = (float)this._screenHalfWidth;
		}
		else if (this.PanelDirection1 == GUIGoals.Direction.RIGHT_TO_LEFT)
		{
			tweenPos.from.x = (float)(this._screenWidth + this._screenHalfWidth);
			tweenPos.to.x = (float)(this._screenWidth - this._screenHalfWidth);
		}
		label.SetKey(goalsData.Text, false);
	}

	// Token: 0x06004EC4 RID: 20164 RVA: 0x00164068 File Offset: 0x00162268
	private void RepositionAllElements()
	{
		if (this._goals >= 1)
		{
			this.SetPanelValues(this.SpritePanel1, this.TweenPosition1, this.LabelPosition1, this._goalList[0], 1);
		}
		if (this._goals >= 2)
		{
			this.SetPanelValues(this.SpritePanel2, this.TweenPosition2, this.LabelPosition2, this._goalList[1], 2);
		}
		if (this._goals >= 3)
		{
			this.SetPanelValues(this.SpritePanel3, this.TweenPosition3, this.LabelPosition3, this._goalList[2], 3);
		}
		switch (this._goals)
		{
		case 1:
			this.SpritePanel1.transform.localPosition = new Vector3(this.TweenPosition1.from.x - 100f, 0f, this.SpritePanel1.transform.localPosition.z);
			this.TweenPosition1.from.y = 0f;
			this.TweenPosition1.to.y = 0f;
			this.SpritePanel2.transform.localPosition = new Vector3(this.TweenPosition1.from.x - 100f, this.SpritePanel2.transform.localPosition.y, this.SpritePanel2.transform.localPosition.z);
			this.SpritePanel3.transform.localPosition = new Vector3(this.TweenPosition1.from.x - 100f, this.SpritePanel3.transform.localPosition.y, this.SpritePanel3.transform.localPosition.z);
			break;
		case 2:
			this.SpritePanel1.transform.localPosition = new Vector3(this.TweenPosition1.from.x - 100f, (float)this.SpritePanel1.height * 0.5f, this.SpritePanel1.transform.localPosition.z);
			this.TweenPosition1.from.y = (float)this.SpritePanel1.height * 0.54f;
			this.TweenPosition1.to.y = (float)this.SpritePanel1.height * 0.54f;
			this.SpritePanel2.transform.localPosition = new Vector3(this.TweenPosition2.from.x - 100f, (float)(-(float)this.SpritePanel2.height) * 0.5f, this.SpritePanel2.transform.localPosition.z);
			this.TweenPosition2.from.y = (float)(-(float)this.SpritePanel2.height) * 0.54f;
			this.TweenPosition2.to.y = (float)(-(float)this.SpritePanel2.height) * 0.54f;
			this.SpritePanel3.transform.localPosition = new Vector3(this.TweenPosition1.from.x - 100f, this.SpritePanel3.transform.localPosition.y, this.SpritePanel3.transform.localPosition.z);
			break;
		case 3:
			this.SpritePanel1.transform.localPosition = new Vector3(this.TweenPosition1.from.x - 100f, (float)this.SpritePanel1.height * 0.5f, this.SpritePanel1.transform.localPosition.z);
			this.TweenPosition1.from.y = (float)this.SpritePanel1.height;
			this.TweenPosition1.to.y = (float)this.SpritePanel1.height;
			this.SpritePanel2.transform.localPosition = new Vector3(this.TweenPosition2.from.x - 100f, 0f, this.SpritePanel2.transform.localPosition.z);
			this.TweenPosition2.from.y = 0f;
			this.TweenPosition2.to.y = 0f;
			this.SpritePanel3.transform.localPosition = new Vector3(this.TweenPosition3.from.x - 100f, (float)(-(float)this.SpritePanel2.height) * 0.5f, this.SpritePanel2.transform.localPosition.z);
			this.TweenPosition3.from.y = (float)(-(float)this.SpritePanel2.height);
			this.TweenPosition3.to.y = (float)(-(float)this.SpritePanel2.height);
			break;
		}
	}

	// Token: 0x06004EC5 RID: 20165 RVA: 0x00164588 File Offset: 0x00162788
	private void GetGoalsForLevel()
	{
		this._goalList = GameData.Instance.GetGoalsForLevel(UserState.Instance.CurrentLevel);
		for (int i = 0; i < this._goalList.Count; i++)
		{
			if (this._goalList[i].Id >= 0)
			{
				this._goals++;
			}
		}
		if (GameController.instance != null && GameController.instance.GameMode != null)
		{
			this._gameMode = GameController.instance.GameMode;
		}
	}

	// Token: 0x06004EC6 RID: 20166 RVA: 0x00164628 File Offset: 0x00162828
	private IEnumerator OnEnableTouch()
	{
		yield return new WaitForSeconds(this.waitToSkipLabel);
		this.WidgetPassLevel.GetComponent<Collider>().enabled = true;
		this.TapToSkip.SetActive(true);
		this.TapToSkip.GetComponent<UILabel>().SetKey("TapStart", false);
		yield break;
	}

	// Token: 0x06004EC7 RID: 20167 RVA: 0x00164644 File Offset: 0x00162844
	private void Reset()
	{
		this._screenWidth = 0;
		this._screenHalfWidth = 0;
		this._goalList.Clear();
		this._goals = 0;
		this._gameMode = null;
		this.goalsGO.SetActive(true);
		this.WidgetPassLevel.GetComponent<Collider>().enabled = false;
		this.WidgetPassLevel.SetActive(true);
		this.TextureGoal.gameObject.SetActive(false);
		this.TweenPosition1.ResetToBeginning();
		this.TweenPosition2.ResetToBeginning();
		this.TweenPosition3.ResetToBeginning();
	}

	// Token: 0x06004EC8 RID: 20168 RVA: 0x001646D4 File Offset: 0x001628D4
	private void OnEnable()
	{
		this.Reset();
		UIController.Instance.HideTopBlockScreen();
		base.StartCoroutine(this.OnEnableTouch());
		this.GetGoalsForLevel();
		float num = (float)this.root.activeHeight / (float)ScreenResolution.Instance.GetScreenResolutionHeight;
		this._screenWidth = Mathf.CeilToInt((float)ScreenResolution.Instance.GetScreenResolutionWidth * num);
		this._screenHalfWidth = Mathf.CeilToInt((float)this._screenWidth * 0.5f);
		this.RepositionAllElements();
		this.GoalTitle.ResetAndUpdateAnchors();
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			this.GoalTitle.SetKey(levelById.GoalTitle, false);
		}
		base.StartCoroutine(this.WaitAndDoAction(0.5f, delegate
		{
			this.EnableTweenPositionPrincipal();
		}));
		switch (this._goals)
		{
		case 1:
			base.StartCoroutine(this.WaitAndDoAction(0.5f, delegate
			{
				this.EnableTweenPosition1();
			}));
			break;
		case 2:
			base.StartCoroutine(this.WaitAndDoAction(0.5f, delegate
			{
				this.EnableTweenPosition1();
				this.EnableTweenPosition2();
			}));
			break;
		case 3:
			base.StartCoroutine(this.WaitAndDoAction(0.5f, delegate
			{
				this.EnableTweenPosition1();
				this.EnableTweenPosition2();
				this.EnableTweenPosition3();
			}));
			break;
		}
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE)
		{
			this.SendFunnels();
		}
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGamePadSubmit, new Action(this.StartInPad));
	}

	// Token: 0x06004EC9 RID: 20169 RVA: 0x00164868 File Offset: 0x00162A68
	private void StartInPad()
	{
		ProxyPadController.Instance.PadControlManager.EnableTouchesPad(true);
		this.StartLevel();
	}

	// Token: 0x06004ECA RID: 20170 RVA: 0x00164880 File Offset: 0x00162A80
	private void SendFunnels()
	{
		int episodeMaxLevelReached = UserState.Instance.EpisodeMaxLevelReached;
		switch (episodeMaxLevelReached)
		{
		case 1:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalScreenLevel1);
			break;
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalScreenLevel2);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalScreenLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalScreenLevel5);
			break;
		default:
			if (episodeMaxLevelReached != 21)
			{
				if (episodeMaxLevelReached == 22)
				{
					EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalTouchStartEpisode2Level2);
				}
			}
			else
			{
				EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalTouchStartEpisode2);
			}
			break;
		}
	}

	// Token: 0x06004ECB RID: 20171 RVA: 0x00164944 File Offset: 0x00162B44
	private void StopGoalsAnimation()
	{
		this.goalsGO.SetActive(false);
		if (this.TextureGoal.mainTexture != null)
		{
			Resources.UnloadAsset(this.TextureGoal.mainTexture);
			this.TextureGoal.mainTexture = null;
		}
	}

	// Token: 0x06004ECC RID: 20172 RVA: 0x00164990 File Offset: 0x00162B90
	public void StartLevel()
	{
		this.StopGoalsAnimation();
		GameObject gameObject = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
		if (gameObject && this._gameMode.GetGameMode() != IGameMode.GameModeType.RACE && this._gameMode.GetGameMode() != IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE)
		{
			gameObject.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = false;
		}
		if (Camera.main.GetComponent<CameraThirdPerson>() && !Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			GameController.instance.LevelStart();
		}
		if (GameController.instance != null && (GameController.instance.IsGameMode(IGameMode.GameModeType.RACE) || GameController.instance.IsGameMode(IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE)))
		{
			if (gameObject)
			{
				gameObject.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
			}
			GUIManager.instance.ShowRaceStartCountDownWithColors();
			GUIManager.instance.CountdownFinishAction = delegate()
			{
				this.OnCountdownEnds();
			};
		}
		GameController.instance.AddJoystick();
		if (Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			Camera.main.transform.GetComponent<CameraThirdPerson>().setKinematicAround(true, delegate
			{
				this.showInterface();
			});
		}
		else
		{
			if (CameraController.Instance)
			{
				CameraHelper.UpdateTriggersCamera(true);
			}
			this.showInterface();
		}
		this.SendFunnelTouchScreen();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			base.transform.GetChild(i).gameObject.SetActive(false);
		}
	}

	// Token: 0x06004ECD RID: 20173 RVA: 0x00164B40 File Offset: 0x00162D40
	private void SendFunnelTouchScreen()
	{
		switch (UserState.Instance.CurrentLevel)
		{
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalTouchStartLevel2);
			break;
		case 3:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalTouchStartLevel3);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventGoalTouchStartLevel5);
			break;
		}
	}

	// Token: 0x06004ECE RID: 20174 RVA: 0x00164BB4 File Offset: 0x00162DB4
	private void OnCountdownEnds()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonInputsController.IgnoreInput = false;
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			IGameController.IGCInstance.ProxyPlayers[i].GetDragon().DragonInputsController.IgnoreInput = false;
		}
	}

	// Token: 0x06004ECF RID: 20175 RVA: 0x00164C1C File Offset: 0x00162E1C
	private IEnumerator OnStartInRace()
	{
		yield return new WaitForSeconds(0.5f);
		GameController.instance.ShowGUIScene();
		GameController.instance.LevelStart();
		yield return new WaitForSeconds(0.5f);
		if (GameController.instance.GameMode.GetGameMode() == IGameMode.GameModeType.RACE)
		{
			GUIManager.instance.HideRaceWithColors();
		}
		yield break;
	}

	// Token: 0x06004ED0 RID: 20176 RVA: 0x00164C30 File Offset: 0x00162E30
	public void showInterface()
	{
		if (GameController.instance.GameMode.GetGameMode() != IGameMode.GameModeType.RACE)
		{
			GameController.instance.ShowGUIScene();
			GameController.instance.LevelStart();
		}
		else
		{
			base.StartCoroutine(this.OnStartInRace());
		}
		if (UserState.Instance.CurrentLevel == 1 && GameData.Instance.GameMode == GAMEMODE.EPISODE)
		{
			GameController.instance.StartTutorial();
		}
	}

	// Token: 0x06004ED1 RID: 20177 RVA: 0x00164CA4 File Offset: 0x00162EA4
	private void OnDisable()
	{
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGamePadSubmit, new Action(this.StartInPad));
	}

	// Token: 0x04003E4B RID: 15947
	public UIRoot root;

	// Token: 0x04003E4C RID: 15948
	public GameObject goalsGO;

	// Token: 0x04003E4D RID: 15949
	public GameObject PrincipalGO;

	// Token: 0x04003E4E RID: 15950
	public UITexture TextureGoal;

	// Token: 0x04003E4F RID: 15951
	public UIGrid GridElements;

	// Token: 0x04003E50 RID: 15952
	public GameObject GridElementsToInstantiate;

	// Token: 0x04003E51 RID: 15953
	public UISprite SpritePanel1;

	// Token: 0x04003E52 RID: 15954
	public TweenPosition TweenPosition1;

	// Token: 0x04003E53 RID: 15955
	public UILabel LabelPosition1;

	// Token: 0x04003E54 RID: 15956
	public UISprite SpritePanel2;

	// Token: 0x04003E55 RID: 15957
	public TweenPosition TweenPosition2;

	// Token: 0x04003E56 RID: 15958
	public UILabel LabelPosition2;

	// Token: 0x04003E57 RID: 15959
	public UISprite SpritePanel3;

	// Token: 0x04003E58 RID: 15960
	public TweenPosition TweenPosition3;

	// Token: 0x04003E59 RID: 15961
	public UILabel LabelPosition3;

	// Token: 0x04003E5A RID: 15962
	public GUIGoals.Direction PanelDirection1;

	// Token: 0x04003E5B RID: 15963
	public GUIGoals.Direction PanelDirection2;

	// Token: 0x04003E5C RID: 15964
	public GUIGoals.Direction PanelDirection3;

	// Token: 0x04003E5D RID: 15965
	public GameObject WidgetPassLevel;

	// Token: 0x04003E5E RID: 15966
	public GameObject TapToSkip;

	// Token: 0x04003E5F RID: 15967
	public UILabel GoalTitle;

	// Token: 0x04003E60 RID: 15968
	public float waitToSkipLabel = 2f;

	// Token: 0x04003E61 RID: 15969
	private int _screenWidth;

	// Token: 0x04003E62 RID: 15970
	private int _screenHalfWidth;

	// Token: 0x04003E63 RID: 15971
	private List<GoalsData> _goalList = new List<GoalsData>();

	// Token: 0x04003E64 RID: 15972
	private int _goals;

	// Token: 0x04003E65 RID: 15973
	private IGameMode _gameMode;

	// Token: 0x02000A7A RID: 2682
	public enum Direction
	{
		// Token: 0x04003E67 RID: 15975
		LEFT_TO_RIGHT,
		// Token: 0x04003E68 RID: 15976
		RIGHT_TO_LEFT
	}
}
