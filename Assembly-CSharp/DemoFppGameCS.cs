using System;
using UnityEngine;

// Token: 0x02000005 RID: 5
[AddComponentMenu("ControlFreak-Demos-CS/DemoFppGameCS")]
public class DemoFppGameCS : MonoBehaviour
{
	// Token: 0x06000025 RID: 37 RVA: 0x000031B4 File Offset: 0x000013B4
	private void Start()
	{
		if (this.touchCtrl != null)
		{
			this.touchCtrl.InitController();
			this.touchCtrl.HideController(0f);
			this.touchCtrl.ShowController(2f);
		}
		if (this.chara != null)
		{
			this.chara.SetTouchController(this.touchCtrl);
		}
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00003220 File Offset: 0x00001420
	private void Update()
	{
		if (this.touchCtrl != null)
		{
			this.touchCtrl.PollController();
			if (this.touchCtrl.LayoutChanged())
			{
				this.touchCtrl.GetZone(4).SetRect(new Rect(5f, 5f, 32f, 32f));
				if (this.chara != null && this.chara.playerViewCam != null)
				{
					Rect screenEmuRect = this.touchCtrl.GetScreenEmuRect(true);
					this.chara.playerViewCam.pixelRect = screenEmuRect;
				}
				this.touchCtrl.LayoutChangeHandled();
			}
		}
		if (this.touchCtrl != null)
		{
			this.touchCtrl.UpdateController();
		}
		if (this.IsPaused())
		{
			this.UpdatePauseMenu();
		}
		else
		{
			if (this.popupBox != null)
			{
				if (!this.popupBox.IsVisible())
				{
					if (Input.GetKeyDown(KeyCode.Space))
					{
						this.popupBox.Show("Inctructions", "<color='#FF0000'>* Walking.\n</color>Press on the left half of the screen to activate the dynamic stick.\n\n<color='#FF0000'>* Aiming.\n</color>Drag on the right half of the screen.\n\n<color='#FF0000'>* Reset Vertical Aim.\n</color>Double tap on the right half of the screen.\n\n<color='#FF0000'>* Toggle Zoom.\n</color>Tap on the ZOOM button.\n\n<color='#FF0000'>* Zoom In/Out.\n</color>When zoom is activated, touch the ZOOM button and drag up or down.", string.Empty);
					}
				}
				else if (Input.GetKeyDown(KeyCode.Space))
				{
					this.popupBox.Hide();
				}
			}
			if (this.chara != null)
			{
				this.chara.UpdateChara();
			}
			if (Input.GetKeyUp(KeyCode.Escape))
			{
				DemoSwipeMenuCS.LoadMenuScene();
				return;
			}
			if (this.touchCtrl.GetZone(4).JustUniReleased(true, false))
			{
				this.StartPauseMenu();
			}
		}
	}

	// Token: 0x06000027 RID: 39 RVA: 0x000033B4 File Offset: 0x000015B4
	private void OnGUI()
	{
		if (this.chara != null)
		{
			this.chara.DrawGUIBG();
		}
		GUI.skin = this.guiSkin;
		if (this.touchCtrl != null)
		{
			this.touchCtrl.DrawControllerGUI();
		}
		if (this.chara != null)
		{
			this.chara.DrawCustomGUI();
		}
		if (this.IsPaused())
		{
			this.DrawPauseMenu();
		}
		if (this.popupBox != null && this.popupBox.IsVisible())
		{
			this.popupBox.DrawGUI();
		}
		else
		{
			GUI.color = Color.white;
			GUI.Label(new Rect(40f, 10f, (float)(Screen.width - 100), 100f), "FPP Demo - Press [Space] for help, [Esc] to quit.");
		}
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00003494 File Offset: 0x00001694
	public void StartPauseMenu()
	{
		this.chara.OnPauseStart();
		this.pauseMenuOn = true;
		this.pauseMenuTimer.Start(this.pauseMenuAnimDuration);
		this.pauseMenuFadeIn = true;
		this.pauseMenuRect = new Rect(0.05f * (float)Screen.width, 0.05f * (float)Screen.height, 0.9f * (float)Screen.width, 0.9f * (float)Screen.height);
		this.pauseMenuAnim.Reset((float)(-(float)Screen.height));
		this.pauseMenuAnim.MoveTo(this.pauseMenuRect.y);
		this.touchCtrl.DisableController();
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0000353C File Offset: 0x0000173C
	public void ExitPauseMenu()
	{
		this.pauseMenuTimer.Start(this.pauseMenuAnimDuration);
		this.pauseMenuFadeIn = false;
		this.pauseMenuAnim.MoveTo((float)(-(float)Screen.height));
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00003574 File Offset: 0x00001774
	private void OnPauseEnd()
	{
		this.pauseMenuOn = false;
		this.chara.OnPauseEnd();
		this.touchCtrl.EnableController();
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00003594 File Offset: 0x00001794
	private void UpdatePauseMenu()
	{
		if (!this.pauseMenuOn)
		{
			return;
		}
		if (this.pauseMenuTimer.Enabled)
		{
			if (this.pauseMenuTimer.Completed)
			{
				this.pauseMenuTimer.Disable();
				if (!this.pauseMenuFadeIn)
				{
					this.OnPauseEnd();
				}
			}
			else
			{
				this.pauseMenuTimer.Update(Time.deltaTime);
				this.pauseMenuAnim.Update(this.pauseMenuTimer.Nt * this.pauseMenuTimer.Nt);
			}
		}
		else if (Input.GetKeyDown(KeyCode.Escape))
		{
			this.ExitPauseMenu();
		}
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00003638 File Offset: 0x00001838
	private void DrawPauseMenu()
	{
		if (!this.pauseMenuOn)
		{
			return;
		}
		Rect position = this.pauseMenuRect;
		position.y = this.pauseMenuAnim.cur;
		GUI.color = Color.white;
		GUI.contentColor = new Color(1f, 1f, 1f, 1f);
		GUI.backgroundColor = new Color(0.3f, 0.3f, 0.3f, 1f);
		GUI.Box(position, "PAUSE");
		position.x += this.pauseMenuRect.width * 0.1f;
		position.y += 30f;
		position.width = this.pauseMenuRect.width * 0.8f;
		position.height = 30f;
		GUI.Label(position, "Aim Sensitivity");
		position.y += position.height + 10f;
		this.chara.aimSensitivity = GUI.HorizontalSlider(position, this.chara.aimSensitivity, 0f, 1f);
		position.y += position.height + 10f;
		bool leftHandedMode = this.touchCtrl.GetLeftHandedMode();
		if (leftHandedMode != GUI.Toggle(position, leftHandedMode, "Left Handed Mode"))
		{
			this.touchCtrl.SetLeftHandedMode(!leftHandedMode);
		}
		position.y += position.height + 10f;
		position.height = 30f;
		if (GUI.Button(position, "EXIT"))
		{
			this.ExitPauseMenu();
		}
		GUI.color = Color.white;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x000037EC File Offset: 0x000019EC
	public bool IsPaused()
	{
		return this.pauseMenuOn;
	}

	// Token: 0x04000057 RID: 87
	public const int STICK_WALK = 0;

	// Token: 0x04000058 RID: 88
	public const int ZONE_FIRE = 0;

	// Token: 0x04000059 RID: 89
	public const int ZONE_ZOOM = 1;

	// Token: 0x0400005A RID: 90
	public const int ZONE_RELOAD = 2;

	// Token: 0x0400005B RID: 91
	public const int ZONE_AIM = 3;

	// Token: 0x0400005C RID: 92
	public const int ZONE_PAUSE = 4;

	// Token: 0x0400005D RID: 93
	private const string CAPTION_COLOR_BEGIN = "<color='#FF0000'>";

	// Token: 0x0400005E RID: 94
	private const string CAPTION_COLOR_END = "</color>";

	// Token: 0x0400005F RID: 95
	private const string INSTRUCTIONS_TITLE = "Inctructions";

	// Token: 0x04000060 RID: 96
	private const string INSTRUCTIONS_BUTTON_TEXT = "";

	// Token: 0x04000061 RID: 97
	private const string INSTRUCTIONS_TEXT = "<color='#FF0000'>* Walking.\n</color>Press on the left half of the screen to activate the dynamic stick.\n\n<color='#FF0000'>* Aiming.\n</color>Drag on the right half of the screen.\n\n<color='#FF0000'>* Reset Vertical Aim.\n</color>Double tap on the right half of the screen.\n\n<color='#FF0000'>* Toggle Zoom.\n</color>Tap on the ZOOM button.\n\n<color='#FF0000'>* Zoom In/Out.\n</color>When zoom is activated, touch the ZOOM button and drag up or down.";

	// Token: 0x04000062 RID: 98
	public GUISkin guiSkin;

	// Token: 0x04000063 RID: 99
	public TouchController touchCtrl;

	// Token: 0x04000064 RID: 100
	public DemoFppCharaCS chara;

	// Token: 0x04000065 RID: 101
	public PopupBoxCS popupBox;

	// Token: 0x04000066 RID: 102
	private bool pauseMenuOn;

	// Token: 0x04000067 RID: 103
	private AnimTimer pauseMenuTimer;

	// Token: 0x04000068 RID: 104
	private bool pauseMenuFadeIn;

	// Token: 0x04000069 RID: 105
	public float pauseMenuAnimDuration = 0.3f;

	// Token: 0x0400006A RID: 106
	private TouchController.AnimFloat pauseMenuAnim;

	// Token: 0x0400006B RID: 107
	private Rect pauseMenuRect;
}
