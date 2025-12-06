using System;
using UnityEngine;

// Token: 0x02000A7B RID: 2683
public class GUIInputsTutorial : MonoBehaviour
{
	// Token: 0x06004ED9 RID: 20185 RVA: 0x00164D20 File Offset: 0x00162F20
	private void Start()
	{
		this._isFirstLevel = (UserState.Instance.CurrentLevel == 1);
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			this.StartGame();
			UnityEngine.Object.Destroy(this);
			return;
		}
		if (this._isFirstLevel)
		{
			GameController.instance.JoystickControllerRef.CurrentStick.DLAnchored = true;
			GameController.instance.JoystickControllerRef.CurrentStick.DLDisappear = false;
			GameController.instance.JoystickControllerRef.CurrentStick.DLFadeOutGradual = false;
			this.FirstInputTutorialGUI();
		}
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventArrowsToJoystickFirstLevel);
	}

	// Token: 0x06004EDA RID: 20186 RVA: 0x00164DC0 File Offset: 0x00162FC0
	private void FirstInputTutorialGUI()
	{
		Camera renderingCamera = this.GetRenderingCamera();
		Vector3 position = renderingCamera.ScreenToWorldPoint(GameController.instance.JoystickControllerRef.CurrentStick.GetDefaultCameraPosition());
		this.ArrowJoystick.transform.position = position;
		this.ArrowJoystick.transform.localPosition = this.ArrowJoystick.transform.localPosition + this.ArrowJoystick.transform.up * this.ArrowJoystick.GetComponent<UITexture>().CalculateBounds().size.y;
		Vector3 buttonBounds = GameController.instance.JoystickControllerRef.JumpButton.GetButtonBounds();
		this.ArrowJumpButton.transform.localPosition = GameController.instance.JoystickControllerRef.JumpButton.transform.localPosition + Vector3.left * buttonBounds.x / 2f + Vector3.up * buttonBounds.y / 2f + this.ArrowJumpButton.transform.up * this.ArrowJumpButton.GetComponent<UITexture>().CalculateBounds().size.y / 2f;
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		dragon.GetInputController().IgnoreInput = true;
	}

	// Token: 0x06004EDB RID: 20187 RVA: 0x00164F3C File Offset: 0x0016313C
	private void StartGame()
	{
		this._end = true;
		GameController.instance.ApplyTimeCounter = true;
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		dragon.GetInputController().IgnoreInput = false;
		if (this._isFirstLevel)
		{
			TutorialController.instance.StartTutorial();
			IGameController.IGCInstance.JoystickControllerRef.SetJoystickAlwaysVisible();
		}
		else
		{
			GameController.instance.LevelStart();
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06004EDC RID: 20188 RVA: 0x00164FB8 File Offset: 0x001631B8
	private Camera GetRenderingCamera()
	{
		Camera[] allCameras = Camera.allCameras;
		foreach (Camera camera in allCameras)
		{
			if (camera.orthographic && (camera.cullingMask & LayerMask.GetMask(new string[]
			{
				"GUILevel2"
			})) != 0)
			{
				return camera;
			}
		}
		return null;
	}

	// Token: 0x06004EDD RID: 20189 RVA: 0x00165014 File Offset: 0x00163214
	public void OnItemsButtonClicked()
	{
		this.StartGame();
		GameController.instance.GuiMain.ItemsButton.gameObject.SetActive(true);
	}

	// Token: 0x06004EDE RID: 20190 RVA: 0x00165044 File Offset: 0x00163244
	private void Update()
	{
		if (!this._isArrowActivated)
		{
			this._isArrowActivated = true;
		}
		if (GameController.instance.ApplyTimeCounter && !this._end)
		{
			GameController.instance.ApplyTimeCounter = false;
		}
		if (UserState.Instance.CurrentLevel == 1 && Input.touchCount >= 1 && Input.GetTouch(0).phase == TouchPhase.Began)
		{
			this.StartGame();
			IGameController.IGCInstance.JoystickControllerRef.SetJoystickAlwaysVisible();
		}
	}

	// Token: 0x04003E69 RID: 15977
	private TutorialController tutorial;

	// Token: 0x04003E6A RID: 15978
	public GameObject ArrowJoystick;

	// Token: 0x04003E6B RID: 15979
	public GameObject ArrowJumpButton;

	// Token: 0x04003E6C RID: 15980
	public UILabel TapLabel;

	// Token: 0x04003E6D RID: 15981
	private bool _isArrowActivated;

	// Token: 0x04003E6E RID: 15982
	private bool _isFirstLevel;

	// Token: 0x04003E6F RID: 15983
	private bool _end;
}
