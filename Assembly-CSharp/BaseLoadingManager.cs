using System;
using System.Collections;
using System.Text;
using SocialPoint.Crash;
using SocialPoint.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000D4A RID: 3402
public class BaseLoadingManager : MonoBehaviour
{
	// Token: 0x140000A7 RID: 167
	// (add) Token: 0x060064E3 RID: 25827 RVA: 0x001DA22C File Offset: 0x001D842C
	// (remove) Token: 0x060064E4 RID: 25828 RVA: 0x001DA248 File Offset: 0x001D8448
	public event BaseLoadingManager.OnLevelLoaded OnLevelLoadedEvent = delegate(string A_0)
	{
	};

	// Token: 0x140000A8 RID: 168
	// (add) Token: 0x060064E5 RID: 25829 RVA: 0x001DA264 File Offset: 0x001D8464
	// (remove) Token: 0x060064E6 RID: 25830 RVA: 0x001DA280 File Offset: 0x001D8480
	public event BaseLoadingManager.OnLevelError OnDownloadEventError = delegate(string A_0)
	{
	};

	// Token: 0x140000A9 RID: 169
	// (add) Token: 0x060064E7 RID: 25831 RVA: 0x001DA29C File Offset: 0x001D849C
	// (remove) Token: 0x060064E8 RID: 25832 RVA: 0x001DA2B8 File Offset: 0x001D84B8
	public event BaseLoadingManager.OnLevelError OnLoadLevelError = delegate(string A_0)
	{
	};

	// Token: 0x17000B62 RID: 2914
	// (get) Token: 0x060064E9 RID: 25833 RVA: 0x001DA2D4 File Offset: 0x001D84D4
	// (set) Token: 0x060064EA RID: 25834 RVA: 0x001DA2DC File Offset: 0x001D84DC
	public BreadcrumbManager Breadcrumbs { get; set; }

	// Token: 0x060064EB RID: 25835 RVA: 0x001DA2E8 File Offset: 0x001D84E8
	private void OnLevelWasLoaded(int level)
	{
		Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
		this.LoadedLevelBc(activeScene.name);
		this.OnLevelWasLoadedInternal(level, true, activeScene.name);
	}

	// Token: 0x060064EC RID: 25836 RVA: 0x001DA318 File Offset: 0x001D8518
	public void LoadedLevelBc(string nameLevel)
	{
		if (this.Breadcrumbs == null)
		{
			return;
		}
		this._stringBuilder.Length = 0;
		this.Breadcrumbs.Log(this._stringBuilder.AppendFormat("Loaded Level : {0}", nameLevel).ToString());
	}

	// Token: 0x060064ED RID: 25837 RVA: 0x001DA360 File Offset: 0x001D8560
	public void LoadLevelBc(string nameLevel)
	{
		if (this.Breadcrumbs == null)
		{
			return;
		}
		this._stringBuilder.Length = 0;
		this.Breadcrumbs.Log(this._stringBuilder.AppendFormat("Load Level : {0}{1}{2}", nameLevel, Environment.NewLine, TimeUtils.Now).ToString());
		this._stringBuilder.Length = 0;
		this.Breadcrumbs.Log(this._stringBuilder.AppendFormat("Loading Level : {0} from Level : {1}", nameLevel, UnityEngine.SceneManagement.SceneManager.GetActiveScene().name).ToString());
	}

	// Token: 0x17000B63 RID: 2915
	// (get) Token: 0x060064EE RID: 25838 RVA: 0x001DA3F0 File Offset: 0x001D85F0
	// (set) Token: 0x060064EF RID: 25839 RVA: 0x001DA3F8 File Offset: 0x001D85F8
	public bool ShowPopupPlayAfterDownload { get; protected set; }

	// Token: 0x17000B64 RID: 2916
	// (get) Token: 0x060064F0 RID: 25840 RVA: 0x001DA404 File Offset: 0x001D8604
	// (set) Token: 0x060064F1 RID: 25841 RVA: 0x001DA40C File Offset: 0x001D860C
	public int LastLoadedLevelLoadingTime { get; protected set; }

	// Token: 0x060064F2 RID: 25842 RVA: 0x001DA418 File Offset: 0x001D8618
	public bool IsDownloadLevelRequired(string levelName)
	{
		string bundleFile = DownloadManager.Instance.AddBundleSuffix(levelName);
		return !DownloadManager.Instance.IsAssetCached(bundleFile);
	}

	// Token: 0x060064F3 RID: 25843 RVA: 0x001DA440 File Offset: 0x001D8640
	public bool HasCurrentDownloadSucceed()
	{
		return this._currentSceneSucceed;
	}

	// Token: 0x060064F4 RID: 25844 RVA: 0x001DA448 File Offset: 0x001D8648
	public bool HasCurrentDownloadFailed()
	{
		return this._currentSceneFailed;
	}

	// Token: 0x060064F5 RID: 25845 RVA: 0x001DA450 File Offset: 0x001D8650
	private void PrepareDownload(string levelName)
	{
		string value = DownloadManager.Instance.AddBundleSuffix(levelName);
		if (this._currentAssetName != null && !this._currentAssetName.Equals(value))
		{
			this.StopDownload();
		}
	}

	// Token: 0x060064F6 RID: 25846 RVA: 0x001DA48C File Offset: 0x001D868C
	public void StartDownload(string levelName, bool showPopup, bool resume = true)
	{
		this.ShowPopupPlayAfterDownload = showPopup;
		this.PrepareDownload(levelName);
		base.StartCoroutine(this.DownloadBundle(levelName, resume));
	}

	// Token: 0x060064F7 RID: 25847 RVA: 0x001DA4B8 File Offset: 0x001D86B8
	public void StopDownload()
	{
		if (this._currentAssetName != null)
		{
			DownloadManager.Instance.DisposeWWW(this._currentAssetName);
			base.StopAllCoroutines();
		}
		this._currentAssetName = null;
	}

	// Token: 0x060064F8 RID: 25848 RVA: 0x001DA4F0 File Offset: 0x001D86F0
	public bool IsDownloading(string levelName)
	{
		return this._currentAssetName != null && this._currentAssetName.Equals(DownloadManager.Instance.AddBundleSuffix(levelName)) && !this._currentSceneFailed && !this._currentSceneSucceed;
	}

	// Token: 0x060064F9 RID: 25849 RVA: 0x001DA530 File Offset: 0x001D8730
	public void LoadLevel(string levelName)
	{
		this.LoadFromBuild(levelName, false);
	}

	// Token: 0x060064FA RID: 25850 RVA: 0x001DA53C File Offset: 0x001D873C
	public void LoadLevelAsync(string levelName)
	{
		this.LoadLevelBc(levelName);
		base.StartCoroutine(this.LoadFromBuildAsync(levelName));
	}

	// Token: 0x060064FB RID: 25851 RVA: 0x001DA554 File Offset: 0x001D8754
	public void LoadLevelAdditive(string levelName)
	{
		this.LoadLevelBc(levelName);
		this.LoadFromBuild(levelName, true);
	}

	// Token: 0x060064FC RID: 25852 RVA: 0x001DA568 File Offset: 0x001D8768
	public void LoadLevelBundle(string levelName)
	{
		if (!DownloadManager.Instance.IsInBundle(levelName))
		{
		}
		this.PrepareDownload(levelName);
		base.StartCoroutine(this.LoadBundle(levelName, true, false, false));
	}

	// Token: 0x060064FD RID: 25853 RVA: 0x001DA5A0 File Offset: 0x001D87A0
	public void LoadLevelAsyncBundle(string levelName, bool allowSceneChange = true)
	{
		if (!DownloadManager.Instance.IsInBundle(levelName))
		{
			return;
		}
		this.LoadLevelBc(levelName);
		this.PrepareDownload(levelName);
		base.StartCoroutine(this.LoadBundle(levelName, allowSceneChange, true, false));
	}

	// Token: 0x060064FE RID: 25854 RVA: 0x001DA5E0 File Offset: 0x001D87E0
	public void LoadLevelAdditiveAsync(string levelName, bool allowSceneChange = true)
	{
		if (!DownloadManager.Instance.IsInBundle(levelName))
		{
			return;
		}
		this.LoadLevelBc(levelName);
		this.PrepareDownload(levelName);
		base.StartCoroutine(this.LoadBundle(levelName, allowSceneChange, true, true));
	}

	// Token: 0x060064FF RID: 25855 RVA: 0x001DA620 File Offset: 0x001D8820
	private void LoadFromBuild(string levelName, bool isAdditive)
	{
		this.StartLoadingInfoTime();
		UnityEngine.SceneManagement.SceneManager.LoadScene(levelName, (!isAdditive) ? LoadSceneMode.Single : LoadSceneMode.Additive);
		if (this.OnLevelLoadedEvent != null)
		{
			this.OnLevelLoadedEvent(levelName);
		}
	}

	// Token: 0x06006500 RID: 25856 RVA: 0x001DA660 File Offset: 0x001D8860
	private IEnumerator LoadFromBuildAsync(string levelName)
	{
		this.StartLoadingInfoTime();
		AsyncOperation asyncLevel = null;
		asyncLevel = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(levelName);
		if (asyncLevel != null)
		{
			while (!asyncLevel.isDone)
			{
				yield return null;
			}
		}
		if (this.OnLevelLoadedEvent != null)
		{
			this.OnLevelLoadedEvent(levelName);
		}
		yield break;
	}

	// Token: 0x06006501 RID: 25857 RVA: 0x001DA68C File Offset: 0x001D888C
	private IEnumerator LoadBundle(string levelName, bool allowSceneChange, bool isAsync, bool isAdditive)
	{
		yield return base.StartCoroutine(this.DownloadBundle(levelName, false));
		if (this._currentSceneFailed)
		{
			this.DownloadFailed(levelName);
			yield break;
		}
		WWW downloadedScene = DownloadManager.Instance.GetWWW(this._currentAssetName);
		if (downloadedScene != null)
		{
			AssetBundle assetBundle = downloadedScene.assetBundle;
			this.StartLoadingInfoTime();
			if (isAsync)
			{
				this._loadLevelOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(levelName, (!isAdditive) ? LoadSceneMode.Single : LoadSceneMode.Additive);
			}
			else
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene(levelName, LoadSceneMode.Single);
			}
			if (this._loadLevelOperation != null)
			{
				this._loadLevelOperation.allowSceneActivation = allowSceneChange;
				float endTime = Time.realtimeSinceStartup + 1f;
				while (!this._loadLevelOperation.isDone)
				{
					float timeLeft = endTime - Time.realtimeSinceStartup;
					if (timeLeft < 0f)
					{
						this._loadLevelOperation.allowSceneActivation = true;
					}
					yield return null;
				}
			}
			this.OnLevelWasLoadedInternal(-1, true, levelName);
		}
		else
		{
			if (this.OnLoadLevelError != null)
			{
				this.OnLoadLevelError(levelName);
			}
			DownloadScenesInBackgroundManager.Instance.Resume();
		}
		yield break;
	}

	// Token: 0x06006502 RID: 25858 RVA: 0x001DA6E4 File Offset: 0x001D88E4
	private IEnumerator DownloadBundle(string levelName, bool resume)
	{
		DownloadScenesInBackgroundManager.Instance.Stop();
		this._currentSceneSucceed = false;
		this._currentSceneFailed = false;
		this._currentAssetName = DownloadManager.Instance.AddBundleSuffix(levelName);
		yield return base.StartCoroutine(DownloadManager.Instance.WaitDownload(this._currentAssetName, 10));
		string error = DownloadManager.Instance.GetError(this._currentAssetName);
		if (error != null)
		{
			this.Unload(false);
			this._currentSceneFailed = true;
			this._currentAssetName = null;
		}
		else
		{
			this._currentSceneSucceed = true;
		}
		if (resume)
		{
			DownloadScenesInBackgroundManager.Instance.Resume();
		}
		yield break;
	}

	// Token: 0x06006503 RID: 25859 RVA: 0x001DA71C File Offset: 0x001D891C
	private void DownloadFailed(string levelName)
	{
		this._currentSceneFailed = false;
		DownloadScenesInBackgroundManager.Instance.Resume();
		if (this.OnDownloadEventError != null)
		{
			this.OnDownloadEventError(levelName);
		}
	}

	// Token: 0x06006504 RID: 25860 RVA: 0x001DA754 File Offset: 0x001D8954
	private void OnLevelWasLoadedInternal(int level, bool notify, string levelName)
	{
		this.EndLoadingInfoTime();
		this.Unload(true);
		if (level == -1)
		{
			this._currentAssetName = null;
			this._loadLevelOperation = null;
			this._currentSceneSucceed = false;
			this._currentSceneFailed = false;
			base.StopAllCoroutines();
		}
		if (notify && this.OnLevelLoadedEvent != null)
		{
			this.OnLevelLoadedEvent(levelName);
		}
	}

	// Token: 0x06006505 RID: 25861 RVA: 0x001DA7B4 File Offset: 0x001D89B4
	private void Unload(bool removeTexture)
	{
		if (this._currentAssetName != null)
		{
			DownloadManager.Instance.UnloadHierarchy(this._currentAssetName);
			if (removeTexture)
			{
				TextureReferenceController.Instance.RemoveTexture();
			}
		}
	}

	// Token: 0x06006506 RID: 25862 RVA: 0x001DA7E4 File Offset: 0x001D89E4
	public float DownloadProgress()
	{
		if (this._currentAssetName != null)
		{
			return DownloadManager.Instance.ProgressOfBundles(new string[]
			{
				this._currentAssetName
			});
		}
		return 100f;
	}

	// Token: 0x06006507 RID: 25863 RVA: 0x001DA81C File Offset: 0x001D8A1C
	public void AllowSceneActivation()
	{
		if (this._loadLevelOperation != null)
		{
			this._loadLevelOperation.allowSceneActivation = true;
		}
	}

	// Token: 0x06006508 RID: 25864 RVA: 0x001DA838 File Offset: 0x001D8A38
	private void StartLoadingInfoTime()
	{
		this._loadingStartDateTime = DateTime.Now;
	}

	// Token: 0x06006509 RID: 25865 RVA: 0x001DA848 File Offset: 0x001D8A48
	private void EndLoadingInfoTime()
	{
		try
		{
			this.LastLoadedLevelLoadingTime = ((!(this._loadingStartDateTime != DateTime.MinValue)) ? 0 : Convert.ToInt32((DateTime.Now - this._loadingStartDateTime).TotalSeconds * 1000.0));
		}
		catch
		{
			this.LastLoadedLevelLoadingTime = 0;
		}
		this._loadingStartDateTime = DateTime.MinValue;
	}

	// Token: 0x0600650A RID: 25866 RVA: 0x001DA8D8 File Offset: 0x001D8AD8
	public void RegisterOnLevelLoadedEvent(BaseLoadingManager.OnLevelLoaded cbk)
	{
		this.OnLevelLoadedEvent = (BaseLoadingManager.OnLevelLoaded)Delegate.Combine(this.OnLevelLoadedEvent, cbk);
	}

	// Token: 0x0600650B RID: 25867 RVA: 0x001DA8F4 File Offset: 0x001D8AF4
	public void UnregisterOnLevelLoadedEvent(BaseLoadingManager.OnLevelLoaded cbk)
	{
		this.OnLevelLoadedEvent = (BaseLoadingManager.OnLevelLoaded)Delegate.Remove(this.OnLevelLoadedEvent, cbk);
	}

	// Token: 0x0600650C RID: 25868 RVA: 0x001DA910 File Offset: 0x001D8B10
	public void RegisterOnDownloadLevelFailed(BaseLoadingManager.OnLevelError cbk)
	{
		this.OnDownloadEventError = (BaseLoadingManager.OnLevelError)Delegate.Combine(this.OnDownloadEventError, cbk);
	}

	// Token: 0x0600650D RID: 25869 RVA: 0x001DA92C File Offset: 0x001D8B2C
	public void UnRegisterOnDownloadLevelFailed(BaseLoadingManager.OnLevelError cbk)
	{
		this.OnDownloadEventError = (BaseLoadingManager.OnLevelError)Delegate.Remove(this.OnDownloadEventError, cbk);
	}

	// Token: 0x0600650E RID: 25870 RVA: 0x001DA948 File Offset: 0x001D8B48
	public void RegisterOnLoadLevelFailed(BaseLoadingManager.OnLevelError cbk)
	{
		this.OnLoadLevelError = (BaseLoadingManager.OnLevelError)Delegate.Combine(this.OnLoadLevelError, cbk);
	}

	// Token: 0x0600650F RID: 25871 RVA: 0x001DA964 File Offset: 0x001D8B64
	public void UnRegisterOnLoadLevelFailed(BaseLoadingManager.OnLevelError cbk)
	{
		this.OnLoadLevelError = (BaseLoadingManager.OnLevelError)Delegate.Remove(this.OnLoadLevelError, cbk);
	}

	// Token: 0x040056A6 RID: 22182
	private const float _allowSceneChangeTimer = 1f;

	// Token: 0x040056A7 RID: 22183
	private StringBuilder _stringBuilder = new StringBuilder();

	// Token: 0x040056A8 RID: 22184
	private string _currentAssetName;

	// Token: 0x040056A9 RID: 22185
	private bool _currentSceneSucceed;

	// Token: 0x040056AA RID: 22186
	private bool _currentSceneFailed;

	// Token: 0x040056AB RID: 22187
	private AsyncOperation _loadLevelOperation;

	// Token: 0x040056AC RID: 22188
	private DateTime _loadingStartDateTime = DateTime.MinValue;

	// Token: 0x02000EA3 RID: 3747
	// (Invoke) Token: 0x0600704A RID: 28746
	public delegate void OnLevelLoaded(string levelName);

	// Token: 0x02000EA4 RID: 3748
	// (Invoke) Token: 0x0600704E RID: 28750
	public delegate void OnLevelError(string levelName);
}
