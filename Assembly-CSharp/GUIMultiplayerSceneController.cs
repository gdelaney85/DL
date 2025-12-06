using System;
using UnityEngine;

// Token: 0x02000A86 RID: 2694
public class GUIMultiplayerSceneController : MonoBehaviour
{
	// Token: 0x06004F9D RID: 20381 RVA: 0x00169EE0 File Offset: 0x001680E0
	private void Awake()
	{
		NetworkGameController.instance.GUISceneController = this;
	}

	// Token: 0x06004F9E RID: 20382 RVA: 0x00169EF0 File Offset: 0x001680F0
	private void Start()
	{
		this.ShowGoals(true);
	}

	// Token: 0x06004F9F RID: 20383 RVA: 0x00169EFC File Offset: 0x001680FC
	public void ShowGoals(bool show)
	{
		this.GUIGoals.gameObject.SetActive(show);
	}

	// Token: 0x06004FA0 RID: 20384 RVA: 0x00169F10 File Offset: 0x00168110
	public void HideGameGUI()
	{
		GameController.instance.ActivateJoystick(false, false);
		this.GUIScene.gameObject.SetActive(true);
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToUIController();
		}
	}

	// Token: 0x06004FA1 RID: 20385 RVA: 0x00169F54 File Offset: 0x00168154
	public void ShowGameGUI()
	{
		this.GUIGoals.gameObject.SetActive(false);
		this.GUIScene.gameObject.SetActive(true);
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.GUIScene.Pause), true);
		}
	}

	// Token: 0x04003F5D RID: 16221
	public GUIMultiplayerMessages GUIMultiplayerMessages;

	// Token: 0x04003F5E RID: 16222
	public NetworkGoalsGUI GUIGoals;

	// Token: 0x04003F5F RID: 16223
	public GUIMainMultiplayer GUIScene;
}
