using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

// Token: 0x02000268 RID: 616
public class GeneralSharing : MonoBehaviour
{
	// Token: 0x0600135D RID: 4957 RVA: 0x00045B54 File Offset: 0x00043D54
	private void ScreenshotSaved(string text, string subject, string path)
	{
		UIController.Instance.HideBlockScreen();
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x00045B60 File Offset: 0x00043D60
	private IEnumerator SaveAndShare(string imagenName, string text, string subject)
	{
		yield return new WaitForEndOfFrame();
		AndroidJavaClass androidClass = new AndroidJavaClass("es.socialpoint.unity.utils.ShareUtils");
		androidClass.CallStatic("shareImage", new object[]
		{
			Path.Combine(Application.persistentDataPath, imagenName),
			text,
			subject
		});
		yield break;
	}

	// Token: 0x0600135F RID: 4959 RVA: 0x00045BA0 File Offset: 0x00043DA0
	public void OnShareTextWithImage(Texture2D texture, string text, string subject)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0}_{1}_{2}.png", "DRAGON_LAND", ScreenshotHandler.ScreenShotNumber++.ToString(), DateTime.Now.ToString("dd-MM-yy"));
		UIController.Instance.HideBlockScreen();
		PrototypeHelper.SaveFileToDisk(texture, stringBuilder.ToString());
		base.StartCoroutine(this.SaveAndShare(stringBuilder.ToString(), text, subject));
	}

	// Token: 0x06001360 RID: 4960 RVA: 0x00045C18 File Offset: 0x00043E18
	public void OnShareTextWithFile(string filePath)
	{
		base.StartCoroutine(this.SaveAndShare(filePath, string.Empty, string.Empty));
	}
}
