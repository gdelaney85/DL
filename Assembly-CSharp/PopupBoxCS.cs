using System;
using UnityEngine;

// Token: 0x0200000E RID: 14
[AddComponentMenu("ControlFreak-Demos-CS/PopupBoxCS")]
public class PopupBoxCS : MonoBehaviour
{
	// Token: 0x0600006C RID: 108 RVA: 0x000054D4 File Offset: 0x000036D4
	public void Show(Rect rect, string title, string text, string buttonText = "")
	{
		if (this.guiSkin == null)
		{
			return;
		}
		this.visible = true;
		this.complete = false;
		this.titleText = title;
		this.buttonText = buttonText;
		this.text = text;
		this.boxRect = rect;
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00005514 File Offset: 0x00003714
	public void Show(string title, string text, string buttonText = "")
	{
		this.Show(new Rect((float)Screen.width * 0.05f, (float)Screen.height * 0.05f, (float)Screen.width * 0.9f, (float)Screen.height * 0.9f), title, text, buttonText);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00005560 File Offset: 0x00003760
	public void End()
	{
		this.complete = true;
	}

	// Token: 0x0600006F RID: 111 RVA: 0x0000556C File Offset: 0x0000376C
	public bool IsComplete()
	{
		return this.complete;
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00005574 File Offset: 0x00003774
	public void Hide()
	{
		this.visible = false;
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00005580 File Offset: 0x00003780
	public bool IsVisible()
	{
		return this.visible;
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00005588 File Offset: 0x00003788
	public void DrawGUI()
	{
		if (!this.visible)
		{
			return;
		}
		bool enabled = GUI.enabled;
		GUISkin skin = GUI.skin;
		int depth = GUI.depth;
		GUI.enabled = !this.complete;
		GUI.skin = this.guiSkin;
		GUI.depth = this.guiDepth;
		GUI.color = Color.white;
		GUI.backgroundColor = Color.white;
		GUI.contentColor = Color.white;
		GUI.Box(this.boxRect, string.Empty);
		GUILayout.BeginArea(this.boxRect);
		GUILayout.Label(this.titleText, new GUILayoutOption[0]);
		this.scrollPos = GUILayout.BeginScrollView(this.scrollPos, new GUILayoutOption[0]);
		GUILayout.Box(this.text, this.guiSkin.customStyles[0], new GUILayoutOption[0]);
		GUILayout.EndScrollView();
		if (this.buttonText != null && this.buttonText.Length > 0 && GUILayout.Button(this.buttonText, new GUILayoutOption[0]))
		{
			this.End();
		}
		GUILayout.EndArea();
		GUI.depth = depth;
		GUI.skin = skin;
		GUI.enabled = enabled;
	}

	// Token: 0x040000F8 RID: 248
	public GUISkin guiSkin;

	// Token: 0x040000F9 RID: 249
	public int guiDepth = 100;

	// Token: 0x040000FA RID: 250
	private bool visible;

	// Token: 0x040000FB RID: 251
	private bool complete;

	// Token: 0x040000FC RID: 252
	private string text;

	// Token: 0x040000FD RID: 253
	private string titleText;

	// Token: 0x040000FE RID: 254
	private string buttonText;

	// Token: 0x040000FF RID: 255
	private Vector2 textSize;

	// Token: 0x04000100 RID: 256
	private Vector2 scrollPos;

	// Token: 0x04000101 RID: 257
	private Rect boxRect;

	// Token: 0x04000102 RID: 258
	private Rect titleRect;

	// Token: 0x04000103 RID: 259
	private Rect buttonRect;

	// Token: 0x04000104 RID: 260
	private Rect textRect;
}
