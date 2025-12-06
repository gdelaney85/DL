using System;
using SocialPoint.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000A4D RID: 2637
public class AdminController : MonoBehaviour
{
	// Token: 0x06004DBD RID: 19901 RVA: 0x0015D338 File Offset: 0x0015B538
	private void Start()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		SharedDataDragon.Instance.adminController = this;
		Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
		this._nameScene.text = activeScene.name;
		this.CheckButtonState();
		LogCallbackHandler.RegisterLogCallback(new Application.LogCallback(this.HandleLog));
	}

	// Token: 0x06004DBE RID: 19902 RVA: 0x0015D38C File Offset: 0x0015B58C
	private void OnDestroy()
	{
		LogCallbackHandler.UnregisterLogCallback(new Application.LogCallback(this.HandleLog));
	}

	// Token: 0x06004DBF RID: 19903 RVA: 0x0015D3A0 File Offset: 0x0015B5A0
	private void OnLevelWasLoaded(int level)
	{
		Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
		this._nameScene.SetText(activeScene.name, false);
		this.button.GetComponent<Collider>().enabled = true;
	}

	// Token: 0x06004DC0 RID: 19904 RVA: 0x0015D3D8 File Offset: 0x0015B5D8
	private void Update()
	{
		if (!this.button.GetComponent<Collider>().enabled)
		{
			this.button.GetComponent<Collider>().enabled = true;
		}
	}

	// Token: 0x06004DC1 RID: 19905 RVA: 0x0015D40C File Offset: 0x0015B60C
	public void SetSceneName(string name)
	{
		this._nameScene.text = name;
	}

	// Token: 0x06004DC2 RID: 19906 RVA: 0x0015D41C File Offset: 0x0015B61C
	private void HandleLog(string logString, string stackTrace, LogType type)
	{
		if (type == LogType.Exception)
		{
			AdminController.ExceptionThrown = true;
			this.CheckButtonState();
		}
	}

	// Token: 0x06004DC3 RID: 19907 RVA: 0x0015D434 File Offset: 0x0015B634
	private void CheckButtonState()
	{
		if (AdminController.ExceptionThrown)
		{
			this.button.defaultColor = this.redAlpha;
		}
	}

	// Token: 0x04003CF5 RID: 15605
	private static bool ExceptionThrown;

	// Token: 0x04003CF6 RID: 15606
	public UILabel _nameScene;

	// Token: 0x04003CF7 RID: 15607
	public UIButton button;

	// Token: 0x04003CF8 RID: 15608
	private Color redAlpha = new Color(1f, 0f, 0f, 0.5f);
}
