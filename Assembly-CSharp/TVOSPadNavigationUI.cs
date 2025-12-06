using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004C5 RID: 1221
public class TVOSPadNavigationUI : IPadNavigationUI
{
	// Token: 0x06002801 RID: 10241 RVA: 0x000BD034 File Offset: 0x000BB234
	private void Awake()
	{
	}

	// Token: 0x06002802 RID: 10242 RVA: 0x000BD038 File Offset: 0x000BB238
	private void Start()
	{
		this.cursor.padNavUI = this;
		this.controlInput = ProxyPadController.Instance.PadControlManager;
	}

	// Token: 0x06002803 RID: 10243 RVA: 0x000BD058 File Offset: 0x000BB258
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

	// Token: 0x06002804 RID: 10244 RVA: 0x000BD098 File Offset: 0x000BB298
	private void CheckMovements()
	{
		if (!this._canPress)
		{
			this._timeDelta += ((!(GameController.instance != null)) ? Time.deltaTime : Time.fixedDeltaTime);
			if (this._timeDelta >= TVOSPadNavigationUI.kTimeToPress)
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
		if (joystickValue.y > 0.8f)
		{
			UIKeyNavigationCustom component = this.focusObject.GetComponent<UIKeyNavigationCustom>();
			if (component && !this._lockMove)
			{
				this.ChangeFocus(component.up, IPadNavigationUI.PressTypeButton.UP);
			}
		}
		else if (joystickValue.y < -0.8f)
		{
			UIKeyNavigationCustom component2 = this.focusObject.GetComponent<UIKeyNavigationCustom>();
			if (component2 && !this._lockMove)
			{
				this.ChangeFocus(component2.down, IPadNavigationUI.PressTypeButton.DOWN);
			}
		}
		else if (joystickValue.x < -0.8f)
		{
			UIKeyNavigationCustom component3 = this.focusObject.GetComponent<UIKeyNavigationCustom>();
			if (component3 && !this._lockMove)
			{
				this.ChangeFocus(component3.left, IPadNavigationUI.PressTypeButton.LEFT);
			}
		}
		else if (joystickValue.x > 0.8f)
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

	// Token: 0x06002805 RID: 10245 RVA: 0x000BD310 File Offset: 0x000BB510
	public override void LockPress()
	{
		this._lockPress = true;
	}

	// Token: 0x06002806 RID: 10246 RVA: 0x000BD31C File Offset: 0x000BB51C
	public override void UnlockPress()
	{
		this._lockPress = false;
	}

	// Token: 0x06002807 RID: 10247 RVA: 0x000BD328 File Offset: 0x000BB528
	public override void LockMovement()
	{
		this._lockMove = true;
	}

	// Token: 0x06002808 RID: 10248 RVA: 0x000BD334 File Offset: 0x000BB534
	public override void UnlockMovement()
	{
		this._lockMove = false;
	}

	// Token: 0x06002809 RID: 10249 RVA: 0x000BD340 File Offset: 0x000BB540
	private void ApplyPress()
	{
		this._canPress = false;
	}

	// Token: 0x0600280A RID: 10250 RVA: 0x000BD34C File Offset: 0x000BB54C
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

	// Token: 0x0600280B RID: 10251 RVA: 0x000BD3B8 File Offset: 0x000BB5B8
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

	// Token: 0x0600280C RID: 10252 RVA: 0x000BD4A0 File Offset: 0x000BB6A0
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

	// Token: 0x0600280D RID: 10253 RVA: 0x000BD5F0 File Offset: 0x000BB7F0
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

	// Token: 0x0600280E RID: 10254 RVA: 0x000BD670 File Offset: 0x000BB870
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

	// Token: 0x0600280F RID: 10255 RVA: 0x000BD814 File Offset: 0x000BBA14
	public override void SetDragonFocus(GameObject focus)
	{
		this._focusObjectNodeMap = focus;
	}

	// Token: 0x06002810 RID: 10256 RVA: 0x000BD820 File Offset: 0x000BBA20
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

	// Token: 0x06002811 RID: 10257 RVA: 0x000BD8F0 File Offset: 0x000BBAF0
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

	// Token: 0x06002812 RID: 10258 RVA: 0x000BD978 File Offset: 0x000BBB78
	public override void LoadDefaultConfig()
	{
		this._previousStateGeneralScreen = null;
	}

	// Token: 0x06002813 RID: 10259 RVA: 0x000BD984 File Offset: 0x000BBB84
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

	// Token: 0x06002814 RID: 10260 RVA: 0x000BDAD0 File Offset: 0x000BBCD0
	public override void ForceFocusButton(string button)
	{
		GameObject gameObject = GameObject.Find(button);
		if (gameObject != null)
		{
			this.focusObject = gameObject;
			this.Focus(gameObject.GetComponent<UIButton>());
		}
	}

	// Token: 0x06002815 RID: 10261 RVA: 0x000BDB04 File Offset: 0x000BBD04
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

	// Token: 0x06002816 RID: 10262 RVA: 0x000BDC64 File Offset: 0x000BBE64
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

	// Token: 0x06002817 RID: 10263 RVA: 0x000BDD00 File Offset: 0x000BBF00
	public override void ReloadFocus()
	{
		UIKeyNavigationCustom[] array = UnityEngine.Object.FindObjectsOfType<UIKeyNavigationCustom>();
		foreach (UIKeyNavigationCustom obj in array)
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}
		this.cursor.padNavUI = this;
	}

	// Token: 0x06002818 RID: 10264 RVA: 0x000BDD40 File Offset: 0x000BBF40
	public override void LoadPopUp(string namePopUp, bool savePreviousState = true)
	{
		if (savePreviousState)
		{
			this._previousState.Push(this.focusObject);
			this._previousScreen.Push(this._currentScreen);
		}
		this.ReloadNavigationPopUp(namePopUp);
	}

	// Token: 0x06002819 RID: 10265 RVA: 0x000BDD74 File Offset: 0x000BBF74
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

	// Token: 0x0600281A RID: 10266 RVA: 0x000BDDF0 File Offset: 0x000BBFF0
	public override void ResetFocus()
	{
		this.focusObject = null;
	}

	// Token: 0x0600281B RID: 10267 RVA: 0x000BDDFC File Offset: 0x000BBFFC
	public override void DisableFocus()
	{
		this.highlightController.DisableHighlights();
		this.cursor.CursorEnabled = false;
	}

	// Token: 0x0600281C RID: 10268 RVA: 0x000BDE18 File Offset: 0x000BC018
	public override void LooseFocus()
	{
		this.focusObject = null;
		this._previousState.Clear();
		this._previousScreen.Clear();
	}

	// Token: 0x04001CBC RID: 7356
	private static readonly float kTimeToPress = 0.3f;

	// Token: 0x04001CBD RID: 7357
	private GameObject _focusObjectScrollView;

	// Token: 0x04001CBE RID: 7358
	private GameObject _focusObjectNodeMap;

	// Token: 0x04001CBF RID: 7359
	private Stack<GameObject> _previousState = new Stack<GameObject>();

	// Token: 0x04001CC0 RID: 7360
	private Stack<string> _previousScreen = new Stack<string>();

	// Token: 0x04001CC1 RID: 7361
	private GameObject _previousStateGeneralScreen;

	// Token: 0x04001CC2 RID: 7362
	private bool _lockPress;

	// Token: 0x04001CC3 RID: 7363
	private bool _lockMove;

	// Token: 0x04001CC4 RID: 7364
	private bool _canPress = true;

	// Token: 0x04001CC5 RID: 7365
	private float _timeDelta;

	// Token: 0x04001CC6 RID: 7366
	private string _currentScreen = KScreenNavigationUI.kSelectModeGame;

	// Token: 0x04001CC7 RID: 7367
	private IPadControlInputManager controlInput;
}
