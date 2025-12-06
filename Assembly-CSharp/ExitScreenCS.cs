using System;
using UnityEngine;

// Token: 0x02000010 RID: 16
public class ExitScreenCS : MonoBehaviour
{
	// Token: 0x06000077 RID: 119 RVA: 0x00005754 File Offset: 0x00003954
	private void Start()
	{
		this.elapsed = 0f;
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00005764 File Offset: 0x00003964
	private void Update()
	{
		this.elapsed += Time.deltaTime;
		if (this.elapsed > this.forcedDuration && Input.GetKeyUp(KeyCode.Escape))
		{
			Application.Quit();
		}
	}

	// Token: 0x06000079 RID: 121 RVA: 0x000057A8 File Offset: 0x000039A8
	private void OnGUI()
	{
		GUI.skin = this.guiSkin;
		GUI.color = new Color(0.4f, 0.4f, 0.4f, 1f);
		GUI.Label(new Rect(0f, (float)Screen.height * 0.05f, (float)Screen.width, 200f), "Thank you for trying our demo!");
		GUI.color = Color.white;
		GUILayout.BeginArea(new Rect((float)Screen.width * 0.1f, (float)(Screen.height - 150), (float)Screen.width * 0.8f, 130f));
		if (GUILayout.Button("Visit our Shop", new GUILayoutOption[0]))
		{
			Application.OpenURL("https://www.facebook.com/DansGameTools/app_251458316228");
			Application.Quit();
		}
		if (GUILayout.Button("Visit Asset Store", new GUILayoutOption[0]))
		{
			Application.OpenURL("http://u3d.as/5GT");
			Application.Quit();
		}
		if (GUILayout.Button("Return to Main Menu", new GUILayoutOption[0]))
		{
			DemoSwipeMenuCS.LoadMenuScene();
			return;
		}
		GUILayout.EndArea();
	}

	// Token: 0x04000108 RID: 264
	private const string siteUrl = "https://www.facebook.com/DansGameTools/app_251458316228";

	// Token: 0x04000109 RID: 265
	private const string assetStoreUrl = "http://u3d.as/5GT";

	// Token: 0x0400010A RID: 266
	public float forcedDuration = 2f;

	// Token: 0x0400010B RID: 267
	public GUISkin guiSkin;

	// Token: 0x0400010C RID: 268
	private float elapsed;
}
