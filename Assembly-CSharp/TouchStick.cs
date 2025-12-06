using System;
using UnityEngine;

// Token: 0x0200001F RID: 31
[Serializable]
public class TouchStick : TouchableControl
{
	// Token: 0x1700000C RID: 12
	// (get) Token: 0x06000111 RID: 273 RVA: 0x00008B54 File Offset: 0x00006D54
	public bool dynamicVisible
	{
		get
		{
			return this.animAlpha.cur > 0.01f;
		}
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00008B68 File Offset: 0x00006D68
	public bool Pressed()
	{
		return this.pressedCur;
	}

	// Token: 0x06000113 RID: 275 RVA: 0x00008B70 File Offset: 0x00006D70
	public bool JustPressed()
	{
		return this.pressedCur && !this.pressedPrev;
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00008B8C File Offset: 0x00006D8C
	public bool JustReleased()
	{
		return !this.pressedCur && this.pressedPrev;
	}

	// Token: 0x06000115 RID: 277 RVA: 0x00008BA4 File Offset: 0x00006DA4
	public float GetTilt()
	{
		return this.tilt;
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00008BAC File Offset: 0x00006DAC
	public float GetAngle()
	{
		return this.angle;
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00008BB4 File Offset: 0x00006DB4
	public Vector2 GetVec()
	{
		return this.posRaw;
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00008BBC File Offset: 0x00006DBC
	public Vector2 GetNormalizedVec()
	{
		return this.dirVec;
	}

	// Token: 0x06000119 RID: 281 RVA: 0x00008BC4 File Offset: 0x00006DC4
	public Vector2 GetVecEx(TouchStick.StickPosMode vis)
	{
		float dirCodeAngle = this.angle;
		float num = this.tilt;
		switch (vis)
		{
		case TouchStick.StickPosMode.FULL_ANALOG:
			return this.posRaw;
		case TouchStick.StickPosMode.ANALOG_8WAY:
			dirCodeAngle = TouchStick.GetDirCodeAngle(this.dir8way);
			num = ((this.dir8way == TouchStick.StickDir.NEUTRAL) ? 0f : num);
			break;
		case TouchStick.StickPosMode.ANALOG_4WAY:
			dirCodeAngle = TouchStick.GetDirCodeAngle(this.dir4way);
			num = ((this.dir4way == TouchStick.StickDir.NEUTRAL) ? 0f : num);
			break;
		case TouchStick.StickPosMode.DIGITAL_8WAY:
			dirCodeAngle = TouchStick.GetDirCodeAngle(this.dir8way);
			num = (float)((this.dir8way == TouchStick.StickDir.NEUTRAL) ? 0 : 1);
			break;
		case TouchStick.StickPosMode.DIGITAL_4WAY:
			dirCodeAngle = TouchStick.GetDirCodeAngle(this.dir4way);
			num = (float)((this.dir4way == TouchStick.StickDir.NEUTRAL) ? 0 : 1);
			break;
		}
		return TouchStick.RotateVec2(new Vector2(0f, 1f), dirCodeAngle) * num;
	}

	// Token: 0x0600011A RID: 282 RVA: 0x00008CC0 File Offset: 0x00006EC0
	public Vector3 GetVec3d(bool normalized, float orientByAngle)
	{
		Vector2 pos = (!normalized) ? this.posRaw : this.dirVec;
		if (orientByAngle != 0f)
		{
			pos = TouchStick.RotateVec2(pos, orientByAngle);
		}
		return new Vector3(pos.x, 0f, pos.y);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x00008D10 File Offset: 0x00006F10
	public Vector3 GetVec3d(TouchStick.Vec3DMode vecMode, bool normalized, float orientByAngle)
	{
		Vector2 pos = (!normalized) ? this.posRaw : this.dirVec;
		if (orientByAngle != 0f)
		{
			pos = TouchStick.RotateVec2(pos, orientByAngle);
		}
		if (vecMode == TouchStick.Vec3DMode.XZ)
		{
			return new Vector3(pos.x, 0f, pos.y);
		}
		if (vecMode != TouchStick.Vec3DMode.XY)
		{
			return Vector3.zero;
		}
		return new Vector3(pos.x, pos.y, 0f);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x00008D94 File Offset: 0x00006F94
	public Vector3 GetVec3d(TouchStick.Vec3DMode vecMode, bool normalized)
	{
		return this.GetVec3d(vecMode, normalized, 0f);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00008DA4 File Offset: 0x00006FA4
	public TouchStick.StickDir GetDigitalDir(bool eightWayMode)
	{
		return (!eightWayMode) ? this.dir4way : this.dir8way;
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00008DC0 File Offset: 0x00006FC0
	public TouchStick.StickDir GetDigitalDir()
	{
		return this.dir8way;
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00008DC8 File Offset: 0x00006FC8
	public TouchStick.StickDir GetFourWayDir()
	{
		return this.dir4way;
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00008DD0 File Offset: 0x00006FD0
	public TouchStick.StickDir GetPrevDigitalDir(bool eightWayMode = true)
	{
		return (!eightWayMode) ? this.dir4wayPrev : this.dir8wayPrev;
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00008DEC File Offset: 0x00006FEC
	public TouchStick.StickDir GetPrevDigitalDir()
	{
		return this.dir8wayPrev;
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00008DF4 File Offset: 0x00006FF4
	public TouchStick.StickDir GetPrevFourWayDir()
	{
		return this.dir4wayPrev;
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00008DFC File Offset: 0x00006FFC
	public bool DigitalJustChanged(bool eightWayMode)
	{
		return (!eightWayMode) ? (this.dir4way != this.dir4wayPrev) : (this.dir8way != this.dir8wayPrev);
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00008E2C File Offset: 0x0000702C
	public bool DigitalJustChanged()
	{
		return this.dir8way != this.dir8wayPrev;
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00008E40 File Offset: 0x00007040
	public bool FourWayJustChanged()
	{
		return this.dir4way != this.dir4wayPrev;
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00008E54 File Offset: 0x00007054
	private static bool KeyCodeInDir(KeyCode keyCode, TouchStick.StickDir dir)
	{
		if (dir == TouchStick.StickDir.NEUTRAL)
		{
			return false;
		}
		switch (keyCode)
		{
		case KeyCode.A:
			break;
		default:
			switch (keyCode)
			{
			case KeyCode.UpArrow:
				break;
			case KeyCode.DownArrow:
				goto IL_6A;
			case KeyCode.RightArrow:
				goto IL_96;
			case KeyCode.LeftArrow:
				goto IL_80;
			default:
				if (keyCode == KeyCode.S)
				{
					goto IL_6A;
				}
				if (keyCode != KeyCode.W)
				{
					return false;
				}
				break;
			}
			return dir == TouchStick.StickDir.U || dir == TouchStick.StickDir.UL || dir == TouchStick.StickDir.UR;
			IL_6A:
			return dir == TouchStick.StickDir.D || dir == TouchStick.StickDir.DL || dir == TouchStick.StickDir.DR;
		case KeyCode.D:
			goto IL_96;
		}
		IL_80:
		return dir == TouchStick.StickDir.L || dir == TouchStick.StickDir.DL || dir == TouchStick.StickDir.UL;
		IL_96:
		return dir == TouchStick.StickDir.R || dir == TouchStick.StickDir.DR || dir == TouchStick.StickDir.UR;
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00008F10 File Offset: 0x00007110
	public float GetAxis(string name)
	{
		bool flag = false;
		return this.GetAxisEx(name, out flag);
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00008F28 File Offset: 0x00007128
	public float GetAxisEx(string name, out bool supported)
	{
		if (!this.enableGetAxis)
		{
			supported = false;
			return 0f;
		}
		if (name == this.axisHorzName)
		{
			supported = true;
			return (!this.axisHorzFlip) ? this.posRaw.x : (-this.posRaw.x);
		}
		if (name == this.axisVertName)
		{
			supported = true;
			return (!this.axisVertFlip) ? this.posRaw.y : (-this.posRaw.y);
		}
		supported = false;
		return 0f;
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00008FCC File Offset: 0x000071CC
	public bool GetButton(string buttonName)
	{
		bool flag = false;
		return this.GetButtonEx(buttonName, out flag);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00008FE4 File Offset: 0x000071E4
	public bool GetButtonDown(string buttonName)
	{
		bool flag = false;
		return this.GetButtonDownEx(buttonName, out flag);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00008FFC File Offset: 0x000071FC
	public bool GetButtonUp(string buttonName)
	{
		bool flag = false;
		return this.GetButtonUpEx(buttonName, out flag);
	}

	// Token: 0x0600012C RID: 300 RVA: 0x00009014 File Offset: 0x00007214
	public bool GetButtonEx(string buttonName, out bool buttonSupported)
	{
		return (buttonSupported = (this.enableGetButton && buttonName == this.getButtonName)) && this.Pressed();
	}

	// Token: 0x0600012D RID: 301 RVA: 0x00009050 File Offset: 0x00007250
	public bool GetButtonDownEx(string buttonName, out bool buttonSupported)
	{
		return (buttonSupported = (this.enableGetButton && buttonName == this.getButtonName)) && this.JustPressed();
	}

	// Token: 0x0600012E RID: 302 RVA: 0x0000908C File Offset: 0x0000728C
	public bool GetButtonUpEx(string buttonName, out bool buttonSupported)
	{
		return (buttonSupported = (this.enableGetButton && buttonName == this.getButtonName)) && this.JustReleased();
	}

	// Token: 0x0600012F RID: 303 RVA: 0x000090C8 File Offset: 0x000072C8
	public bool GetKey(KeyCode key)
	{
		return this.enableGetKey && key != KeyCode.None && (((key == this.getKeyCodePress || key == this.getKeyCodePressAlt) && this.Pressed()) || (this.dir8way != TouchStick.StickDir.NEUTRAL && this.CheckKeyCode(key, this.dir8way)));
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00009128 File Offset: 0x00007328
	public bool GetKeyDown(KeyCode key)
	{
		return this.enableGetKey && key != KeyCode.None && (((key == this.getKeyCodePress || key == this.getKeyCodePressAlt) && this.JustPressed()) || (this.dir8way != this.dir8wayPrev && this.CheckKeyCode(key, this.dir8way) && !this.CheckKeyCode(key, this.dir8wayPrev)));
	}

	// Token: 0x06000131 RID: 305 RVA: 0x000091A4 File Offset: 0x000073A4
	public bool GetKeyUp(KeyCode key)
	{
		return this.enableGetKey && key != KeyCode.None && (((key == this.getKeyCodePress || key == this.getKeyCodePressAlt) && this.JustReleased()) || (this.dir8way != this.dir8wayPrev && !this.CheckKeyCode(key, this.dir8way) && this.CheckKeyCode(key, this.dir8wayPrev)));
	}

	// Token: 0x06000132 RID: 306 RVA: 0x0000921C File Offset: 0x0000741C
	public bool GetKeyEx(KeyCode key, out bool keySupported)
	{
		keySupported = this.IsKeySupported(key);
		return this.GetKey(key);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00009230 File Offset: 0x00007430
	public bool GetKeyDownEx(KeyCode key, out bool keySupported)
	{
		keySupported = this.IsKeySupported(key);
		return this.GetKeyDown(key);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00009244 File Offset: 0x00007444
	public bool GetKeyUpEx(KeyCode key, out bool keySupported)
	{
		keySupported = this.IsKeySupported(key);
		return this.GetKeyUp(key);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00009258 File Offset: 0x00007458
	public bool IsKeySupported(KeyCode key)
	{
		return !this.enableGetKey || key == this.getKeyCodePress || key == this.getKeyCodePressAlt || key == this.getKeyCodeUp || key == this.getKeyCodeUpAlt || key == this.getKeyCodeDown || key == this.getKeyCodeDownAlt || key == this.getKeyCodeLeft || key == this.getKeyCodeLeftAlt || key == this.getKeyCodeRight || key == this.getKeyCodeRightAlt;
	}

	// Token: 0x06000136 RID: 310 RVA: 0x000092EC File Offset: 0x000074EC
	private bool CheckKeyCode(KeyCode key, TouchStick.StickDir dir)
	{
		if (dir == TouchStick.StickDir.NEUTRAL)
		{
			return false;
		}
		if (key == this.getKeyCodeUp || key == this.getKeyCodeUpAlt)
		{
			return dir == TouchStick.StickDir.U || dir == TouchStick.StickDir.UL || dir == TouchStick.StickDir.UR;
		}
		if (key == this.getKeyCodeDown || key == this.getKeyCodeDownAlt)
		{
			return dir == TouchStick.StickDir.D || dir == TouchStick.StickDir.DL || dir == TouchStick.StickDir.DR;
		}
		if (key == this.getKeyCodeLeft || key == this.getKeyCodeLeftAlt)
		{
			return dir == TouchStick.StickDir.L || dir == TouchStick.StickDir.DL || dir == TouchStick.StickDir.UL;
		}
		return (key == this.getKeyCodeRight || key == this.getKeyCodeRightAlt) && (dir == TouchStick.StickDir.R || dir == TouchStick.StickDir.DR || dir == TouchStick.StickDir.UR);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x000093BC File Offset: 0x000075BC
	public void SetDynamicMode(bool dynamicMode)
	{
		if (this.dynamicMode != dynamicMode)
		{
			this.dynamicMode = dynamicMode;
			this.joy.SetLayoutDirtyFlag();
		}
	}

	// Token: 0x06000138 RID: 312 RVA: 0x000093DC File Offset: 0x000075DC
	public override void Enable(bool skipAnimation)
	{
		this.enabled = true;
		this.AnimateParams((!this.overrideScale) ? this.joy.releasedStickHatScale : this.releasedHatScale, (!this.overrideScale) ? this.joy.releasedStickBaseScale : this.releasedBaseScale, (!this.overrideColors) ? this.joy.defaultReleasedStickHatColor : this.releasedHatColor, (!this.overrideColors) ? this.joy.defaultReleasedStickBaseColor : this.releasedBaseColor, (float)((!this.dynamicMode) ? 1 : 0), (!skipAnimation) ? ((!this.overrideAnimDuration) ? this.joy.enableAnimDuration : this.enableAnimDuration) : 0f);
	}

	// Token: 0x06000139 RID: 313 RVA: 0x000094C0 File Offset: 0x000076C0
	public override void Disable(bool skipAnimation)
	{
		this.enabled = false;
		this.ReleaseTouches();
		this.AnimateParams((!this.overrideScale) ? this.joy.disabledStickHatScale : this.disabledHatScale, (!this.overrideScale) ? this.joy.disabledStickBaseScale : this.disabledBaseScale, (!this.overrideColors) ? this.joy.defaultDisabledStickHatColor : this.disabledHatColor, (!this.overrideColors) ? this.joy.defaultDisabledStickBaseColor : this.disabledBaseColor, (float)((!this.dynamicMode) ? 1 : 0), (!skipAnimation) ? ((!this.overrideAnimDuration) ? this.joy.disableAnimDuration : this.disableAnimDuration) : 0f);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x000095A8 File Offset: 0x000077A8
	public override void Show(bool skipAnim)
	{
		this.visible = true;
		this.AnimateParams((!this.overrideScale) ? ((!this.enabled) ? this.joy.disabledStickHatScale : this.joy.releasedStickHatScale) : ((!this.enabled) ? this.disabledHatScale : this.releasedHatScale), (!this.overrideScale) ? ((!this.enabled) ? this.joy.disabledStickBaseScale : this.joy.releasedStickBaseScale) : ((!this.enabled) ? this.disabledBaseScale : this.releasedBaseScale), (!this.overrideColors) ? ((!this.enabled) ? this.joy.defaultDisabledStickHatColor : this.joy.defaultReleasedStickHatColor) : ((!this.enabled) ? this.disabledHatColor : this.releasedHatColor), (!this.overrideColors) ? ((!this.enabled) ? this.joy.defaultDisabledStickBaseColor : this.joy.defaultReleasedStickBaseColor) : ((!this.enabled) ? this.disabledBaseColor : this.releasedBaseColor), (float)((!this.dynamicMode) ? 1 : ((!this.Pressed()) ? 0 : 1)), (!skipAnim) ? ((!this.overrideAnimDuration) ? this.joy.showAnimDuration : this.showAnimDuration) : 0f);
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00009760 File Offset: 0x00007960
	public override void Hide(bool skipAnim)
	{
		this.visible = false;
		this.ReleaseTouches();
		Color end = this.animHatColor.end;
		Color end2 = this.animBaseColor.end;
		this.AnimateParams(this.animHatScale.end, this.animBaseScale.end, end, end2, 0f, (!skipAnim) ? ((!this.overrideAnimDuration) ? this.joy.hideAnimDuration : this.hideAnimDuration) : 0f);
	}

	// Token: 0x0600013C RID: 316 RVA: 0x000097E8 File Offset: 0x000079E8
	public void SetRect(Rect r)
	{
		Vector2 center = r.center;
		float num = Mathf.Min(r.width, r.height) / 2f;
		if (!this.dynamicMode && (this.posPx != center || this.radPx != num))
		{
			this.posPx = center;
			this.radPx = num;
			this.OnReset();
		}
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00009854 File Offset: 0x00007A54
	public override void ResetRect()
	{
		if (!this.dynamicMode)
		{
			this.posPx = this.layoutPosPx;
			this.radPx = this.layoutRadPx;
		}
		else if (this.DLAnchored)
		{
			this.posPx = new Vector2(this.GetScreenRad() + 15f, (float)Screen.height - this.GetScreenRad() - 15f);
		}
	}

	// Token: 0x0600013E RID: 318 RVA: 0x000098C0 File Offset: 0x00007AC0
	public Rect GetRect(bool getAutoRect)
	{
		return TouchController.GetCenRect((!getAutoRect) ? this.posPx : this.layoutPosPx, ((!getAutoRect) ? this.radPx : this.layoutRadPx) * 2f);
	}

	// Token: 0x0600013F RID: 319 RVA: 0x000098FC File Offset: 0x00007AFC
	public Rect GetRect()
	{
		return this.GetRect(false);
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00009908 File Offset: 0x00007B08
	public Vector2 GetScreenPos()
	{
		return this.posPx;
	}

	// Token: 0x06000141 RID: 321 RVA: 0x00009910 File Offset: 0x00007B10
	public float GetScreenRad()
	{
		return this.radPx;
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00009918 File Offset: 0x00007B18
	public Rect GetHatDisplayRect(bool applyScale)
	{
		return TouchController.GetCenRect(this.posPx + TouchStick.InternalToScreenPos(this.displayPos) * this.radPx * this.hatMoveScale, 2f * this.radPx * ((!applyScale) ? 1f : this.animHatScale.cur));
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00009980 File Offset: 0x00007B80
	public Rect GetHatDisplayRect()
	{
		return this.GetHatDisplayRect(true);
	}

	// Token: 0x06000144 RID: 324 RVA: 0x0000998C File Offset: 0x00007B8C
	public Rect GetBaseDisplayRect(bool applyScale = true)
	{
		return TouchController.GetCenRect(this.posPx, this.radPx * 2f * ((!applyScale) ? 1f : this.animBaseScale.cur));
	}

	// Token: 0x06000145 RID: 325 RVA: 0x000099C4 File Offset: 0x00007BC4
	public Rect GetBaseDisplayRect()
	{
		return this.GetBaseDisplayRect(true);
	}

	// Token: 0x06000146 RID: 326 RVA: 0x000099D0 File Offset: 0x00007BD0
	public Color GetHatColor()
	{
		return this.animHatColor.cur;
	}

	// Token: 0x06000147 RID: 327 RVA: 0x000099E0 File Offset: 0x00007BE0
	public Color GetBaseColor()
	{
		return this.animBaseColor.cur;
	}

	// Token: 0x06000148 RID: 328 RVA: 0x000099F0 File Offset: 0x00007BF0
	public int GetGUIDepth()
	{
		return this.joy.guiDepth + this.guiDepth + ((!this.Pressed()) ? 0 : this.joy.guiPressedOfs);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00009A24 File Offset: 0x00007C24
	public Texture2D GetBaseDisplayTex()
	{
		return (!this.enabled || !this.Pressed()) ? this.releasedBaseImg : this.pressedBaseImg;
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00009A50 File Offset: 0x00007C50
	public Texture2D GetHatDisplayTex()
	{
		return (!this.enabled || !this.Pressed()) ? this.releasedHatImg : this.pressedHatImg;
	}

	// Token: 0x0600014B RID: 331 RVA: 0x00009A7C File Offset: 0x00007C7C
	public static bool IsDiagonalAxis(TouchStick.StickDir dir)
	{
		return (dir - TouchStick.StickDir.U & 1) == 1;
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00009A88 File Offset: 0x00007C88
	public static float GetDirCodeAngle(TouchStick.StickDir d)
	{
		if (d < TouchStick.StickDir.U || d > TouchStick.StickDir.UL)
		{
			return 0f;
		}
		return (float)(d - TouchStick.StickDir.U) * 45f;
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00009AA8 File Offset: 0x00007CA8
	public static TouchStick.StickDir GetDirCodeFromAngle(float ang, bool as8way)
	{
		ang += ((!as8way) ? 45f : 22.5f);
		ang = TouchStick.NormalizeAnglePositive(ang);
		if (as8way)
		{
			if (ang < 45f)
			{
				return TouchStick.StickDir.U;
			}
			if (ang < 90f)
			{
				return TouchStick.StickDir.UR;
			}
			if (ang < 135f)
			{
				return TouchStick.StickDir.R;
			}
			if (ang < 180f)
			{
				return TouchStick.StickDir.DR;
			}
			if (ang < 225f)
			{
				return TouchStick.StickDir.D;
			}
			if (ang < 270f)
			{
				return TouchStick.StickDir.DL;
			}
			if (ang < 315f)
			{
				return TouchStick.StickDir.L;
			}
			return TouchStick.StickDir.UL;
		}
		else
		{
			if (ang < 90f)
			{
				return TouchStick.StickDir.U;
			}
			if (ang < 180f)
			{
				return TouchStick.StickDir.R;
			}
			if (ang < 270f)
			{
				return TouchStick.StickDir.D;
			}
			return TouchStick.StickDir.L;
		}
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00009B64 File Offset: 0x00007D64
	private void AnimateParams(float hatScale, float baseScale, Color hatColor, Color baseColor, float alpha, float duration)
	{
		if (duration <= 0f)
		{
			this.animTimer.Reset(0f);
			this.animTimer.Disable();
			this.animHatColor.Reset(hatColor);
			this.animHatScale.Reset(hatScale);
			this.animBaseColor.Reset(baseColor);
			this.animBaseScale.Reset(baseScale);
			this.animAlpha.Reset(alpha);
			this.displayPosStart = (this.displayPos = ((!this.Pressed()) ? Vector2.zero : this.GetVecEx(this.stickVis)));
		}
		else
		{
			this.animTimer.Start(duration);
			this.animHatScale.MoveTo(hatScale);
			this.animHatColor.MoveTo(hatColor);
			this.animBaseScale.MoveTo(baseScale);
			this.animBaseColor.MoveTo(baseColor);
			this.animAlpha.MoveTo(alpha);
		}
	}

	// Token: 0x0600014F RID: 335 RVA: 0x00009C58 File Offset: 0x00007E58
	public override void Init(TouchController joy)
	{
		base.Init(joy);
		this.OnReset();
		if (this.initiallyDisabled)
		{
			this.Disable(true);
		}
		if (this.initiallyHidden)
		{
			this.Hide(true);
		}
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00009C98 File Offset: 0x00007E98
	public override void OnReset()
	{
		this.pressedCur = false;
		this.pressedPrev = false;
		this.touchId = -1;
		this.dir4way = TouchStick.StickDir.NEUTRAL;
		this.dir8way = TouchStick.StickDir.NEUTRAL;
		this.dir4wayLastNonNeutral = TouchStick.StickDir.NEUTRAL;
		this.dir8wayLastNonNeutral = TouchStick.StickDir.NEUTRAL;
		this.dir4wayPrev = TouchStick.StickDir.NEUTRAL;
		this.dir8wayPrev = TouchStick.StickDir.NEUTRAL;
		this.touchCanceled = false;
		this.SetInternalPos(Vector2.zero);
		this.tilt = 0f;
		this.dirVec = Vector2.zero;
		this.posRaw = Vector2.zero;
		this.displayPos = Vector2.zero;
		this.displayPosStart = Vector2.zero;
		this.AnimateParams((!this.overrideScale) ? this.joy.releasedStickHatScale : this.releasedHatScale, (!this.overrideScale) ? this.joy.releasedStickBaseScale : this.releasedBaseScale, (!this.overrideColors) ? this.joy.defaultReleasedStickHatColor : this.releasedHatColor, (!this.overrideColors) ? this.joy.defaultReleasedStickBaseColor : this.releasedBaseColor, (float)((!this.dynamicMode) ? 1 : 0), 0f);
		if (!this.enabled)
		{
			this.Disable(true);
		}
		if (!this.visible)
		{
			this.Hide(true);
		}
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00009DF4 File Offset: 0x00007FF4
	public static Vector2 InternalToScreenPos(Vector2 internalStickPos)
	{
		internalStickPos.y = -internalStickPos.y;
		return internalStickPos;
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00009E08 File Offset: 0x00008008
	private void SetPollPos(Vector2 pos, bool screenPos)
	{
		if (screenPos)
		{
			if (this.DLFollowFinger && Vector2.Distance(pos, this.posPx) > this.DLFollowRadius)
			{
				if (this.DLFollowDelay)
				{
					this.posPx = Vector2.Lerp(this.posPx, pos + (this.posPx - pos).normalized * this.DLFollowRadius, 0.05f);
				}
				else
				{
					this.posPx = pos + (this.posPx - pos).normalized * this.DLFollowRadius;
				}
			}
			pos = (pos - this.posPx) / this.radPx;
			pos.y = -pos.y;
		}
		this.pollPos = pos;
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00009EE4 File Offset: 0x000080E4
	private void SetInternalPos(Vector2 pos)
	{
		this.pollPos = pos;
		if (this.disableX)
		{
			pos.x = 0f;
		}
		if (this.disableY)
		{
			pos.y = 0f;
		}
		float num = Mathf.Clamp01(pos.magnitude);
		Vector2 normalized = this.dirVec;
		float num2 = this.safeAngle;
		if (num > 0.01f)
		{
			normalized = pos.normalized;
			num2 = Mathf.Atan2(normalized.x, normalized.y) * 57.29578f;
		}
		if (num > ((this.dir8way != TouchStick.StickDir.NEUTRAL) ? this.joy.stickDigitalLeaveThresh : this.joy.stickDigitalEnterThresh))
		{
			if (this.dir8wayLastNonNeutral == TouchStick.StickDir.NEUTRAL)
			{
				this.dir4way = TouchStick.GetDirCodeFromAngle(num2, false);
				this.dir8way = TouchStick.GetDirCodeFromAngle(num2, true);
			}
			else if (num > this.joy.stickDigitalEnterThresh)
			{
				float dirCodeAngle = TouchStick.GetDirCodeAngle(this.dir8wayLastNonNeutral);
				if (Mathf.Abs(Mathf.DeltaAngle(dirCodeAngle, num2)) > 22.5f + this.joy.stickMagnetAngleMargin)
				{
					this.dir8way = TouchStick.GetDirCodeFromAngle(num2, true);
				}
				else
				{
					this.dir8way = this.dir8wayLastNonNeutral;
				}
				float dirCodeAngle2 = TouchStick.GetDirCodeAngle(this.dir4wayLastNonNeutral);
				if (Mathf.Abs(Mathf.DeltaAngle(dirCodeAngle2, num2)) > 45f + this.joy.stickMagnetAngleMargin)
				{
					this.dir4way = TouchStick.GetDirCodeFromAngle(num2, false);
				}
				else
				{
					this.dir4way = this.dir4wayLastNonNeutral;
				}
			}
		}
		else
		{
			this.dir4way = TouchStick.StickDir.NEUTRAL;
			this.dir8way = TouchStick.StickDir.NEUTRAL;
		}
		if (this.dir4way != TouchStick.StickDir.NEUTRAL)
		{
			this.dir4wayLastNonNeutral = this.dir4way;
		}
		if (this.dir8way != TouchStick.StickDir.NEUTRAL)
		{
			this.dir8wayLastNonNeutral = this.dir8way;
		}
		this.tilt = num;
		this.angle = num2;
		this.safeAngle = num2;
		this.posRaw = normalized * num;
		this.dirVec = normalized;
	}

	// Token: 0x06000154 RID: 340 RVA: 0x0000A0DC File Offset: 0x000082DC
	public override void OnPrePoll()
	{
		this.touchVerified = false;
	}

	// Token: 0x06000155 RID: 341 RVA: 0x0000A0E8 File Offset: 0x000082E8
	public override void OnPostPoll()
	{
		if (!this.touchVerified && this.touchId >= 0)
		{
			this.OnTouchEnd(this.touchId, false);
		}
	}

	// Token: 0x06000156 RID: 342 RVA: 0x0000A110 File Offset: 0x00008310
	public override void ReleaseTouches()
	{
		if (this.touchId >= 0)
		{
			this.OnTouchEnd(this.touchId, true);
		}
	}

	// Token: 0x06000157 RID: 343 RVA: 0x0000A12C File Offset: 0x0000832C
	public override void TakeoverTouches(TouchableControl controlToUntouch)
	{
		if (controlToUntouch != null && this.touchId >= 0)
		{
			controlToUntouch.OnTouchEnd(this.touchId, true);
		}
	}

	// Token: 0x06000158 RID: 344 RVA: 0x0000A15C File Offset: 0x0000835C
	public Vector2 GetDefaultScreenPosition()
	{
		return new Vector2(this.GetScreenRad() + 15f, (float)Screen.height - this.GetScreenRad() - 15f);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x0000A190 File Offset: 0x00008390
	public Vector3 GetDefaultCameraPosition()
	{
		return new Vector3(this.GetScreenRad() * 2f + 15f, this.GetScreenRad() * 2f + 15f, 0f);
	}

	// Token: 0x0600015A RID: 346 RVA: 0x0000A1CC File Offset: 0x000083CC
	public override void OnUpdate(bool firstUpdate)
	{
		this.dir8wayPrev = this.dir8way;
		this.dir4wayPrev = this.dir4way;
		this.pressedPrev = this.pressedCur;
		this.pressedCur = (this.touchId >= 0);
		this.SetInternalPos(this.pollPos);
		if (this.pressedCur)
		{
			this.displayPos = (this.displayPosStart = this.GetVecEx(this.stickVis));
		}
		else if (!this.smoothReturn)
		{
			this.displayPos = (this.displayPosStart = Vector2.zero);
		}
		if (!this.pressedCur && this.DLAnchored)
		{
			this.posPx = Vector2.Lerp(this.posPx, this.GetDefaultScreenPosition(), 0.05f);
		}
		if (this.pressedCur != this.pressedPrev && this.enabled)
		{
			if (this.pressedCur)
			{
				this.dynamicFadeOutAnimPending = false;
				this.AnimateParams((!this.overrideScale) ? this.joy.pressedStickHatScale : this.pressedHatScale, (!this.overrideScale) ? this.joy.pressedStickBaseScale : this.pressedBaseScale, (!this.overrideColors) ? this.joy.defaultPressedStickHatColor : this.pressedHatColor, (!this.overrideColors) ? this.joy.defaultPressedStickBaseColor : this.pressedBaseColor, 1f, (!this.overrideAnimDuration) ? this.joy.pressAnimDuration : this.pressAnimDuration);
			}
			else
			{
				this.dynamicFadeOutAnimPending = (this.dynamicMode && !this.touchCanceled);
				this.AnimateParams((!this.overrideScale) ? this.joy.releasedStickHatScale : this.releasedHatScale, (!this.overrideScale) ? this.joy.releasedStickBaseScale : this.releasedBaseScale, (!this.overrideColors) ? this.joy.defaultReleasedStickHatColor : this.releasedHatColor, (!this.overrideColors) ? this.joy.defaultReleasedStickBaseColor : this.releasedBaseColor, (!this.dynamicMode) ? 1f : ((!this.touchCanceled) ? this.animAlpha.cur : 0f), (!this.touchCanceled) ? ((!this.overrideAnimDuration) ? this.joy.releaseAnimDuration : this.releaseAnimDuration) : this.joy.cancelAnimDuration);
			}
		}
		if (this.animTimer.Enabled)
		{
			this.animTimer.Update(this.joy.deltaTime);
			float num = TouchController.SlowDownEase(this.animTimer.Nt);
			this.animAlpha.Update(num);
			this.animHatColor.Update(num);
			this.animHatScale.Update(num);
			this.animBaseColor.Update(num);
			this.animBaseScale.Update(num);
			if (this.smoothReturn && !this.Pressed())
			{
				this.displayPos = Vector2.Lerp(this.displayPosStart, Vector2.zero, num);
			}
			if (this.animTimer.Completed)
			{
				this.displayPosStart = this.displayPos;
				if (this.dynamicMode && this.dynamicFadeOutAnimPending)
				{
					this.dynamicFadeOutAnimPending = false;
					this.AnimateParams((!this.overrideScale) ? this.joy.releasedStickHatScale : this.releasedHatScale, (!this.overrideScale) ? this.joy.releasedStickBaseScale : this.releasedBaseScale, (!this.overrideColors) ? this.joy.defaultReleasedStickHatColor : this.releasedHatColor, (!this.overrideColors) ? this.joy.defaultReleasedStickBaseColor : this.releasedBaseColor, 0f, this.dynamicFadeOutDuration);
				}
				else
				{
					this.animTimer.Disable();
				}
			}
		}
		this.DLFollowRadius = this.radPx * 1.5f;
	}

	// Token: 0x0600015B RID: 347 RVA: 0x0000A624 File Offset: 0x00008824
	public override TouchController.HitTestResult HitTest(Vector2 pos, int touchId)
	{
		if (this.touchId >= 0 || !this.enabled || !this.visible)
		{
			return new TouchController.HitTestResult(false);
		}
		TouchController.HitTestResult result;
		if (this.dynamicMode)
		{
			if (!this.dynamicAlwaysReset && this.dynamicVisible)
			{
				TouchController.HitTestResult hitTestResult;
				result = (hitTestResult = this.joy.HitTestCircle(this.posPx, this.radPx, pos, true));
				if (hitTestResult.hit)
				{
					result.prio = this.prio;
					this.dynamicResetPos = false;
					return result;
				}
			}
			this.dynamicResetPos = true;
			result = this.joy.HitTestRect(this.dynamicRegionPx, pos, true);
			result.prio = this.dynamicRegionPrio;
			result.distScale = this.hitDistScale;
			return result;
		}
		result = this.joy.HitTestCircle(this.posPx, this.radPx, pos, true);
		result.prio = this.prio;
		result.distScale = this.hitDistScale;
		return result;
	}

	// Token: 0x0600015C RID: 348 RVA: 0x0000A728 File Offset: 0x00008928
	public override TouchController.EventResult OnTouchStart(int touchId, Vector2 touchPos)
	{
		if (this.dynamicMode && this.dynamicResetPos)
		{
			float num = Mathf.Min(this.joy.GetScreenHeight(), this.joy.GetScreenWidth());
			if (this.dynamicClamp)
			{
				float num2 = this.radPx + this.dynamicMarginCm * this.joy.GetDPCM();
				float num3 = (num - this.radPx * 2f) / 2f;
				num2 = ((num3 > 0f) ? Mathf.Clamp(num2, 0f, num3) : 0f);
				this.posPx.x = Mathf.Clamp(touchPos.x, this.joy.GetScreenX(0f) + num2, this.joy.GetScreenX(1f) - num2);
				this.posPx.y = Mathf.Clamp(touchPos.y, this.joy.GetScreenY(0f) + num2, this.joy.GetScreenY(1f) - num2);
			}
			else
			{
				this.posPx = touchPos;
			}
		}
		this.touchCanceled = false;
		this.touchId = touchId;
		this.touchVerified = true;
		this.SetPollPos(touchPos, true);
		this.fadeJoystickCounter = 0f;
		this.lastTimeCheckFade = Time.time;
		return TouchController.EventResult.HANDLED;
	}

	// Token: 0x0600015D RID: 349 RVA: 0x0000A87C File Offset: 0x00008A7C
	public override TouchController.EventResult OnTouchEnd(int touchId, bool cancelMode = false)
	{
		if (this.touchId != touchId)
		{
			return TouchController.EventResult.NOT_HANDLED;
		}
		if (this.dynamicMode)
		{
		}
		this.touchId = -1;
		this.touchVerified = true;
		this.touchCanceled = cancelMode;
		this.SetPollPos(Vector2.zero, false);
		this.fadeJoystickCounter = 0f;
		this.lastTimeCheckFade = Time.time;
		return TouchController.EventResult.HANDLED;
	}

	// Token: 0x0600015E RID: 350 RVA: 0x0000A8DC File Offset: 0x00008ADC
	public override TouchController.EventResult OnTouchMove(int touchId, Vector2 touchPos)
	{
		if (this.touchId != touchId)
		{
			return TouchController.EventResult.NOT_HANDLED;
		}
		if (this.DLScreenLimit)
		{
			if (touchPos.x > (float)Screen.width * this.DLScreenLimitX)
			{
				this.OnTouchEnd(touchId, false);
			}
			if (touchPos.y < (float)Screen.height * this.DLScreenLimitY)
			{
				this.OnTouchEnd(touchId, false);
			}
		}
		this.touchVerified = true;
		this.SetPollPos(touchPos, true);
		return TouchController.EventResult.HANDLED;
	}

	// Token: 0x0600015F RID: 351 RVA: 0x0000A958 File Offset: 0x00008B58
	public override void OnLayoutAddContent()
	{
		if (this.dynamicMode)
		{
			return;
		}
		this.joy.layoutBoxes[this.layoutBoxId].AddContent(this.posCm, this.sizeCm);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x0000A98C File Offset: 0x00008B8C
	public override void OnLayout()
	{
		this.dynamicRegionPx = this.joy.NormalizedRectToPx(this.dynamicRegion, true);
		if (this.dynamicMode)
		{
			this.radPx = this.CalculateDynamicRad();
		}
		else
		{
			this.layoutPosPx = this.joy.layoutBoxes[this.layoutBoxId].GetScreenPos(this.posCm);
			this.layoutRadPx = this.joy.layoutBoxes[this.layoutBoxId].GetScreenSize(this.sizeCm / 2f);
			this.posPx = this.layoutPosPx;
			this.radPx = this.layoutRadPx;
		}
		this.OnReset();
	}

	// Token: 0x06000161 RID: 353 RVA: 0x0000AA38 File Offset: 0x00008C38
	public override void DrawGUI()
	{
		float num = 1f;
		if (this.DLFadeOutGradual)
		{
			this.fadeJoystickCounter += Time.time - this.lastTimeCheckFade;
			this.lastTimeCheckFade = Time.time;
			num = Mathf.InverseLerp(this.fadeAfterSeconds + this.fadeDuration, this.fadeAfterSeconds, this.fadeJoystickCounter);
			if (num < 0.2f)
			{
				num = 0.2f;
			}
		}
		GUI.color = Color.white;
		bool flag = this.Pressed();
		Color cur = this.animHatColor.cur;
		Color cur2 = this.animBaseColor.cur;
		Texture2D texture2D = (!flag) ? this.releasedHatImg : this.pressedHatImg;
		Texture2D texture2D2 = (!flag) ? this.releasedBaseImg : this.pressedBaseImg;
		GUI.depth = this.joy.guiDepth + this.guiDepth + ((!this.Pressed()) ? 0 : this.joy.guiPressedOfs);
		if (texture2D2 != null)
		{
			if (this.DLDisappear)
			{
				GUI.color = TouchController.ScaleAlpha(cur2, this.joy.GetAlpha() * this.animAlpha.cur * num);
			}
			else if (this.DLFadeOutGradual)
			{
				GUI.color = TouchController.ScaleAlpha(cur, num);
			}
			GUI.DrawTexture(this.GetBaseDisplayRect(true), texture2D2);
		}
		if (texture2D != null)
		{
			if (this.DLDisappear)
			{
				GUI.color = TouchController.ScaleAlpha(cur, this.joy.GetAlpha() * this.animAlpha.cur * num);
			}
			else if (this.DLFadeOutGradual)
			{
				GUI.color = TouchController.ScaleAlpha(cur, num);
			}
			GUI.DrawTexture(this.GetHatDisplayRect(true), texture2D);
		}
	}

	// Token: 0x06000162 RID: 354 RVA: 0x0000AC08 File Offset: 0x00008E08
	private float CalculateDynamicRad()
	{
		float num = Mathf.Min(this.joy.GetScreenHeight(), this.joy.GetScreenWidth());
		return Mathf.Max(4f, 0.5f * Mathf.Min(this.sizeCm * this.joy.GetDPCM(), num * Mathf.Clamp(this.dynamicMaxRelativeSize, 0.01f, 1f)));
	}

	// Token: 0x06000163 RID: 355 RVA: 0x0000AC70 File Offset: 0x00008E70
	private static Vector2 RotateVec2(Vector2 pos, float ang)
	{
		float num = Mathf.Sin(-ang * 0.017453292f);
		float num2 = Mathf.Cos(-ang * 0.017453292f);
		return new Vector2(pos.x * num2 - pos.y * num, pos.x * num + pos.y * num2);
	}

	// Token: 0x06000164 RID: 356 RVA: 0x0000ACC4 File Offset: 0x00008EC4
	private static float NormalizeAnglePositive(float a)
	{
		if (a >= 360f)
		{
			return Mathf.Repeat(a, 360f);
		}
		if (a >= 0f)
		{
			return a;
		}
		if (a <= -360f)
		{
			a = Mathf.Repeat(a, 360f);
		}
		return 360f + a;
	}

	// Token: 0x040001C7 RID: 455
	private const TouchStick.StickDir StickDirFirst = TouchStick.StickDir.U;

	// Token: 0x040001C8 RID: 456
	private const TouchStick.StickDir StickDirLast = TouchStick.StickDir.UL;

	// Token: 0x040001C9 RID: 457
	private float safeAngle;

	// Token: 0x040001CA RID: 458
	public TouchStick.StickPosMode stickVis;

	// Token: 0x040001CB RID: 459
	public bool smoothReturn = true;

	// Token: 0x040001CC RID: 460
	public Vector2 posCm = new Vector2(2f, 5f);

	// Token: 0x040001CD RID: 461
	public float sizeCm = 2f;

	// Token: 0x040001CE RID: 462
	public Vector2 layoutPosPx;

	// Token: 0x040001CF RID: 463
	private float layoutRadPx;

	// Token: 0x040001D0 RID: 464
	public Vector2 posPx = new Vector2(100f, 100f);

	// Token: 0x040001D1 RID: 465
	private float radPx = 40f;

	// Token: 0x040001D2 RID: 466
	public bool DLFollowFinger = true;

	// Token: 0x040001D3 RID: 467
	public bool DLFollowDelay;

	// Token: 0x040001D4 RID: 468
	public bool DLAnchored;

	// Token: 0x040001D5 RID: 469
	public bool DLDisappear = true;

	// Token: 0x040001D6 RID: 470
	public bool DLFadeOutGradual = true;

	// Token: 0x040001D7 RID: 471
	private float DLFollowRadius = 1f;

	// Token: 0x040001D8 RID: 472
	private float fadeAfterSeconds = 1f;

	// Token: 0x040001D9 RID: 473
	private float fadeDuration = 5f;

	// Token: 0x040001DA RID: 474
	private float fadeJoystickCounter;

	// Token: 0x040001DB RID: 475
	private float lastTimeCheckFade;

	// Token: 0x040001DC RID: 476
	public bool DLScreenLimit;

	// Token: 0x040001DD RID: 477
	public float DLScreenLimitX = 0.5f;

	// Token: 0x040001DE RID: 478
	public float DLScreenLimitY = 0.5f;

	// Token: 0x040001DF RID: 479
	public bool overrideAnimDuration;

	// Token: 0x040001E0 RID: 480
	public float pressAnimDuration;

	// Token: 0x040001E1 RID: 481
	public float releaseAnimDuration;

	// Token: 0x040001E2 RID: 482
	public float disableAnimDuration;

	// Token: 0x040001E3 RID: 483
	public float enableAnimDuration;

	// Token: 0x040001E4 RID: 484
	public float hideAnimDuration;

	// Token: 0x040001E5 RID: 485
	public float showAnimDuration;

	// Token: 0x040001E6 RID: 486
	private AnimTimer animTimer;

	// Token: 0x040001E7 RID: 487
	private TouchController.AnimFloat animHatScale;

	// Token: 0x040001E8 RID: 488
	private TouchController.AnimFloat animBaseScale;

	// Token: 0x040001E9 RID: 489
	private TouchController.AnimFloat animAlpha;

	// Token: 0x040001EA RID: 490
	private TouchController.AnimColor animHatColor;

	// Token: 0x040001EB RID: 491
	private TouchController.AnimColor animBaseColor;

	// Token: 0x040001EC RID: 492
	private bool dynamicFadeOutAnimPending;

	// Token: 0x040001ED RID: 493
	public bool keyboardEmu;

	// Token: 0x040001EE RID: 494
	public KeyCode keyUp = KeyCode.W;

	// Token: 0x040001EF RID: 495
	public KeyCode keyDown = KeyCode.S;

	// Token: 0x040001F0 RID: 496
	public KeyCode keyLeft = KeyCode.A;

	// Token: 0x040001F1 RID: 497
	public KeyCode keyRight = KeyCode.D;

	// Token: 0x040001F2 RID: 498
	public bool dynamicMode;

	// Token: 0x040001F3 RID: 499
	public int dynamicRegionPrio;

	// Token: 0x040001F4 RID: 500
	public bool dynamicClamp;

	// Token: 0x040001F5 RID: 501
	public float dynamicMaxRelativeSize = 0.2f;

	// Token: 0x040001F6 RID: 502
	public float dynamicMarginCm = 0.5f;

	// Token: 0x040001F7 RID: 503
	public float dynamicFadeOutDelay;

	// Token: 0x040001F8 RID: 504
	public float dynamicFadeOutDuration = 2f;

	// Token: 0x040001F9 RID: 505
	public Rect dynamicRegion = new Rect(0f, 0f, 0.5f, 1f);

	// Token: 0x040001FA RID: 506
	private Rect dynamicRegionPx = new Rect(0f, 0f, 1f, 1f);

	// Token: 0x040001FB RID: 507
	public bool dynamicAlwaysReset;

	// Token: 0x040001FC RID: 508
	private bool dynamicResetPos;

	// Token: 0x040001FD RID: 509
	public float hatMoveScale = 0.5f;

	// Token: 0x040001FE RID: 510
	public bool disableX;

	// Token: 0x040001FF RID: 511
	public bool disableY;

	// Token: 0x04000200 RID: 512
	private Vector2 touchStart;

	// Token: 0x04000201 RID: 513
	private int touchId;

	// Token: 0x04000202 RID: 514
	private bool touchVerified;

	// Token: 0x04000203 RID: 515
	private Vector2 pollPos;

	// Token: 0x04000204 RID: 516
	private float angle;

	// Token: 0x04000205 RID: 517
	private Vector2 posRaw;

	// Token: 0x04000206 RID: 518
	private Vector2 dirVec;

	// Token: 0x04000207 RID: 519
	private float tilt;

	// Token: 0x04000208 RID: 520
	private Vector2 displayPosStart;

	// Token: 0x04000209 RID: 521
	private Vector2 displayPos;

	// Token: 0x0400020A RID: 522
	private TouchStick.StickDir dir8way;

	// Token: 0x0400020B RID: 523
	private TouchStick.StickDir dir4way;

	// Token: 0x0400020C RID: 524
	private TouchStick.StickDir dir8wayPrev;

	// Token: 0x0400020D RID: 525
	private TouchStick.StickDir dir4wayPrev;

	// Token: 0x0400020E RID: 526
	private TouchStick.StickDir dir8wayLastNonNeutral;

	// Token: 0x0400020F RID: 527
	private TouchStick.StickDir dir4wayLastNonNeutral;

	// Token: 0x04000210 RID: 528
	private bool pressedCur;

	// Token: 0x04000211 RID: 529
	private bool pressedPrev;

	// Token: 0x04000212 RID: 530
	public Texture2D releasedHatImg;

	// Token: 0x04000213 RID: 531
	public Texture2D releasedBaseImg;

	// Token: 0x04000214 RID: 532
	public Texture2D pressedHatImg;

	// Token: 0x04000215 RID: 533
	public Texture2D pressedBaseImg;

	// Token: 0x04000216 RID: 534
	public bool overrideScale;

	// Token: 0x04000217 RID: 535
	public float releasedHatScale = 1f;

	// Token: 0x04000218 RID: 536
	public float pressedHatScale = 1f;

	// Token: 0x04000219 RID: 537
	public float disabledHatScale = 1f;

	// Token: 0x0400021A RID: 538
	public float releasedBaseScale = 1f;

	// Token: 0x0400021B RID: 539
	public float pressedBaseScale = 1f;

	// Token: 0x0400021C RID: 540
	public float disabledBaseScale = 1f;

	// Token: 0x0400021D RID: 541
	public bool overrideColors;

	// Token: 0x0400021E RID: 542
	public Color releasedHatColor;

	// Token: 0x0400021F RID: 543
	public Color releasedBaseColor;

	// Token: 0x04000220 RID: 544
	public Color pressedHatColor;

	// Token: 0x04000221 RID: 545
	public Color pressedBaseColor;

	// Token: 0x04000222 RID: 546
	public Color disabledHatColor;

	// Token: 0x04000223 RID: 547
	public Color disabledBaseColor;

	// Token: 0x04000224 RID: 548
	private bool touchCanceled;

	// Token: 0x04000225 RID: 549
	public bool enableGetKey;

	// Token: 0x04000226 RID: 550
	public KeyCode getKeyCodePress;

	// Token: 0x04000227 RID: 551
	public KeyCode getKeyCodePressAlt;

	// Token: 0x04000228 RID: 552
	public KeyCode getKeyCodeUp;

	// Token: 0x04000229 RID: 553
	public KeyCode getKeyCodeUpAlt;

	// Token: 0x0400022A RID: 554
	public KeyCode getKeyCodeDown;

	// Token: 0x0400022B RID: 555
	public KeyCode getKeyCodeDownAlt;

	// Token: 0x0400022C RID: 556
	public KeyCode getKeyCodeLeft;

	// Token: 0x0400022D RID: 557
	public KeyCode getKeyCodeLeftAlt;

	// Token: 0x0400022E RID: 558
	public KeyCode getKeyCodeRight;

	// Token: 0x0400022F RID: 559
	public KeyCode getKeyCodeRightAlt;

	// Token: 0x04000230 RID: 560
	public bool enableGetButton;

	// Token: 0x04000231 RID: 561
	public string getButtonName;

	// Token: 0x04000232 RID: 562
	public bool enableGetAxis;

	// Token: 0x04000233 RID: 563
	public string axisHorzName;

	// Token: 0x04000234 RID: 564
	public string axisVertName;

	// Token: 0x04000235 RID: 565
	public bool axisHorzFlip;

	// Token: 0x04000236 RID: 566
	public bool axisVertFlip;

	// Token: 0x04000237 RID: 567
	public bool codeCustomGUI;

	// Token: 0x04000238 RID: 568
	public bool codeCustomLayout;

	// Token: 0x02000020 RID: 32
	public enum StickPosMode
	{
		// Token: 0x0400023A RID: 570
		FULL_ANALOG,
		// Token: 0x0400023B RID: 571
		ANALOG_8WAY,
		// Token: 0x0400023C RID: 572
		ANALOG_4WAY,
		// Token: 0x0400023D RID: 573
		DIGITAL_8WAY,
		// Token: 0x0400023E RID: 574
		DIGITAL_4WAY
	}

	// Token: 0x02000021 RID: 33
	public enum StickDir
	{
		// Token: 0x04000240 RID: 576
		NEUTRAL,
		// Token: 0x04000241 RID: 577
		U,
		// Token: 0x04000242 RID: 578
		UR,
		// Token: 0x04000243 RID: 579
		R,
		// Token: 0x04000244 RID: 580
		DR,
		// Token: 0x04000245 RID: 581
		D,
		// Token: 0x04000246 RID: 582
		DL,
		// Token: 0x04000247 RID: 583
		L,
		// Token: 0x04000248 RID: 584
		UL
	}

	// Token: 0x02000022 RID: 34
	public enum Vec3DMode
	{
		// Token: 0x0400024A RID: 586
		XZ,
		// Token: 0x0400024B RID: 587
		XY
	}
}
