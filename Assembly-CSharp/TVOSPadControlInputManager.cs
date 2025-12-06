using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004C4 RID: 1220
public class TVOSPadControlInputManager : IPadControlInputManager
{
	// Token: 0x060027EB RID: 10219 RVA: 0x000BC6B4 File Offset: 0x000BA8B4
	private void Awake()
	{
		base.Init();
	}

	// Token: 0x060027EC RID: 10220 RVA: 0x000BC6BC File Offset: 0x000BA8BC
	public override void CheckPads()
	{
		base.StartCoroutine(base.CheckForControllers());
	}

	// Token: 0x060027ED RID: 10221 RVA: 0x000BC6CC File Offset: 0x000BA8CC
	private void Start()
	{
	}

	// Token: 0x060027EE RID: 10222 RVA: 0x000BC6D0 File Offset: 0x000BA8D0
	private void Update()
	{
		if (!this._gamePadsConnected)
		{
			return;
		}
		if (this._timeToChangeDragon >= 0f)
		{
			this._timeToChangeDragon += Time.deltaTime;
			if (this._timeToChangeDragon >= TVOSPadControlInputManager.kMaxTimeToApplyTap)
			{
				this._timeToChangeDragon = -1f;
			}
		}
		this.CheckGyro();
		this.CheckTap();
		foreach (KeyValuePair<string, ButtonControlInput> keyValuePair in this._buttonDictionary)
		{
			keyValuePair.Value.Update();
		}
		this.CheckSwipe();
		this.CheckMenuButton();
	}

	// Token: 0x060027EF RID: 10223 RVA: 0x000BC79C File Offset: 0x000BA99C
	protected override void InitButtons()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		cInput.ResetInputs();
		bool flag = false;
		if (GameData.Instance.GetContainerGamePadData().GamePads.ContainsKey(this._nameJoystick))
		{
			Dictionary<string, ContainerGamePadData.ButtonData> dictionary = GameData.Instance.GetContainerGamePadData().GamePads[this._nameJoystick];
			foreach (KeyValuePair<string, ContainerGamePadData.ButtonData> keyValuePair in dictionary)
			{
				string idButton = keyValuePair.Value.IdButton;
				if (idButton.Contains("axis") && !flag)
				{
					if (idButton.Contains("x_"))
					{
						text = idButton;
					}
					else
					{
						text2 = idButton;
					}
					if (text != string.Empty && text2 != string.Empty)
					{
						flag = true;
						base.CreateJoystickControlInput(this._nameJoystick, text, text2);
					}
				}
				else
				{
					base.CreateButtonControlInput(idButton, keyValuePair.Value.KeyButton, keyValuePair.Value.SecondaryKeyButton);
				}
			}
		}
	}

	// Token: 0x060027F0 RID: 10224 RVA: 0x000BC8E0 File Offset: 0x000BAAE0
	private bool CanApplyTap()
	{
		return this._timeToChangeDragon == -1f;
	}

	// Token: 0x060027F1 RID: 10225 RVA: 0x000BC8F0 File Offset: 0x000BAAF0
	private void CheckTap()
	{
		if (Input.touchCount > 0)
		{
			if (Input.GetTouch(0).phase == TouchPhase.Began)
			{
				this._phase = TouchPhase.Began;
			}
			else if (Input.GetTouch(0).phase == TouchPhase.Moved || Input.GetTouch(0).phase == TouchPhase.Canceled || (base.GetButton(IPadControlInputManager.kGameFlyname, true) != null && base.GetButton(IPadControlInputManager.kGameFlyname, true).Pressed))
			{
				this._phase = TouchPhase.Canceled;
			}
			else if (Input.GetTouch(0).phase == TouchPhase.Ended && this._phase == TouchPhase.Began)
			{
				this._phase = TouchPhase.Canceled;
			}
		}
	}

	// Token: 0x060027F2 RID: 10226 RVA: 0x000BC9A8 File Offset: 0x000BABA8
	private void CheckGyro()
	{
		if (Input.gyro.userAcceleration.magnitude >= TVOSPadControlInputManager.kMaxAccelGyro && this._callbackGyro != null)
		{
			this._callbackGyro();
		}
	}

	// Token: 0x060027F3 RID: 10227 RVA: 0x000BC9E8 File Offset: 0x000BABE8
	private void CheckMenuButton()
	{
		if (this._multipleTouch)
		{
			return;
		}
		if (base.GetButton(IPadControlInputManager.kMenu, true).JustPressed || this._timePress > -1f)
		{
			if (this._timePress == -1f)
			{
				this._timePress = 0f;
			}
			this._timePress += Time.fixedDeltaTime;
			if (base.GetButton(IPadControlInputManager.kMenu, true).JustPressed)
			{
				this._tapsPressMenu++;
			}
			else if (this._timePress >= TVOSPadControlInputManager.kMaxTimeToPress)
			{
				if (this._tapsPressMenu == 1)
				{
					if (this._callbackMenu != null)
					{
						this._callbackMenu();
					}
				}
				else if (this._tapsPressMenu > 1 && this._callbackAdminPanel != null)
				{
					this._callbackAdminPanel();
				}
				base.StartCoroutine(this.OnFreezeTapsMenu());
				this._timePress = -1f;
				this._tapsPressMenu = 0;
			}
		}
		if (base.GetButton(IPadControlInputManager.kMenu, true).JustReleased && this._tapsPressMenu == 2)
		{
			if (this._callbackAdminPanel != null)
			{
				this._callbackAdminPanel();
			}
			base.StartCoroutine(this.OnFreezeTapsMenu());
			this._timePress = -1f;
			this._tapsPressMenu = 0;
		}
	}

	// Token: 0x060027F4 RID: 10228 RVA: 0x000BCB4C File Offset: 0x000BAD4C
	private IEnumerator OnFreezeTapsMenu()
	{
		this._multipleTouch = true;
		yield return new WaitForSeconds(0.2f);
		this._multipleTouch = false;
		yield break;
	}

	// Token: 0x060027F5 RID: 10229 RVA: 0x000BCB68 File Offset: 0x000BAD68
	private void CheckSwipe()
	{
		if (base.GetButton(IPadControlInputManager.kGamePadUp, true) != null && base.GetButton(IPadControlInputManager.kGamePadUp, true).Pressed && !this._buttonSwipes.Contains(base.GetButton(IPadControlInputManager.kGamePadUp, true)))
		{
			this._buttonSwipes.Add(base.GetButton(IPadControlInputManager.kGamePadUp, true));
		}
		if (base.GetButton(IPadControlInputManager.kGamePadRight, true) != null && base.GetButton(IPadControlInputManager.kGamePadRight, true).Pressed && !this._buttonSwipes.Contains(base.GetButton(IPadControlInputManager.kGamePadRight, true)))
		{
			this._buttonSwipes.Add(base.GetButton(IPadControlInputManager.kGamePadRight, true));
		}
		if (base.GetButton(IPadControlInputManager.kGamePadLeft, true) != null && base.GetButton(IPadControlInputManager.kGamePadLeft, true).Pressed && !this._buttonSwipes.Contains(base.GetButton(IPadControlInputManager.kGamePadLeft, true)))
		{
			this._buttonSwipes.Add(base.GetButton(IPadControlInputManager.kGamePadLeft, true));
		}
		if (base.GetButton(IPadControlInputManager.kGamePadDown, true) != null && base.GetButton(IPadControlInputManager.kGamePadDown, true).Pressed && !this._buttonSwipes.Contains(base.GetButton(IPadControlInputManager.kGamePadDown, true)))
		{
			this._buttonSwipes.Add(base.GetButton(IPadControlInputManager.kGamePadDown, true));
		}
		if (this._buttonSwipes.Count > 0)
		{
			this._timeSwipe += Time.deltaTime;
			if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
			{
				this._maxAccel = Mathf.Max(new float[]
				{
					Input.GetTouch(0).deltaPosition.magnitude
				});
			}
			if (this._timeSwipe >= TVOSPadControlInputManager.kMaxTimeSwipe)
			{
				this._timeSwipe = 0f;
				this._maxAccel = 0f;
				this._buttonSwipes.Clear();
			}
			else if (this._buttonSwipes.Count >= 2 && Input.touchCount == 0)
			{
				if (this._maxAccel >= TVOSPadControlInputManager.kMaxLengthToSwipe && this.CallbackTap != null)
				{
					if (base.GetButton(IPadControlInputManager.kGamePadUp, true).Pressed)
					{
						this.CallbackTap(true);
					}
					else
					{
						this.CallbackTap(false);
					}
				}
				this._maxAccel = 0f;
				this._timeSwipe = 0f;
				this._buttonSwipes.Clear();
			}
		}
	}

	// Token: 0x060027F6 RID: 10230 RVA: 0x000BCE0C File Offset: 0x000BB00C
	public override bool ButtonJustPressed(string button, bool checkPad = true)
	{
		ButtonControlInput button2 = base.GetButton(button, checkPad);
		return button2 != null && button2.JustPressed;
	}

	// Token: 0x060027F7 RID: 10231 RVA: 0x000BCE30 File Offset: 0x000BB030
	public override void RegisterEventJustPressed(string button, Action callback)
	{
		ButtonControlInput button2 = base.GetButton(button, true);
		if (button2 != null)
		{
			button2.EventJustPressed += callback;
		}
	}

	// Token: 0x060027F8 RID: 10232 RVA: 0x000BCE54 File Offset: 0x000BB054
	public override void UnRegisterEventJustPressed(string button, Action callback)
	{
		ButtonControlInput button2 = base.GetButton(button, true);
		if (button2 != null)
		{
			button2.EventJustPressed -= callback;
		}
	}

	// Token: 0x060027F9 RID: 10233 RVA: 0x000BCE78 File Offset: 0x000BB078
	public override Vector2 GetJoystickValue(string joystick)
	{
		JoystickControlInput joystick2 = base.GetJoystick(joystick);
		if (joystick2 != null)
		{
			Vector2 vec = joystick2.GetVec();
			float x = vec.x;
			float x2 = -vec.y;
			vec.x = x2;
			vec.y = x;
			return vec;
		}
		return Vector2.zero;
	}

	// Token: 0x060027FA RID: 10234 RVA: 0x000BCEC4 File Offset: 0x000BB0C4
	public override void RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad type, Action callback)
	{
		switch (type)
		{
		case IPadControlInputManager.TypeSpecialEventPad.SWIPE:
			this._callbackSwipe = (Action)Delegate.Combine(this._callbackSwipe, callback);
			break;
		case IPadControlInputManager.TypeSpecialEventPad.GYRO:
			this._callbackGyro = (Action)Delegate.Combine(this._callbackGyro, callback);
			break;
		case IPadControlInputManager.TypeSpecialEventPad.MENU:
			this._callbackMenu = callback;
			break;
		case IPadControlInputManager.TypeSpecialEventPad.ADMINPANEL:
			this._callbackAdminPanel = (Action)Delegate.Combine(this._callbackAdminPanel, callback);
			break;
		}
	}

	// Token: 0x060027FB RID: 10235 RVA: 0x000BCF58 File Offset: 0x000BB158
	public override void UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad type, Action callback = null)
	{
		switch (type)
		{
		case IPadControlInputManager.TypeSpecialEventPad.SWIPE:
			this._callbackSwipe = null;
			break;
		case IPadControlInputManager.TypeSpecialEventPad.GYRO:
			this._callbackGyro = null;
			break;
		case IPadControlInputManager.TypeSpecialEventPad.MENU:
			this._callbackMenu = null;
			break;
		case IPadControlInputManager.TypeSpecialEventPad.ADMINPANEL:
			this._callbackAdminPanel = null;
			break;
		}
	}

	// Token: 0x060027FC RID: 10236 RVA: 0x000BCFBC File Offset: 0x000BB1BC
	public override bool ButtonPressed(string button, bool checkPad = true)
	{
		ButtonControlInput button2 = base.GetButton(button, checkPad);
		return button2 != null && button2.Pressed;
	}

	// Token: 0x060027FD RID: 10237 RVA: 0x000BCFE0 File Offset: 0x000BB1E0
	public override bool GamePadIsConnected()
	{
		return base.GamePadConnected;
	}

	// Token: 0x060027FE RID: 10238 RVA: 0x000BCFE8 File Offset: 0x000BB1E8
	public override void EnableTouchesPad(bool enabled)
	{
	}

	// Token: 0x04001CAA RID: 7338
	private Action _callbackSwipe;

	// Token: 0x04001CAB RID: 7339
	public CallbackTapCorners CallbackTap;

	// Token: 0x04001CAC RID: 7340
	private Action _callbackGyro;

	// Token: 0x04001CAD RID: 7341
	private Action _callbackMenu;

	// Token: 0x04001CAE RID: 7342
	private Action _callbackAdminPanel;

	// Token: 0x04001CAF RID: 7343
	private static readonly float kMaxLengthToSwipe = 200f;

	// Token: 0x04001CB0 RID: 7344
	private static readonly float kMaxAccelGyro = 1f;

	// Token: 0x04001CB1 RID: 7345
	private static readonly float kMaxTimeToApplyTap = 2f;

	// Token: 0x04001CB2 RID: 7346
	private static readonly float kMaxTimeToPress = 0.5f;

	// Token: 0x04001CB3 RID: 7347
	private static readonly float kMaxTimeSwipe = 0.5f;

	// Token: 0x04001CB4 RID: 7348
	private bool _multipleTouch;

	// Token: 0x04001CB5 RID: 7349
	private int _tapsPressMenu;

	// Token: 0x04001CB6 RID: 7350
	private float _timePress = -1f;

	// Token: 0x04001CB7 RID: 7351
	private float _timeSwipe;

	// Token: 0x04001CB8 RID: 7352
	private float _maxAccel = -1000f;

	// Token: 0x04001CB9 RID: 7353
	private float _timeToChangeDragon = -1f;

	// Token: 0x04001CBA RID: 7354
	private List<ButtonControlInput> _buttonSwipes = new List<ButtonControlInput>();

	// Token: 0x04001CBB RID: 7355
	private TouchPhase _phase = TouchPhase.Canceled;
}
