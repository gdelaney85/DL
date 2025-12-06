using System;
using UnityEngine;

// Token: 0x02000004 RID: 4
[AddComponentMenu("ControlFreak-Demos-CS/DemoFppCharaCS")]
public class DemoFppCharaCS : MonoBehaviour
{
	// Token: 0x0600000F RID: 15 RVA: 0x00002884 File Offset: 0x00000A84
	private void Start()
	{
		if (this.charaCtrl == null)
		{
			this.charaCtrl = base.gameObject.GetComponent<CharacterController>();
		}
		if (this.upperBodyBone != null)
		{
			this.upperBodyInitialPos = this.upperBodyBone.localPosition;
		}
	}

	// Token: 0x06000010 RID: 16 RVA: 0x000028D8 File Offset: 0x00000AD8
	public void ControlByTouch()
	{
		if (this.touchCtrl == null)
		{
			return;
		}
		TouchStick stick = this.touchCtrl.GetStick(0);
		TouchZone zone = this.touchCtrl.GetZone(3);
		TouchZone zone2 = this.touchCtrl.GetZone(0);
		TouchZone zone3 = this.touchCtrl.GetZone(1);
		TouchZone zone4 = this.touchCtrl.GetZone(2);
		if (stick.Pressed())
		{
			Vector2 vec = stick.GetVec();
			this.SetWalkSpeed(vec.y, vec.x);
		}
		else
		{
			this.SetWalkSpeed(0f, 0f);
		}
		this.SetTriggerState(zone2.UniPressed(true, false));
		if (zone4.JustUniPressed(true, true))
		{
			this.ReloadWeapon();
		}
		if (zone3.JustTapped())
		{
			this.zoomActive = !this.zoomActive;
		}
		if (this.zoomActive && zone3.UniPressed(false, false))
		{
			if (!this.isZoomDragging)
			{
				this.isZoomDragging = true;
				this.zoomFactorRaw = this.zoomFactor;
			}
			this.zoomFactorRaw += this.zoomFactorPerCm * zone3.GetUniDragDelta(TouchCoordSys.SCREEN_CM, true).y;
			this.zoomFactor = Mathf.Clamp(this.zoomFactorRaw, 0f, 1f);
		}
		else
		{
			this.isZoomDragging = false;
		}
		if (zone.UniPressed(false, false) || zone2.UniPressed(false, false))
		{
			if (!this.isAiming)
			{
				this.isAiming = true;
				this.aimVertRaw = this.aimVert;
				this.aimHorzRaw = this.aimHorz;
			}
			Vector2 a = zone.GetUniDragDelta(TouchCoordSys.SCREEN_CM, true) + zone2.GetUniDragDelta(TouchCoordSys.SCREEN_CM, true);
			a *= Mathf.Lerp(0.1f, 1f, this.aimSensitivity);
			a.x *= this.horzAimSpeed;
			a.y *= this.vertAimSpeed;
			this.aimHorzRaw += a.x;
			this.aimVertRaw += a.y;
			this.Aim(this.aimHorzRaw, this.aimVertRaw);
		}
		else
		{
			this.isAiming = false;
		}
		if (zone.JustDoubleTapped())
		{
			this.Aim(this.aimHorz, 0f);
		}
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002B38 File Offset: 0x00000D38
	public void UpdateChara()
	{
		if (this.touchCtrl != null)
		{
			this.ControlByTouch();
		}
		this.aimHorzDisplay = Mathf.SmoothDamp(this.aimHorzDisplay, this.aimHorz, ref this.aimHorzDampVel, this.aimSmoothingTime);
		this.aimVertDisplay = Mathf.SmoothDamp(this.aimVertDisplay, this.aimVert, ref this.aimVertDampVel, this.aimSmoothingTime);
		this.walkCurDir = Vector3.SmoothDamp(this.walkCurDir, this.walkTargetDir, ref this.walkDirDampVel, this.walkSmoothingTime);
		float magnitude = this.walkCurDir.magnitude;
		this.walkingPrev = this.walkingCur;
		this.walkingCur = (magnitude > 0.1f);
		if (this.walkingCur)
		{
			if (!this.walkingPrev)
			{
				this.walkElapsed = 0f;
			}
			else
			{
				this.walkElapsed += Time.deltaTime;
			}
		}
		if (this.walkingCur)
		{
			this.walkBobVec = Vector3.zero;
			this.walkBobVec.y = DemoFppCharaCS.SineBobPositive(this.walkElapsed, this.walkVertBobFreq) * this.walkVertBobScale;
			this.walkBobVec *= Mathf.Clamp01(magnitude);
		}
		else
		{
			this.walkBobVec = Vector3.zero;
		}
		Vector3 vector = new Vector3(this.walkCurDir.x, 0f, this.walkCurDir.y);
		vector.z *= this.walkSpeed;
		vector.x *= this.strafeSpeed;
		vector *= Time.deltaTime;
		vector = Quaternion.Euler(0f, this.aimHorz, 0f) * vector;
		if (this.charaCtrl != null)
		{
			this.charaCtrl.Move(vector);
		}
		else
		{
			base.transform.position += vector;
		}
		base.transform.localRotation = Quaternion.Euler(0f, this.aimHorzDisplay, 0f);
		if (this.upperBodyBone != null)
		{
			this.upperBodyBone.localRotation = Quaternion.Euler(this.aimVertDisplay, 0f, 0f);
			this.upperBodyBone.localPosition = this.upperBodyInitialPos + this.walkBobVec;
		}
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00002DAC File Offset: 0x00000FAC
	public void OnPauseStart()
	{
		if (this.gun != null)
		{
			this.gun.SetTriggerState(false);
		}
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00002DCC File Offset: 0x00000FCC
	public void OnPauseEnd()
	{
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002DD0 File Offset: 0x00000FD0
	private static float SineBobPositive(float t, float freq)
	{
		return (Mathf.Sin((t / freq + 0.75f) * 3.1415927f * 2f) + 1f) / 2f;
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00002E04 File Offset: 0x00001004
	private static float SineBob(float t, float freq)
	{
		return Mathf.Sin(t / freq) * 3.1415927f * 2f;
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00002E1C File Offset: 0x0000101C
	public void OnInventoryChange()
	{
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00002E20 File Offset: 0x00001020
	public void SetWalkSpeed(float forward, float side)
	{
		this.walkTargetDir.y = Mathf.Clamp(forward, -1f, 1f);
		this.walkTargetDir.x = Mathf.Clamp(side, -1f, 1f);
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00002E64 File Offset: 0x00001064
	public void SetWalkSpeed(Vector2 vec)
	{
		this.SetWalkSpeed(vec.x, vec.y);
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00002E7C File Offset: 0x0000107C
	public void Aim(float horzAngle, float vertAngle)
	{
		vertAngle = Mathf.Clamp(vertAngle, -50f, 70f);
		this.aimVert = vertAngle;
		this.aimHorz = horzAngle;
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00002EAC File Offset: 0x000010AC
	public void PickupAmmo(int amount)
	{
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00002EB0 File Offset: 0x000010B0
	public void PerformAction()
	{
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00002EB4 File Offset: 0x000010B4
	public void ReloadWeapon()
	{
		if (this.gun != null)
		{
			this.gun.Reload();
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00002ED4 File Offset: 0x000010D4
	public void SetTriggerState(bool on)
	{
		if (this.gun != null)
		{
			this.gun.SetTriggerState(on);
		}
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00002EF4 File Offset: 0x000010F4
	public void SetTouchController(TouchController joy)
	{
		this.touchCtrl = joy;
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00002F00 File Offset: 0x00001100
	public void ChangeWeapon(int delta)
	{
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00002F04 File Offset: 0x00001104
	public void PositionCamera()
	{
		if (this.playerViewCam == null)
		{
			return;
		}
		Transform transform = this.playerViewCam.transform;
		if (this.headBone != null)
		{
			transform.position = this.headBone.position;
			transform.rotation = this.headBone.rotation;
		}
		else
		{
			transform.position = base.transform.position + this.camOfs;
			transform.rotation = Quaternion.Euler(this.aimVertDisplay, this.aimHorzDisplay, 0f);
		}
		if (this.zoomActive)
		{
			this.playerViewCam.fieldOfView = Mathf.Lerp(this.zoomFovMin, this.zoomFovMax, this.zoomFactor);
		}
		else
		{
			this.playerViewCam.fieldOfView = this.normalFov;
		}
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00002FE4 File Offset: 0x000011E4
	private void LateUpdate()
	{
		this.PositionCamera();
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00002FEC File Offset: 0x000011EC
	public void DrawGUIBG()
	{
		if (!this.zoomActive)
		{
			return;
		}
		if (this.scopeTex != null && Event.current.type == EventType.Repaint)
		{
			GUI.color = Color.white;
			GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), this.scopeTex, ScaleMode.ScaleAndCrop);
		}
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00003058 File Offset: 0x00001258
	public void DrawCustomGUI()
	{
		if (this.gun != null && Event.current.type == EventType.Repaint)
		{
			GUI.color = ((this.gun.bulletCount <= 0) ? Color.red : Color.white);
			GUI.depth = 1;
			GUI.Label(new Rect((float)(Screen.width - 50), 10f, 50f, 30f), string.Concat(new object[]
			{
				string.Empty,
				this.gun.bulletCount,
				"/",
				this.gun.bulletCapacity
			}));
			if (this.zoomActive)
			{
				Rect displayRect = this.touchCtrl.GetZone(1).GetDisplayRect(true);
				displayRect = new Rect(displayRect.center.x - 50f, displayRect.y - 30f, 100f, 30f);
				GUI.color = Color.white;
				GUI.Label(displayRect, "ZOOM " + ((int)(this.zoomFactor * 100f)).ToString("00") + "%");
			}
		}
	}

	// Token: 0x04000029 RID: 41
	private const float WALK_DEADZONE = 0.1f;

	// Token: 0x0400002A RID: 42
	private const float MIN_AIM_ANGLE = -50f;

	// Token: 0x0400002B RID: 43
	private const float MAX_AIM_ANGLE = 70f;

	// Token: 0x0400002C RID: 44
	public Camera playerViewCam;

	// Token: 0x0400002D RID: 45
	public CharacterController charaCtrl;

	// Token: 0x0400002E RID: 46
	public Texture2D scopeTex;

	// Token: 0x0400002F RID: 47
	public GunCS gun;

	// Token: 0x04000030 RID: 48
	public Transform headBone;

	// Token: 0x04000031 RID: 49
	public Transform upperBodyBone;

	// Token: 0x04000032 RID: 50
	public Transform gunBone;

	// Token: 0x04000033 RID: 51
	public float normalFov = 40f;

	// Token: 0x04000034 RID: 52
	public float zoomFovMin = 20f;

	// Token: 0x04000035 RID: 53
	public float zoomFovMax = 10f;

	// Token: 0x04000036 RID: 54
	private bool zoomActive;

	// Token: 0x04000037 RID: 55
	private float zoomFactor;

	// Token: 0x04000038 RID: 56
	public float zoomFactorPerCm = 0.5f;

	// Token: 0x04000039 RID: 57
	public float walkSpeed = 8f;

	// Token: 0x0400003A RID: 58
	public float strafeSpeed = 5f;

	// Token: 0x0400003B RID: 59
	public float aimSensitivity = 1f;

	// Token: 0x0400003C RID: 60
	public float horzAimSpeed = 20f;

	// Token: 0x0400003D RID: 61
	public float vertAimSpeed = 10f;

	// Token: 0x0400003E RID: 62
	public Vector3 camOfs = new Vector3(0f, 1.6f, 0f);

	// Token: 0x0400003F RID: 63
	private float aimHorz;

	// Token: 0x04000040 RID: 64
	private float aimVert;

	// Token: 0x04000041 RID: 65
	private float aimHorzDisplay;

	// Token: 0x04000042 RID: 66
	private float aimVertDisplay;

	// Token: 0x04000043 RID: 67
	public float aimSmoothingTime = 0.1f;

	// Token: 0x04000044 RID: 68
	private float aimHorzDampVel;

	// Token: 0x04000045 RID: 69
	private float aimVertDampVel;

	// Token: 0x04000046 RID: 70
	private bool isAiming;

	// Token: 0x04000047 RID: 71
	private float aimVertRaw;

	// Token: 0x04000048 RID: 72
	private float aimHorzRaw;

	// Token: 0x04000049 RID: 73
	private bool isZoomDragging;

	// Token: 0x0400004A RID: 74
	private float zoomFactorRaw;

	// Token: 0x0400004B RID: 75
	private Vector2 walkTargetDir;

	// Token: 0x0400004C RID: 76
	private Vector2 walkCurDir;

	// Token: 0x0400004D RID: 77
	private bool walkingCur;

	// Token: 0x0400004E RID: 78
	private bool walkingPrev;

	// Token: 0x0400004F RID: 79
	private float walkElapsed;

	// Token: 0x04000050 RID: 80
	public float walkVertBobScale = 0.1f;

	// Token: 0x04000051 RID: 81
	public float walkVertBobFreq = 0.5f;

	// Token: 0x04000052 RID: 82
	public float walkSmoothingTime = 0.2f;

	// Token: 0x04000053 RID: 83
	private Vector3 walkDirDampVel;

	// Token: 0x04000054 RID: 84
	private Vector3 walkBobVec;

	// Token: 0x04000055 RID: 85
	private Vector3 upperBodyInitialPos;

	// Token: 0x04000056 RID: 86
	private TouchController touchCtrl;
}
