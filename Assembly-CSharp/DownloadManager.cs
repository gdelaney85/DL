using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using LitJson;
using SocialPoint.AssetSerializer.Helpers;
using SocialPoint.IO;
using UnityEngine;

// Token: 0x020001FD RID: 509
public class DownloadManager : MonoBehaviour
{
	// Token: 0x0600106C RID: 4204 RVA: 0x00032880 File Offset: 0x00030A80
	public string GetError(string url)
	{
		if (!this.ConfigLoaded)
		{
			return null;
		}
		url = this.formatUrl(url);
		if (this.failedRequest.ContainsKey(url))
		{
			return this.failedRequest[url].error;
		}
		return null;
	}

	// Token: 0x0600106D RID: 4205 RVA: 0x000328C8 File Offset: 0x00030AC8
	public bool IsUrlRequested(string url)
	{
		if (!this.ConfigLoaded)
		{
			return this.isInBeforeInitList(url);
		}
		url = this.formatUrl(url);
		return this.isInWaitingList(url) || this.processingRequest.ContainsKey(url) || this.succeedRequest.ContainsKey(url) || this.failedRequest.ContainsKey(url);
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x00032930 File Offset: 0x00030B30
	public WWW GetWWW(string url)
	{
		if (!this.ConfigLoaded)
		{
			return null;
		}
		url = this.formatUrl(url);
		if (this.succeedRequest.ContainsKey(url))
		{
			DownloadManager.WWWRequest wwwrequest = this.succeedRequest[url];
			this.prepareDependBundles(this.stripBundleSuffix(wwwrequest.requestString));
			return wwwrequest.www;
		}
		return null;
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x0003298C File Offset: 0x00030B8C
	public IEnumerator WaitDownload(string url)
	{
		yield return base.StartCoroutine(this.WaitDownload(url, -1));
		yield break;
	}

	// Token: 0x06001070 RID: 4208 RVA: 0x000329B8 File Offset: 0x00030BB8
	public IEnumerator WaitDownload(string url, int priority)
	{
		while (!this.ConfigLoaded)
		{
			yield return null;
		}
		DownloadManager.WWWRequest request = new DownloadManager.WWWRequest();
		request.requestString = url;
		request.url = this.formatUrl(url);
		this.download(request);
		while (this.isDownloadingWWW(request.url))
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x000329E4 File Offset: 0x00030BE4
	public void StartDownload(string url)
	{
		this.StartDownload(url, -1);
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x000329F0 File Offset: 0x00030BF0
	public void StartDownload(string url, int priority)
	{
		DownloadManager.WWWRequest wwwrequest = new DownloadManager.WWWRequest();
		wwwrequest.requestString = url;
		wwwrequest.url = this.formatUrl(url);
		wwwrequest.priority = priority;
		if (!this.ConfigLoaded)
		{
			if (!this.isInBeforeInitList(url))
			{
				this.requestedBeforeInit.Add(wwwrequest);
			}
		}
		else
		{
			this.download(wwwrequest);
		}
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x00032A50 File Offset: 0x00030C50
	public void StopDownload(string url)
	{
		if (!this.ConfigLoaded)
		{
			this.requestedBeforeInit.RemoveAll((DownloadManager.WWWRequest x) => x.url == url);
		}
		else
		{
			url = this.formatUrl(url);
			this.waitingRequests.RemoveAll((DownloadManager.WWWRequest x) => x.url == url);
			if (this.processingRequest.ContainsKey(url))
			{
				this.processingRequest[url].Dispose();
				this.processingRequest.Remove(url);
			}
		}
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x00032AFC File Offset: 0x00030CFC
	public void DisposeWWW(string url)
	{
		url = this.formatUrl(url);
		this.StopDownload(url);
		if (this.succeedRequest.ContainsKey(url))
		{
			this.succeedRequest[url].Dispose();
			this.succeedRequest.Remove(url);
		}
		if (this.failedRequest.ContainsKey(url))
		{
			this.failedRequest[url].Dispose();
			this.failedRequest.Remove(url);
		}
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x00032B78 File Offset: 0x00030D78
	public void StopAll()
	{
		this.requestedBeforeInit.Clear();
		this.waitingRequests.Clear();
		foreach (DownloadManager.WWWRequest wwwrequest in this.processingRequest.Values)
		{
			wwwrequest.Dispose();
		}
		this.processingRequest.Clear();
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x00032C04 File Offset: 0x00030E04
	public void UnloadHierarchy(string url)
	{
		string text = this.stripBundleSuffix(url);
		List<string> dependList = this.getDependList(text);
		dependList.Add(text);
		dependList.Reverse();
		for (int i = 0; i < dependList.Count; i++)
		{
			string url2 = this.AddBundleSuffix(dependList[i]);
			WWW www = this.GetWWW(url2);
			if (www != null)
			{
				www.assetBundle.Unload(false);
			}
			this.DisposeWWW(url2);
		}
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x00032C78 File Offset: 0x00030E78
	public float ProgressOfBundles(string[] bundlefiles)
	{
		if (!this.ConfigLoaded)
		{
			return 0f;
		}
		List<string> list = new List<string>();
		foreach (string text in bundlefiles)
		{
			if (!text.EndsWith("." + this.bmConfiger.bundleSuffix, StringComparison.OrdinalIgnoreCase))
			{
				Debug.LogWarning("ProgressOfBundles only accept bundle files. " + text + " is not a bundle file.");
			}
			else
			{
				list.Add(Path.GetFileNameWithoutExtension(text));
			}
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (string text2 in list)
		{
			foreach (string item in this.getDependList(text2))
			{
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
				}
			}
			if (!hashSet.Contains(text2))
			{
				hashSet.Add(text2);
			}
		}
		long num = 0L;
		long num2 = 0L;
		foreach (string text3 in hashSet)
		{
			if (!this.buildStatesDict.ContainsKey(text3))
			{
				Debug.LogError("Cannot get progress of [" + text3 + "]. It's not such bundle in bundle build states list.");
			}
			else
			{
				long size = this.buildStatesDict[text3].size;
				num2 += size;
				string key = this.formatUrl(this.AddBundleSuffix(text3));
				if (this.processingRequest.ContainsKey(key))
				{
					num += (long)(this.processingRequest[key].www.progress * (float)size);
				}
				if (this.succeedRequest.ContainsKey(key))
				{
					num += size;
				}
			}
		}
		if (num2 == 0L)
		{
			return 0f;
		}
		return (float)num / (float)num2;
	}

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x06001078 RID: 4216 RVA: 0x00032EE4 File Offset: 0x000310E4
	public bool ConfigLoaded
	{
		get
		{
			return this.bundleDict.Count > 0 && this.buildStatesDict.Count > 0 && this.bmConfiger != null;
		}
	}

	// Token: 0x170001A4 RID: 420
	// (get) Token: 0x06001079 RID: 4217 RVA: 0x00032F18 File Offset: 0x00031118
	public string SpamPort
	{
		get
		{
			if (this._spamPort == null)
			{
				this._spamPort = DownloadManager.PlatformToSpamPort(this._currentBuildPlatform);
			}
			return this._spamPort;
		}
	}

	// Token: 0x170001A5 RID: 421
	// (get) Token: 0x0600107A RID: 4218 RVA: 0x00032F48 File Offset: 0x00031148
	public BundleData[] BuiltBundles
	{
		get
		{
			if (this.bundles == null)
			{
				return null;
			}
			return this.bundles.ToArray();
		}
	}

	// Token: 0x170001A6 RID: 422
	// (get) Token: 0x0600107B RID: 4219 RVA: 0x00032F64 File Offset: 0x00031164
	public BundleBuildState[] BuildStates
	{
		get
		{
			if (this.buildStates == null)
			{
				return null;
			}
			return this.buildStates.ToArray();
		}
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x00032F80 File Offset: 0x00031180
	private void SetCurrentPlatform()
	{
		if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor)
		{
			this._currentBuildPlatform = BuildPlatform.Android;
		}
		else
		{
			this._currentBuildPlatform = this.GetRuntimePlatform();
		}
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x00032FB0 File Offset: 0x000311B0
	public void SetConfig(AssetBundleConfigData assetBundleConfigData, Dictionary<string, AssetBundleData> assetBundles)
	{
		Caching.expirationDelay = assetBundleConfigData.ExpirationDelay;
		this.SetCurrentPlatform();
		this.initRootUrl(assetBundleConfigData);
		this.initBMCOnfiger();
		this.bundleDict.Clear();
		this.buildStatesDict.Clear();
		foreach (AssetBundleData assetBundleData in assetBundles.Values)
		{
			BundleData bundleData = new BundleData();
			bundleData.name = assetBundleData.Name;
			bundleData.parent = assetBundleData.Parent;
			this.bundleDict.Add(bundleData.name, bundleData);
			BundleBuildState bundleBuildState = new BundleBuildState();
			bundleBuildState.bundleName = assetBundleData.Name;
			bundleBuildState.version = assetBundleData.Version;
			bundleBuildState.size = assetBundleData.Size;
			this.buildStatesDict.Add(bundleBuildState.bundleName, bundleBuildState);
			if (assetBundleData.Version.Equals(assetBundleData.PackageVersion))
			{
				this.bundlesInPackage.Add(this.AddBundleSuffix(assetBundleData.Name));
			}
		}
		this.assetBundlesDataDict = assetBundles;
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x000330E8 File Offset: 0x000312E8
	private void initBMCOnfiger()
	{
		this.bmConfiger = new BMConfiger();
		this.bmConfiger.deterministicBundle = true;
		this.bmConfiger.downloadThreadsCount = 2;
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x00033110 File Offset: 0x00031310
	private void Update()
	{
		if (!this.ConfigLoaded)
		{
			return;
		}
		if (!Caching.ready)
		{
			return;
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (DownloadManager.WWWRequest wwwrequest in this.processingRequest.Values)
		{
			if (wwwrequest.www.error != null)
			{
				if (wwwrequest.triedTimes - 1 < this.bmConfiger.downloadRetryTime)
				{
					wwwrequest.CreatWWW();
				}
				else
				{
					wwwrequest.error = wwwrequest.www.error;
					list2.Add(wwwrequest.url);
					Debug.LogError(string.Concat(new object[]
					{
						"Download ",
						wwwrequest.url,
						" failed for ",
						wwwrequest.triedTimes,
						" times.\nError: ",
						wwwrequest.www.error
					}));
				}
			}
			else if (wwwrequest.www.isDone)
			{
				list.Add(wwwrequest.url);
			}
		}
		foreach (string key in list)
		{
			this.succeedRequest.Add(key, this.processingRequest[key]);
			this.processingRequest.Remove(key);
		}
		foreach (string key2 in list2)
		{
			if (!this.failedRequest.ContainsKey(key2))
			{
				this.failedRequest.Add(key2, this.processingRequest[key2]);
			}
			this.processingRequest.Remove(key2);
		}
		if (this.waitingRequests.Count != 0)
		{
			for (int i = 0; i < this.waitingRequests.Count; i++)
			{
				DownloadManager.WWWRequest wwwrequest2 = this.waitingRequests[i];
				bool flag = wwwrequest2.bundleData != null && this.isBundleDependenciesFailed(wwwrequest2.bundleData.name, ref wwwrequest2.error);
				if (flag && !this.failedRequest.ContainsKey(wwwrequest2.url))
				{
					this.failedRequest.Add(wwwrequest2.url, wwwrequest2);
				}
			}
			this.waitingRequests.RemoveAll((DownloadManager.WWWRequest request) => request.error != null);
			for (int j = 0; j < this.waitingRequests.Count; j++)
			{
				DownloadManager.WWWRequest wwwrequest3 = this.waitingRequests[j];
				bool flag2 = (wwwrequest3.bundleData == null || this.isBundleDependenciesReady(wwwrequest3.bundleData.name)) && wwwrequest3.bundleData != null && this.IsAssetCached(this.AddBundleSuffix(wwwrequest3.bundleData.name));
				if (flag2)
				{
					wwwrequest3.CreatWWW();
					this.processingRequest.Add(wwwrequest3.url, wwwrequest3);
				}
			}
			this.waitingRequests.RemoveAll((DownloadManager.WWWRequest request) => request.www != null);
			int num = 0;
			while (this.processingRequest.Count < this.bmConfiger.downloadThreadsCount && num < this.waitingRequests.Count)
			{
				DownloadManager.WWWRequest wwwrequest4 = this.waitingRequests[num++];
				bool flag3 = wwwrequest4.bundleData == null || this.isBundleDependenciesReady(wwwrequest4.bundleData.name);
				if (flag3)
				{
					wwwrequest4.CreatWWW();
					this.processingRequest.Add(wwwrequest4.url, wwwrequest4);
				}
			}
			this.waitingRequests.RemoveAll((DownloadManager.WWWRequest request) => request.www != null);
		}
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x00033594 File Offset: 0x00031794
	private bool isBundleDependenciesReady(string bundleName)
	{
		List<string> dependList = this.getDependList(bundleName);
		foreach (string bundleName2 in dependList)
		{
			string key = this.formatUrl(this.AddBundleSuffix(bundleName2));
			if (!this.succeedRequest.ContainsKey(key))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x00033624 File Offset: 0x00031824
	private bool isBundleDependenciesFailed(string bundleName, ref string error)
	{
		List<string> dependList = this.getDependList(bundleName);
		foreach (string bundleName2 in dependList)
		{
			string key = this.formatUrl(this.AddBundleSuffix(bundleName2));
			if (this.failedRequest.ContainsKey(key))
			{
				error = this.failedRequest[key].error;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001082 RID: 4226 RVA: 0x000336C4 File Offset: 0x000318C4
	private void prepareDependBundles(string bundleName)
	{
		List<string> dependList = this.getDependList(bundleName);
		foreach (string bundleName2 in dependList)
		{
			string key = this.formatUrl(this.AddBundleSuffix(bundleName2));
			if (this.succeedRequest.ContainsKey(key))
			{
				AssetBundle assetBundle = this.succeedRequest[key].www.assetBundle;
			}
		}
	}

	// Token: 0x06001083 RID: 4227 RVA: 0x00033760 File Offset: 0x00031960
	private void download(DownloadManager.WWWRequest request)
	{
		if (this.isDownloadingWWW(request.url) || this.succeedRequest.ContainsKey(request.url))
		{
			return;
		}
		if (this.isBundleUrl(request.url))
		{
			string text = this.stripBundleSuffix(request.requestString);
			if (!this.bundleDict.ContainsKey(text))
			{
				Debug.LogError("Cannot download bundle [" + text + "]. It's not in the bundle config.");
				return;
			}
			List<string> dependList = this.getDependList(text);
			foreach (string text2 in dependList)
			{
				string text3 = this.AddBundleSuffix(text2);
				string text4 = this.formatUrl(text3);
				if (!this.processingRequest.ContainsKey(text4) && !this.succeedRequest.ContainsKey(text4))
				{
					DownloadManager.WWWRequest wwwrequest = new DownloadManager.WWWRequest();
					wwwrequest.bundleData = this.bundleDict[text2];
					wwwrequest.bundleBuildState = this.buildStatesDict[text2];
					wwwrequest.requestString = text3;
					wwwrequest.url = text4;
					if (request.priority > wwwrequest.bundleData.priority)
					{
						wwwrequest.priority = request.priority;
					}
					else
					{
						wwwrequest.priority = wwwrequest.bundleData.priority;
					}
					this.addRequestToWaitingList(wwwrequest);
				}
			}
			request.bundleData = this.bundleDict[text];
			request.bundleBuildState = this.buildStatesDict[text];
			if (request.priority == -1)
			{
				request.priority = request.bundleData.priority;
			}
			this.addRequestToWaitingList(request);
		}
		else
		{
			if (request.priority == -1)
			{
				request.priority = 0;
			}
			this.addRequestToWaitingList(request);
		}
	}

	// Token: 0x06001084 RID: 4228 RVA: 0x00033950 File Offset: 0x00031B50
	private bool isInWaitingList(string url)
	{
		foreach (DownloadManager.WWWRequest wwwrequest in this.waitingRequests)
		{
			if (wwwrequest.url == url)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x000339CC File Offset: 0x00031BCC
	private void addRequestToWaitingList(DownloadManager.WWWRequest request)
	{
		if (this.succeedRequest.ContainsKey(request.url) || this.isInWaitingList(request.url))
		{
			return;
		}
		int num = this.waitingRequests.FindIndex((DownloadManager.WWWRequest x) => x.priority < request.priority);
		num = ((num != -1) ? num : this.waitingRequests.Count);
		this.waitingRequests.Insert(num, request);
	}

	// Token: 0x06001086 RID: 4230 RVA: 0x00033A5C File Offset: 0x00031C5C
	private bool isDownloadingWWW(string url)
	{
		foreach (DownloadManager.WWWRequest wwwrequest in this.waitingRequests)
		{
			if (wwwrequest.url == url)
			{
				return true;
			}
		}
		return this.processingRequest.ContainsKey(url);
	}

	// Token: 0x06001087 RID: 4231 RVA: 0x00033AE4 File Offset: 0x00031CE4
	private bool isInBeforeInitList(string url)
	{
		foreach (DownloadManager.WWWRequest wwwrequest in this.requestedBeforeInit)
		{
			if (wwwrequest.url == url)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001088 RID: 4232 RVA: 0x00033B60 File Offset: 0x00031D60
	private List<string> getDependList(string bundle)
	{
		if (!this.ConfigLoaded)
		{
			Debug.LogError("getDependList() should be call after download manger inited");
			return null;
		}
		List<string> list = new List<string>();
		if (!this.bundleDict.ContainsKey(bundle))
		{
			Debug.LogError("Cannot find parent bundle [" + bundle + "], Please check your bundle config.");
			return list;
		}
		while (this.bundleDict[bundle].parent != string.Empty)
		{
			bundle = this.bundleDict[bundle].parent;
			if (!this.bundleDict.ContainsKey(bundle))
			{
				Debug.LogError("Cannot find parent bundle [" + bundle + "], Please check your bundle config.");
				break;
			}
			list.Add(bundle);
		}
		list.Reverse();
		return list;
	}

	// Token: 0x06001089 RID: 4233 RVA: 0x00033C28 File Offset: 0x00031E28
	public bool IsInBundle(string bundle)
	{
		return this.bundleDict.ContainsKey(bundle);
	}

	// Token: 0x0600108A RID: 4234 RVA: 0x00033C38 File Offset: 0x00031E38
	public BuildPlatform GetRuntimePlatform()
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.WindowsEditor)
		{
			return BuildPlatform.Standalones;
		}
		if (Application.platform == RuntimePlatform.OSXWebPlayer || Application.platform == RuntimePlatform.WindowsWebPlayer)
		{
			return BuildPlatform.WebPlayer;
		}
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return BuildPlatform.IOS;
		}
		if (Application.platform == RuntimePlatform.Android)
		{
			return BuildPlatform.Android;
		}
		Debug.LogError("Platform " + Application.platform + " is not supported by BundleManager.");
		return BuildPlatform.Standalones;
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x00033CC4 File Offset: 0x00031EC4
	public void RegisterDownloadAndNotify(string assetbundle, UnityEngine.Object objectBundle, Action callback)
	{
		this._assetBundlesDownloaded.Add(objectBundle, callback);
		base.StartCoroutine(this.DownloadAndNotify(assetbundle, objectBundle));
	}

	// Token: 0x0600108C RID: 4236 RVA: 0x00033CE4 File Offset: 0x00031EE4
	public void UnregisterDownloadAndNotify(UnityEngine.Object objectBundle)
	{
		if (this._assetBundlesDownloaded.ContainsKey(objectBundle))
		{
			this._assetBundlesDownloaded.Remove(objectBundle);
		}
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x00033D04 File Offset: 0x00031F04
	private IEnumerator DownloadAndNotify(string prefabDependentAssetBundleName, UnityEngine.Object objectBundle)
	{
		yield return base.StartCoroutine(this.WaitDownload(prefabDependentAssetBundleName, 5));
		if (this.GetError(prefabDependentAssetBundleName) == null && this._assetBundlesDownloaded.ContainsKey(objectBundle))
		{
			this._assetBundlesDownloaded[objectBundle]();
			this._assetBundlesDownloaded.Remove(objectBundle);
		}
		this.DisposeWWW(prefabDependentAssetBundleName);
		yield break;
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x00033D3C File Offset: 0x00031F3C
	private void initRootUrl(AssetBundleConfigData assetBundleConfigData)
	{
		Uri uri = new Uri(assetBundleConfigData.StaticsProdAndroidUrl);
		this.downloadRootUrl = uri.AbsoluteUri + "/" + this.SpamPort;
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x00033D74 File Offset: 0x00031F74
	private string formatUrl(string urlstr)
	{
		Uri uri;
		if (this.bundlesInPackage.Contains(urlstr))
		{
			uri = new Uri(string.Concat(new string[]
			{
				Application.streamingAssetsPath,
				"/",
				this.SpamPort,
				"/",
				urlstr
			}));
			return uri.AbsoluteUri;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(urlstr);
		if (this.assetBundlesDataDict.ContainsKey(fileNameWithoutExtension))
		{
			AssetBundleData assetBundleData = this.assetBundlesDataDict[fileNameWithoutExtension];
			string str = string.Empty;
			if (!string.IsNullOrEmpty(assetBundleData.Prefix))
			{
				str = string.Format("{0}/", assetBundleData.Prefix);
			}
			string str2 = string.Format("v{0}/", assetBundleData.Version.ToString());
			urlstr = str + str2 + urlstr;
		}
		if (!this.isAbsoluteUrl(urlstr))
		{
			uri = new Uri(new Uri(this.downloadRootUrl + '/'), urlstr);
		}
		else
		{
			uri = new Uri(urlstr);
		}
		return uri.AbsoluteUri;
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x00033E80 File Offset: 0x00032080
	private bool isAbsoluteUrl(string url)
	{
		Uri uri;
		return Uri.TryCreate(url, UriKind.Absolute, out uri);
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x00033E98 File Offset: 0x00032098
	private bool isBundleUrl(string url)
	{
		return string.Compare(Path.GetExtension(url), "." + this.bmConfiger.bundleSuffix, StringComparison.OrdinalIgnoreCase) == 0;
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x00033ECC File Offset: 0x000320CC
	private string stripBundleSuffix(string requestString)
	{
		return requestString.Substring(0, requestString.Length - this.bmConfiger.bundleSuffix.Length - 1);
	}

	// Token: 0x06001093 RID: 4243 RVA: 0x00033EFC File Offset: 0x000320FC
	public string AddBundleSuffix(string bundleName)
	{
		if (this.bmConfiger != null)
		{
			return bundleName + "." + this.bmConfiger.bundleSuffix;
		}
		Debug.LogError("DownloadManager : Config not loaded properly, downloading bundles might not work as expected.");
		return bundleName;
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x00033F2C File Offset: 0x0003212C
	public GameObject GetGOWithLinkedBehaviours(WWW www, string path)
	{
		GameObject gameObject = null;
		if (www != null)
		{
			if (www.assetBundle != null)
			{
				gameObject = (www.assetBundle.LoadAsset(path, typeof(GameObject)) as GameObject);
				if (gameObject != null)
				{
					this.LinkBehaviours(gameObject, path, www.assetBundle);
				}
				else
				{
					Debug.LogError("go is NULL!! Path: " + path);
				}
			}
			else
			{
				Debug.LogError("www.assetBundle is NULL!! Path: " + path);
			}
		}
		else
		{
			Debug.LogError("WWW is NULL!! Path: " + path);
		}
		return gameObject;
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x00033FC8 File Offset: 0x000321C8
	public void LinkBehavioursForMainAsset(GameObject mainAsset, AssetBundle bundle)
	{
		string b = mainAsset.name + "_JSON_Data";
		TextAsset jsonDataAsset = null;
		int num = 0;
		foreach (UnityEngine.Object @object in bundle.LoadAllAssets(typeof(TextAsset)))
		{
			if (@object.name == b)
			{
				if (num > 0)
				{
					throw new Exception(string.Format("Main asset '{0}' in bundle '{1}' has a duplicated name and cannot be deserialized.", mainAsset.name, bundle.name));
				}
				jsonDataAsset = (@object as TextAsset);
				num++;
			}
		}
		this.LinkBehaviours(mainAsset, jsonDataAsset);
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x00034064 File Offset: 0x00032264
	public void LinkBehaviours(GameObject go, string path, AssetBundle bundle)
	{
		string text = path;
		if (text.StartsWith("Assets/"))
		{
			text = text.Substring(text.IndexOf("/") + 1);
		}
		text += "_JSON_Data";
		TextAsset jsonDataAsset = bundle.LoadAsset(text, typeof(TextAsset)) as TextAsset;
		this.LinkBehaviours(go, jsonDataAsset);
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x000340C4 File Offset: 0x000322C4
	private void LinkBehaviours(GameObject go, TextAsset jsonDataAsset)
	{
		if (jsonDataAsset != null)
		{
			Debug.Log(" -> Loading JSON data asset: " + jsonDataAsset.name);
			ComponentHelper.RemoveAllBehaviours(go, true);
			ComponentHelper.DeserializeObject(go, jsonDataAsset.text, null);
		}
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x00034108 File Offset: 0x00032308
	public bool IsAssetCached(string bundleFile)
	{
		if (this.IsAssetInPackage(bundleFile))
		{
			return true;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(bundleFile);
		return this.buildStatesDict.ContainsKey(fileNameWithoutExtension) && Caching.IsVersionCached(bundleFile, this.buildStatesDict[fileNameWithoutExtension].version);
	}

	// Token: 0x06001099 RID: 4249 RVA: 0x00034154 File Offset: 0x00032354
	public bool IsAssetInPackage(string bundleFile)
	{
		return this.bundlesInPackage.Contains(bundleFile);
	}

	// Token: 0x170001A7 RID: 423
	// (get) Token: 0x0600109A RID: 4250 RVA: 0x00034164 File Offset: 0x00032364
	public static DownloadManager Instance
	{
		get
		{
			if (DownloadManager.instance == null)
			{
				DownloadManager.instance = new GameObject("DownloadManager").AddComponent<DownloadManager>();
				UnityEngine.Object.DontDestroyOnLoad(DownloadManager.instance.gameObject);
			}
			return DownloadManager.instance;
		}
	}

	// Token: 0x170001A8 RID: 424
	// (get) Token: 0x0600109B RID: 4251 RVA: 0x000341AC File Offset: 0x000323AC
	public static bool IsValid
	{
		get
		{
			return DownloadManager.instance != null;
		}
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x000341BC File Offset: 0x000323BC
	private static string PlatformToSpamPort(BuildPlatform platform)
	{
		string text;
		if (platform != BuildPlatform.IOS)
		{
			if (platform != BuildPlatform.Android)
			{
				text = DownloadManager.PlatformToSpamPort(BuildPlatform.IOS);
				text = DownloadManager.PlatformToSpamPort(BuildPlatform.Android);
				Debug.LogWarning(string.Format("Unsupported targetted platform for asset bundles '{0}'. Defaulting to '{1}'.", platform.ToString(), text));
			}
			else
			{
				text = "Android_" + BMUrls.GetBestTextureFormatSupport();
			}
		}
		else
		{
			text = "IOS";
		}
		return text.ToLowerInvariant();
	}

	// Token: 0x0600109D RID: 4253 RVA: 0x00034234 File Offset: 0x00032434
	public string GetCardDefinititionImage(string dir)
	{
		return (!RenderData.IsUltraTablet) ? ((!RenderData.CheckIfHD()) ? (dir + "_sd") : (dir + "_hd")) : (dir + "_uhd");
	}

	// Token: 0x0600109E RID: 4254 RVA: 0x00034280 File Offset: 0x00032480
	public string GetDefinititionImage(string dir)
	{
		return (!RenderData.CheckIfHD()) ? (dir + "_sd") : (dir + "_hd");
	}

	// Token: 0x0400098F RID: 2447
	private Dictionary<UnityEngine.Object, Action> _assetBundlesDownloaded = new Dictionary<UnityEngine.Object, Action>();

	// Token: 0x04000990 RID: 2448
	private List<BundleData> bundles;

	// Token: 0x04000991 RID: 2449
	private List<BundleBuildState> buildStates;

	// Token: 0x04000992 RID: 2450
	private BMConfiger bmConfiger;

	// Token: 0x04000993 RID: 2451
	private string downloadRootUrl;

	// Token: 0x04000994 RID: 2452
	private BuildPlatform _currentBuildPlatform;

	// Token: 0x04000995 RID: 2453
	private string _spamPort;

	// Token: 0x04000996 RID: 2454
	private Dictionary<string, BundleData> bundleDict = new Dictionary<string, BundleData>();

	// Token: 0x04000997 RID: 2455
	private Dictionary<string, BundleBuildState> buildStatesDict = new Dictionary<string, BundleBuildState>();

	// Token: 0x04000998 RID: 2456
	private HashSet<string> bundlesInPackage = new HashSet<string>();

	// Token: 0x04000999 RID: 2457
	private Dictionary<string, AssetBundleData> assetBundlesDataDict = new Dictionary<string, AssetBundleData>();

	// Token: 0x0400099A RID: 2458
	private Dictionary<string, DownloadManager.WWWRequest> processingRequest = new Dictionary<string, DownloadManager.WWWRequest>();

	// Token: 0x0400099B RID: 2459
	private Dictionary<string, DownloadManager.WWWRequest> succeedRequest = new Dictionary<string, DownloadManager.WWWRequest>();

	// Token: 0x0400099C RID: 2460
	private Dictionary<string, DownloadManager.WWWRequest> failedRequest = new Dictionary<string, DownloadManager.WWWRequest>();

	// Token: 0x0400099D RID: 2461
	private List<DownloadManager.WWWRequest> waitingRequests = new List<DownloadManager.WWWRequest>();

	// Token: 0x0400099E RID: 2462
	private List<DownloadManager.WWWRequest> requestedBeforeInit = new List<DownloadManager.WWWRequest>();

	// Token: 0x0400099F RID: 2463
	private static DownloadManager instance;

	// Token: 0x020001FE RID: 510
	private class WWWRequest
	{
		// Token: 0x060010A3 RID: 4259 RVA: 0x000342F8 File Offset: 0x000324F8
		public void CreatWWW()
		{
			this.triedTimes++;
			if (DownloadManager.instance.bmConfiger.useCache && this.bundleBuildState != null)
			{
				if (DownloadManager.instance.bmConfiger.useCRC)
				{
					this.www = WWW.LoadFromCacheOrDownload(this.url, this.bundleBuildState.version, this.bundleBuildState.crc);
				}
				else
				{
					this.www = WWW.LoadFromCacheOrDownload(this.url, this.bundleBuildState.version);
				}
			}
			else
			{
				this.www = new WWW(this.url);
			}
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x000343A4 File Offset: 0x000325A4
		public void Dispose()
		{
			if (this.www != null)
			{
				this.www.Dispose();
			}
		}

		// Token: 0x040009A3 RID: 2467
		public string requestString = string.Empty;

		// Token: 0x040009A4 RID: 2468
		public string url = string.Empty;

		// Token: 0x040009A5 RID: 2469
		public int triedTimes;

		// Token: 0x040009A6 RID: 2470
		public int priority;

		// Token: 0x040009A7 RID: 2471
		public BundleData bundleData;

		// Token: 0x040009A8 RID: 2472
		public BundleBuildState bundleBuildState;

		// Token: 0x040009A9 RID: 2473
		public WWW www;

		// Token: 0x040009AA RID: 2474
		public string error;
	}

	// Token: 0x020001FF RID: 511
	public class SpamData
	{
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060010A6 RID: 4262 RVA: 0x000343C4 File Offset: 0x000325C4
		public static DownloadManager.SpamData Instance
		{
			get
			{
				if (DownloadManager.SpamData._instance == null)
				{
					string path = Path.Combine(Application.streamingAssetsPath, "json/spamData.json");
					string json = FileUtils.ReadAllText(path);
					DownloadManager.SpamData._instance = JsonMapper.ToObject<DownloadManager.SpamData>(json);
				}
				return DownloadManager.SpamData._instance;
			}
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x00034404 File Offset: 0x00032604
		public static string ClientToPath(string client)
		{
			return "v" + client.Replace(".", "_");
		}

		// Token: 0x040009AB RID: 2475
		[NonSerialized]
		private static DownloadManager.SpamData _instance;

		// Token: 0x040009AC RID: 2476
		public string client;

		// Token: 0x040009AD RID: 2477
		public string project;
	}
}
