using System;
using UnityEngine;

// Token: 0x02000003 RID: 3
[AddComponentMenu("ControlFreak-Demos-CS/DemoDualStickShooterGameCS")]
public class DemoDualStickShooterGameCS : MonoBehaviour
{
	// Token: 0x0600000B RID: 11 RVA: 0x000024AC File Offset: 0x000006AC
	private void Start()
	{
		this.player.Init(this);
		if (this.cam != null && this.player != null)
		{
			this.camOfs = this.cam.transform.position - this.player.transform.position;
		}
		else
		{
			this.camOfs = new Vector3(0f, 5f, -5f);
		}
	}

	// Token: 0x0600000C RID: 12 RVA: 0x00002534 File Offset: 0x00000734
	private void Update()
	{
		if (this.popupBox != null && this.popupBox.IsVisible())
		{
			if (Input.GetKeyUp(KeyCode.Escape))
			{
				this.popupBox.End();
			}
			if (this.popupBox.IsComplete())
			{
				this.popupBox.Hide();
				this.ctrl.EnableController();
				this.player.OnUnpause();
			}
		}
		else
		{
			if (Input.GetKeyUp(KeyCode.Escape))
			{
				DemoSwipeMenuCS.LoadMenuScene();
				return;
			}
			if (this.ctrl)
			{
				TouchStick stick = this.ctrl.GetStick(0);
				TouchStick stick2 = this.ctrl.GetStick(1);
				TouchZone zone = this.ctrl.GetZone(1);
				if (zone.JustUniReleased() || Input.GetKeyUp(KeyCode.Space))
				{
					this.popupBox.Show("Inctructions", "<color='#FF0000'>* Walking.\n</color>Press on the left half of the screen to activate blue dynamic stick.\n\n<color='#FF0000'>* Shooting.\n</color>Press on the right half of the screen to activate red dynamic stick.\nHolding the stick will activate gun's trigger.\n\n<color='#FF0000'>* Aiming.\n</color>Moving the stick from it's neutral position will orient the character in it's direction.\nAiming speed is proportional to stick's tilt.\n", "OK");
					this.ctrl.DisableController();
					this.player.OnPause();
				}
				else
				{
					if (stick.Pressed())
					{
						this.player.Move(stick.GetVec3d(true, 0f), stick.GetTilt());
					}
					else
					{
						this.player.Move(Vector3.zero, 0f);
					}
					if (stick2.Pressed())
					{
						this.player.SetTriggerState(true);
						this.player.Aim(stick2.GetAngle(), stick2.GetTilt());
					}
					else
					{
						this.player.SetTriggerState(false);
						this.player.Aim(0f, 0f);
					}
				}
			}
		}
		this.player.UpdateChara();
		if (this.cam != null)
		{
			Transform transform = this.cam.transform;
			transform.position = this.player.transform.position + this.camOfs;
		}
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00002724 File Offset: 0x00000924
	private void OnGUI()
	{
		if (this.ctrl != null)
		{
			this.ctrl.DrawControllerGUI();
		}
		if (this.popupBox != null && !this.popupBox.IsVisible())
		{
			GUI.skin = this.guiSkin;
			GUI.color = Color.white;
			GUI.Label(new Rect(40f, 10f, (float)(Screen.width - 100), 100f), "Dual Stick Demo - Press [Space] for help, [Esc] to quit.");
		}
		if (this.popupBox != null)
		{
			this.popupBox.DrawGUI();
		}
	}

	// Token: 0x0400001A RID: 26
	public const int STICK_WALK = 0;

	// Token: 0x0400001B RID: 27
	public const int STICK_FIRE = 1;

	// Token: 0x0400001C RID: 28
	public const int ZONE_SCREEN = 0;

	// Token: 0x0400001D RID: 29
	public const int ZONE_PAUSE = 1;

	// Token: 0x0400001E RID: 30
	private const string CAPTION_COLOR_BEGIN = "<color='#FF0000'>";

	// Token: 0x0400001F RID: 31
	private const string CAPTION_COLOR_END = "</color>";

	// Token: 0x04000020 RID: 32
	private const string INFO_TITLE = "Inctructions";

	// Token: 0x04000021 RID: 33
	private const string INFO_BUTTON_TEXT = "OK";

	// Token: 0x04000022 RID: 34
	private const string INFO_BODY = "<color='#FF0000'>* Walking.\n</color>Press on the left half of the screen to activate blue dynamic stick.\n\n<color='#FF0000'>* Shooting.\n</color>Press on the right half of the screen to activate red dynamic stick.\nHolding the stick will activate gun's trigger.\n\n<color='#FF0000'>* Aiming.\n</color>Moving the stick from it's neutral position will orient the character in it's direction.\nAiming speed is proportional to stick's tilt.\n";

	// Token: 0x04000023 RID: 35
	public TouchController ctrl;

	// Token: 0x04000024 RID: 36
	public DemoDualStickShooterCharaCS player;

	// Token: 0x04000025 RID: 37
	public Camera cam;

	// Token: 0x04000026 RID: 38
	public GUISkin guiSkin;

	// Token: 0x04000027 RID: 39
	public PopupBoxCS popupBox;

	// Token: 0x04000028 RID: 40
	private Vector3 camOfs;
}
