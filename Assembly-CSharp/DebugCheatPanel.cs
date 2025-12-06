using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000939 RID: 2361
public class DebugCheatPanel : IDebugPanel
{
	// Token: 0x060043CF RID: 17359 RVA: 0x0012867C File Offset: 0x0012687C
	public DebugCheatPanel()
	{
	}

	// Token: 0x060043D0 RID: 17360 RVA: 0x00128690 File Offset: 0x00126890
	public DebugCheatPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060043D1 RID: 17361 RVA: 0x001286A8 File Offset: 0x001268A8
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Add fov +2", Color.white, new IDebugPanel.Function(this.AddFov), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Remove fov -2", Color.white, new IDebugPanel.Function(this.RemoveFov), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Add 0.25 height", Color.white, new IDebugPanel.Function(this.AddHeightOffsetCamera), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Remove 0.25 height", Color.white, new IDebugPanel.Function(this.RemoveHeightOffsetCamera), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Pass Level", Color.white, new IDebugPanel.Function(this.PassLevel), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Lose Level", Color.white, new IDebugPanel.Function(this.LoseLevel), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Pass Level To GUI", Color.white, new IDebugPanel.Function(this.PassLevelByGUI), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Enable Respawn Points", Color.white, new IDebugPanel.Function(this.EnableRespawnPoints), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Enemy Magnet On/Off", Color.white, new IDebugPanel.Function(this.ToogleEnemyMagnet), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle Coin Magnet On/Off", Color.white, new IDebugPanel.Function(this.ToogleCoinMagnet), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Freeze Bot", Color.white, new IDebugPanel.Function(this.FreezeBot), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Freeze Bots multiplayer", Color.white, new IDebugPanel.Function(this.FreezeBotMultiPlayer), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle enable nodes", Color.white, new IDebugPanel.Function(this.ToogleSelectNodeMapLevel), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Toogle god mode", Color.white, new IDebugPanel.Function(this.ToogleIsGodMode), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Instant Death", Color.white, new IDebugPanel.Function(this.InstantDeath), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("TimeScale to 0.3", Color.white, new IDebugPanel.Function(this.AddTimeScale), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Skip Tutorials", Color.white, new IDebugPanel.Function(this.SkipTutorials), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Introduction", Color.white, new IDebugPanel.Function(this.ShowIntroduction), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Look For Empty components", Color.white, new IDebugPanel.Function(this.FindInSelected), 0));
	}

	// Token: 0x060043D2 RID: 17362 RVA: 0x001289A8 File Offset: 0x00126BA8
	public override void OnDestroy()
	{
	}

	// Token: 0x060043D3 RID: 17363 RVA: 0x001289AC File Offset: 0x00126BAC
	public override void OnEnable()
	{
	}

	// Token: 0x060043D4 RID: 17364 RVA: 0x001289B0 File Offset: 0x00126BB0
	public override void OnDisable()
	{
	}

	// Token: 0x060043D5 RID: 17365 RVA: 0x001289B4 File Offset: 0x00126BB4
	public override void Update()
	{
	}

	// Token: 0x060043D6 RID: 17366 RVA: 0x001289B8 File Offset: 0x00126BB8
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x060043D7 RID: 17367 RVA: 0x001289D8 File Offset: 0x00126BD8
	private void AddFov(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		Camera.main.fieldOfView = Mathf.Min(60f, Camera.main.fieldOfView + 2f);
		buttonInfo.Text = "Add fov +2 current fov : " + Camera.main.fieldOfView;
	}

	// Token: 0x060043D8 RID: 17368 RVA: 0x00128A28 File Offset: 0x00126C28
	private void RemoveFov(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		Camera.main.fieldOfView = Mathf.Max(40f, Camera.main.fieldOfView - 2f);
		buttonInfo.Text = "Remove fov -2 current fov : " + Camera.main.fieldOfView;
	}

	// Token: 0x060043D9 RID: 17369 RVA: 0x00128A78 File Offset: 0x00126C78
	private void AddHeightOffsetCamera(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (CameraController.Instance)
		{
			float num = CameraController.Instance.AddOffsetHeight(0.25f);
			buttonInfo.Text = "Add 0.25 height  current height is " + num;
		}
	}

	// Token: 0x060043DA RID: 17370 RVA: 0x00128ABC File Offset: 0x00126CBC
	private void RemoveHeightOffsetCamera(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (CameraController.Instance)
		{
			float num = CameraController.Instance.AddOffsetHeight(-0.25f);
			buttonInfo.Text = "Remove 0.25 height  current height is " + num;
		}
	}

	// Token: 0x060043DB RID: 17371 RVA: 0x00128B00 File Offset: 0x00126D00
	private void AddTimeScale(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this._timeScale += 0.05f;
		if (this._timeScale > 1f)
		{
			this._timeScale = 0.3f;
		}
		Time.timeScale = this._timeScale;
		buttonInfo.Text = "Next TimeScale " + (this._timeScale + 0.05f).ToString();
	}

	// Token: 0x060043DC RID: 17372 RVA: 0x00128B6C File Offset: 0x00126D6C
	private void EnableRespawnPoints(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (IGameController.IGCInstance != null)
		{
			ChangePositionReset[] array = UnityEngine.Object.FindObjectsOfType<ChangePositionReset>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].CreateMeshRespawnPoints();
			}
		}
	}

	// Token: 0x060043DD RID: 17373 RVA: 0x00128BAC File Offset: 0x00126DAC
	private void ToogleEnemyMagnet(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameController.instance.autoHelp = !GameController.instance.autoHelp;
	}

	// Token: 0x060043DE RID: 17374 RVA: 0x00128BC8 File Offset: 0x00126DC8
	private void ToogleCoinMagnet(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameController.instance.CoinMagnetEnabled = !GameController.instance.CoinMagnetEnabled;
	}

	// Token: 0x060043DF RID: 17375 RVA: 0x00128BE4 File Offset: 0x00126DE4
	private void FreezeBot(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		DragonCharacterController component = GameObject.FindGameObjectWithTag("PlayerBot").GetComponent<DragonCharacterController>();
		if (component)
		{
			component.DragonInputsController.IgnoreInput = !component.DragonInputsController.IgnoreInput;
		}
	}

	// Token: 0x060043E0 RID: 17376 RVA: 0x00128C28 File Offset: 0x00126E28
	private void InstantDeath(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		ResetPlayer resetPlayer = UnityEngine.Object.FindObjectOfType<ResetPlayer>();
		if (resetPlayer)
		{
			resetPlayer.ForceTriggerEnter();
		}
	}

	// Token: 0x060043E1 RID: 17377 RVA: 0x00128C4C File Offset: 0x00126E4C
	private void FreezeBotMultiPlayer(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		NetworkGameController networkGameController = IGameController.IGCInstance as NetworkGameController;
		if (networkGameController)
		{
			networkGameController.ResetTimer();
		}
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			if (IGameController.IGCInstance.ProxyPlayers[i] != IGameController.IGCInstance.PlayerControllerProxyRef)
			{
				IGameController.IGCInstance.ProxyPlayers[i].GetDragon().gameObject.SetActive(!IGameController.IGCInstance.ProxyPlayers[i].GetDragon().gameObject.activeSelf);
			}
		}
	}

	// Token: 0x060043E2 RID: 17378 RVA: 0x00128CF8 File Offset: 0x00126EF8
	public void PassLevelMethod()
	{
		if (UnityEngine.Object.FindObjectOfType<GUIMain>())
		{
			bool flag = UserState.Instance.LevelComplete(0, true, false, false, false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, null, 0, false);
			if (flag)
			{
				SharedDataDragon.Instance.HasMoveOn = true;
			}
			ServiceLocator.Instance.LoadInitScreen(false);
		}
	}

	// Token: 0x060043E3 RID: 17379 RVA: 0x00128D50 File Offset: 0x00126F50
	private void PassLevel(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this.PassLevelMethod();
	}

	// Token: 0x060043E4 RID: 17380 RVA: 0x00128D58 File Offset: 0x00126F58
	private void LoseLevel(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		if (GameController.instance != null)
		{
			LifePlayer component = GameController.instance.PlayerControllerProxyRef.GetDragon().GetComponent<LifePlayer>();
			if (component != null)
			{
				component.SetHP(0);
			}
		}
	}

	// Token: 0x060043E5 RID: 17381 RVA: 0x00128DA0 File Offset: 0x00126FA0
	private void SkipTutorials(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.AllowSync(true);
		UserState.Instance.SkipTutorials();
	}

	// Token: 0x060043E6 RID: 17382 RVA: 0x00128DB8 File Offset: 0x00126FB8
	private void ResetTutorial(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		UserState.Instance.ClearResources();
		UserState.Instance.ResetTutorials();
		NodeMapPopUpController nodeMapPopUpController = SharedDataDragon.Instance.nodeMapPopUpController;
		if (nodeMapPopUpController)
		{
			nodeMapPopUpController.FirstTimeEnter = true;
		}
		NodeMapCameraEffects nodeMapCameraEffects = UnityEngine.Object.FindObjectOfType<NodeMapCameraEffects>();
		if (nodeMapCameraEffects)
		{
			nodeMapCameraEffects.FirtsTimetutorial = false;
		}
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x060043E7 RID: 17383 RVA: 0x00128E1C File Offset: 0x0012701C
	public void PassLevelByGUIMethod()
	{
		if (GameController.instance != null)
		{
			GameObject gameObject = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
			FinalCoin finalCoin = UnityEngine.Object.FindObjectOfType<FinalCoin>();
			if (finalCoin)
			{
				gameObject.transform.position = finalCoin.transform.position + Vector3.up;
				return;
			}
			TreasureReward treasureReward = UnityEngine.Object.FindObjectOfType<TreasureReward>();
			if (treasureReward)
			{
				gameObject.transform.position = treasureReward.transform.position + Vector3.up;
				return;
			}
			BlockedDragon blockedDragon = UnityEngine.Object.FindObjectOfType<BlockedDragon>();
			if (blockedDragon)
			{
				gameObject.transform.position = blockedDragon.transform.position + Vector3.up;
				return;
			}
		}
		else if (NetworkGameController.instance != null)
		{
			GameObject gameObject2 = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
			NetworkGoalZone networkGoalZone = UnityEngine.Object.FindObjectOfType<NetworkGoalZone>();
			if (networkGoalZone != null)
			{
				gameObject2.transform.position = networkGoalZone.transform.position + Vector3.up;
			}
		}
	}

	// Token: 0x060043E8 RID: 17384 RVA: 0x00128F48 File Offset: 0x00127148
	private void PassLevelByGUI(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		this.PassLevelByGUIMethod();
	}

	// Token: 0x060043E9 RID: 17385 RVA: 0x00128F50 File Offset: 0x00127150
	private void FindInSelected(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject[] array = UnityEngine.Object.FindObjectsOfType<GameObject>();
		this.go_count = 0;
		this.components_count = 0;
		this.missing_count = 0;
		foreach (GameObject g in array)
		{
			this.FindInGO(g);
		}
		Debug.Log(string.Format("Searched {0} GameObjects, {1} components, found {2} missing", this.go_count, this.components_count, this.missing_count));
	}

	// Token: 0x060043EA RID: 17386 RVA: 0x00128FCC File Offset: 0x001271CC
	private void FindInGO(GameObject g)
	{
		this.go_count++;
		Component[] components = g.GetComponents<Component>();
		for (int i = 0; i < components.Length; i++)
		{
			this.components_count++;
			if (components[i] == null)
			{
				this.missing_count++;
				string text = g.name;
				Transform transform = g.transform;
				while (transform.parent != null)
				{
					text = transform.parent.name + "/" + text;
					transform = transform.parent;
				}
				Debug.Log(text + " has an empty script attached in position: " + i, g);
			}
		}
		foreach (object obj in g.transform)
		{
			Transform transform2 = (Transform)obj;
			this.FindInGO(transform2.gameObject);
		}
	}

	// Token: 0x060043EB RID: 17387 RVA: 0x001290F8 File Offset: 0x001272F8
	private void ToogleSelectNodeMapLevel(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x060043EC RID: 17388 RVA: 0x001290FC File Offset: 0x001272FC
	private void ToogleIsGodMode(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x060043ED RID: 17389 RVA: 0x00129100 File Offset: 0x00127300
	private void ToogleUseInfiniteBoosters(IDebugPanel.DebugButtonInfo buttonInfo)
	{
	}

	// Token: 0x060043EE RID: 17390 RVA: 0x00129104 File Offset: 0x00127304
	private void ShowIntroduction(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.LoadingManager.LoadLevel("introduction_art");
	}

	// Token: 0x0400356A RID: 13674
	private float _timeScale = 0.3f;

	// Token: 0x0400356B RID: 13675
	private List<IDebugPanel.DebugButtonInfo> _buttons;

	// Token: 0x0400356C RID: 13676
	private int go_count;

	// Token: 0x0400356D RID: 13677
	private int components_count;

	// Token: 0x0400356E RID: 13678
	private int missing_count;
}
