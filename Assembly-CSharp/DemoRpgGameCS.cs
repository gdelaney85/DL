using System;
using UnityEngine;

// Token: 0x0200000B RID: 11
[AddComponentMenu("ControlFreak-Demos-CS/DemoRpgGameCS")]
public class DemoRpgGameCS : MonoBehaviour
{
	// Token: 0x0600005B RID: 91 RVA: 0x00004E64 File Offset: 0x00003064
	private void Start()
	{
		if (this.ctrl == null)
		{
			Debug.LogError("TouchController not assigned!");
		}
		if (this.cam == null)
		{
			Debug.LogError("Camera not assigned!");
		}
		this.ctrl.InitController();
		this.SnapCameraDisplay();
	}

	// Token: 0x0600005C RID: 92 RVA: 0x00004EB8 File Offset: 0x000030B8
	[ContextMenu("Snap Cam Display")]
	private void SnapCameraDisplay()
	{
		this.camZoomForDisplay = this.camZoom;
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00004EC8 File Offset: 0x000030C8
	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Escape))
		{
			DemoSwipeMenuCS.LoadMenuScene();
			return;
		}
		this.ctrl.PollController();
		this.ctrl.UpdateController();
		if (this.player != null)
		{
			this.player.ControlByTouch(this.ctrl, this);
			this.player.UpdateChara();
		}
		if (this.popupBox != null)
		{
			if (!this.popupBox.IsVisible())
			{
				if (Input.GetKeyDown(KeyCode.Space))
				{
					this.popupBox.Show("Inctructions", "<color='#FF0000'>* Walking.\n</color>Press anywhere on the screen to activate the dynamic stick.\n\n<color='#FF0000'>* Action.\n</color>Tap on the screen or press the ACTION button to perform ACTION move.\n\n<color='#FF0000'>* Zoom.\n</color>Place two fingers on the screen and spread them to zoom out or pinch to zoom-in.\n\n<color='#FF0000'>* Fire Weapon.\n</color>Hold FIRE button to fire yout weapon.\n", string.Empty);
				}
			}
			else if (Input.GetKeyDown(KeyCode.Space))
			{
				this.popupBox.Hide();
			}
		}
		TouchZone zone = this.ctrl.GetZone(0);
		TouchStick stick = this.ctrl.GetStick(0);
		if (zone.MultiPressed(false, true))
		{
			if (!this.isMultiTouching)
			{
				this.pinchStartZoom = this.camZoom;
				this.isMultiTouching = true;
				zone.TakeoverTouches(stick);
			}
			if (zone.Pinched())
			{
				this.pinchStartZoom += this.zoomFactorPerCm * zone.GetPinchDistDelta(TouchCoordSys.SCREEN_CM);
				this.SetZoom(this.pinchStartZoom);
			}
		}
		else
		{
			this.isMultiTouching = false;
		}
		this.camZoom = Mathf.Clamp01(this.camZoom);
		this.camZoomForDisplay = Mathf.SmoothDamp(this.camZoomForDisplay, this.camZoom, ref this.camZoomVel, this.camSmoothingTime);
		this.PlaceCamera();
	}

	// Token: 0x0600005E RID: 94 RVA: 0x00005054 File Offset: 0x00003254
	private void SetZoom(float zoomFactor)
	{
		this.camZoom = Mathf.Clamp01(zoomFactor);
	}

	// Token: 0x0600005F RID: 95 RVA: 0x00005064 File Offset: 0x00003264
	private void PlaceCamera()
	{
		this.camZoom = Mathf.Clamp01(this.camZoom);
		this.camBank = Mathf.Lerp(this.camCloseBank, this.camFarBank, this.camZoomForDisplay);
		this.camDist = Mathf.Lerp(this.camCloseDist, this.camFarDist, this.camZoomForDisplay);
		this.camFov = Mathf.Lerp(this.camCloseFov, this.camFarFov, this.camZoomForDisplay);
		if (this.cam != null)
		{
			Quaternion rotation = Quaternion.Euler(this.camBank, this.camOrbitalAngle, 0f);
			this.cam.transform.rotation = rotation;
			this.cam.transform.position = this.player.transform.position + new Vector3(0f, 1.5f, 0f) + rotation * new Vector3(0f, 0f, -this.camDist);
			this.cam.fieldOfView = this.camFov;
		}
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00005180 File Offset: 0x00003380
	public void OnGUI()
	{
		GUI.skin = this.guiSkin;
		if (this.ctrl != null)
		{
			this.ctrl.DrawControllerGUI();
		}
		if (this.popupBox != null && this.popupBox.IsVisible())
		{
			this.popupBox.DrawGUI();
		}
		else
		{
			GUI.color = Color.white;
			GUI.Label(new Rect(10f, 10f, (float)(Screen.width - 20), 100f), "RPG Demo - Press [Space] for help, [Esc] to quit.");
		}
	}

	// Token: 0x040000C9 RID: 201
	public const int STICK_WALK = 0;

	// Token: 0x040000CA RID: 202
	public const int ZONE_SCREEN = 0;

	// Token: 0x040000CB RID: 203
	public const int ZONE_FIRE = 1;

	// Token: 0x040000CC RID: 204
	public const int ZONE_ACTION = 2;

	// Token: 0x040000CD RID: 205
	private const string INSTRUCTIONS_TITLE = "Inctructions";

	// Token: 0x040000CE RID: 206
	private const string INSTRUCTIONS_BUTTON_TEXT = "";

	// Token: 0x040000CF RID: 207
	private const string CAPTION_COLOR_BEGIN = "<color='#FF0000'>";

	// Token: 0x040000D0 RID: 208
	private const string CAPTION_COLOR_END = "</color>";

	// Token: 0x040000D1 RID: 209
	private const string INSTRUCTIONS_TEXT = "<color='#FF0000'>* Walking.\n</color>Press anywhere on the screen to activate the dynamic stick.\n\n<color='#FF0000'>* Action.\n</color>Tap on the screen or press the ACTION button to perform ACTION move.\n\n<color='#FF0000'>* Zoom.\n</color>Place two fingers on the screen and spread them to zoom out or pinch to zoom-in.\n\n<color='#FF0000'>* Fire Weapon.\n</color>Hold FIRE button to fire yout weapon.\n";

	// Token: 0x040000D2 RID: 210
	public DemoRpgCharaCS player;

	// Token: 0x040000D3 RID: 211
	public Camera cam;

	// Token: 0x040000D4 RID: 212
	public TouchController ctrl;

	// Token: 0x040000D5 RID: 213
	public GUISkin guiSkin;

	// Token: 0x040000D6 RID: 214
	public PopupBoxCS popupBox;

	// Token: 0x040000D7 RID: 215
	public float camOrbitalAngle;

	// Token: 0x040000D8 RID: 216
	private float camFov;

	// Token: 0x040000D9 RID: 217
	private float camDist;

	// Token: 0x040000DA RID: 218
	private float camBank;

	// Token: 0x040000DB RID: 219
	public float zoomFactorPerCm = 0.3f;

	// Token: 0x040000DC RID: 220
	public float camSmoothingTime = 0.2f;

	// Token: 0x040000DD RID: 221
	public float camZoom = 0.5f;

	// Token: 0x040000DE RID: 222
	private float camZoomForDisplay;

	// Token: 0x040000DF RID: 223
	private float camZoomVel;

	// Token: 0x040000E0 RID: 224
	public float camFarBank = 60f;

	// Token: 0x040000E1 RID: 225
	public float camCloseBank = 25f;

	// Token: 0x040000E2 RID: 226
	public float camFarFov = 60f;

	// Token: 0x040000E3 RID: 227
	public float camCloseFov = 50f;

	// Token: 0x040000E4 RID: 228
	public float camFarDist = 10f;

	// Token: 0x040000E5 RID: 229
	public float camCloseDist = 4f;

	// Token: 0x040000E6 RID: 230
	private bool isMultiTouching;

	// Token: 0x040000E7 RID: 231
	private float twistStartAngle;

	// Token: 0x040000E8 RID: 232
	private float pinchStartZoom;
}
