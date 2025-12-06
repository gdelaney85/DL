using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004B7 RID: 1207
public class IPadControlInputManager : ControlInputManager
{
	// Token: 0x060027A2 RID: 10146 RVA: 0x000BC05C File Offset: 0x000BA25C
	public void LockPressed()
	{
		this._lockPressed = true;
	}

	// Token: 0x060027A3 RID: 10147 RVA: 0x000BC068 File Offset: 0x000BA268
	public void UnlockPressed()
	{
		this._lockPressed = false;
	}

	// Token: 0x060027A4 RID: 10148 RVA: 0x000BC074 File Offset: 0x000BA274
	public void LockMovement()
	{
		this._lockMovement = true;
	}

	// Token: 0x060027A5 RID: 10149 RVA: 0x000BC080 File Offset: 0x000BA280
	public void UnlockMovement()
	{
		this._lockMovement = false;
	}

	// Token: 0x060027A6 RID: 10150 RVA: 0x000BC08C File Offset: 0x000BA28C
	public virtual bool ButtonJustPressed(string button, bool checkPad = true)
	{
		return false;
	}

	// Token: 0x060027A7 RID: 10151 RVA: 0x000BC090 File Offset: 0x000BA290
	public virtual void RegisterEventJustPressed(string button, Action callback)
	{
	}

	// Token: 0x060027A8 RID: 10152 RVA: 0x000BC094 File Offset: 0x000BA294
	public virtual void UnRegisterEventJustPressed(string button, Action callback)
	{
	}

	// Token: 0x060027A9 RID: 10153 RVA: 0x000BC098 File Offset: 0x000BA298
	public virtual Vector2 GetJoystickValue(string joystick)
	{
		return Vector2.zero;
	}

	// Token: 0x060027AA RID: 10154 RVA: 0x000BC0A0 File Offset: 0x000BA2A0
	public virtual void RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad type, Action callback)
	{
	}

	// Token: 0x060027AB RID: 10155 RVA: 0x000BC0A4 File Offset: 0x000BA2A4
	public virtual void UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad type, Action callback = null)
	{
	}

	// Token: 0x060027AC RID: 10156 RVA: 0x000BC0A8 File Offset: 0x000BA2A8
	public virtual bool ButtonPressed(string button, bool checkPad = true)
	{
		return false;
	}

	// Token: 0x060027AD RID: 10157 RVA: 0x000BC0AC File Offset: 0x000BA2AC
	public virtual bool GamePadIsConnected()
	{
		return false;
	}

	// Token: 0x060027AE RID: 10158 RVA: 0x000BC0B0 File Offset: 0x000BA2B0
	public virtual void EnableTouchesPad(bool enabled)
	{
	}

	// Token: 0x060027AF RID: 10159 RVA: 0x000BC0B4 File Offset: 0x000BA2B4
	public virtual void CheckPads()
	{
	}

	// Token: 0x04001C5B RID: 7259
	public static string kGameJumpname = "a_button";

	// Token: 0x04001C5C RID: 7260
	public static string kGameFlyname = "b_button";

	// Token: 0x04001C5D RID: 7261
	public static string kGameAttackname = "x_button";

	// Token: 0x04001C5E RID: 7262
	public static string kGamePadLeft = "dpad_left";

	// Token: 0x04001C5F RID: 7263
	public static string kGamePadRight = "dpad_right";

	// Token: 0x04001C60 RID: 7264
	public static string kGamePadUp = "dpad_up";

	// Token: 0x04001C61 RID: 7265
	public static string kGamePadDown = "dpad_down";

	// Token: 0x04001C62 RID: 7266
	public static string kGamePadSubmit = "a_button";

	// Token: 0x04001C63 RID: 7267
	public static string kBackButtonAndroid = "BackAndroid";

	// Token: 0x04001C64 RID: 7268
	public static string kMenu = "start_button";

	// Token: 0x04001C65 RID: 7269
	protected bool _lockPressed;

	// Token: 0x04001C66 RID: 7270
	protected bool _lockMovement;

	// Token: 0x04001C67 RID: 7271
	protected Dictionary<IPadControlInputManager.TypeSpecialEventPad, Action> _callbacksNotRegisteredSpecialEvents = new Dictionary<IPadControlInputManager.TypeSpecialEventPad, Action>();

	// Token: 0x04001C68 RID: 7272
	protected Dictionary<string, Action> _callbacksNotRegisteredButtons = new Dictionary<string, Action>();

	// Token: 0x020004B8 RID: 1208
	public enum TypeSpecialEventPad
	{
		// Token: 0x04001C6A RID: 7274
		SWIPE,
		// Token: 0x04001C6B RID: 7275
		TAP,
		// Token: 0x04001C6C RID: 7276
		GYRO,
		// Token: 0x04001C6D RID: 7277
		MENU,
		// Token: 0x04001C6E RID: 7278
		ADMINPANEL,
		// Token: 0x04001C6F RID: 7279
		BACK
	}
}
