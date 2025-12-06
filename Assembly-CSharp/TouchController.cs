using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000013 RID: 19
[AddComponentMenu("ControlFreak/Control Freak Controller")]
[ExecuteInEditMode]
public class TouchController : MonoBehaviour
{
	// Token: 0x06000096 RID: 150 RVA: 0x00006208 File Offset: 0x00004408
	public void InitController()
	{
		this.contentDirtyFlag = false;
		this.firstPostPollUpdate = true;
		this.curTime = 0f;
		this.deltaTime = 0.016666668f;
		this.invDeltaTime = 1f / this.deltaTime;
		this.lastRealTime = Time.realtimeSinceStartup;
		this.emuMousePos = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		if (this.sticks == null)
		{
			this.sticks = new TouchStick[0];
		}
		if (this.touchZones == null)
		{
			this.touchZones = new TouchZone[0];
		}
		if (this.touchables == null)
		{
			this.touchables = new List<TouchableControl>(16);
		}
		this.touchables.Clear();
		if (this.sticks != null)
		{
			foreach (TouchStick touchStick in this.sticks)
			{
				if (touchStick != null)
				{
					this.touchables.Add(touchStick);
				}
			}
		}
		if (this.touchZones != null)
		{
			foreach (TouchZone touchZone in this.touchZones)
			{
				if (touchZone != null)
				{
					this.touchables.Add(touchZone);
				}
			}
		}
		foreach (TouchableControl touchableControl in this.touchables)
		{
			touchableControl.Init(this);
		}
		if (!this.initialized)
		{
			this.StartAlphaAnim(1f, 0f);
		}
		this.Layout();
		this.initialized = true;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x000063D0 File Offset: 0x000045D0
	public void PollController()
	{
		if (this.automaticMode)
		{
			return;
		}
		this.PollControllerInternal();
	}

	// Token: 0x06000098 RID: 152 RVA: 0x000063E4 File Offset: 0x000045E4
	public void UpdateController()
	{
		if (this.automaticMode)
		{
			return;
		}
		this.UpdateControllerInternal();
	}

	// Token: 0x06000099 RID: 153 RVA: 0x000063F8 File Offset: 0x000045F8
	public void DrawControllerGUI()
	{
		if (this.automaticMode && !this.manualGui)
		{
			return;
		}
		this.DrawControllerGUIInternal();
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00006418 File Offset: 0x00004618
	public void ResetController()
	{
		if (this.touchables != null)
		{
			for (int i = 0; i < this.touchables.Count; i++)
			{
				this.touchables[i].OnReset();
			}
		}
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00006460 File Offset: 0x00004660
	public void ReleaseTouches()
	{
		foreach (TouchableControl touchableControl in this.touchables)
		{
			touchableControl.ReleaseTouches();
		}
	}

	// Token: 0x0600009C RID: 156 RVA: 0x000064C8 File Offset: 0x000046C8
	public void ShowController(float animDuration)
	{
		this.StartAlphaAnim(1f, animDuration);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x000064D8 File Offset: 0x000046D8
	public void HideController(float animDuration)
	{
		this.StartAlphaAnim(0f, animDuration);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x000064E8 File Offset: 0x000046E8
	public float GetAlpha()
	{
		return this.globalAlpha;
	}

	// Token: 0x0600009F RID: 159 RVA: 0x000064F0 File Offset: 0x000046F0
	public void SetAlpha(float alpha)
	{
		this.globalAlpha = alpha;
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x000064FC File Offset: 0x000046FC
	public void DisableController()
	{
		this.disableAll = true;
		this.ReleaseTouches();
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x0000650C File Offset: 0x0000470C
	public void EnableController()
	{
		this.disableAll = false;
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00006518 File Offset: 0x00004718
	public bool ControllerEnabled()
	{
		return !this.disableAll;
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00006524 File Offset: 0x00004724
	public bool LayoutChanged()
	{
		return this.customLayoutNeedsRebuild;
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x0000652C File Offset: 0x0000472C
	public void LayoutChangeHandled()
	{
		this.customLayoutNeedsRebuild = false;
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00006538 File Offset: 0x00004738
	public void ResetAllRects()
	{
		foreach (TouchableControl touchableControl in this.touchables)
		{
			touchableControl.ResetRect();
		}
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x000065A0 File Offset: 0x000047A0
	public float GetDPI()
	{
		return this.GetActualDPI();
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x000065A8 File Offset: 0x000047A8
	public float GetDPCM()
	{
		return this.GetDPI() / 2.54f;
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x000065B8 File Offset: 0x000047B8
	public float GetActualDPI()
	{
		if (Screen.dpi != 0f)
		{
			return Screen.dpi;
		}
		return 96f;
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x000065D4 File Offset: 0x000047D4
	public Rect GetScreenEmuRect(bool viewportRect = false)
	{
		return new Rect(0f, 0f, (float)Screen.width, (float)Screen.height);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x000065F4 File Offset: 0x000047F4
	public bool GetLeftHandedMode()
	{
		return this.leftHandedMode;
	}

	// Token: 0x060000AB RID: 171 RVA: 0x000065FC File Offset: 0x000047FC
	public void SetLeftHandedMode(bool enableLeftedHandMode)
	{
		if (this.leftHandedMode != enableLeftedHandMode)
		{
			this.leftHandedMode = enableLeftedHandMode;
			this.SetLayoutDirtyFlag();
		}
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00006618 File Offset: 0x00004818
	public void ResetMaskAreas()
	{
		if (this.maskAreas == null)
		{
			this.maskAreas = new List<Rect>(8);
		}
		else
		{
			this.maskAreas.Clear();
		}
	}

	// Token: 0x060000AD RID: 173 RVA: 0x00006644 File Offset: 0x00004844
	public void AddMaskArea(Rect r)
	{
		if (this.maskAreas == null)
		{
			this.maskAreas = new List<Rect>(8);
		}
		this.maskAreas.Add(r);
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x060000AE RID: 174 RVA: 0x0000666C File Offset: 0x0000486C
	public int StickCount
	{
		get
		{
			return this.sticks.Length;
		}
	}

	// Token: 0x060000AF RID: 175 RVA: 0x00006678 File Offset: 0x00004878
	public int GetStickCount()
	{
		return this.sticks.Length;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00006684 File Offset: 0x00004884
	public int GetStickId(string name)
	{
		return this.GetTouchableArrayElemId(this.sticks, name);
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00006694 File Offset: 0x00004894
	public TouchStick GetStick(int id)
	{
		if (id < 0 || this.sticks == null || id >= this.sticks.Length)
		{
			return this.GetBlankStick();
		}
		return this.sticks[id];
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x000066C8 File Offset: 0x000048C8
	public TouchStick GetStick(string name)
	{
		return this.GetStick(this.GetStickId(name));
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x000066D8 File Offset: 0x000048D8
	public TouchStick GetStickOrNull(int id)
	{
		if (id < 0 || this.sticks == null || id >= this.sticks.Length)
		{
			return null;
		}
		return this.sticks[id];
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00006710 File Offset: 0x00004910
	public TouchStick GetStickOrNull(string name)
	{
		return this.GetStickOrNull(this.GetStickId(name));
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00006720 File Offset: 0x00004920
	private TouchStick GetBlankStick()
	{
		if (this.blankStick != null)
		{
			return this.blankStick;
		}
		this.blankStick = new TouchStick();
		this.blankStick.Init(this);
		this.blankStick.OnReset();
		this.blankStick.name = "BLANK-STICK";
		return this.blankStick;
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x060000B6 RID: 182 RVA: 0x00006778 File Offset: 0x00004978
	public int ZoneCount
	{
		get
		{
			return this.touchZones.Length;
		}
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00006784 File Offset: 0x00004984
	public int GetZoneCount()
	{
		return this.touchZones.Length;
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00006790 File Offset: 0x00004990
	public int GetZoneId(string name)
	{
		return this.GetTouchableArrayElemId(this.touchZones, name);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x000067A0 File Offset: 0x000049A0
	public TouchZone GetZone(int id)
	{
		if (id < 0 || this.touchZones == null || id >= this.touchZones.Length)
		{
			return this.GetBlankZone();
		}
		return this.touchZones[id];
	}

	// Token: 0x060000BA RID: 186 RVA: 0x000067D4 File Offset: 0x000049D4
	public TouchZone GetZone(string name)
	{
		return this.GetZone(this.GetZoneId(name));
	}

	// Token: 0x060000BB RID: 187 RVA: 0x000067E4 File Offset: 0x000049E4
	public TouchZone GetZoneOrNull(int id)
	{
		if (id < 0 || this.touchZones == null || id >= this.touchZones.Length)
		{
			return null;
		}
		return this.touchZones[id];
	}

	// Token: 0x060000BC RID: 188 RVA: 0x0000681C File Offset: 0x00004A1C
	public TouchZone GetZoneOrNull(string name)
	{
		return this.GetZoneOrNull(this.GetZoneId(name));
	}

	// Token: 0x060000BD RID: 189 RVA: 0x0000682C File Offset: 0x00004A2C
	private TouchZone GetBlankZone()
	{
		if (this.blankZone != null)
		{
			return this.blankZone;
		}
		this.blankZone = new TouchZone();
		this.blankZone.Init(this);
		this.blankZone.OnReset();
		this.blankZone.name = "NULL";
		return this.blankZone;
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x060000BE RID: 190 RVA: 0x00006884 File Offset: 0x00004A84
	public int ControlCount
	{
		get
		{
			return (this.touchables != null) ? this.touchables.Count : 0;
		}
	}

	// Token: 0x060000BF RID: 191 RVA: 0x000068A4 File Offset: 0x00004AA4
	public int GetControlCount()
	{
		return (this.touchables != null) ? this.touchables.Count : 0;
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x000068C4 File Offset: 0x00004AC4
	public TouchableControl GetControl(int id)
	{
		if (id < 0 || this.touchables == null || id >= this.touchables.Count)
		{
			return null;
		}
		return this.touchables[id];
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x000068F8 File Offset: 0x00004AF8
	public float GetAxisEx(string name, out bool axisSupported)
	{
		axisSupported = false;
		float num = 0f;
		for (int i = 0; i < this.sticks.Length; i++)
		{
			bool flag = false;
			float axisEx = this.sticks[i].GetAxisEx(name, out flag);
			if (flag)
			{
				axisSupported = true;
				num += axisEx;
			}
		}
		for (int j = 0; j < this.touchZones.Length; j++)
		{
			bool flag2 = false;
			float axisEx2 = this.touchZones[j].GetAxisEx(name, out flag2);
			if (flag2)
			{
				axisSupported = true;
				num += axisEx2;
			}
		}
		return num;
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x0000698C File Offset: 0x00004B8C
	public float GetAxis(string name)
	{
		bool flag = false;
		return this.GetAxisEx(name, out flag);
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x000069A4 File Offset: 0x00004BA4
	public float GetAxisRaw(string name)
	{
		return this.GetAxis(name);
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x000069B0 File Offset: 0x00004BB0
	public bool GetButton(string buttonName)
	{
		bool flag = false;
		return this.GetButtonEx(buttonName, out flag);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x000069C8 File Offset: 0x00004BC8
	public bool GetButtonDown(string buttonName)
	{
		bool flag = false;
		return this.GetButtonDownEx(buttonName, out flag);
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x000069E0 File Offset: 0x00004BE0
	public bool GetButtonUp(string buttonName)
	{
		bool flag = false;
		return this.GetButtonUpEx(buttonName, out flag);
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x000069F8 File Offset: 0x00004BF8
	public bool GetButtonEx(string buttonName, out bool buttonSupported)
	{
		buttonSupported = false;
		for (int i = 0; i < this.sticks.Length; i++)
		{
			bool flag = false;
			bool buttonEx = this.sticks[i].GetButtonEx(buttonName, out flag);
			if (flag)
			{
				buttonSupported = true;
			}
			if (buttonEx)
			{
				return true;
			}
		}
		for (int j = 0; j < this.touchZones.Length; j++)
		{
			bool flag2 = false;
			bool buttonEx2 = this.touchZones[j].GetButtonEx(buttonName, out flag2);
			if (flag2)
			{
				buttonSupported = true;
			}
			if (buttonEx2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00006A88 File Offset: 0x00004C88
	public bool GetButtonDownEx(string buttonName, out bool buttonSupported)
	{
		buttonSupported = false;
		for (int i = 0; i < this.sticks.Length; i++)
		{
			bool flag = false;
			bool buttonDownEx = this.sticks[i].GetButtonDownEx(buttonName, out flag);
			if (flag)
			{
				buttonSupported = true;
			}
			if (buttonDownEx)
			{
				return true;
			}
		}
		for (int j = 0; j < this.touchZones.Length; j++)
		{
			bool flag2 = false;
			bool buttonDownEx2 = this.touchZones[j].GetButtonDownEx(buttonName, out flag2);
			if (flag2)
			{
				buttonSupported = true;
			}
			if (buttonDownEx2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00006B18 File Offset: 0x00004D18
	public bool GetButtonUpEx(string buttonName, out bool buttonSupported)
	{
		buttonSupported = false;
		for (int i = 0; i < this.sticks.Length; i++)
		{
			bool flag = false;
			bool buttonUpEx = this.sticks[i].GetButtonUpEx(buttonName, out flag);
			if (flag)
			{
				buttonSupported = true;
			}
			if (buttonUpEx)
			{
				return true;
			}
		}
		for (int j = 0; j < this.touchZones.Length; j++)
		{
			bool flag2 = false;
			bool buttonUpEx2 = this.touchZones[j].GetButtonUpEx(buttonName, out flag2);
			if (flag2)
			{
				buttonSupported = true;
			}
			if (buttonUpEx2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00006BA8 File Offset: 0x00004DA8
	public bool GetKey(KeyCode keyCode)
	{
		bool flag = false;
		return this.GetKeyEx(keyCode, out flag);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00006BC0 File Offset: 0x00004DC0
	public bool GetKeyDown(KeyCode keyCode)
	{
		bool flag = false;
		return this.GetKeyDownEx(keyCode, out flag);
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00006BD8 File Offset: 0x00004DD8
	public bool GetKeyUp(KeyCode keyCode)
	{
		bool flag = false;
		return this.GetKeyUpEx(keyCode, out flag);
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00006BF0 File Offset: 0x00004DF0
	public bool GetKeyEx(KeyCode keyCode, out bool keySupported)
	{
		keySupported = false;
		for (int i = 0; i < this.sticks.Length; i++)
		{
			bool flag = false;
			bool keyEx = this.sticks[i].GetKeyEx(keyCode, out flag);
			if (flag)
			{
				keySupported = true;
			}
			if (keyEx)
			{
				return true;
			}
		}
		for (int j = 0; j < this.touchZones.Length; j++)
		{
			bool flag2 = false;
			bool keyEx2 = this.touchZones[j].GetKeyEx(keyCode, out flag2);
			if (flag2)
			{
				keySupported = true;
			}
			if (keyEx2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00006C80 File Offset: 0x00004E80
	public bool GetKeyDownEx(KeyCode keyCode, out bool keySupported)
	{
		keySupported = false;
		for (int i = 0; i < this.sticks.Length; i++)
		{
			bool flag = false;
			bool keyDownEx = this.sticks[i].GetKeyDownEx(keyCode, out flag);
			if (flag)
			{
				keySupported = true;
			}
			if (keyDownEx)
			{
				return true;
			}
		}
		for (int j = 0; j < this.touchZones.Length; j++)
		{
			bool flag2 = false;
			bool keyDownEx2 = this.touchZones[j].GetKeyDownEx(keyCode, out flag2);
			if (flag2)
			{
				keySupported = true;
			}
			if (keyDownEx2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00006D10 File Offset: 0x00004F10
	public bool GetKeyUpEx(KeyCode keyCode, out bool keySupported)
	{
		keySupported = false;
		for (int i = 0; i < this.sticks.Length; i++)
		{
			bool flag = false;
			bool keyUpEx = this.sticks[i].GetKeyUpEx(keyCode, out flag);
			if (flag)
			{
				keySupported = true;
			}
			if (keyUpEx)
			{
				return true;
			}
		}
		for (int j = 0; j < this.touchZones.Length; j++)
		{
			bool flag2 = false;
			bool keyUpEx2 = this.touchZones[j].GetKeyUpEx(keyCode, out flag2);
			if (flag2)
			{
				keySupported = true;
			}
			if (keyUpEx2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00006DA0 File Offset: 0x00004FA0
	public bool GetMouseButton(int i)
	{
		return this.GetKey((i != 0) ? ((i != 1) ? ((i != 2) ? KeyCode.None : KeyCode.Mouse2) : KeyCode.Mouse1) : KeyCode.Mouse0);
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00006DDC File Offset: 0x00004FDC
	public bool GetMouseButtonDown(int i)
	{
		return this.GetKeyDown((i != 0) ? ((i != 1) ? ((i != 2) ? KeyCode.None : KeyCode.Mouse2) : KeyCode.Mouse1) : KeyCode.Mouse0);
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00006E18 File Offset: 0x00005018
	public bool GetMouseButtonUp(int i)
	{
		return this.GetKeyUp((i != 0) ? ((i != 1) ? ((i != 2) ? KeyCode.None : KeyCode.Mouse2) : KeyCode.Mouse1) : KeyCode.Mouse0);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00006E54 File Offset: 0x00005054
	public Vector2 GetMousePos()
	{
		return this.emuMousePos;
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00006E5C File Offset: 0x0000505C
	public static Collider PickCollider(Vector2 screenPos, Camera cam, LayerMask layerMask)
	{
		Ray ray = cam.ScreenPointToRay(new Vector3(screenPos.x, (float)Screen.height - screenPos.y, 0f));
		float radius = 0.1f;
		RaycastHit raycastHit;
		if (!Physics.SphereCast(ray, radius, out raycastHit, float.PositiveInfinity, layerMask))
		{
			return null;
		}
		return raycastHit.collider;
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x00006EB8 File Offset: 0x000050B8
	private void InitIfNeeded()
	{
		if (!this.initialized || this.contentDirtyFlag)
		{
			this.InitController();
		}
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00006ED8 File Offset: 0x000050D8
	private void OnEnable()
	{
		this.InitIfNeeded();
		this.ResetLayoutBoxes();
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00006EE8 File Offset: 0x000050E8
	public static bool IsSupported()
	{
		return (SystemInfo.deviceType == DeviceType.Handheld && Input.multiTouchEnabled) || Application.platform == RuntimePlatform.IPhonePlayer;
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00006F18 File Offset: 0x00005118
	private void Awake()
	{
		this.InitIfNeeded();
		if (this.disableWhenNoTouchScreen && !TouchController.IsSupported())
		{
			base.enabled = false;
		}
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00006F48 File Offset: 0x00005148
	private void OnDestroy()
	{
		if (CFInput.ctrl == this)
		{
			CFInput.ctrl = null;
		}
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00006F60 File Offset: 0x00005160
	private void Start()
	{
		if (this.automaticMode && !this.initialized)
		{
			this.InitController();
		}
		if (this.autoActivate)
		{
			CFInput.ctrl = this;
		}
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00006F90 File Offset: 0x00005190
	private void Update()
	{
		this.InitIfNeeded();
		if (this.automaticMode)
		{
			this.PollControllerInternal();
			this.UpdateControllerInternal();
		}
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00006FB0 File Offset: 0x000051B0
	private void OnGUI()
	{
		if (this.automaticMode && !this.manualGui)
		{
			this.DrawControllerGUIInternal();
		}
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00006FD0 File Offset: 0x000051D0
	private void OnApplicationPause(bool pause)
	{
		this.releaseTouchesFlag = true;
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00006FDC File Offset: 0x000051DC
	public void SetLayoutDirtyFlag()
	{
		this.layoutDirtyFlag = true;
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00006FE8 File Offset: 0x000051E8
	public void SetContentDirtyFlag()
	{
		this.contentDirtyFlag = true;
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00006FF4 File Offset: 0x000051F4
	private void LayoutIfDirty()
	{
		if (this.layoutDirtyFlag || Screen.width != this.screenWidth || Screen.height != this.screenHeight)
		{
			this.Layout();
		}
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00007028 File Offset: 0x00005228
	private int GetTouchableArrayElemId(TouchableControl[] carr, string name)
	{
		if (carr == null)
		{
			return -1;
		}
		for (int i = 0; i < carr.Length; i++)
		{
			if (name.Equals(carr[i].name, StringComparison.OrdinalIgnoreCase))
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00007068 File Offset: 0x00005268
	private void Layout()
	{
		this.customLayoutNeedsRebuild = true;
		this.releaseTouchesFlag = true;
		this.layoutDirtyFlag = false;
		this.screenWidth = Screen.width;
		this.screenHeight = Screen.height;
		this.fingerBufferRadPx = Mathf.Max(1f, 0.5f * (this.fingerBufferCm * this.GetDPCM()));
		this.touchTapMaxDistPx = Mathf.Clamp(this.touchTapMaxDistCm * this.GetDPCM(), 1f, Mathf.Min(this.GetScreenWidth(), this.GetScreenHeight()) * 0.3f);
		this.pinchMinDistPx = Mathf.Clamp(this.pinchMinDistCm * this.GetDPCM(), 1f, Mathf.Min(this.GetScreenWidth(), this.GetScreenHeight()) * 0.3f);
		this.twistSafeFingerDistPx = Mathf.Clamp(this.twistSafeFingerDistCm * this.GetDPCM(), 1f, Mathf.Min(this.GetScreenWidth(), this.GetScreenHeight()) * 0.3f);
		this.ResetLayoutBoxes();
		foreach (TouchableControl touchableControl in this.touchables)
		{
			touchableControl.OnLayoutAddContent();
		}
		foreach (TouchController.LayoutBox layoutBox in this.layoutBoxes)
		{
			layoutBox.ContentFinalize();
		}
		if (this.touchables != null)
		{
			foreach (TouchableControl touchableControl2 in this.touchables)
			{
				touchableControl2.OnLayout();
			}
		}
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x0000724C File Offset: 0x0000544C
	private void ResetLayoutBoxes()
	{
		if (this.layoutBoxes == null || this.layoutBoxes.Length != 17 || this.layoutBoxes[0] == null)
		{
			this.layoutBoxes = new TouchController.LayoutBox[17];
			for (int i = 0; i < this.layoutBoxes.Length; i++)
			{
				switch (i)
				{
				case 0:
					this.layoutBoxes[i] = new TouchController.LayoutBox("Full-Screen", 0f, 0f, 1f, 1f, TouchController.LayoutAnchor.TOP_LEFT);
					break;
				case 1:
					this.layoutBoxes[i] = new TouchController.LayoutBox("Right-Half", 0.5f, 0f, 0.5f, 1f, TouchController.LayoutAnchor.MID_RIGHT);
					break;
				case 2:
					this.layoutBoxes[i] = new TouchController.LayoutBox("Left-Half", 0f, 0f, 0.5f, 1f, TouchController.LayoutAnchor.MID_LEFT);
					break;
				case 3:
					this.layoutBoxes[i] = new TouchController.LayoutBox("Top-Half", 0f, 0f, 1f, 0.5f, TouchController.LayoutAnchor.TOP_CENTER);
					break;
				case 4:
					this.layoutBoxes[i] = new TouchController.LayoutBox("Bottom-Half", 0f, 0.5f, 1f, 0.5f, TouchController.LayoutAnchor.BOTTOM_CENTER);
					break;
				case 5:
					this.layoutBoxes[i] = new TouchController.LayoutBox("Bottom-Right-Qrtr", 0f, 0f, 1f, 1f, TouchController.LayoutAnchor.BOTTOM_RIGHT);
					break;
				case 6:
					this.layoutBoxes[i] = new TouchController.LayoutBox("Bottom-Left-Qrtr", 0f, 0f, 1f, 1f, TouchController.LayoutAnchor.BOTTOM_LEFT);
					break;
				case 7:
					this.layoutBoxes[i] = new TouchController.LayoutBox("Top-Right-Qrtr", 0.5f, 0f, 0.5f, 0.5f, TouchController.LayoutAnchor.TOP_RIGHT);
					break;
				case 8:
					this.layoutBoxes[i] = new TouchController.LayoutBox("Top-Left-Qrtr", 0f, 0f, 0.5f, 0.5f, TouchController.LayoutAnchor.TOP_LEFT);
					break;
				case 9:
					this.layoutBoxes[i] = new TouchController.LayoutBox("Full-Screen-Anchor-Bottom-Right", 0f, 0f, 1f, 1f, TouchController.LayoutAnchor.BOTTOM_RIGHT);
					break;
				default:
					this.layoutBoxes[i] = new TouchController.LayoutBox("User" + i.ToString("00"), 0f, 0f, 1f, 1f, TouchController.LayoutAnchor.TOP_LEFT);
					break;
				}
			}
		}
		foreach (TouchController.LayoutBox layoutBox in this.layoutBoxes)
		{
			layoutBox.SetController(this);
			layoutBox.ResetContent();
		}
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00007500 File Offset: 0x00005700
	private void PollControllerInternal()
	{
		this.firstPostPollUpdate = true;
		this.LayoutIfDirty();
		foreach (TouchableControl touchableControl in this.touchables)
		{
			touchableControl.OnPrePoll();
		}
		if (this.releaseTouchesFlag)
		{
			foreach (TouchableControl touchableControl2 in this.touchables)
			{
				touchableControl2.ReleaseTouches();
			}
			this.releaseTouchesFlag = false;
		}
		int touchCount = Input.touchCount;
		int i = 0;
		while (i < touchCount)
		{
			Vector2 zero = Vector2.zero;
			Touch touch = Input.GetTouch(i);
			TouchPhase phase = touch.phase;
			int fingerId = touch.fingerId;
			zero = new Vector2(touch.position.x, (float)Screen.height - touch.position.y);
			if (phase != TouchPhase.Began || this.maskAreas == null)
			{
				goto IL_162;
			}
			bool flag = false;
			for (int j = 0; j < this.maskAreas.Count; j++)
			{
				if (this.maskAreas[j].Contains(zero))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				goto IL_162;
			}
			IL_314:
			i++;
			continue;
			IL_162:
			switch (phase)
			{
			case TouchPhase.Began:
				if (this.disableAll)
				{
					goto IL_314;
				}
				for (int k = 0; k < 8; k++)
				{
					TouchableControl touchableControl3 = null;
					TouchController.HitTestResult r = new TouchController.HitTestResult(false);
					for (int l = 0; l < this.touchables.Count; l++)
					{
						if (k <= 0 || this.touchables[l].acceptSharedTouches)
						{
							if (touchableControl3 == null || r.prio <= this.touchables[l].prio)
							{
								TouchController.HitTestResult hitTestResult = this.touchables[l].HitTest(zero, fingerId);
								if (hitTestResult.hit)
								{
									if (touchableControl3 == null || hitTestResult.IsCloserThan(r))
									{
										touchableControl3 = this.touchables[l];
										r = hitTestResult;
									}
								}
							}
						}
					}
					if (touchableControl3 != null)
					{
						if (touchableControl3.OnTouchStart(fingerId, zero) != TouchController.EventResult.SHARED)
						{
							break;
						}
					}
				}
				goto IL_314;
			case TouchPhase.Moved:
			case TouchPhase.Stationary:
				for (int m = 0; m < this.touchables.Count; m++)
				{
					this.touchables[m].OnTouchMove(fingerId, zero);
				}
				goto IL_314;
			case TouchPhase.Ended:
			case TouchPhase.Canceled:
				for (int n = 0; n < this.touchables.Count; n++)
				{
					this.touchables[n].OnTouchEnd(fingerId, false);
				}
				goto IL_314;
			default:
				goto IL_314;
			}
		}
		foreach (TouchableControl touchableControl4 in this.touchables)
		{
			touchableControl4.OnPostPoll();
		}
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x000078BC File Offset: 0x00005ABC
	private void UpdateControllerInternal()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		this.deltaTime = realtimeSinceStartup - this.lastRealTime;
		if (this.deltaTime <= 0.0001f)
		{
			this.deltaTime = 0.016666668f;
		}
		this.invDeltaTime = 1f / this.deltaTime;
		this.curTime += this.deltaTime;
		this.lastRealTime = realtimeSinceStartup;
		if (this.globalAlphaTimer.Enabled)
		{
			this.globalAlphaTimer.Update(this.deltaTime);
			this.globalAlpha = Mathf.Lerp(this.globalAlphaStart, this.globalAlphaEnd, this.globalAlphaTimer.Nt);
			if (this.globalAlphaTimer.Completed)
			{
				this.globalAlphaTimer.Disable();
			}
		}
		if (this.touchables != null)
		{
			foreach (TouchableControl touchableControl in this.touchables)
			{
				touchableControl.OnUpdate(this.firstPostPollUpdate);
			}
			foreach (TouchableControl touchableControl2 in this.touchables)
			{
				touchableControl2.OnPostUpdate(this.firstPostPollUpdate);
			}
		}
		this.firstPostPollUpdate = false;
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00007A50 File Offset: 0x00005C50
	private void DrawControllerGUIInternal()
	{
		if (Event.current.type != EventType.Repaint)
		{
			return;
		}
		bool enabled = GUI.enabled;
		int depth = GUI.depth;
		GUI.depth = this.guiDepth;
		GUI.enabled = true;
		if (this.touchables != null)
		{
			for (int i = 0; i < this.touchables.Count; i++)
			{
				this.touchables[i].DrawGUI();
			}
		}
		GUI.depth = depth;
		if (GUI.enabled != enabled)
		{
			GUI.enabled = enabled;
		}
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00007ADC File Offset: 0x00005CDC
	public void SetInternalMousePos(Vector2 pos, bool inGuiSpace = true)
	{
		if (inGuiSpace)
		{
			pos.y = (float)Screen.height - pos.y;
		}
		this.emuMousePos = pos;
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00007B0C File Offset: 0x00005D0C
	private void StartAlphaAnim(float targetAlpha, float time)
	{
		if (time <= 0f)
		{
			this.globalAlphaTimer.Reset(0f);
			this.globalAlpha = targetAlpha;
			this.globalAlphaEnd = targetAlpha;
			this.globalAlphaStart = targetAlpha;
		}
		else
		{
			this.globalAlphaStart = this.globalAlpha;
			this.globalAlphaEnd = targetAlpha;
			this.globalAlphaTimer.Start(time);
		}
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00007B74 File Offset: 0x00005D74
	public TouchController.HitTestResult HitTestCircle(Vector2 cen, float rad, Vector2 touchPos, bool useFingerBuffer = true)
	{
		TouchController.HitTestResult result = new TouchController.HitTestResult(false);
		result.dist = (touchPos - cen).magnitude;
		if (result.dist > rad + ((!useFingerBuffer) ? 0f : this.fingerBufferRadPx))
		{
			result.hit = false;
			return result;
		}
		result.hit = true;
		result.hitInside = (result.dist <= rad);
		result.distScale = 1f;
		return result;
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00007BF8 File Offset: 0x00005DF8
	public TouchController.HitTestResult HitTestBox(Vector2 cen, Vector2 size, Vector2 touchPos, bool useFingerBuffer = true)
	{
		TouchController.HitTestResult result = new TouchController.HitTestResult(false);
		float num = (!useFingerBuffer) ? 0f : this.fingerBufferRadPx;
		Vector2 vector = new Vector2(Mathf.Abs(touchPos.x - cen.x), Mathf.Abs(touchPos.y - cen.y));
		size *= 0.5f;
		if (vector.x > size.x + num || vector.y > size.y + num)
		{
			result.hit = false;
			return result;
		}
		result.hit = true;
		result.hitInside = (vector.x <= size.x && vector.y <= size.y);
		result.dist = vector.magnitude;
		result.distScale = 1f;
		return result;
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00007CE8 File Offset: 0x00005EE8
	public TouchController.HitTestResult HitTestRect(Rect rect, Vector2 touchPos, bool useFingerBuffer = true)
	{
		TouchController.HitTestResult result = new TouchController.HitTestResult(false);
		float num = (!useFingerBuffer) ? 0f : this.fingerBufferRadPx;
		Vector2 vector = touchPos - rect.center;
		vector.x = Mathf.Abs(vector.x);
		vector.y = Mathf.Abs(vector.y);
		Vector2 vector2 = new Vector2(rect.width * 0.5f, rect.height * 0.5f);
		if (vector.x > vector2.x + num || vector.y > vector2.y + num)
		{
			result.hit = false;
			return result;
		}
		result.hit = true;
		result.hitInside = (vector.x <= vector2.x && vector.y <= vector2.y);
		result.dist = vector.magnitude;
		result.distScale = 1f;
		return result;
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00007DF0 File Offset: 0x00005FF0
	public void EndTouch(int touchId, TouchableControl ctrlToIgnore)
	{
		if (touchId < 0)
		{
			return;
		}
		foreach (TouchableControl touchableControl in this.touchables)
		{
			if (touchableControl != ctrlToIgnore)
			{
				touchableControl.OnTouchEnd(touchId, false);
			}
		}
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00007E6C File Offset: 0x0000606C
	public float GetScreenWidth()
	{
		return (float)Screen.width;
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00007E74 File Offset: 0x00006074
	public float GetScreenHeight()
	{
		return (float)Screen.height;
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00007E7C File Offset: 0x0000607C
	public float GetScreenX(float xFactor)
	{
		return xFactor * (float)Screen.width;
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00007E88 File Offset: 0x00006088
	public float GetScreenY(float yFactor)
	{
		return yFactor * (float)Screen.height;
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00007E94 File Offset: 0x00006094
	public float CmToPixels(float cmVal)
	{
		return this.GetDPCM() * cmVal;
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00007EA0 File Offset: 0x000060A0
	public float PixelsToWorld(float pxVal)
	{
		float num = (this.rwUnit != TouchController.RealWorldUnit.CM) ? this.GetDPI() : this.GetDPCM();
		if (num <= 1E-05f)
		{
			return 0f;
		}
		return pxVal / num;
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00007EE0 File Offset: 0x000060E0
	public Rect NormalizedRectToPx(Rect nrect, bool respectLeftHandMode = true)
	{
		Rect rect = Rect.MinMaxRect(this.GetScreenX(nrect.xMin), this.GetScreenY(nrect.yMin), this.GetScreenX(nrect.xMax), this.GetScreenY(nrect.yMax));
		if (respectLeftHandMode)
		{
			return this.RightHandToScreenRect(rect);
		}
		return rect;
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00007F38 File Offset: 0x00006138
	public float GetPreviewScale()
	{
		return 1f;
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00007F40 File Offset: 0x00006140
	public Vector2 RightHandToScreen(Vector2 pos)
	{
		if (!this.leftHandedMode)
		{
			return pos;
		}
		pos.x = (float)Screen.width - pos.x;
		return pos;
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00007F68 File Offset: 0x00006168
	public Rect RightHandToScreenRect(Rect rect)
	{
		if (!this.leftHandedMode)
		{
			return rect;
		}
		Vector2 vector = this.RightHandToScreen(new Vector2(rect.xMin, rect.yMin));
		Vector2 vector2 = this.RightHandToScreen(new Vector2(rect.xMax, rect.yMax));
		return Rect.MinMaxRect(Mathf.Min(vector.x, vector2.x), Mathf.Min(vector.y, vector2.y), Mathf.Max(vector.x, vector2.x), Mathf.Max(vector.y, vector2.y));
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00008008 File Offset: 0x00006208
	private static Vector2 AnchorLeftover(Vector2 topLeftOfs, TouchController.LayoutAnchor anchor, float maxMarginX = 0f, float maxMarginY = 0f, bool uniformMargins = false)
	{
		float num = 0f;
		float num2 = 0f;
		if (topLeftOfs.x > 0f)
		{
			num = Mathf.Min(topLeftOfs.x, maxMarginX);
		}
		if (topLeftOfs.y > 0f)
		{
			num2 = Mathf.Min(topLeftOfs.y, maxMarginY);
		}
		if (uniformMargins && maxMarginX > 0.001f && maxMarginY > 0.001f)
		{
			float num3 = Mathf.Min(num / maxMarginX, num2 / maxMarginY);
			num = num3 * maxMarginX;
			num2 = num3 * maxMarginY;
		}
		switch (anchor)
		{
		case TouchController.LayoutAnchor.BOTTOM_LEFT:
			topLeftOfs.y -= num2;
			topLeftOfs.x = 0f + num;
			break;
		case TouchController.LayoutAnchor.BOTTOM_CENTER:
			topLeftOfs.y -= num2;
			topLeftOfs.x *= 0.5f;
			break;
		case TouchController.LayoutAnchor.BOTTOM_RIGHT:
			topLeftOfs.y -= num2;
			topLeftOfs.x -= num;
			break;
		case TouchController.LayoutAnchor.MID_LEFT:
			topLeftOfs.y *= 0.5f;
			topLeftOfs.x = 0f + num;
			break;
		case TouchController.LayoutAnchor.MID_CENTER:
			topLeftOfs.y *= 0.5f;
			topLeftOfs.x *= 0.5f;
			break;
		case TouchController.LayoutAnchor.MID_RIGHT:
			topLeftOfs.y *= 0.5f;
			topLeftOfs.x -= num;
			break;
		case TouchController.LayoutAnchor.TOP_LEFT:
			topLeftOfs.y = 0f + num2;
			topLeftOfs.x = 0f + num;
			break;
		case TouchController.LayoutAnchor.TOP_CENTER:
			topLeftOfs.y = 0f + num2;
			topLeftOfs.x *= 0.5f;
			break;
		case TouchController.LayoutAnchor.TOP_RIGHT:
			topLeftOfs.y = 0f + num2;
			topLeftOfs.x -= num;
			break;
		}
		return topLeftOfs;
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x0000821C File Offset: 0x0000641C
	public static float SlowDownEase(float t)
	{
		t = 1f - t;
		return 1f - t * t;
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00008230 File Offset: 0x00006430
	public static float SpeedUpEase(float t)
	{
		return t * t;
	}

	// Token: 0x060000FA RID: 250 RVA: 0x00008238 File Offset: 0x00006438
	public static Color ScaleAlpha(Color c, float alphaScale)
	{
		c.a *= alphaScale;
		return c;
	}

	// Token: 0x060000FB RID: 251 RVA: 0x0000824C File Offset: 0x0000644C
	public static Rect GetCenImgRectAtPos(Vector2 pos, Texture2D img, float scale = 1f)
	{
		if (img == null)
		{
			return new Rect(pos.x, pos.y, 1f, 1f);
		}
		pos.x -= (float)img.width * 0.5f * scale;
		pos.y -= (float)img.height * 0.5f * scale;
		return new Rect(pos.x, pos.y, (float)img.width * scale, (float)img.height * scale);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x000082E4 File Offset: 0x000064E4
	public static Rect GetCenRect(Vector2 pos, Vector2 size)
	{
		pos.x -= size.x * 0.5f;
		pos.y -= size.y * 0.5f;
		return new Rect(pos.x, pos.y, size.x, size.y);
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00008348 File Offset: 0x00006548
	public static Rect GetCenRect(Vector2 pos, float size)
	{
		pos.x -= size * 0.5f;
		pos.y -= size * 0.5f;
		return new Rect(pos.x, pos.y, size, size);
	}

	// Token: 0x04000114 RID: 276
	public const int DEFAULT_ZONE_PRIO = 0;

	// Token: 0x04000115 RID: 277
	public const int DEFAULT_STICK_PRIO = 0;

	// Token: 0x04000116 RID: 278
	private const int MAX_EVENT_SHARE_COUNT = 8;

	// Token: 0x04000117 RID: 279
	private const float NON_MOBILE_DIAGONAL_INCHES = 7f;

	// Token: 0x04000118 RID: 280
	private const float DEFAULT_MONITOR_DPI = 96f;

	// Token: 0x04000119 RID: 281
	public const int LayoutBoxCount = 17;

	// Token: 0x0400011A RID: 282
	[NonSerialized]
	private const double EDITOR_SAFETY_UPDATE_INTERVAL = 2.0;

	// Token: 0x0400011B RID: 283
	public bool automaticMode = true;

	// Token: 0x0400011C RID: 284
	public bool manualGui;

	// Token: 0x0400011D RID: 285
	public bool autoActivate = true;

	// Token: 0x0400011E RID: 286
	public bool disableWhenNoTouchScreen;

	// Token: 0x0400011F RID: 287
	public int guiDepth = 10;

	// Token: 0x04000120 RID: 288
	public int guiPressedOfs = 10;

	// Token: 0x04000121 RID: 289
	public float fingerBufferCm = 0.8f;

	// Token: 0x04000122 RID: 290
	private float fingerBufferRadPx = 10f;

	// Token: 0x04000123 RID: 291
	public float stickMagnetAngleMargin = 10f;

	// Token: 0x04000124 RID: 292
	public float stickDigitalEnterThresh = 0.5f;

	// Token: 0x04000125 RID: 293
	public float stickDigitalLeaveThresh = 0.4f;

	// Token: 0x04000126 RID: 294
	public float touchTapMaxTime = 0.13333334f;

	// Token: 0x04000127 RID: 295
	public float doubleTapMaxGapTime = 0.33333334f;

	// Token: 0x04000128 RID: 296
	public float strictMultiFingerMaxTime = 0.2f;

	// Token: 0x04000129 RID: 297
	public float velPreserveTime = 0.1f;

	// Token: 0x0400012A RID: 298
	public float touchTapMaxDistCm = 0.5f;

	// Token: 0x0400012B RID: 299
	public float twistThresh = 5f;

	// Token: 0x0400012C RID: 300
	public float pinchMinDistCm = 0.5f;

	// Token: 0x0400012D RID: 301
	public float twistSafeFingerDistCm = 1f;

	// Token: 0x0400012E RID: 302
	public float curTime;

	// Token: 0x0400012F RID: 303
	public float deltaTime = 0.016666668f;

	// Token: 0x04000130 RID: 304
	public float invDeltaTime = 60f;

	// Token: 0x04000131 RID: 305
	private float lastRealTime;

	// Token: 0x04000132 RID: 306
	private bool initialized;

	// Token: 0x04000133 RID: 307
	public TouchStick[] sticks;

	// Token: 0x04000134 RID: 308
	public TouchZone[] touchZones;

	// Token: 0x04000135 RID: 309
	public TouchController.LayoutBox[] layoutBoxes;

	// Token: 0x04000136 RID: 310
	[NonSerialized]
	private TouchStick blankStick;

	// Token: 0x04000137 RID: 311
	[NonSerialized]
	private TouchZone blankZone;

	// Token: 0x04000138 RID: 312
	[NonSerialized]
	private List<TouchableControl> touchables;

	// Token: 0x04000139 RID: 313
	[NonSerialized]
	private List<Rect> maskAreas;

	// Token: 0x0400013A RID: 314
	private bool layoutDirtyFlag;

	// Token: 0x0400013B RID: 315
	private bool contentDirtyFlag;

	// Token: 0x0400013C RID: 316
	private bool releaseTouchesFlag;

	// Token: 0x0400013D RID: 317
	public float pressAnimDuration = 0.1f;

	// Token: 0x0400013E RID: 318
	public float releaseAnimDuration = 0.3f;

	// Token: 0x0400013F RID: 319
	public float disableAnimDuration = 0.3f;

	// Token: 0x04000140 RID: 320
	public float enableAnimDuration = 0.3f;

	// Token: 0x04000141 RID: 321
	public float cancelAnimDuration = 0.3f;

	// Token: 0x04000142 RID: 322
	public float showAnimDuration = 0.3f;

	// Token: 0x04000143 RID: 323
	public float hideAnimDuration = 0.3f;

	// Token: 0x04000144 RID: 324
	public float releasedZoneScale = 1f;

	// Token: 0x04000145 RID: 325
	public float pressedZoneScale = 1.1f;

	// Token: 0x04000146 RID: 326
	public float disabledZoneScale = 1f;

	// Token: 0x04000147 RID: 327
	public float releasedStickHatScale = 0.75f;

	// Token: 0x04000148 RID: 328
	public float pressedStickHatScale = 0.9f;

	// Token: 0x04000149 RID: 329
	public float disabledStickHatScale = 0.75f;

	// Token: 0x0400014A RID: 330
	public float releasedStickBaseScale = 1f;

	// Token: 0x0400014B RID: 331
	public float pressedStickBaseScale = 0.9f;

	// Token: 0x0400014C RID: 332
	public float disabledStickBaseScale = 1f;

	// Token: 0x0400014D RID: 333
	public Color defaultPressedZoneColor = new Color(1f, 1f, 1f, 1f);

	// Token: 0x0400014E RID: 334
	public Color defaultReleasedZoneColor = new Color(1f, 1f, 1f, 0.75f);

	// Token: 0x0400014F RID: 335
	public Color defaultDisabledZoneColor = new Color(0.5f, 0.5f, 0.5f, 0.35f);

	// Token: 0x04000150 RID: 336
	public Color defaultPressedStickHatColor = new Color(1f, 1f, 1f, 1f);

	// Token: 0x04000151 RID: 337
	public Color defaultReleasedStickHatColor = new Color(1f, 1f, 1f, 0.75f);

	// Token: 0x04000152 RID: 338
	public Color defaultDisabledStickHatColor = new Color(0.5f, 0.5f, 0.5f, 0.35f);

	// Token: 0x04000153 RID: 339
	public Color defaultPressedStickBaseColor = new Color(1f, 1f, 1f, 1f);

	// Token: 0x04000154 RID: 340
	public Color defaultReleasedStickBaseColor = new Color(1f, 1f, 1f, 0.75f);

	// Token: 0x04000155 RID: 341
	public Color defaultDisabledStickBaseColor = new Color(0.5f, 0.5f, 0.5f, 0.35f);

	// Token: 0x04000156 RID: 342
	private float globalAlpha = 1f;

	// Token: 0x04000157 RID: 343
	private float globalAlphaStart;

	// Token: 0x04000158 RID: 344
	private float globalAlphaEnd;

	// Token: 0x04000159 RID: 345
	private AnimTimer globalAlphaTimer;

	// Token: 0x0400015A RID: 346
	private int screenWidth;

	// Token: 0x0400015B RID: 347
	private int screenHeight;

	// Token: 0x0400015C RID: 348
	private bool disableAll;

	// Token: 0x0400015D RID: 349
	private bool leftHandedMode;

	// Token: 0x0400015E RID: 350
	public KeyCode debugSecondTouchDragModeKey = KeyCode.LeftShift;

	// Token: 0x0400015F RID: 351
	public KeyCode debugSecondTouchPinchModeKey = KeyCode.LeftControl;

	// Token: 0x04000160 RID: 352
	public KeyCode debugSecondTouchTwistModeKey = KeyCode.LeftAlt;

	// Token: 0x04000161 RID: 353
	public bool debugDrawTouches = true;

	// Token: 0x04000162 RID: 354
	public bool debugDrawLayoutBoxes = true;

	// Token: 0x04000163 RID: 355
	public bool debugDrawAreas = true;

	// Token: 0x04000164 RID: 356
	public Texture2D debugTouchSprite;

	// Token: 0x04000165 RID: 357
	public Texture2D debugSecondTouchSprite;

	// Token: 0x04000166 RID: 358
	public Color debugFirstTouchNormalColor = new Color(1f, 1f, 0.6f, 0.3f);

	// Token: 0x04000167 RID: 359
	public Color debugFirstTouchActiveColor = new Color(1f, 1f, 0f, 0.7f);

	// Token: 0x04000168 RID: 360
	public Color debugSecondTouchNormalColor = new Color(1f, 1f, 1f, 0.3f);

	// Token: 0x04000169 RID: 361
	public Color debugSecondTouchActiveColor = new Color(1f, 0f, 0f, 0.6f);

	// Token: 0x0400016A RID: 362
	public Texture2D defaultZoneImg;

	// Token: 0x0400016B RID: 363
	public Texture2D defaultStickHatImg;

	// Token: 0x0400016C RID: 364
	public Texture2D defaultStickBaseImg;

	// Token: 0x0400016D RID: 365
	public Texture2D debugCircleImg;

	// Token: 0x0400016E RID: 366
	public Texture2D debugRectImg;

	// Token: 0x0400016F RID: 367
	public bool screenEmuOn;

	// Token: 0x04000170 RID: 368
	public bool screenEmuPortrait;

	// Token: 0x04000171 RID: 369
	public bool screenEmuShrink = true;

	// Token: 0x04000172 RID: 370
	public Vector2 screenEmuPan = new Vector2(0.5f, 0.5f);

	// Token: 0x04000173 RID: 371
	public int screenEmuHwDpi = 250;

	// Token: 0x04000174 RID: 372
	public TouchController.ScreenEmuMode screenEmuMode = TouchController.ScreenEmuMode.EXPAND;

	// Token: 0x04000175 RID: 373
	public int screenEmuHwHorzRes = 1024;

	// Token: 0x04000176 RID: 374
	public int screenEmuHwVertRes = 640;

	// Token: 0x04000177 RID: 375
	public float monitorDiagonal = 15f;

	// Token: 0x04000178 RID: 376
	public Color screenEmuBorderColor = new Color(0f, 0f, 0f, 0.75f);

	// Token: 0x04000179 RID: 377
	public Color screenEmuBorderBadColor = new Color(0.5f, 0f, 0f, 0.75f);

	// Token: 0x0400017A RID: 378
	public TouchController.RealWorldUnit rwUnit;

	// Token: 0x0400017B RID: 379
	public TouchController.PreviewMode previewMode;

	// Token: 0x0400017C RID: 380
	private bool firstPostPollUpdate;

	// Token: 0x0400017D RID: 381
	private bool customLayoutNeedsRebuild;

	// Token: 0x0400017E RID: 382
	private Vector2 emuMousePos;

	// Token: 0x0400017F RID: 383
	public int version;

	// Token: 0x04000180 RID: 384
	public float twistSafeFingerDistPx = 10f;

	// Token: 0x04000181 RID: 385
	public float pinchMinDistPx = 10f;

	// Token: 0x04000182 RID: 386
	public float touchTapMaxDistPx = 10f;

	// Token: 0x04000183 RID: 387
	[NonSerialized]
	private double editorLastSafetyUpdateTime;

	// Token: 0x02000014 RID: 20
	public enum RealWorldUnit
	{
		// Token: 0x04000185 RID: 389
		CM,
		// Token: 0x04000186 RID: 390
		INCH
	}

	// Token: 0x02000015 RID: 21
	public enum PreviewMode
	{
		// Token: 0x04000188 RID: 392
		RELEASED,
		// Token: 0x04000189 RID: 393
		PRESSED,
		// Token: 0x0400018A RID: 394
		DISABLED
	}

	// Token: 0x02000016 RID: 22
	public enum LayoutAnchor
	{
		// Token: 0x0400018C RID: 396
		BOTTOM_LEFT,
		// Token: 0x0400018D RID: 397
		BOTTOM_CENTER,
		// Token: 0x0400018E RID: 398
		BOTTOM_RIGHT,
		// Token: 0x0400018F RID: 399
		MID_LEFT,
		// Token: 0x04000190 RID: 400
		MID_CENTER,
		// Token: 0x04000191 RID: 401
		MID_RIGHT,
		// Token: 0x04000192 RID: 402
		TOP_LEFT,
		// Token: 0x04000193 RID: 403
		TOP_CENTER,
		// Token: 0x04000194 RID: 404
		TOP_RIGHT
	}

	// Token: 0x02000017 RID: 23
	public enum ControlShape
	{
		// Token: 0x04000196 RID: 406
		CIRCLE,
		// Token: 0x04000197 RID: 407
		RECT,
		// Token: 0x04000198 RID: 408
		SCREEN_REGION
	}

	// Token: 0x02000018 RID: 24
	public enum ScreenEmuMode
	{
		// Token: 0x0400019A RID: 410
		PIXEL_PERFECT,
		// Token: 0x0400019B RID: 411
		PHYSICAL,
		// Token: 0x0400019C RID: 412
		EXPAND
	}

	// Token: 0x02000019 RID: 25
	public enum EventResult
	{
		// Token: 0x0400019E RID: 414
		NOT_HANDLED,
		// Token: 0x0400019F RID: 415
		HANDLED,
		// Token: 0x040001A0 RID: 416
		SHARED
	}

	// Token: 0x0200001A RID: 26
	public struct HitTestResult
	{
		// Token: 0x060000FE RID: 254 RVA: 0x00008394 File Offset: 0x00006594
		public HitTestResult(bool hit)
		{
			this.hit = hit;
			this.dist = 1f;
			this.distScale = 1f;
			this.hitInside = false;
			this.prio = 0;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000083C4 File Offset: 0x000065C4
		public bool IsCloserThan(TouchController.HitTestResult r)
		{
			return this.hit && (this.prio > r.prio || (this.hitInside && !r.hitInside) || ((this.prio != r.prio) ? (this.dist < r.dist) : (this.dist * this.distScale < r.dist * r.distScale)));
		}

		// Token: 0x040001A1 RID: 417
		public bool hit;

		// Token: 0x040001A2 RID: 418
		public float dist;

		// Token: 0x040001A3 RID: 419
		public int prio;

		// Token: 0x040001A4 RID: 420
		public bool hitInside;

		// Token: 0x040001A5 RID: 421
		public float distScale;
	}

	// Token: 0x0200001B RID: 27
	[Serializable]
	public class LayoutBox
	{
		// Token: 0x06000100 RID: 256 RVA: 0x00008450 File Offset: 0x00006650
		public LayoutBox(string name, float left, float top, float width, float height, TouchController.LayoutAnchor anchor)
		{
			this.name = name;
			this.normalizedRect = new Rect(left, top, width, height);
			this.anchor = anchor;
			this.uniformMargins = true;
			this.horzMarginMax = 0.5f;
			this.vertMarginMax = 0.5f;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000084C0 File Offset: 0x000066C0
		public void SetController(TouchController joy)
		{
			this.joy = joy;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000084CC File Offset: 0x000066CC
		public void ResetContent()
		{
			this.contentSize = Vector2.zero;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000084DC File Offset: 0x000066DC
		private void AddContentMinMax(Vector2 bbmin, Vector2 bbmax)
		{
			if (this.contentSize.x < 0.001f)
			{
				this.contentOfs = bbmin;
				this.contentSize = bbmax - bbmin;
			}
			else
			{
				Vector2 a = this.contentOfs + this.contentSize;
				this.contentOfs.x = Mathf.Min(bbmin.x, this.contentOfs.x);
				this.contentOfs.y = Mathf.Min(bbmin.y, this.contentOfs.y);
				a.x = Mathf.Max(bbmax.x, a.x);
				a.y = Mathf.Max(bbmax.y, a.y);
				this.contentSize = a - this.contentOfs;
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000085B4 File Offset: 0x000067B4
		public void AddContent(Vector2 cen, float size)
		{
			size *= 0.5f;
			Vector2 b = new Vector2(size, size);
			this.AddContentMinMax(cen - b, cen + b);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000085E8 File Offset: 0x000067E8
		public void AddContent(Vector2 cen, Vector2 size)
		{
			size *= 0.5f;
			this.AddContentMinMax(cen - size, cen + size);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000860C File Offset: 0x0000680C
		public void ContentFinalize()
		{
			float screenX = this.joy.GetScreenX(this.normalizedRect.xMin);
			float screenX2 = this.joy.GetScreenX(this.normalizedRect.xMax);
			float screenY = this.joy.GetScreenY(this.normalizedRect.yMin);
			float screenY2 = this.joy.GetScreenY(this.normalizedRect.yMax);
			Vector2 a = new Vector2(screenX2 - screenX, screenY2 - screenY);
			float num = this.joy.CmToPixels(this.contentSize.x);
			float num2 = this.joy.CmToPixels(this.contentSize.y);
			if (num < 0.01f || num2 < 0.01f)
			{
				this.contentPosScale = Vector2.one;
				this.contentSizeScale = 1f;
			}
			else
			{
				float num3 = Mathf.Clamp01(a.x / num);
				float num4 = Mathf.Clamp01(a.y / num2);
				this.contentSizeScale = Mathf.Clamp01(Mathf.Min(num3, num4));
				if (this.allowNonuniformScale)
				{
					this.contentPosScale = new Vector2(Mathf.Clamp01(num3), Mathf.Clamp01(num4));
				}
				else
				{
					this.contentPosScale = new Vector2(this.contentSizeScale, this.contentSizeScale);
				}
			}
			Vector2 b = new Vector2(this.contentPosScale.x * num, this.contentPosScale.y * num2);
			this.contentPosScale *= this.joy.GetDPCM();
			this.contentSizeScale *= this.joy.GetDPCM();
			Vector2 topLeftOfs = a - b;
			float maxMarginX = this.horzMarginMax * this.joy.GetDPCM();
			float maxMarginY = this.vertMarginMax * this.joy.GetDPCM();
			this.screenDstOfs = new Vector2(screenX, screenY) + TouchController.AnchorLeftover(topLeftOfs, this.anchor, maxMarginX, maxMarginY, this.uniformMargins);
			this.contentScreenBox = new Rect(this.screenDstOfs.x, this.screenDstOfs.y, b.x, b.y);
			this.availableScreenBox = new Rect(screenX, screenY, a.x, a.y);
			if (!this.ignoreLeftHandedMode)
			{
				this.contentScreenBox = this.joy.RightHandToScreenRect(this.contentScreenBox);
				this.availableScreenBox = this.joy.RightHandToScreenRect(this.availableScreenBox);
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00008894 File Offset: 0x00006A94
		public Vector2 GetScreenPos(Vector2 pos)
		{
			pos -= this.contentOfs;
			pos.x *= this.contentPosScale.x;
			pos.y *= this.contentPosScale.y;
			pos += this.screenDstOfs;
			return (!this.ignoreLeftHandedMode) ? this.joy.RightHandToScreen(pos) : pos;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000890C File Offset: 0x00006B0C
		public float GetScreenSize(float size)
		{
			return size * this.contentSizeScale;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00008918 File Offset: 0x00006B18
		public Vector2 GetScreenSize(Vector2 size)
		{
			return size * this.contentSizeScale;
		}

		// Token: 0x040001A6 RID: 422
		public string name;

		// Token: 0x040001A7 RID: 423
		public TouchController.LayoutAnchor anchor;

		// Token: 0x040001A8 RID: 424
		public bool allowNonuniformScale;

		// Token: 0x040001A9 RID: 425
		public bool ignoreLeftHandedMode;

		// Token: 0x040001AA RID: 426
		public Rect normalizedRect;

		// Token: 0x040001AB RID: 427
		public float horzMarginMax;

		// Token: 0x040001AC RID: 428
		public float vertMarginMax;

		// Token: 0x040001AD RID: 429
		public bool uniformMargins;

		// Token: 0x040001AE RID: 430
		private TouchController joy;

		// Token: 0x040001AF RID: 431
		private Vector2 contentOfs;

		// Token: 0x040001B0 RID: 432
		private Vector2 contentSize;

		// Token: 0x040001B1 RID: 433
		private Vector2 contentPosScale;

		// Token: 0x040001B2 RID: 434
		private float contentSizeScale;

		// Token: 0x040001B3 RID: 435
		private Vector2 screenDstOfs;

		// Token: 0x040001B4 RID: 436
		private Rect contentScreenBox;

		// Token: 0x040001B5 RID: 437
		private Rect availableScreenBox;

		// Token: 0x040001B6 RID: 438
		public Color debugColor = new Color(1f, 1f, 1f, 0.2f);

		// Token: 0x040001B7 RID: 439
		public bool debugDraw;
	}

	// Token: 0x0200001C RID: 28
	public struct AnimFloat
	{
		// Token: 0x0600010A RID: 266 RVA: 0x00008928 File Offset: 0x00006B28
		public void Reset(float val)
		{
			this.cur = val;
			this.end = val;
			this.start = val;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00008950 File Offset: 0x00006B50
		public void MoveTo(float val)
		{
			this.start = this.cur;
			this.end = val;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00008968 File Offset: 0x00006B68
		public void Update(float lerpt)
		{
			this.cur = Mathf.Lerp(this.start, this.end, lerpt);
		}

		// Token: 0x040001B8 RID: 440
		public float start;

		// Token: 0x040001B9 RID: 441
		public float end;

		// Token: 0x040001BA RID: 442
		public float cur;
	}

	// Token: 0x0200001D RID: 29
	public struct AnimColor
	{
		// Token: 0x0600010D RID: 269 RVA: 0x00008984 File Offset: 0x00006B84
		public void Reset(Color val)
		{
			this.cur = val;
			this.end = val;
			this.start = val;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000089AC File Offset: 0x00006BAC
		public void MoveTo(Color val)
		{
			this.start = this.cur;
			this.end = val;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000089C4 File Offset: 0x00006BC4
		public void Update(float lerpt)
		{
			this.cur = Color.Lerp(this.start, this.end, lerpt);
		}

		// Token: 0x040001BB RID: 443
		public Color start;

		// Token: 0x040001BC RID: 444
		public Color end;

		// Token: 0x040001BD RID: 445
		public Color cur;
	}
}
