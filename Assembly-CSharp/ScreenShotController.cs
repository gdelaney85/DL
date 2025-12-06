using System;
using System.IO;
using UnityEngine;

// Token: 0x02000AC9 RID: 2761
public class ScreenShotController : MonoBehaviour
{
	// Token: 0x17000901 RID: 2305
	// (get) Token: 0x06005191 RID: 20881 RVA: 0x00177E6C File Offset: 0x0017606C
	public static ScreenShotController Instance
	{
		get
		{
			return ScreenShotController._instance;
		}
	}

	// Token: 0x17000902 RID: 2306
	// (get) Token: 0x06005192 RID: 20882 RVA: 0x00177E74 File Offset: 0x00176074
	public static bool IsValid
	{
		get
		{
			return ScreenShotController._instance != null;
		}
	}

	// Token: 0x06005193 RID: 20883 RVA: 0x00177E84 File Offset: 0x00176084
	private void Awake()
	{
		ScreenShotController._instance = this;
	}

	// Token: 0x06005194 RID: 20884 RVA: 0x00177E8C File Offset: 0x0017608C
	public void MakeFirstScreenShot()
	{
		if (this.firstUseScreenShot == FirstUseScreenShot.UseFirstScreenShotToFile)
		{
			PrototypeHelper.GetScreenShotTextureAndSave(Camera.main, "BASE_SCREENSHOT.png", true, true);
		}
		else
		{
			this.UnloadScreenShot();
			this.startScreenShotTexture = PrototypeHelper.GetScreenShotTexture(Camera.main, true, true, true);
		}
	}

	// Token: 0x06005195 RID: 20885 RVA: 0x00177ED4 File Offset: 0x001760D4
	private void UnloadScreenShot()
	{
		if (this.startScreenShotTexture != null)
		{
			UnityEngine.Object.Destroy(this.startScreenShotTexture);
			this.startScreenShotTexture = null;
		}
	}

	// Token: 0x06005196 RID: 20886 RVA: 0x00177EFC File Offset: 0x001760FC
	public Texture2D GetFirstTexture()
	{
		if (this.firstUseScreenShot != FirstUseScreenShot.UseFirstScreenShotToFile)
		{
			return this.startScreenShotTexture;
		}
		string path = Path.Combine(Application.persistentDataPath, "BASE_SCREENSHOT.png");
		byte[] array = File.ReadAllBytes(path);
		Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGB24, false);
		if (array != null)
		{
			texture2D.LoadImage(array);
			return texture2D;
		}
		return null;
	}

	// Token: 0x06005197 RID: 20887 RVA: 0x00177F50 File Offset: 0x00176150
	public void GeneralShare(Texture2D text)
	{
		UIController.Instance.HideBlockScreen();
		this.generalSharing.OnShareTextWithImage(text, this._textToShare, this._subjectToShare);
	}

	// Token: 0x06005198 RID: 20888 RVA: 0x00177F80 File Offset: 0x00176180
	public void DeletePolaroid()
	{
		if (this._spc != null)
		{
			UnityEngine.Object.Destroy(this._spc.gameObject);
		}
	}

	// Token: 0x06005199 RID: 20889 RVA: 0x00177FA4 File Offset: 0x001761A4
	public void ShareScreenShot(Transform parent, Texture2D texture, string TextToShare, string SubjectToShare, Action afterShareAction, Action afterFailShareAction)
	{
		this._textToShare = TextToShare;
		this._subjectToShare = SubjectToShare;
		if (this.generalSharing == null)
		{
			this.generalSharing = base.gameObject.AddComponent<GeneralSharing>();
		}
		if (this._spc == null)
		{
			this._spc = UnityEngine.Object.FindObjectOfType<SharePolaroidController>();
		}
		if (this.generalSharing != null)
		{
			if (this._spc == null)
			{
				GameObject original = Resources.Load("SharePolaroidUI") as GameObject;
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
				gameObject.transform.parent = parent;
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localPosition = Vector3.zero;
				this._spc = gameObject.GetComponent<SharePolaroidController>();
				this._spc.Init(texture, afterShareAction, afterFailShareAction);
			}
			else
			{
				this.generalSharing.OnShareTextWithImage(texture, this._textToShare, this._subjectToShare);
			}
		}
		else
		{
			UIController.Instance.HideBlockScreen();
		}
	}

	// Token: 0x0600519A RID: 20890 RVA: 0x001780AC File Offset: 0x001762AC
	public void Clear()
	{
		this.UnloadScreenShot();
		if (this.generalSharing != null)
		{
			UnityEngine.Object.Destroy(this.generalSharing);
			this.generalSharing = null;
		}
	}

	// Token: 0x04004219 RID: 16921
	private const string startScreenShotFileName = "BASE_SCREENSHOT.png";

	// Token: 0x0400421A RID: 16922
	public Texture2D startScreenShotTexture;

	// Token: 0x0400421B RID: 16923
	private FirstUseScreenShot firstUseScreenShot = FirstUseScreenShot.UseFirstScreenShotToMemory;

	// Token: 0x0400421C RID: 16924
	private string _textToShare = string.Empty;

	// Token: 0x0400421D RID: 16925
	private string _subjectToShare = string.Empty;

	// Token: 0x0400421E RID: 16926
	private GeneralSharing generalSharing;

	// Token: 0x0400421F RID: 16927
	private static ScreenShotController _instance;

	// Token: 0x04004220 RID: 16928
	private SharePolaroidController _spc;
}
