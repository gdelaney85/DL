using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004B1 RID: 1201
public class ControlInputManager : MonoBehaviour
{
	// Token: 0x0600274E RID: 10062 RVA: 0x000BA26C File Offset: 0x000B846C
	protected void Init()
	{
		this.InitDictionaries();
	}

	// Token: 0x0600274F RID: 10063 RVA: 0x000BA274 File Offset: 0x000B8474
	protected void InitDictionaries()
	{
		this._buttonDictionary = new Dictionary<string, ButtonControlInput>();
		this._joystickDictionary = new Dictionary<string, JoystickControlInput>();
	}

	// Token: 0x06002750 RID: 10064 RVA: 0x000BA28C File Offset: 0x000B848C
	private void Awake()
	{
		this.Init();
	}

	// Token: 0x06002751 RID: 10065 RVA: 0x000BA294 File Offset: 0x000B8494
	public virtual void RegisterEventPadConnected(Action callback)
	{
		this._callbackConnectPad = (Action)Delegate.Combine(this._callbackConnectPad, callback);
	}

	// Token: 0x06002752 RID: 10066 RVA: 0x000BA2B0 File Offset: 0x000B84B0
	public virtual void RegisterEventPadDisconnected(Action callback)
	{
		this._callbackDisconnectPad = (Action)Delegate.Combine(this._callbackDisconnectPad, callback);
	}

	// Token: 0x06002753 RID: 10067 RVA: 0x000BA2CC File Offset: 0x000B84CC
	public virtual void UnregisterEventPadConnected(Action callback)
	{
		this._callbackConnectPad = (Action)Delegate.Remove(this._callbackConnectPad, callback);
	}

	// Token: 0x06002754 RID: 10068 RVA: 0x000BA2E8 File Offset: 0x000B84E8
	public virtual void UnregisterEventPadDisconnected(Action callback)
	{
		this._callbackDisconnectPad = (Action)Delegate.Remove(this._callbackDisconnectPad, callback);
	}

	// Token: 0x06002755 RID: 10069 RVA: 0x000BA304 File Offset: 0x000B8504
	protected virtual void InitButtons()
	{
	}

	// Token: 0x06002756 RID: 10070 RVA: 0x000BA308 File Offset: 0x000B8508
	protected IEnumerator CheckForControllers()
	{
		for (;;)
		{
			string[] controllers = Input.GetJoystickNames();
			if (!this._gamePadsConnected && controllers.Length > 0)
			{
				this._nameJoystick = controllers[0];
				this._gamePadsConnected = true;
				if (this._callbackConnectPad != null)
				{
					this._callbackConnectPad();
				}
				this._nameJoystick = this._nameJoystick.ToLower();
				this._nameJoystick = this._nameJoystick.Replace(" ", "_");
				this._nameJoystick = GameData.Instance.GetContainerGamePadData().GetConvertedJoystickStandarName(this._nameJoystick);
				this.InitButtons();
				this.RegisterPendentsEvents();
			}
			else if (this._gamePadsConnected && controllers.Length == 0)
			{
				this._gamePadsConnected = false;
				if (this._callbackDisconnectPad != null)
				{
					this._callbackDisconnectPad();
				}
			}
			yield return new WaitForSeconds(1f);
		}
		yield break;
	}

	// Token: 0x06002757 RID: 10071 RVA: 0x000BA324 File Offset: 0x000B8524
	protected ButtonControlInput CreateButtonControlInput(string axeName, string key, string keySecondary)
	{
		if (this._buttonDictionary.ContainsKey(axeName))
		{
			return this._buttonDictionary[axeName];
		}
		if (keySecondary != string.Empty)
		{
			cInput.SetKey(axeName, key, keySecondary);
		}
		else
		{
			cInput.SetKey(axeName, key);
		}
		try
		{
			cInput.GetButton(axeName);
		}
		catch (Exception)
		{
			return null;
		}
		ButtonControlInput buttonControlInput = new ButtonControlInput(axeName);
		this._buttonDictionary.Add(axeName, buttonControlInput);
		return buttonControlInput;
	}

	// Token: 0x06002758 RID: 10072 RVA: 0x000BA3C4 File Offset: 0x000B85C4
	protected JoystickControlInput CreateJoystickControlInput(string joystickName, string axisXName, string axisYName)
	{
		if (this._joystickDictionary.ContainsKey(joystickName))
		{
			return this._joystickDictionary[joystickName];
		}
		cInput.SetAxis(axisXName, "left", "right");
		cInput.SetAxis(axisYName, "down", "up");
		try
		{
			cInput.GetAxis(axisXName);
			cInput.GetAxis(axisYName);
		}
		catch (Exception)
		{
			return null;
		}
		JoystickControlInput joystickControlInput = new JoystickControlInput(axisXName, axisYName);
		this._joystickDictionary.Add(joystickName, joystickControlInput);
		return joystickControlInput;
	}

	// Token: 0x06002759 RID: 10073 RVA: 0x000BA468 File Offset: 0x000B8668
	protected JoystickControlInput GetJoystick(string name)
	{
		if (!this.GamePadConnected)
		{
			return null;
		}
		return this._joystickDictionary[name];
	}

	// Token: 0x0600275A RID: 10074 RVA: 0x000BA484 File Offset: 0x000B8684
	protected ButtonControlInput GetButton(string name, bool checkPad = true)
	{
		if (!this.GamePadConnected && checkPad)
		{
			return null;
		}
		return this._buttonDictionary[name];
	}

	// Token: 0x170005CE RID: 1486
	// (get) Token: 0x0600275B RID: 10075 RVA: 0x000BA4A8 File Offset: 0x000B86A8
	protected bool GamePadConnected
	{
		get
		{
			return this._gamePadsConnected;
		}
	}

	// Token: 0x0600275C RID: 10076 RVA: 0x000BA4B0 File Offset: 0x000B86B0
	public string GetJoystickName()
	{
		return this._nameJoystick;
	}

	// Token: 0x0600275D RID: 10077 RVA: 0x000BA4B8 File Offset: 0x000B86B8
	protected virtual void RegisterPendentsEvents()
	{
	}

	// Token: 0x04001C3C RID: 7228
	protected Dictionary<string, ButtonControlInput> _buttonDictionary;

	// Token: 0x04001C3D RID: 7229
	protected Dictionary<string, JoystickControlInput> _joystickDictionary;

	// Token: 0x04001C3E RID: 7230
	protected bool _gamePadsConnected;

	// Token: 0x04001C3F RID: 7231
	protected Action _callbackConnectPad;

	// Token: 0x04001C40 RID: 7232
	protected Action _callbackDisconnectPad;

	// Token: 0x04001C41 RID: 7233
	protected string _nameJoystick = string.Empty;
}
