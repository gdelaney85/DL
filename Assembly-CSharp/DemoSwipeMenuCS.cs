using System;
using UnityEngine;

// Token: 0x02000007 RID: 7
[AddComponentMenu("ControlFreak-Demos-CS/DemoSwipeMenuCS")]
public class DemoSwipeMenuCS : MonoBehaviour
{
	// Token: 0x0600003E RID: 62 RVA: 0x000040A0 File Offset: 0x000022A0
	public static void LoadMenuScene()
	{
		Application.LoadLevel("CF-Demo-CS-Menu");
	}

	// Token: 0x0600003F RID: 63 RVA: 0x000040AC File Offset: 0x000022AC
	private void Start()
	{
		this.menu.Init(4, 0, (float)Screen.width, this.ctrl.GetDPI(), false);
		this.fadeInTimer.Start(this.fadeInDuration);
	}

	// Token: 0x06000040 RID: 64 RVA: 0x000040EC File Offset: 0x000022EC
	private void StartDemo(string sceneName)
	{
		Application.LoadLevel(sceneName);
	}

	// Token: 0x06000041 RID: 65 RVA: 0x000040F4 File Offset: 0x000022F4
	private void Update()
	{
		if (this.ctrl != null && this.ctrl.LayoutChanged())
		{
			this.menu.SetWindowSize((float)Screen.width, this.ctrl.GetDPI());
		}
		if (this.fadeInTimer.Enabled)
		{
			this.fadeInTimer.Update(Time.deltaTime);
			if (this.fadeInTimer.Completed)
			{
				this.fadeInTimer.Disable();
			}
		}
		else
		{
			if (Input.GetKeyUp(KeyCode.Escape))
			{
				Application.LoadLevel("CF-Demo-Exit-Screen");
				return;
			}
			TouchZone zone = this.ctrl.GetZone(0);
			if (zone.JustTapped())
			{
				this.menu.OnTap();
			}
			if (zone.JustUniPressed())
			{
				this.menu.OnPress();
			}
			if (zone.UniDragged())
			{
				this.menu.Move(-zone.GetUniDragDelta(TouchCoordSys.SCREEN_PX).x);
			}
			else if (zone.JustUniReleased())
			{
				this.menu.OnRelease(-zone.GetReleasedUniDragVel().x);
			}
		}
		this.menu.UpdateMenu();
		if (this.menu.JustCompleted())
		{
			switch (this.menu.GetCurItem())
			{
			case 0:
				this.StartDemo("CF-Demo-CS-Dual-Stick-Shooter");
				return;
			case 1:
				this.StartDemo("CF-Demo-CS-FPP");
				return;
			case 2:
				this.StartDemo("CF-Demo-CS-RPG");
				return;
			case 3:
				this.StartDemo("CF-Demo-CS-Map");
				return;
			}
		}
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00004290 File Offset: 0x00002490
	private void OnGUI()
	{
		GUI.skin = this.guiSkin;
		GUI.color = ((!this.fadeInTimer.Enabled) ? Color.white : new Color(1f, 1f, 1f, this.fadeInTimer.Nt));
		float num = (!this.fadeInTimer.Enabled) ? 0f : Mathf.Lerp((float)Screen.height, 0f, this.fadeInTimer.Nt);
		float x = (float)Screen.width * 0.5f - this.menu.windowSize * 0.5f + -this.menu.displayPos;
		Rect rect = new Rect(x, num, this.menu.windowSize, (float)Screen.height * 0.66f);
		for (int i = 0; i < 4; i++)
		{
			Texture2D image = null;
			string text = string.Empty;
			switch (i)
			{
			case 0:
				image = this.imgDualStick;
				text = "DUAL STICK SHOOTER DEMO\nSimple Dual Sticks and Pause Button.";
				break;
			case 1:
				image = this.imgFpp;
				text = "FPP DEMO\nDynamic Stick, tapping, dragging, etc.";
				break;
			case 2:
				image = this.imgRpg;
				text = "RPG DEMO\nDynamic Stick, Tap, Pinch, Canceling";
				break;
			case 3:
				image = this.imgMap;
				text = "MAP DEMO\nTwist, Pinch, Drag, Double Tap, Multi-finger Tap";
				break;
			}
			float num2 = 1f;
			if (this.menu.Selected() && i == this.menu.curItem)
			{
				num2 = 1f - Mathf.Clamp01(this.menu.GetTimeSinceSelection() / this.menu.completionDuration);
				num2 *= num2;
			}
			Rect position = rect;
			position.width *= num2;
			position.height *= num2;
			position.x = rect.center.x - position.width * 0.5f;
			position.y = rect.center.y - position.height * 0.5f;
			GUI.DrawTexture(position, image, ScaleMode.ScaleToFit);
			GUI.Box(new Rect(rect.x, num + (float)Screen.height * 0.65f, rect.width, (float)Screen.height * 0.35f), text);
			rect.x += this.menu.windowSize;
		}
	}

	// Token: 0x04000085 RID: 133
	private const string MENU_SCENE_NAME = "CF-Demo-CS-Menu";

	// Token: 0x04000086 RID: 134
	private const string FPP_DEMO_SCENE_NAME = "CF-Demo-CS-FPP";

	// Token: 0x04000087 RID: 135
	private const string RPG_DEMO_SCENE_NAME = "CF-Demo-CS-RPG";

	// Token: 0x04000088 RID: 136
	private const string MAP_DEMO_SCENE_NAME = "CF-Demo-CS-Map";

	// Token: 0x04000089 RID: 137
	private const string DUAL_STICK_DEMO_SCENE_NAME = "CF-Demo-CS-Dual-Stick-Shooter";

	// Token: 0x0400008A RID: 138
	private const string EXIT_SCREEN_SCENE_NAME = "CF-Demo-Exit-Screen";

	// Token: 0x0400008B RID: 139
	public const int ITEM_DSS = 0;

	// Token: 0x0400008C RID: 140
	public const int ITEM_FPP = 1;

	// Token: 0x0400008D RID: 141
	public const int ITEM_RPG = 2;

	// Token: 0x0400008E RID: 142
	public const int ITEM_MAP = 3;

	// Token: 0x0400008F RID: 143
	public const int ITEM_COUNT = 4;

	// Token: 0x04000090 RID: 144
	private const string FPP_DEMO_DESCRIPTION = "FPP DEMO\nDynamic Stick, tapping, dragging, etc.";

	// Token: 0x04000091 RID: 145
	private const string RPG_DEMO_DESCRIPTION = "RPG DEMO\nDynamic Stick, Tap, Pinch, Canceling";

	// Token: 0x04000092 RID: 146
	private const string MAP_DEMO_DESCRIPTION = "MAP DEMO\nTwist, Pinch, Drag, Double Tap, Multi-finger Tap";

	// Token: 0x04000093 RID: 147
	private const string DSS_DEMO_DESCRIPTION = "DUAL STICK SHOOTER DEMO\nSimple Dual Sticks and Pause Button.";

	// Token: 0x04000094 RID: 148
	public TouchController ctrl;

	// Token: 0x04000095 RID: 149
	public SwipeMenuCS menu;

	// Token: 0x04000096 RID: 150
	public GUISkin guiSkin;

	// Token: 0x04000097 RID: 151
	public float fadeInDuration = 1f;

	// Token: 0x04000098 RID: 152
	private AnimTimer fadeInTimer;

	// Token: 0x04000099 RID: 153
	public Texture2D imgFpp;

	// Token: 0x0400009A RID: 154
	public Texture2D imgRpg;

	// Token: 0x0400009B RID: 155
	public Texture2D imgMap;

	// Token: 0x0400009C RID: 156
	public Texture2D imgDualStick;
}
