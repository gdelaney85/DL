using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004B5 RID: 1205
public class IOSPadControlInputManager : IPadControlInputManager
{
	// Token: 0x06002770 RID: 10096 RVA: 0x000BAA3C File Offset: 0x000B8C3C
	private void Awake()
	{
		base.Init();
	}

	// Token: 0x06002771 RID: 10097 RVA: 0x000BAA44 File Offset: 0x000B8C44
	public override void CheckPads()
	{
		base.StartCoroutine(base.CheckForControllers());
	}

	// Token: 0x06002772 RID: 10098 RVA: 0x000BAA54 File Offset: 0x000B8C54
	private void Start()
	{
		this.names = Enum.GetValues(typeof(KeyCode));
	}

	// Token: 0x06002773 RID: 10099 RVA: 0x000BAA6C File Offset: 0x000B8C6C
	private void Update()
	{
		if (!this._gamePadsConnected)
		{
			return;
		}
		foreach (object obj in this.names)
		{
			if (obj.ToString().Contains("Joystick") && Input.GetKey((KeyCode)((int)obj)))
			{
				if (Input.touchCount > 0)
				{
					Debug.Log(Input.GetTouch(0).position);
				}
				Debug.Log(obj);
			}
		}
		foreach (KeyValuePair<string, ButtonControlInput> keyValuePair in this._buttonDictionary)
		{
			keyValuePair.Value.Update();
		}
		this.CheckMenuButton();
	}

	// Token: 0x06002774 RID: 10100 RVA: 0x000BAB90 File Offset: 0x000B8D90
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

	// Token: 0x06002775 RID: 10101 RVA: 0x000BACD4 File Offset: 0x000B8ED4
	private void CheckMenuButton()
	{
		if (this.ButtonJustPressed(IPadControlInputManager.kMenu, true) && this._callbackMenu != null)
		{
			this._callbackMenu();
		}
	}

	// Token: 0x06002776 RID: 10102 RVA: 0x000BAD00 File Offset: 0x000B8F00
	public override bool ButtonJustPressed(string button, bool checkPad = true)
	{
		ButtonControlInput button2 = base.GetButton(button, checkPad);
		return button2 != null && button2.JustPressed;
	}

	// Token: 0x06002777 RID: 10103 RVA: 0x000BAD24 File Offset: 0x000B8F24
	public override void RegisterEventJustPressed(string button, Action callback)
	{
		if (!this.GamePadIsConnected())
		{
			this._callbacksNotRegisteredButtons[button] = callback;
			return;
		}
		ButtonControlInput button2 = base.GetButton(button, true);
		if (button2 != null)
		{
			button2.EventJustPressed += callback;
		}
	}

	// Token: 0x06002778 RID: 10104 RVA: 0x000BAD60 File Offset: 0x000B8F60
	public override void UnRegisterEventJustPressed(string button, Action callback)
	{
		this._callbacksNotRegisteredButtons[button] = null;
		ButtonControlInput button2 = base.GetButton(button, true);
		if (button2 != null)
		{
			button2.EventJustPressed -= callback;
		}
	}

	// Token: 0x06002779 RID: 10105 RVA: 0x000BAD90 File Offset: 0x000B8F90
	public override Vector2 GetJoystickValue(string joystick)
	{
		JoystickControlInput joystick2 = base.GetJoystick(joystick);
		if (joystick2 != null)
		{
			return joystick2.GetVec();
		}
		return Vector2.zero;
	}

	// Token: 0x0600277A RID: 10106 RVA: 0x000BADB8 File Offset: 0x000B8FB8
	public override void RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad type, Action callback)
	{
		if (!this.GamePadIsConnected())
		{
			this._callbacksNotRegisteredSpecialEvents[type] = callback;
			return;
		}
		if (type == IPadControlInputManager.TypeSpecialEventPad.MENU)
		{
			this.RegisterEventJustPressed(IPadControlInputManager.kMenu, callback);
		}
	}

	// Token: 0x0600277B RID: 10107 RVA: 0x000BAE00 File Offset: 0x000B9000
	public override void UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad type, Action callback = null)
	{
		this._callbacksNotRegisteredSpecialEvents[type] = null;
		if (type == IPadControlInputManager.TypeSpecialEventPad.MENU)
		{
			this.UnRegisterEventJustPressed(IPadControlInputManager.kMenu, callback);
		}
	}

	// Token: 0x0600277C RID: 10108 RVA: 0x000BAE3C File Offset: 0x000B903C
	public override bool ButtonPressed(string button, bool checkPad = true)
	{
		ButtonControlInput button2 = base.GetButton(button, checkPad);
		return button2 != null && button2.Pressed;
	}

	// Token: 0x0600277D RID: 10109 RVA: 0x000BAE60 File Offset: 0x000B9060
	public override bool GamePadIsConnected()
	{
		return base.GamePadConnected;
	}

	// Token: 0x0600277E RID: 10110 RVA: 0x000BAE68 File Offset: 0x000B9068
	protected override void RegisterPendentsEvents()
	{
		foreach (KeyValuePair<IPadControlInputManager.TypeSpecialEventPad, Action> keyValuePair in this._callbacksNotRegisteredSpecialEvents)
		{
			if (keyValuePair.Value != null)
			{
				this.RegisterSpecialEvent(keyValuePair.Key, keyValuePair.Value);
			}
		}
		foreach (KeyValuePair<string, Action> keyValuePair2 in this._callbacksNotRegisteredButtons)
		{
			if (keyValuePair2.Value != null)
			{
				this.RegisterEventJustPressed(keyValuePair2.Key, keyValuePair2.Value);
			}
		}
	}

	// Token: 0x04001C4C RID: 7244
	private Action _callbackMenu;

	// Token: 0x04001C4D RID: 7245
	private Array names;
}
