using System;
using UnityEngine;

// Token: 0x02000012 RID: 18
public class CFInput
{
	// Token: 0x06000086 RID: 134 RVA: 0x00005A24 File Offset: 0x00003C24
	public static bool ControllerActive()
	{
		return CFInput.ctrl != null && CFInput.ctrl.enabled;
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x06000087 RID: 135 RVA: 0x00005A44 File Offset: 0x00003C44
	public static Vector3 mousePosition
	{
		get
		{
			if (CFInput.ControllerActive())
			{
				return CFInput.ctrl.GetMousePos();
			}
			return Input.mousePosition;
		}
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00005A68 File Offset: 0x00003C68
	public static bool GetKey(KeyCode key)
	{
		if (CFInput.ControllerActive())
		{
			bool flag = false;
			bool keyEx = CFInput.ctrl.GetKeyEx(key, out flag);
			if (flag)
			{
				return keyEx;
			}
		}
		return Input.GetKey(key);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00005AA0 File Offset: 0x00003CA0
	public static bool GetKeyDown(KeyCode key)
	{
		if (CFInput.ControllerActive())
		{
			bool flag = false;
			bool keyDownEx = CFInput.ctrl.GetKeyDownEx(key, out flag);
			if (flag)
			{
				return keyDownEx;
			}
		}
		return Input.GetKeyDown(key);
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00005AD8 File Offset: 0x00003CD8
	public static bool GetKeyUp(KeyCode key)
	{
		if (CFInput.ControllerActive())
		{
			bool flag = false;
			bool keyUpEx = CFInput.ctrl.GetKeyUpEx(key, out flag);
			if (flag)
			{
				return keyUpEx;
			}
		}
		return Input.GetKeyUp(key);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00005B10 File Offset: 0x00003D10
	public static bool GetButton(string axisName)
	{
		if (CFInput.ControllerActive())
		{
			bool flag = false;
			bool buttonEx = CFInput.ctrl.GetButtonEx(axisName, out flag);
			if (flag)
			{
				return buttonEx;
			}
		}
		try
		{
			return Input.GetButton(axisName);
		}
		catch (UnityException)
		{
		}
		return false;
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00005B78 File Offset: 0x00003D78
	public static bool GetButtonDown(string axisName)
	{
		if (CFInput.ControllerActive())
		{
			bool flag = false;
			bool buttonDownEx = CFInput.ctrl.GetButtonDownEx(axisName, out flag);
			if (flag)
			{
				return buttonDownEx;
			}
		}
		try
		{
			return Input.GetButtonDown(axisName);
		}
		catch (UnityException)
		{
		}
		return false;
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00005BE0 File Offset: 0x00003DE0
	public static bool GetButtonUp(string axisName)
	{
		if (CFInput.ControllerActive())
		{
			bool flag = false;
			bool buttonUpEx = CFInput.ctrl.GetButtonUpEx(axisName, out flag);
			if (flag)
			{
				return buttonUpEx;
			}
		}
		try
		{
			return Input.GetButtonUp(axisName);
		}
		catch (UnityException)
		{
		}
		return false;
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00005C48 File Offset: 0x00003E48
	public static float GetAxis(string axisName)
	{
		if (CFInput.ControllerActive())
		{
			bool flag = false;
			float axisEx = CFInput.ctrl.GetAxisEx(axisName, out flag);
			if (flag)
			{
				return axisEx;
			}
		}
		try
		{
			return Input.GetAxis(axisName);
		}
		catch (UnityException)
		{
		}
		return 0f;
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00005CB4 File Offset: 0x00003EB4
	public static float GetAxisRaw(string axisName)
	{
		if (CFInput.ControllerActive())
		{
			bool flag = false;
			float axisEx = CFInput.ctrl.GetAxisEx(axisName, out flag);
			if (flag)
			{
				return axisEx;
			}
		}
		try
		{
			return Input.GetAxisRaw(axisName);
		}
		catch (UnityException)
		{
		}
		return 0f;
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00005D20 File Offset: 0x00003F20
	public static float GetAxisPx(string axisName, float refResolution = 1280f, float maxDragInches = 1f)
	{
		if (CFInput.ControllerActive() && TouchController.IsSupported())
		{
			float actualDPI = CFInput.ctrl.GetActualDPI();
			float axis = CFInput.GetAxis(axisName);
			return axis / (actualDPI * maxDragInches) * refResolution;
		}
		int width = Screen.currentResolution.width;
		return CFInput.GetAxis(axisName) * ((width != 0) ? (refResolution / (float)width) : 1f);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00005D84 File Offset: 0x00003F84
	public static bool GetMouseButton(int i)
	{
		if (CFInput.ControllerActive())
		{
			return CFInput.ctrl.GetMouseButton(i);
		}
		return Input.GetMouseButton(i);
	}

	// Token: 0x06000092 RID: 146 RVA: 0x00005DA4 File Offset: 0x00003FA4
	public static bool GetMouseButtonDown(int i)
	{
		if (CFInput.ControllerActive())
		{
			return CFInput.ctrl.GetMouseButtonDown(i);
		}
		return Input.GetMouseButtonDown(i);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00005DC4 File Offset: 0x00003FC4
	public static bool GetMouseButtonUp(int i)
	{
		if (CFInput.ControllerActive())
		{
			return CFInput.ctrl.GetMouseButtonUp(i);
		}
		return Input.GetMouseButtonUp(i);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00005DE4 File Offset: 0x00003FE4
	public static void ResetInputAxes()
	{
		Input.ResetInputAxes();
		if (CFInput.ControllerActive())
		{
			CFInput.ctrl.ReleaseTouches();
		}
	}

	// Token: 0x04000113 RID: 275
	public static TouchController ctrl;
}
