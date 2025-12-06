using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000ADC RID: 2780
public class UIController : MonoBehaviour
{
	// Token: 0x14000097 RID: 151
	// (add) Token: 0x06005231 RID: 21041 RVA: 0x0017B01C File Offset: 0x0017921C
	// (remove) Token: 0x06005232 RID: 21042 RVA: 0x0017B038 File Offset: 0x00179238
	public event LockCamera OnLockCamera;

	// Token: 0x17000910 RID: 2320
	// (get) Token: 0x06005233 RID: 21043 RVA: 0x0017B054 File Offset: 0x00179254
	public static UIController Instance
	{
		get
		{
			if (UIController.isShuttingDown)
			{
				return null;
			}
			if (UIController.instance == null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIController") as GameObject);
				UIController.instance = gameObject.GetComponent<UIController>();
				UnityEngine.Object.DontDestroyOnLoad(UIController.instance.gameObject);
			}
			return UIController.instance;
		}
	}

	// Token: 0x17000911 RID: 2321
	// (get) Token: 0x06005234 RID: 21044 RVA: 0x0017B0B4 File Offset: 0x001792B4
	public static bool IsValid
	{
		get
		{
			return UIController.instance != null && !UIController.isShuttingDown;
		}
	}

	// Token: 0x06005235 RID: 21045 RVA: 0x0017B0D4 File Offset: 0x001792D4
	private void OnApplicationQuit()
	{
		UIController.isShuttingDown = true;
	}

	// Token: 0x06005236 RID: 21046 RVA: 0x0017B0DC File Offset: 0x001792DC
	private void OnDestroy()
	{
		this.UnRegisterBackButton();
	}

	// Token: 0x06005237 RID: 21047 RVA: 0x0017B0E4 File Offset: 0x001792E4
	public ViewController GetTopView()
	{
		if (this._createdViews.Count > 0)
		{
			return this._createdViews[this._createdViews.Count];
		}
		return null;
	}

	// Token: 0x06005238 RID: 21048 RVA: 0x0017B110 File Offset: 0x00179310
	public void LockBackButton()
	{
		ProxyPadController.Instance.PadControlManager.LockPressed();
	}

	// Token: 0x06005239 RID: 21049 RVA: 0x0017B124 File Offset: 0x00179324
	public void UnLockBackButton()
	{
		ProxyPadController.Instance.PadControlManager.UnlockPressed();
	}

	// Token: 0x0600523A RID: 21050 RVA: 0x0017B138 File Offset: 0x00179338
	public void RegisterBackButtonToUIController()
	{
		this.LockBackButton();
		this.UnRegisterBackButton();
		ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.BACK, new Action(this.CloseCurrentScreenController));
		this.UnLockBackButton();
	}

	// Token: 0x0600523B RID: 21051 RVA: 0x0017B174 File Offset: 0x00179374
	public void RegisterBackButtonToSpecialUse(Action callbackAction, bool unlockBack = true)
	{
		this.LockBackButton();
		this.UnRegisterBackButton();
		ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.BACK, callbackAction);
		if (unlockBack)
		{
			this.UnLockBackButton();
		}
	}

	// Token: 0x0600523C RID: 21052 RVA: 0x0017B1AC File Offset: 0x001793AC
	public void UnRegisterBackButton()
	{
		ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.BACK, null);
	}

	// Token: 0x0600523D RID: 21053 RVA: 0x0017B1C0 File Offset: 0x001793C0
	public ViewController Push(POPUP_TYPE aType, bool enableBlocScreen = true)
	{
		this.LockCamera(true, false);
		ViewController viewController = null;
		while (this._viewStack.Count > 0 && !this._createdViews.ContainsKey(this._viewStack.Count))
		{
			this._viewStack.Pop();
		}
		if (this._viewStack.Count > 0)
		{
			this._createdViews[this._viewStack.Count].Show(false);
		}
		this._viewStack.Push(aType);
		if (!this._createdViews.ContainsKey(this._viewStack.Count))
		{
			viewController = this.CreateViewController(aType);
			this._createdViews.Add(this._viewStack.Count, viewController);
		}
		this.EnableBlockScreen(enableBlocScreen, true);
		if (enableBlocScreen)
		{
			this.UnLockBackButton();
		}
		return viewController;
	}

	// Token: 0x0600523E RID: 21054 RVA: 0x0017B29C File Offset: 0x0017949C
	public ViewController PopAndPush(POPUP_TYPE aType)
	{
		this.Pop(true);
		return this.Push(aType, true);
	}

	// Token: 0x0600523F RID: 21055 RVA: 0x0017B2B0 File Offset: 0x001794B0
	protected virtual ViewController CreateViewController(POPUP_TYPE aType)
	{
		return null;
	}

	// Token: 0x06005240 RID: 21056 RVA: 0x0017B2C0 File Offset: 0x001794C0
	public void Pop(bool notShowNextPopup = false)
	{
		if (this._viewStack.Count == 0)
		{
			return;
		}
		POPUP_TYPE popup_TYPE = this._viewStack.Pop();
		ViewController viewController = this._createdViews[this._viewStack.Count + 1];
		this._createdViews.Remove(this._viewStack.Count + 1);
		if (viewController != null)
		{
			viewController.Close();
		}
		if (this._viewStack.Count == 0)
		{
			this.EnableBlockScreen(false, true);
			this.UnlockCamera(false);
			if (this._currentScreenController != null)
			{
				this._currentScreenController.PreActiveObjectReload();
				this._currentScreenController.ReloadData();
			}
			this.UnLockBackButton();
			return;
		}
		if (notShowNextPopup)
		{
			return;
		}
		if (!this._createdViews.ContainsKey(this._viewStack.Count))
		{
			Debug.LogError(popup_TYPE + " should be in the dictionary! It has been removed or not pushed into it!");
		}
		this._createdViews[this._viewStack.Count].ReloadData();
		this._createdViews[this._viewStack.Count].Show(true);
		if (this._currentScreenController != null)
		{
			this._currentScreenController.PreActiveObjectReload();
			this._currentScreenController.ReloadData();
		}
		this.UnLockBackButton();
	}

	// Token: 0x06005241 RID: 21057 RVA: 0x0017B418 File Offset: 0x00179618
	public void PopUntil(POPUP_TYPE aType)
	{
		if (this._viewStack.Count > 0)
		{
			do
			{
				if (this._createdViews.ContainsKey(this._viewStack.Count))
				{
					if (this._createdViews[this._viewStack.Count] != null)
					{
						this._createdViews[this._viewStack.Count].Close();
					}
					this._createdViews.Remove(this._viewStack.Count);
				}
			}
			while (this._viewStack.Pop() != aType && this._viewStack.Count > 0);
		}
		if (this._viewStack.Count == 0)
		{
			this.EnableBlockScreen(false, true);
			this.UnlockCamera(true);
			if (this._currentScreenController != null)
			{
				this._currentScreenController.PreActiveObjectReload();
				this._currentScreenController.ReloadData();
			}
			this.UnLockBackButton();
			return;
		}
		this._createdViews[this._viewStack.Count].ReloadData();
		this._createdViews[this._viewStack.Count].Show(true);
		if (this._currentScreenController != null)
		{
			this._currentScreenController.PreActiveObjectReload();
			this._currentScreenController.ReloadData();
		}
		this.UnLockBackButton();
	}

	// Token: 0x06005242 RID: 21058 RVA: 0x0017B578 File Offset: 0x00179778
	public void SetInitialScreen(ScreenController screenController)
	{
		this._currentScreenController = screenController;
	}

	// Token: 0x06005243 RID: 21059 RVA: 0x0017B584 File Offset: 0x00179784
	public void PushScreen(ScreenController screenController)
	{
		ScreenController[] array = UnityEngine.Object.FindObjectsOfType<ScreenController>();
		foreach (ScreenController screenController2 in array)
		{
			if (!screenController.Equals(screenController2))
			{
				screenController2.Show(false);
			}
		}
		screenController.PreActiveObjectReload();
		screenController.Show(true);
		screenController.ReloadData();
		this._currentScreenController = screenController;
		this.UnLockBackButton();
	}

	// Token: 0x06005244 RID: 21060 RVA: 0x0017B5EC File Offset: 0x001797EC
	public void SetCheckPoint()
	{
		this._checkPoint = this._viewStack.Peek();
	}

	// Token: 0x06005245 RID: 21061 RVA: 0x0017B600 File Offset: 0x00179800
	public void RemoveUntilCheckPoint()
	{
		this.PopUntil(this._checkPoint);
	}

	// Token: 0x06005246 RID: 21062 RVA: 0x0017B610 File Offset: 0x00179810
	public void ShowBlockScreen(bool isBlack = true)
	{
		this.popupTouchBackground.SetActive(true);
		this.popupTouchBackground.transform.GetChild(0).GetComponent<UISprite>().enabled = isBlack;
	}

	// Token: 0x06005247 RID: 21063 RVA: 0x0017B648 File Offset: 0x00179848
	public void HideBlockScreen()
	{
		this.popupTouchBackground.transform.GetChild(0).GetComponent<UISprite>().enabled = true;
		this.popupTouchBackground.SetActive(false);
	}

	// Token: 0x06005248 RID: 21064 RVA: 0x0017B680 File Offset: 0x00179880
	public void ShowTopBlockScreen()
	{
		this.popupTouchBackgroundTop.SetActive(true);
	}

	// Token: 0x06005249 RID: 21065 RVA: 0x0017B690 File Offset: 0x00179890
	public void HideTopBlockScreen()
	{
		this.popupTouchBackgroundTop.SetActive(false);
	}

	// Token: 0x0600524A RID: 21066 RVA: 0x0017B6A0 File Offset: 0x001798A0
	public void EnableBlockScreen(bool enable, bool isBlack = true)
	{
		if (enable)
		{
			this.ShowBlockScreen(isBlack);
		}
		else
		{
			this.HideBlockScreen();
		}
	}

	// Token: 0x0600524B RID: 21067 RVA: 0x0017B6BC File Offset: 0x001798BC
	public virtual bool ShowSpin(string text, int timeout = 0, Action timeoutAction = null)
	{
		return true;
	}

	// Token: 0x0600524C RID: 21068 RVA: 0x0017B6C0 File Offset: 0x001798C0
	public virtual void HideSpin()
	{
	}

	// Token: 0x0600524D RID: 21069 RVA: 0x0017B6C4 File Offset: 0x001798C4
	public virtual void CloseCurrentScreenController()
	{
	}

	// Token: 0x0600524E RID: 21070 RVA: 0x0017B6C8 File Offset: 0x001798C8
	public void LockCamera(bool disableCamera, bool resetPos = false)
	{
		if (this.OnLockCamera != null)
		{
			this.OnLockCamera(true, disableCamera, resetPos);
		}
	}

	// Token: 0x0600524F RID: 21071 RVA: 0x0017B6E4 File Offset: 0x001798E4
	public void UnlockCamera(bool resetPos = true)
	{
		if (this.OnLockCamera != null)
		{
			this.OnLockCamera(false, true, resetPos);
		}
	}

	// Token: 0x06005250 RID: 21072 RVA: 0x0017B700 File Offset: 0x00179900
	private void OnLevelWasLoaded(int level)
	{
		this.PopUntil(POPUP_TYPE.BASE);
	}

	// Token: 0x06005251 RID: 21073 RVA: 0x0017B70C File Offset: 0x0017990C
	public bool ViewControllerExists(POPUP_TYPE aType)
	{
		return this._viewStack.Contains(aType);
	}

	// Token: 0x06005252 RID: 21074 RVA: 0x0017B71C File Offset: 0x0017991C
	public bool HasViewControllersOpeneded()
	{
		return this._viewStack.Count > 0;
	}

	// Token: 0x06005253 RID: 21075 RVA: 0x0017B72C File Offset: 0x0017992C
	public bool IsTopViewController(POPUP_TYPE popup)
	{
		return this.HasViewControllersOpeneded() && this._viewStack.Peek() == popup;
	}

	// Token: 0x06005254 RID: 21076 RVA: 0x0017B74C File Offset: 0x0017994C
	public virtual void CheckPopupPriorities(Action callback)
	{
	}

	// Token: 0x040042C8 RID: 17096
	private static UIController instance;

	// Token: 0x040042C9 RID: 17097
	private static bool isShuttingDown;

	// Token: 0x040042CA RID: 17098
	public GameObject sceneParent;

	// Token: 0x040042CB RID: 17099
	public GameObject popupParent;

	// Token: 0x040042CC RID: 17100
	public GameObject popupTouchBackground;

	// Token: 0x040042CD RID: 17101
	public GameObject popupTouchBackgroundTop;

	// Token: 0x040042CE RID: 17102
	public GameObject notificationObject;

	// Token: 0x040042CF RID: 17103
	protected ScreenController _currentScreenController;

	// Token: 0x040042D0 RID: 17104
	protected Dictionary<int, ViewController> _createdViews = new Dictionary<int, ViewController>();

	// Token: 0x040042D1 RID: 17105
	protected Stack<POPUP_TYPE> _viewStack = new Stack<POPUP_TYPE>();

	// Token: 0x040042D2 RID: 17106
	private POPUP_TYPE _checkPoint;

	// Token: 0x040042D3 RID: 17107
	public ConnectivityIconController ConnectivityController;
}
