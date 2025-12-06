using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200026A RID: 618
public class ScreenshotHandler : MonoBehaviour
{
	// Token: 0x14000004 RID: 4
	// (add) Token: 0x06001364 RID: 4964 RVA: 0x00045C50 File Offset: 0x00043E50
	// (remove) Token: 0x06001365 RID: 4965 RVA: 0x00045C68 File Offset: 0x00043E68
	public static event Action<string> ScreenshotFinishedSaving;

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x06001366 RID: 4966 RVA: 0x00045C80 File Offset: 0x00043E80
	// (remove) Token: 0x06001367 RID: 4967 RVA: 0x00045C98 File Offset: 0x00043E98
	public static event Action ImageFinishedSaving;

	// Token: 0x06001368 RID: 4968 RVA: 0x00045CB0 File Offset: 0x00043EB0
	public static IEnumerator Save(string fileName, string text, string albumName, bool callback = false)
	{
		yield return 0;
		if (callback)
		{
			ScreenshotHandler.ScreenshotFinishedSaving(text);
		}
		yield break;
	}

	// Token: 0x06001369 RID: 4969 RVA: 0x00045CE0 File Offset: 0x00043EE0
	public static IEnumerator SaveExisting(string filePath, bool callback = false)
	{
		yield return 0;
		Debug.Log("Save existing file to gallery " + filePath);
		if (callback)
		{
			ScreenshotHandler.ImageFinishedSaving();
		}
		yield break;
	}

	// Token: 0x1700022E RID: 558
	// (get) Token: 0x0600136B RID: 4971 RVA: 0x00045D20 File Offset: 0x00043F20
	// (set) Token: 0x0600136A RID: 4970 RVA: 0x00045D10 File Offset: 0x00043F10
	public static int ScreenShotNumber
	{
		get
		{
			return PlayerPrefs.GetInt("screenShotNumber");
		}
		set
		{
			PlayerPrefs.SetInt("screenShotNumber", value);
		}
	}

	// Token: 0x04000DDE RID: 3550
	public static string savedImagePath = string.Empty;
}
