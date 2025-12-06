using System;
using UnityEngine;

// Token: 0x02000A9D RID: 2717
public class InGameGUIControllersSpawner : MonoBehaviour
{
	// Token: 0x06005027 RID: 20519 RVA: 0x0016D788 File Offset: 0x0016B988
	private void OnDestroy()
	{
		this.guiScenePrefab = null;
		this.guiMultiplayerScenePrefab = null;
		this.joystickScenePrefab = null;
		this.levelFailedPrefab = null;
		this.dialogBossPrefab = null;
		this.rewardRoomPrefab = null;
		if (this.guiScene != null)
		{
			UnityEngine.Object.Destroy(this.guiScene);
			this.guiScene = null;
		}
		if (this.guiMultiplayerScene != null)
		{
			UnityEngine.Object.Destroy(this.guiMultiplayerScene);
			this.guiMultiplayerScene = null;
		}
		if (this.joystickScene != null)
		{
			UnityEngine.Object.Destroy(this.joystickScene);
			this.joystickScene = null;
		}
		if (this.levelFailed != null)
		{
			UnityEngine.Object.Destroy(this.levelFailed);
			this.levelFailed = null;
		}
		if (this.dialogBoss != null)
		{
			UnityEngine.Object.Destroy(this.dialogBoss);
			this.dialogBoss = null;
		}
		if (this.rewardRoom != null)
		{
			UnityEngine.Object.Destroy(this.rewardRoom);
			this.rewardRoom = null;
		}
	}

	// Token: 0x06005028 RID: 20520 RVA: 0x0016D894 File Offset: 0x0016BA94
	public GUIGameSceneController SpawnGUIPrefab()
	{
		if (this.guiScene == null)
		{
			this.guiScenePrefab = (Resources.Load("GUIGame") as GameObject);
			this.guiScene = UnityEngine.Object.Instantiate<GameObject>(this.guiScenePrefab).GetComponent<GUIGameSceneController>();
			this.guiScene.transform.SetParent(base.transform);
		}
		else
		{
			this.guiScene.ResetPanels();
			this.guiScene.ResetGUI();
			this.guiScene.gameObject.SetActive(true);
		}
		return this.guiScene;
	}

	// Token: 0x06005029 RID: 20521 RVA: 0x0016D928 File Offset: 0x0016BB28
	public GUIMultiplayerSceneController SpawnGUIMultiplayerPrefab()
	{
		if (this.guiMultiplayerScenePrefab == null)
		{
			this.guiMultiplayerScenePrefab = (Resources.Load("GUIMultiplayer") as GameObject);
		}
		this.guiMultiplayerScene = UnityEngine.Object.Instantiate<GameObject>(this.guiMultiplayerScenePrefab).GetComponent<GUIMultiplayerSceneController>();
		this.guiMultiplayerScene.transform.SetParent(base.transform);
		return this.guiMultiplayerScene;
	}

	// Token: 0x0600502A RID: 20522 RVA: 0x0016D990 File Offset: 0x0016BB90
	public JoystickController SpawnJoystickPrefab()
	{
		if (this.joystickScene == null)
		{
			this.joystickScenePrefab = (Resources.Load("JoystickGame") as GameObject);
			this.joystickScene = UnityEngine.Object.Instantiate<GameObject>(this.joystickScenePrefab);
			this.joystickScene.transform.SetParent(base.transform);
		}
		this.joystickScene.gameObject.SetActive(true);
		return this.joystickScene.GetComponentInChildren<JoystickController>();
	}

	// Token: 0x0600502B RID: 20523 RVA: 0x0016DA08 File Offset: 0x0016BC08
	public GUILevelFailController SpawnFailScreenPrefab()
	{
		if (this.levelFailed == null)
		{
			this.levelFailedPrefab = (Resources.Load("GUILevelLoose") as GameObject);
			this.levelFailed = UnityEngine.Object.Instantiate<GameObject>(this.levelFailedPrefab).GetComponent<GUILevelFailController>();
			this.levelFailed.transform.SetParent(this.guiScene.UIRoot);
			this.levelFailed.transform.position = Vector3.zero;
			this.levelFailed.transform.localPosition = Vector3.zero;
			this.levelFailed.transform.localScale = Vector3.one;
			this.levelFailed.gameObject.SetActive(true);
		}
		return this.levelFailed;
	}

	// Token: 0x0600502C RID: 20524 RVA: 0x0016DAC4 File Offset: 0x0016BCC4
	public GUIDialogBoss SpawnDialogBossPrefab()
	{
		if (this.dialogBoss == null)
		{
			this.dialogBossPrefab = (Resources.Load("GUIDialogBoss") as GameObject);
			this.dialogBoss = UnityEngine.Object.Instantiate<GameObject>(this.dialogBossPrefab).GetComponent<GUIDialogBoss>();
			this.dialogBoss.transform.SetParent(this.guiScene.UIRoot);
			this.dialogBoss.transform.position = Vector3.zero;
			this.dialogBoss.transform.localPosition = Vector3.zero;
			this.dialogBoss.transform.localScale = Vector3.one;
			this.dialogBoss.gameObject.SetActive(true);
		}
		return this.dialogBoss;
	}

	// Token: 0x0600502D RID: 20525 RVA: 0x0016DB80 File Offset: 0x0016BD80
	public GUIMainRewardRoom SpawnRewardRoomPrefab()
	{
		if (this.rewardRoom == null)
		{
			this.rewardRoomPrefab = (Resources.Load("GUISceneRoomReward") as GameObject);
			this.rewardRoom = UnityEngine.Object.Instantiate<GameObject>(this.rewardRoomPrefab).GetComponent<GUIMainRewardRoom>();
			this.rewardRoom.transform.SetParent(this.guiScene.UIRoot);
			this.rewardRoom.transform.position = Vector3.zero;
			this.rewardRoom.transform.localPosition = Vector3.zero;
			this.rewardRoom.transform.localScale = Vector3.one;
			this.rewardRoom.gameObject.SetActive(true);
		}
		return this.rewardRoom;
	}

	// Token: 0x0600502E RID: 20526 RVA: 0x0016DC3C File Offset: 0x0016BE3C
	public void ReleaseObjects()
	{
		this.ReleaseGUIScene();
		this.ReleaseGUIMultiplayerScene();
		this.ReleaseJoystickScene();
	}

	// Token: 0x0600502F RID: 20527 RVA: 0x0016DC50 File Offset: 0x0016BE50
	private void ReleaseGUIScene()
	{
		if (this.guiScene != null)
		{
			this.guiScene.gameObject.SetActive(false);
		}
	}

	// Token: 0x06005030 RID: 20528 RVA: 0x0016DC80 File Offset: 0x0016BE80
	private void ReleaseGUIMultiplayerScene()
	{
		if (this.guiMultiplayerScene != null)
		{
			this.guiMultiplayerScene.gameObject.SetActive(false);
			this.guiMultiplayerScene.transform.SetParent(null);
			UnityEngine.Object.Destroy(this.guiMultiplayerScene);
			this.guiMultiplayerScene = null;
		}
	}

	// Token: 0x06005031 RID: 20529 RVA: 0x0016DCD4 File Offset: 0x0016BED4
	private void ReleaseJoystickScene()
	{
		if (this.joystickScene != null)
		{
			this.joystickScene.gameObject.SetActive(false);
		}
	}

	// Token: 0x06005032 RID: 20530 RVA: 0x0016DD04 File Offset: 0x0016BF04
	public void ReleaseFailScreen()
	{
		if (this.levelFailed != null)
		{
			this.levelFailed.gameObject.SetActive(false);
			this.levelFailed.transform.SetParent(null);
			UnityEngine.Object.Destroy(this.levelFailed);
			this.levelFailed = null;
		}
	}

	// Token: 0x06005033 RID: 20531 RVA: 0x0016DD58 File Offset: 0x0016BF58
	public void ReleaseDialogBoss()
	{
		this.dialogBoss.gameObject.SetActive(false);
		this.dialogBoss.transform.SetParent(null);
		UnityEngine.Object.Destroy(this.dialogBoss);
		this.dialogBoss = null;
	}

	// Token: 0x06005034 RID: 20532 RVA: 0x0016DD9C File Offset: 0x0016BF9C
	public void ReleaseRewardRoom()
	{
		this.rewardRoom.gameObject.SetActive(false);
		this.rewardRoom.transform.SetParent(null);
		UnityEngine.Object.Destroy(this.rewardRoom);
		this.rewardRoom = null;
	}

	// Token: 0x04004003 RID: 16387
	private GameObject guiScenePrefab;

	// Token: 0x04004004 RID: 16388
	private GameObject guiMultiplayerScenePrefab;

	// Token: 0x04004005 RID: 16389
	private GameObject joystickScenePrefab;

	// Token: 0x04004006 RID: 16390
	private GameObject levelFailedPrefab;

	// Token: 0x04004007 RID: 16391
	private GameObject dialogBossPrefab;

	// Token: 0x04004008 RID: 16392
	private GameObject rewardRoomPrefab;

	// Token: 0x04004009 RID: 16393
	private GUIGameSceneController guiScene;

	// Token: 0x0400400A RID: 16394
	private GUIMultiplayerSceneController guiMultiplayerScene;

	// Token: 0x0400400B RID: 16395
	private GameObject joystickScene;

	// Token: 0x0400400C RID: 16396
	private GUILevelFailController levelFailed;

	// Token: 0x0400400D RID: 16397
	private GUIDialogBoss dialogBoss;

	// Token: 0x0400400E RID: 16398
	private GUIMainRewardRoom rewardRoom;
}
