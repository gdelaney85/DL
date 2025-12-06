using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004B6 RID: 1206
public class IOSPadNavigationUI : IPadNavigationUI
{
	// Token: 0x06002781 RID: 10113 RVA: 0x000BAFAC File Offset: 0x000B91AC
	private void Awake()
	{
	}

	// Token: 0x06002782 RID: 10114 RVA: 0x000BAFB0 File Offset: 0x000B91B0
	private void Start()
	{
		this.cursor.padNavUI = this;
		this.controlInput = ProxyPadController.Instance.PadControlManager;
		this.controlInput.RegisterEventPadConnected(new Action(this.ConnectPad));
		this.controlInput.RegisterEventPadDisconnected(new Action(this.DisconnectPad));
	}

	// Token: 0x06002783 RID: 10115 RVA: 0x000BB008 File Offset: 0x000B9208
	private void Update()
	{
		this.cursor.CheckEnabledCursor();
		this.highlightController.CheckIsConnectedGamePad();
		if (!ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			return;
		}
		this.CheckMovements();
	}

	// Token: 0x06002784 RID: 10116 RVA: 0x000BB048 File Offset: 0x000B9248
	private void CheckMovements()
	{
		if (!this._canPress)
		{
			this._timeDelta += ((!(GameController.instance != null)) ? Time.deltaTime : Time.fixedDeltaTime);
			if (this._timeDelta >= IOSPadNavigationUI.kTimeToPress)
			{
				this._timeDelta = 0f;
				this._canPress = true;
			}
		}
		if (this.focusObject == null)
		{
			return;
		}
		if (!this._canPress)
		{
			return;
		}
		Vector2 joystickValue = this.controlInput.GetJoystickValue(this.controlInput.GetJoystickName());
		if (joystickValue.y > IOSPadNavigationUI.kDeadZone)
		{
			UIKeyNavigationCustom component = this.focusObject.GetComponent<UIKeyNavigationCustom>();
			if (component && !this._lockMove)
			{
				this.ChangeFocus(component.up, IPadNavigationUI.PressTypeButton.UP);
			}
		}
		else if (joystickValue.y < -IOSPadNavigationUI.kDeadZone)
		{
			UIKeyNavigationCustom component2 = this.focusObject.GetComponent<UIKeyNavigationCustom>();
			if (component2 && !this._lockMove)
			{
				this.ChangeFocus(component2.down, IPadNavigationUI.PressTypeButton.DOWN);
			}
		}
		else if (joystickValue.x < -IOSPadNavigationUI.kDeadZone)
		{
			UIKeyNavigationCustom component3 = this.focusObject.GetComponent<UIKeyNavigationCustom>();
			if (component3 && !this._lockMove)
			{
				this.ChangeFocus(component3.left, IPadNavigationUI.PressTypeButton.LEFT);
			}
		}
		else if (joystickValue.x > IOSPadNavigationUI.kDeadZone)
		{
			UIKeyNavigationCustom component4 = this.focusObject.GetComponent<UIKeyNavigationCustom>();
			if (component4 && !this._lockMove)
			{
				this.ChangeFocus(component4.right, IPadNavigationUI.PressTypeButton.RIGHT);
			}
		}
		if (this.controlInput.ButtonJustPressed(IPadControlInputManager.kGamePadSubmit, true) && this.focusObject != null && !this._lockPress)
		{
			UIButton component5 = this.focusObject.GetComponent<UIButton>();
			if (component5)
			{
				this.ApplyPress();
				NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(this._currentScreen, component5.name, false);
				if (navigationUIData != null)
				{
					if (navigationUIData.TypeButton == TypeButtonNavigationEnum.SCROLL || navigationUIData.TypeButton == TypeButtonNavigationEnum.NODE)
					{
						component5.OnClickGamePad();
					}
					else
					{
						component5.OnPressGamePad();
					}
				}
				else if (component5.onPress.Count > 0)
				{
					component5.OnPressGamePad();
				}
				else
				{
					component5.OnClickGamePad();
				}
			}
		}
	}

	// Token: 0x06002785 RID: 10117 RVA: 0x000BB2C0 File Offset: 0x000B94C0
	public override void LockPress()
	{
		this._lockPress = true;
	}

	// Token: 0x06002786 RID: 10118 RVA: 0x000BB2CC File Offset: 0x000B94CC
	public override void UnlockPress()
	{
		this._lockPress = false;
	}

	// Token: 0x06002787 RID: 10119 RVA: 0x000BB2D8 File Offset: 0x000B94D8
	public override void LockMovement()
	{
		this._lockMove = true;
	}

	// Token: 0x06002788 RID: 10120 RVA: 0x000BB2E4 File Offset: 0x000B94E4
	public override void UnlockMovement()
	{
		this._lockMove = false;
	}

	// Token: 0x06002789 RID: 10121 RVA: 0x000BB2F0 File Offset: 0x000B94F0
	private void ApplyPress()
	{
		this._canPress = false;
	}

	// Token: 0x0600278A RID: 10122 RVA: 0x000BB2FC File Offset: 0x000B94FC
	public override void FocusForTutorial(GameObject butGO)
	{
		UIButton component = butGO.GetComponent<UIButton>();
		if (component)
		{
			UIKeyNavigationCustom component2 = component.GetComponent<UIKeyNavigationCustom>();
			if (component2)
			{
				this.focusObject = butGO;
				component2.down = (component2.left = (component2.right = (component2.up = string.Empty)));
				this.Focus(component);
				this.DisableFocus();
			}
		}
	}

	// Token: 0x0600278B RID: 10123 RVA: 0x000BB368 File Offset: 0x000B9568
	private void ChangeFocus(string nextFocus, IPadNavigationUI.PressTypeButton typeButtonPress)
	{
		this.ApplyPress();
		NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(this._currentScreen, this.focusObject.name, false);
		if (nextFocus != string.Empty)
		{
			NavigationUIData navigationUIData2 = GameData.Instance.GetNavigationUIData(this._currentScreen, nextFocus, false);
			this.UpdateNextFocus(navigationUIData, navigationUIData2, nextFocus);
		}
		else
		{
			NavigationUIData navigationUIData3 = GameData.Instance.GetNavigationUIData(KScreenNavigationUI.kGeneralElements, this.focusObject.name, true);
			if (navigationUIData3 != null)
			{
				switch (typeButtonPress)
				{
				case IPadNavigationUI.PressTypeButton.UP:
					this.UpdateGeneralButton(navigationUIData3, navigationUIData3.UpButton);
					break;
				case IPadNavigationUI.PressTypeButton.DOWN:
					this.UpdateGeneralButton(navigationUIData3, navigationUIData3.DownButton);
					break;
				case IPadNavigationUI.PressTypeButton.RIGHT:
					this.UpdateGeneralButton(navigationUIData3, navigationUIData3.RightButton);
					break;
				case IPadNavigationUI.PressTypeButton.LEFT:
					this.UpdateGeneralButton(navigationUIData3, navigationUIData3.LeftButton);
					break;
				}
			}
		}
	}

	// Token: 0x0600278C RID: 10124 RVA: 0x000BB450 File Offset: 0x000B9650
	private void UpdateNextFocus(NavigationUIData nD, NavigationUIData nDNew, string nextFocus)
	{
		GameObject focusObject = this.focusObject;
		if (nD != null && nDNew != null && NavigationDataHelper.IsScrollButton(nDNew.TypeButton) && this._focusObjectScrollView && NavigationDataHelper.IsStaticButton(nD.TypeButton))
		{
			this.focusObject = this._focusObjectScrollView;
			this._focusObjectScrollView = null;
		}
		else if (nD != null && nDNew != null && NavigationDataHelper.IsNodeButton(nDNew.TypeButton) && this._focusObjectNodeMap && NavigationDataHelper.IsStaticButton(nD.TypeButton))
		{
			this.focusObject = this._focusObjectNodeMap;
		}
		else
		{
			GameObject gameObject = GameObject.Find(nextFocus);
			if (gameObject != null)
			{
				this.focusObject = gameObject;
			}
			else if (this._previousStateGeneralScreen != null)
			{
				this.focusObject = this._previousStateGeneralScreen;
				this.Focus(this.focusObject.GetComponent<UIButton>());
				this._previousStateGeneralScreen = null;
			}
		}
		if (nD != null && nDNew != null && NavigationDataHelper.IsScrollButton(nD.TypeButton))
		{
			this._focusObjectScrollView = focusObject;
		}
		if (this.focusObject != null)
		{
			this.Focus(this.focusObject.GetComponent<UIButton>());
		}
	}

	// Token: 0x0600278D RID: 10125 RVA: 0x000BB5A0 File Offset: 0x000B97A0
	private void UpdateGeneralButton(NavigationUIData nD, string nextFocus)
	{
		if (nextFocus != string.Empty)
		{
			NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(KScreenNavigationUI.kGeneralElements, nextFocus, false);
			GameObject focusObject = this.focusObject;
			this.UpdateNextFocus(nD, navigationUIData, nextFocus);
			this._previousStateGeneralScreen = focusObject;
		}
		else if (this._previousStateGeneralScreen != null)
		{
			this.focusObject = this._previousStateGeneralScreen;
			this.Focus(this.focusObject.GetComponent<UIButton>());
			this._previousStateGeneralScreen = null;
		}
	}

	// Token: 0x0600278E RID: 10126 RVA: 0x000BB620 File Offset: 0x000B9820
	public override void Focus(UIButton button)
	{
		NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(this._currentScreen, button.name, false);
		if (navigationUIData != null)
		{
			this.highlightController.ReloadHightLight(navigationUIData.TypeHighlight, button, navigationUIData.ScaleFactorHighlight);
			if (NavigationDataHelper.IsScrollButton(navigationUIData.TypeButton) && button.GetComponentInParent<UICenterOnChild>())
			{
				button.GetComponentInParent<UICenterOnChild>().CenterOnDragonLandMenu(button.transform, true);
				if (navigationUIData.ScrollViewOffset != 0f)
				{
					Vector3 position = button.GetComponentInParent<UIScrollView>().transform.position;
					position.x = navigationUIData.ScrollViewOffset;
					SpringPanel.Begin(button.GetComponentInParent<UIScrollView>().gameObject, position, 6f);
				}
			}
			this.cursor.EnableArrow(true, button.transform);
			this.cursor.SetRotation(navigationUIData.RotationArrow, button);
		}
		else
		{
			NavigationUIData navigationUIData2 = GameData.Instance.GetNavigationUIData(KScreenNavigationUI.kGeneralElements, button.name, true);
			if (navigationUIData2 != null)
			{
				if (button.GetComponentInParent<UICenterOnChild>() != null)
				{
					button.GetComponentInParent<UICenterOnChild>().CenterOnDragonLandMenu(button.transform, true);
					if (navigationUIData2.ScrollViewOffset != 0f)
					{
						Vector3 localPosition = button.GetComponentInParent<UIScrollView>().transform.localPosition;
						localPosition.x = navigationUIData2.ScrollViewOffset;
						SpringPanel.Begin(button.GetComponentInParent<UIScrollView>().gameObject, localPosition, 6f);
					}
				}
				this.highlightController.ReloadHightLight(navigationUIData2.TypeHighlight, button, navigationUIData2.ScaleFactorHighlight);
				this.cursor.EnableArrow(true, button.transform);
				this.cursor.SetRotation(navigationUIData2.RotationArrow, button);
			}
		}
	}

	// Token: 0x0600278F RID: 10127 RVA: 0x000BB7C4 File Offset: 0x000B99C4
	public override void SetDragonFocus(GameObject focus)
	{
		this._focusObjectNodeMap = focus;
	}

	// Token: 0x06002790 RID: 10128 RVA: 0x000BB7D0 File Offset: 0x000B99D0
	private void ReloadNavigationPopUp(string nameScreen)
	{
		this._currentScreen = nameScreen;
		UIButton[] array = UnityEngine.Object.FindObjectsOfType<UIButton>();
		foreach (UIButton uibutton in array)
		{
			NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(this._currentScreen, uibutton.name, false);
			if (navigationUIData != null && !uibutton.GetComponent<UIKeyNavigationCustom>())
			{
				this.ReloadButton(uibutton, navigationUIData);
			}
			else if (navigationUIData != null && navigationUIData.FirstClick)
			{
				this.highlightController.ReloadHightLight(navigationUIData.TypeHighlight, uibutton, navigationUIData.ScaleFactorHighlight);
				this.focusObject = uibutton.gameObject;
				this.cursor.EnableArrow(true, uibutton.transform);
				this.cursor.SetRotation(navigationUIData.RotationArrow, uibutton);
			}
		}
	}

	// Token: 0x06002791 RID: 10129 RVA: 0x000BB8A0 File Offset: 0x000B9AA0
	public override void AddCustomNavigationButton(string nameButton)
	{
		NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(KScreenNavigationUI.kGeneralElements, nameButton, false);
		GameObject gameObject = GameObject.Find(nameButton);
		if (gameObject != null && navigationUIData != null)
		{
			UIButton component = gameObject.GetComponent<UIButton>();
			if (component)
			{
				UIKeyNavigationCustom uikeyNavigationCustom = component.gameObject.AddComponent<UIKeyNavigationCustom>();
				uikeyNavigationCustom.up = navigationUIData.UpButton;
				uikeyNavigationCustom.left = navigationUIData.LeftButton;
				uikeyNavigationCustom.right = navigationUIData.RightButton;
				uikeyNavigationCustom.down = navigationUIData.DownButton;
			}
		}
	}

	// Token: 0x06002792 RID: 10130 RVA: 0x000BB928 File Offset: 0x000B9B28
	public override void LoadDefaultConfig()
	{
		this._previousStateGeneralScreen = null;
	}

	// Token: 0x06002793 RID: 10131 RVA: 0x000BB934 File Offset: 0x000B9B34
	public override void LoadElementInScrollView(UIButton button, string next, string previous, bool isVertical, bool focusable)
	{
		if (button.gameObject.GetComponent<UIKeyNavigationCustom>())
		{
			return;
		}
		UIKeyNavigationCustom uikeyNavigationCustom = button.gameObject.AddComponent<UIKeyNavigationCustom>();
		if (isVertical)
		{
			if (previous != string.Empty)
			{
				uikeyNavigationCustom.up = previous;
			}
			if (next != string.Empty)
			{
				uikeyNavigationCustom.down = next;
			}
		}
		else
		{
			if (previous != string.Empty)
			{
				uikeyNavigationCustom.left = previous;
			}
			if (next != string.Empty)
			{
				uikeyNavigationCustom.right = next;
			}
		}
		if (focusable)
		{
			NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(KScreenNavigationUI.kGeneralElements, button.name, false);
			if (navigationUIData != null)
			{
				this.highlightController.ReloadHightLight(navigationUIData.TypeHighlight, button, navigationUIData.ScaleFactorHighlight);
				this.cursor.EnableArrow(true, button.transform);
				this.cursor.SetRotation(navigationUIData.RotationArrow, button);
				this.focusObject = button.gameObject;
			}
			else
			{
				this.highlightController.ReloadHightLight(TypeHightLightEnum.MEDIUM_BUTTON, button, 1f);
				this.focusObject = button.gameObject;
				this.cursor.EnableArrow(true, button.transform);
				this.cursor.SetRotation(45f, button);
			}
		}
	}

	// Token: 0x06002794 RID: 10132 RVA: 0x000BBA80 File Offset: 0x000B9C80
	public override void ForceFocusButton(string button)
	{
		GameObject gameObject = GameObject.Find(button);
		if (gameObject != null)
		{
			this.focusObject = gameObject;
			this.Focus(gameObject.GetComponent<UIButton>());
		}
	}

	// Token: 0x06002795 RID: 10133 RVA: 0x000BBAB4 File Offset: 0x000B9CB4
	public override void ReloadNavigationScreen(string nameScreen)
	{
		this._previousStateGeneralScreen = null;
		this._previousState.Clear();
		this._previousScreen.Clear();
		if (!nameScreen.Contains("episode"))
		{
			this._focusObjectNodeMap = null;
		}
		this._currentScreen = nameScreen;
		UIKeyNavigationCustom[] array = UnityEngine.Object.FindObjectsOfType<UIKeyNavigationCustom>();
		foreach (UIKeyNavigationCustom obj in array)
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}
		UIButton[] array3 = UnityEngine.Object.FindObjectsOfType<UIButton>();
		foreach (UIButton uibutton in array3)
		{
			NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(this._currentScreen, uibutton.name, false);
			if (navigationUIData != null)
			{
				this.ReloadButton(uibutton, navigationUIData);
			}
		}
		if (this._focusObjectNodeMap != null)
		{
			this.focusObject = this._focusObjectNodeMap;
			UIButton component = this.focusObject.GetComponent<UIButton>();
			NavigationUIData navigationUIData2 = GameData.Instance.GetNavigationUIData(this._currentScreen, component.name, false);
			this.highlightController.ReloadHightLight(navigationUIData2.TypeHighlight, component, navigationUIData2.ScaleFactorHighlight);
			this.cursor.EnableArrow(true, component.transform);
			this.cursor.SetRotation(navigationUIData2.RotationArrow, component);
		}
		this.cursor.CheckEnabledCursor();
		this.highlightController.CheckIsConnectedGamePad();
	}

	// Token: 0x06002796 RID: 10134 RVA: 0x000BBC14 File Offset: 0x000B9E14
	private void ReloadButton(UIButton button, NavigationUIData nud)
	{
		UIKeyNavigationCustom uikeyNavigationCustom = button.gameObject.AddComponent<UIKeyNavigationCustom>();
		uikeyNavigationCustom.left = nud.LeftButton;
		uikeyNavigationCustom.right = nud.RightButton;
		uikeyNavigationCustom.up = nud.UpButton;
		uikeyNavigationCustom.down = nud.DownButton;
		if (nud.FirstClick)
		{
			this.highlightController.ReloadHightLight(nud.TypeHighlight, button, nud.ScaleFactorHighlight);
			this.focusObject = button.gameObject;
			this.cursor.EnableArrow(true, button.transform);
			this.cursor.SetRotation(nud.RotationArrow, button);
		}
	}

	// Token: 0x06002797 RID: 10135 RVA: 0x000BBCB0 File Offset: 0x000B9EB0
	public override void ReloadFocus()
	{
		UIKeyNavigationCustom[] array = UnityEngine.Object.FindObjectsOfType<UIKeyNavigationCustom>();
		foreach (UIKeyNavigationCustom obj in array)
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}
		this.cursor.padNavUI = this;
	}

	// Token: 0x06002798 RID: 10136 RVA: 0x000BBCF0 File Offset: 0x000B9EF0
	public override void LoadPopUp(string namePopUp, bool savePreviousState = true)
	{
		if (savePreviousState)
		{
			this._previousState.Push(this.focusObject);
			this._previousScreen.Push(this._currentScreen);
		}
		this.ReloadNavigationPopUp(namePopUp);
	}

	// Token: 0x06002799 RID: 10137 RVA: 0x000BBD24 File Offset: 0x000B9F24
	public override void UnLoadPopUp()
	{
		if (this._previousState.Count > 0)
		{
			GameObject gameObject = this._previousState.Pop();
			if (gameObject != null)
			{
				this.focusObject = gameObject;
				this._currentScreen = this._previousScreen.Pop();
				this.Focus(this.focusObject.GetComponent<UIButton>());
			}
		}
		else
		{
			this.highlightController.DisableHighlights();
			this.cursor.CursorEnabled = false;
		}
	}

	// Token: 0x0600279A RID: 10138 RVA: 0x000BBDA0 File Offset: 0x000B9FA0
	public override void ResetFocus()
	{
		this.focusObject = null;
	}

	// Token: 0x0600279B RID: 10139 RVA: 0x000BBDAC File Offset: 0x000B9FAC
	public override void DisableFocus()
	{
		this.highlightController.DisableHighlights();
		this.cursor.CursorEnabled = false;
	}

	// Token: 0x0600279C RID: 10140 RVA: 0x000BBDC8 File Offset: 0x000B9FC8
	public override void LooseFocus()
	{
		this.focusObject = null;
		this._previousState.Clear();
		this._previousScreen.Clear();
	}

	// Token: 0x0600279D RID: 10141 RVA: 0x000BBDE8 File Offset: 0x000B9FE8
	private void ConnectPad()
	{
		if (this._focusObjectNodeMap != null)
		{
			this.cursor.CursorEnabled = true;
			NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(this._currentScreen, this._focusObjectNodeMap.name, false);
			if (navigationUIData != null)
			{
				this.highlightController.ReloadHightLight(navigationUIData.TypeHighlight, this._focusObjectNodeMap.GetComponent<UIButton>(), navigationUIData.ScaleFactorHighlight);
			}
		}
		else if (this._focusObjectScrollView != null)
		{
			this.cursor.CursorEnabled = true;
			NavigationUIData navigationUIData2 = GameData.Instance.GetNavigationUIData(this._currentScreen, this._focusObjectNodeMap.name, false);
			if (navigationUIData2 != null)
			{
				this.highlightController.ReloadHightLight(navigationUIData2.TypeHighlight, this._focusObjectNodeMap.GetComponent<UIButton>(), navigationUIData2.ScaleFactorHighlight);
			}
			else
			{
				navigationUIData2 = GameData.Instance.GetNavigationUIData(KScreenNavigationUI.kGeneralElements, this._focusObjectNodeMap.name, false);
				if (navigationUIData2 != null)
				{
					this.highlightController.ReloadHightLight(navigationUIData2.TypeHighlight, this._focusObjectNodeMap.GetComponent<UIButton>(), navigationUIData2.ScaleFactorHighlight);
				}
			}
		}
		else if (this.focusObject != null)
		{
			this.cursor.CursorEnabled = true;
			NavigationUIData navigationUIData3 = GameData.Instance.GetNavigationUIData(this._currentScreen, this.focusObject.name, false);
			if (navigationUIData3 != null)
			{
				this.highlightController.ReloadHightLight(navigationUIData3.TypeHighlight, this.focusObject.GetComponent<UIButton>(), navigationUIData3.ScaleFactorHighlight);
			}
		}
	}

	// Token: 0x0600279E RID: 10142 RVA: 0x000BBF70 File Offset: 0x000BA170
	private void DisconnectPad()
	{
		this.cursor.CursorEnabled = false;
		this.highlightController.DisableHighlights();
	}

	// Token: 0x0600279F RID: 10143 RVA: 0x000BBF8C File Offset: 0x000BA18C
	private void OnDestroy()
	{
		this.controlInput.UnregisterEventPadConnected(new Action(this.ConnectPad));
		this.controlInput.UnregisterEventPadDisconnected(new Action(this.DisconnectPad));
	}

	// Token: 0x04001C4E RID: 7246
	private static readonly float kTimeToPress = 0.3f;

	// Token: 0x04001C4F RID: 7247
	private static readonly float kDeadZone = 0.2f;

	// Token: 0x04001C50 RID: 7248
	private GameObject _focusObjectScrollView;

	// Token: 0x04001C51 RID: 7249
	private GameObject _focusObjectNodeMap;

	// Token: 0x04001C52 RID: 7250
	private Stack<GameObject> _previousState = new Stack<GameObject>();

	// Token: 0x04001C53 RID: 7251
	private Stack<string> _previousScreen = new Stack<string>();

	// Token: 0x04001C54 RID: 7252
	private GameObject _previousStateGeneralScreen;

	// Token: 0x04001C55 RID: 7253
	private bool _lockPress;

	// Token: 0x04001C56 RID: 7254
	private bool _lockMove;

	// Token: 0x04001C57 RID: 7255
	private bool _canPress = true;

	// Token: 0x04001C58 RID: 7256
	private float _timeDelta;

	// Token: 0x04001C59 RID: 7257
	private string _currentScreen = KScreenNavigationUI.kSelectModeGame;

	// Token: 0x04001C5A RID: 7258
	private IPadControlInputManager controlInput;
}
