using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000DC4 RID: 3524
public class TransitionScreenController : MonoBehaviour
{
	// Token: 0x06006B99 RID: 27545 RVA: 0x001FA3C4 File Offset: 0x001F85C4
	public static void GoToInitScreen(bool reset = false, bool loading = true)
	{
		if (reset)
		{
			ServiceLocator.Instance.Reset();
		}
		TransitionScreenController.tType = TransitionType.INITSCREEN;
		TransitionScreenController.withLoading = loading;
		TransitionScreenController.GoTransitionScene();
	}

	// Token: 0x06006B9A RID: 27546 RVA: 0x001FA3E8 File Offset: 0x001F85E8
	public static void GoToScene(string scene, bool loading = true)
	{
		TransitionScreenController.sceneName = scene;
		TransitionScreenController.tType = TransitionType.SCENE;
		TransitionScreenController.withLoading = loading;
		TransitionScreenController.GoTransitionScene();
	}

	// Token: 0x06006B9B RID: 27547 RVA: 0x001FA404 File Offset: 0x001F8604
	private static void GoTransitionScene()
	{
		EndLevelInfo.Instance.GenerateEndTexture();
		ServiceLocator.Instance.LoadingManager.LoadLevel("TransitionScene");
	}

	// Token: 0x06006B9C RID: 27548 RVA: 0x001FA430 File Offset: 0x001F8630
	private void Awake()
	{
		this.AssignTexture();
	}

	// Token: 0x06006B9D RID: 27549 RVA: 0x001FA438 File Offset: 0x001F8638
	private void AssignTexture()
	{
		this.backText.mainTexture = EndLevelInfo.Instance.GetEndTexture(true);
	}

	// Token: 0x06006B9E RID: 27550 RVA: 0x001FA450 File Offset: 0x001F8650
	private void Start()
	{
		base.StartCoroutine(this.Unload());
	}

	// Token: 0x06006B9F RID: 27551 RVA: 0x001FA460 File Offset: 0x001F8660
	private void GoToNextScene()
	{
		TransitionType transitionType = TransitionScreenController.tType;
		if (transitionType != TransitionType.INITSCREEN)
		{
			if (transitionType != TransitionType.SCENE)
			{
				Debug.LogError("INVALID TRANSITION TYPE");
			}
			else
			{
				ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle(TransitionScreenController.sceneName, true);
			}
		}
		else
		{
			ServiceLocator.Instance.LoadInitScreen(false);
		}
	}

	// Token: 0x06006BA0 RID: 27552 RVA: 0x001FA4C0 File Offset: 0x001F86C0
	private IEnumerator Unload()
	{
		yield return null;
		AsyncOperation asyncOp = Resources.UnloadUnusedAssets();
		while (!asyncOp.isDone)
		{
			yield return null;
		}
		this.GoToNextScene();
		if (TransitionScreenController.withLoading)
		{
			this.loadingObject.gameObject.SetActive(true);
			TweenAlpha.Begin(this.loadingObject.gameObject, 0.2f, 1f).from = 0f;
		}
		yield break;
	}

	// Token: 0x06006BA1 RID: 27553 RVA: 0x001FA4DC File Offset: 0x001F86DC
	private void OnDestroy()
	{
		UnityEngine.Object.Destroy(this.backText.mainTexture);
	}

	// Token: 0x04005AB8 RID: 23224
	private static TransitionType tType;

	// Token: 0x04005AB9 RID: 23225
	private static string sceneName = string.Empty;

	// Token: 0x04005ABA RID: 23226
	private static bool withLoading;

	// Token: 0x04005ABB RID: 23227
	public UITexture backText;

	// Token: 0x04005ABC RID: 23228
	public UISprite loadingObject;
}
