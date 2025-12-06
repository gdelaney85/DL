using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D47 RID: 3399
public class AssetBundleManager : MonoBehaviour
{
	// Token: 0x17000B5D RID: 2909
	// (get) Token: 0x060064BD RID: 25789 RVA: 0x001D9B54 File Offset: 0x001D7D54
	public static AssetBundleManager Instance
	{
		get
		{
			if (AssetBundleManager._instance == null)
			{
				if (AssetBundleManager._applicationQuit)
				{
					return null;
				}
				AssetBundleManager._instance = new GameObject("AssetBundleManager").AddComponent<AssetBundleManager>();
				UnityEngine.Object.DontDestroyOnLoad(AssetBundleManager._instance.gameObject);
			}
			return AssetBundleManager._instance;
		}
	}

	// Token: 0x060064BE RID: 25790 RVA: 0x001D9BA8 File Offset: 0x001D7DA8
	private void Awake()
	{
		this.Init();
	}

	// Token: 0x060064BF RID: 25791 RVA: 0x001D9BB0 File Offset: 0x001D7DB0
	public void Init()
	{
		this._dictAssetBundleRefs = new Dictionary<string, AssetBundleManager.AssetBundleRef>();
	}

	// Token: 0x060064C0 RID: 25792 RVA: 0x001D9BC0 File Offset: 0x001D7DC0
	public UnityEngine.Object GetAsset(string url, AssetReferenceComponent comp)
	{
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (this._dictAssetBundleRefs.TryGetValue(url, out assetBundleRef))
		{
			assetBundleRef.AddComponentRef(comp);
			return assetBundleRef.loadedAsset;
		}
		return null;
	}

	// Token: 0x060064C1 RID: 25793 RVA: 0x001D9BF0 File Offset: 0x001D7DF0
	public void DownloadAsset(string url, bool loadMainAsset, bool loadAsync, int priority, AssetReferenceComponent comp)
	{
		if (this._dictAssetBundleRefs.ContainsKey(url))
		{
			return;
		}
		AssetBundleManager.AssetBundleRef value = new AssetBundleManager.AssetBundleRef(url, comp);
		this._dictAssetBundleRefs.Add(url, value);
		base.StartCoroutine(this.Download(url, loadMainAsset, loadAsync, priority));
	}

	// Token: 0x060064C2 RID: 25794 RVA: 0x001D9C38 File Offset: 0x001D7E38
	private IEnumerator Download(string url, bool loadMainAsset, bool loadAsync, int priority)
	{
		string assetBundleName = DownloadManager.Instance.AddBundleSuffix(url);
		yield return base.StartCoroutine(DownloadManager.Instance.WaitDownload(assetBundleName, priority));
		string error = DownloadManager.Instance.GetError(assetBundleName);
		if (error != null)
		{
			this.ProcessDownloadedAssetFailed(url, error);
		}
		else
		{
			WWW www = DownloadManager.Instance.GetWWW(assetBundleName);
			if (www != null)
			{
				if (www.assetBundle != null)
				{
					yield return base.StartCoroutine(AssetBundleManager.LoadAssetFromBundle(url, www.assetBundle, loadMainAsset, loadAsync, false, this._dictAssetBundleRefs));
				}
				else
				{
					this.ProcessDownloadedAssetFailed(url, "Invalid assetbundle for asset : " + url);
				}
			}
			else
			{
				this.ProcessDownloadedAssetFailed(url, "Invalid www for asset : " + url);
			}
		}
		DownloadManager.Instance.DisposeWWW(assetBundleName);
		yield break;
	}

	// Token: 0x060064C3 RID: 25795 RVA: 0x001D9C90 File Offset: 0x001D7E90
	private static IEnumerator LoadAssetFromBundle(string url, AssetBundle assetBundle, bool loadMainAsset, bool loadAsync, bool linkBehaviours, Dictionary<string, AssetBundleManager.AssetBundleRef> assetBundles)
	{
		UnityEngine.Object loadedAsset = null;
		if (assetBundle != null)
		{
			if (loadAsync)
			{
				string assetName = string.Empty;
				if (loadMainAsset)
				{
					string[] assetNames = assetBundle.GetAllAssetNames();
					if (assetNames.Length > 0)
					{
						assetName = assetNames[0];
					}
					else
					{
						loadedAsset = assetBundle.mainAsset;
					}
				}
				else
				{
					assetName = url;
				}
				if (!string.IsNullOrEmpty(assetName))
				{
					AssetBundleRequest assetRequest = assetBundle.LoadAssetAsync(assetName);
					while (assetRequest != null && !assetRequest.isDone)
					{
						yield return null;
					}
					loadedAsset = ((assetRequest == null) ? null : assetRequest.asset);
				}
			}
			else if (loadMainAsset)
			{
				loadedAsset = assetBundle.mainAsset;
			}
			else
			{
				loadedAsset = assetBundle.LoadAsset(url);
			}
			if (linkBehaviours)
			{
				GameObject goLoadedAsset = loadedAsset as GameObject;
				if (goLoadedAsset != null)
				{
					DownloadManager.Instance.LinkBehaviours(goLoadedAsset, url, assetBundle);
				}
			}
		}
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (assetBundles.TryGetValue(url, out assetBundleRef))
		{
			assetBundleRef.Setup(assetBundle, loadedAsset);
		}
		else
		{
			AssetBundleManager.Unload(assetBundle, loadedAsset);
		}
		yield break;
	}

	// Token: 0x060064C4 RID: 25796 RVA: 0x001D9CFC File Offset: 0x001D7EFC
	private void ProcessDownloadedAssetFailed(string url, string error)
	{
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (this._dictAssetBundleRefs.TryGetValue(url, out assetBundleRef))
		{
			assetBundleRef.ProcessAssetFailed(error);
		}
	}

	// Token: 0x060064C5 RID: 25797 RVA: 0x001D9D24 File Offset: 0x001D7F24
	public void RemoveAssetReference(string url, AssetReferenceComponent comp)
	{
		if (string.IsNullOrEmpty(url))
		{
			return;
		}
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (this._dictAssetBundleRefs.TryGetValue(url, out assetBundleRef))
		{
			assetBundleRef.RemoveComponentRef(comp);
			if (assetBundleRef.RefCount().Equals(0))
			{
				AssetBundleManager.Unload(assetBundleRef.assetBundle, assetBundleRef.loadedAsset);
				this._dictAssetBundleRefs.Remove(url);
			}
		}
	}

	// Token: 0x060064C6 RID: 25798 RVA: 0x001D9D8C File Offset: 0x001D7F8C
	private static void Unload(AssetBundle assetBundle, UnityEngine.Object loadedAsset)
	{
		if (assetBundle != null)
		{
			assetBundle.Unload(true);
		}
	}

	// Token: 0x060064C7 RID: 25799 RVA: 0x001D9DA4 File Offset: 0x001D7FA4
	public bool IsAssetReady(string url)
	{
		return this.IsAssetLoaded(url) || DownloadManager.Instance.IsAssetCached(DownloadManager.Instance.AddBundleSuffix(url));
	}

	// Token: 0x060064C8 RID: 25800 RVA: 0x001D9DD4 File Offset: 0x001D7FD4
	public bool IsAssetLoaded(string url)
	{
		AssetBundleManager.AssetBundleRef assetBundleRef;
		return !string.IsNullOrEmpty(url) && this._dictAssetBundleRefs.TryGetValue(url, out assetBundleRef) && assetBundleRef.loadedAsset != null;
	}

	// Token: 0x060064C9 RID: 25801 RVA: 0x001D9E10 File Offset: 0x001D8010
	public bool HasError(string url)
	{
		AssetBundleManager.AssetBundleRef assetBundleRef;
		return !string.IsNullOrEmpty(url) && this._dictAssetBundleRefs.TryGetValue(url, out assetBundleRef) && assetBundleRef.HasError;
	}

	// Token: 0x060064CA RID: 25802 RVA: 0x001D9E48 File Offset: 0x001D8048
	public string Error(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return null;
		}
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (this._dictAssetBundleRefs.TryGetValue(url, out assetBundleRef))
		{
			return assetBundleRef.Error;
		}
		return null;
	}

	// Token: 0x060064CB RID: 25803 RVA: 0x001D9E80 File Offset: 0x001D8080
	private void OnApplicationQuit()
	{
		AssetBundleManager._applicationQuit = true;
	}

	// Token: 0x04005697 RID: 22167
	public const int TexturePriority = 1;

	// Token: 0x04005698 RID: 22168
	public const int PrefabPriority = 5;

	// Token: 0x04005699 RID: 22169
	public const int LoadLevelPriority = 10;

	// Token: 0x0400569A RID: 22170
	private static AssetBundleManager _instance;

	// Token: 0x0400569B RID: 22171
	private Dictionary<string, AssetBundleManager.AssetBundleRef> _dictAssetBundleRefs;

	// Token: 0x0400569C RID: 22172
	private static bool _applicationQuit;

	// Token: 0x02000D48 RID: 3400
	private class AssetBundleRef
	{
		// Token: 0x060064CC RID: 25804 RVA: 0x001D9E88 File Offset: 0x001D8088
		public AssetBundleRef(string strUrlIn, AssetReferenceComponent comp)
		{
			this.url = strUrlIn;
			this._assetBundleComponentsRefs = new List<AssetReferenceComponent>();
			this.AddComponentRef(comp);
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x060064CD RID: 25805 RVA: 0x001D9EAC File Offset: 0x001D80AC
		public bool HasError
		{
			get
			{
				return this.error != null;
			}
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060064CE RID: 25806 RVA: 0x001D9EBC File Offset: 0x001D80BC
		public string Error
		{
			get
			{
				return this.error;
			}
		}

		// Token: 0x060064CF RID: 25807 RVA: 0x001D9EC4 File Offset: 0x001D80C4
		public void AddComponentRef(AssetReferenceComponent comp)
		{
			this._assetBundleComponentsRefs.Add(comp);
		}

		// Token: 0x060064D0 RID: 25808 RVA: 0x001D9ED4 File Offset: 0x001D80D4
		public void RemoveComponentRef(AssetReferenceComponent comp)
		{
			this._assetBundleComponentsRefs.Remove(comp);
		}

		// Token: 0x060064D1 RID: 25809 RVA: 0x001D9EE4 File Offset: 0x001D80E4
		public int RefCount()
		{
			return this._assetBundleComponentsRefs.Count;
		}

		// Token: 0x060064D2 RID: 25810 RVA: 0x001D9EF4 File Offset: 0x001D80F4
		public void Setup(AssetBundle bundle, UnityEngine.Object asset)
		{
			this.assetBundle = bundle;
			this.loadedAsset = asset;
			if (this.loadedAsset == null)
			{
				this.ProcessAssetFailed("Invalid loaded object for asset : " + this.url);
			}
			else
			{
				for (int i = 0; i < this._assetBundleComponentsRefs.Count; i++)
				{
					this._assetBundleComponentsRefs[i].OnAssetLoaded(this.loadedAsset);
				}
			}
		}

		// Token: 0x060064D3 RID: 25811 RVA: 0x001D9F70 File Offset: 0x001D8170
		public void ProcessAssetFailed(string assetError)
		{
			this.error = assetError;
			for (int i = 0; i < this._assetBundleComponentsRefs.Count; i++)
			{
				this._assetBundleComponentsRefs[i].OnAssetFailed(this.error);
			}
		}

		// Token: 0x0400569D RID: 22173
		public string url;

		// Token: 0x0400569E RID: 22174
		public string error;

		// Token: 0x0400569F RID: 22175
		public AssetBundle assetBundle;

		// Token: 0x040056A0 RID: 22176
		public UnityEngine.Object loadedAsset;

		// Token: 0x040056A1 RID: 22177
		private List<AssetReferenceComponent> _assetBundleComponentsRefs;
	}
}
