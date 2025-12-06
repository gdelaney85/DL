using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000201 RID: 513
public class SPAssetBundleRequest
{
	// Token: 0x060010AB RID: 4267 RVA: 0x00034460 File Offset: 0x00032660
	public Coroutine Start()
	{
		return DownloadManager.Instance.StartCoroutine(this.DoAssetLoading());
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x00034474 File Offset: 0x00032674
	private IEnumerator DoAssetLoading()
	{
		AssetBundleRequest request = this.bundle.LoadAssetAsync(this.name, this.type);
		while (!request.isDone)
		{
			yield return null;
		}
		GameObject gameObject = request.asset as GameObject;
		try
		{
			DownloadManager.Instance.LinkBehaviours(gameObject, this.name, this.bundle);
		}
		catch (Exception ex)
		{
			Exception e = ex;
			this.exception = e;
		}
		this.asset = gameObject;
		yield break;
	}

	// Token: 0x040009B3 RID: 2483
	public UnityEngine.Object asset;

	// Token: 0x040009B4 RID: 2484
	public AssetBundle bundle;

	// Token: 0x040009B5 RID: 2485
	public string name;

	// Token: 0x040009B6 RID: 2486
	public Type type;

	// Token: 0x040009B7 RID: 2487
	public Exception exception;
}
