using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x020005AC RID: 1452
	public class SceneManager : MonoBehaviourSingleton<SceneManager>
	{
		// Token: 0x1400008A RID: 138
		// (add) Token: 0x060031DF RID: 12767 RVA: 0x000D8D14 File Offset: 0x000D6F14
		// (remove) Token: 0x060031E0 RID: 12768 RVA: 0x000D8D30 File Offset: 0x000D6F30
		public event EventHandler<SceneLoadingArgs> SceneWillLoad;

		// Token: 0x1400008B RID: 139
		// (add) Token: 0x060031E1 RID: 12769 RVA: 0x000D8D4C File Offset: 0x000D6F4C
		// (remove) Token: 0x060031E2 RID: 12770 RVA: 0x000D8D68 File Offset: 0x000D6F68
		public event EventHandler<SceneLoadingArgs> SceneDidLoad;

		// Token: 0x1400008C RID: 140
		// (add) Token: 0x060031E3 RID: 12771 RVA: 0x000D8D84 File Offset: 0x000D6F84
		// (remove) Token: 0x060031E4 RID: 12772 RVA: 0x000D8D88 File Offset: 0x000D6F88
		public event EventHandler<SceneLoadingArgs> AsyncSceneLoadingProgress
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x060031E5 RID: 12773 RVA: 0x000D8D8C File Offset: 0x000D6F8C
		// (set) Token: 0x060031E6 RID: 12774 RVA: 0x000D8D94 File Offset: 0x000D6F94
		private SceneLoadingArgs CurrentlyLoadingSceneArgs { get; set; }

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x060031E7 RID: 12775 RVA: 0x000D8DA0 File Offset: 0x000D6FA0
		public string InitialSceneName
		{
			get
			{
				return this._initialSceneName;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x060031E8 RID: 12776 RVA: 0x000D8DA8 File Offset: 0x000D6FA8
		public int InitialSceneIndex
		{
			get
			{
				return this._initialSceneIndex;
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060031E9 RID: 12777 RVA: 0x000D8DB0 File Offset: 0x000D6FB0
		public bool IsLoadingScene
		{
			get
			{
				return this.CurrentlyLoadingSceneArgs != null;
			}
		}

		// Token: 0x060031EA RID: 12778 RVA: 0x000D8DC0 File Offset: 0x000D6FC0
		public void AddScene(string sceneName, Action<SceneLoadingArgs> finishedCallback = null)
		{
			SceneLoadingArgs sceneLoadingArgs = new SceneLoadingArgs(sceneName, true, false, finishedCallback);
			base.PrintLog("Start {0}", new object[]
			{
				sceneLoadingArgs
			});
			this.OnSceneWillLoad(sceneLoadingArgs);
			Application.LoadLevelAdditive(sceneLoadingArgs.SceneName);
			base.StartCoroutine(this.WaitOneFrameUntilSceneIsAvailableCO(sceneLoadingArgs));
		}

		// Token: 0x060031EB RID: 12779 RVA: 0x000D8E0C File Offset: 0x000D700C
		public void AddScenes(IList<string> sceneNames, Action<SceneLoadingArgs> finishedCallback = null)
		{
			if (sceneNames.Count <= 0)
			{
				return;
			}
			int num = 0;
			SceneLoadingArgs sceneLoadingArgs;
			do
			{
				sceneLoadingArgs = new SceneLoadingArgs(sceneNames[num], true, false, finishedCallback);
				base.PrintLog("Start {0}", new object[]
				{
					sceneLoadingArgs
				});
				this.OnSceneWillLoad(sceneLoadingArgs);
				Application.LoadLevelAdditive(sceneLoadingArgs.SceneName);
				this.CurrentlyLoadingSceneArgs = null;
				num++;
			}
			while (num < sceneNames.Count);
			this.CurrentlyLoadingSceneArgs = sceneLoadingArgs;
			base.StartCoroutine(this.WaitOneFrameUntilSceneIsAvailableCO(sceneLoadingArgs));
		}

		// Token: 0x060031EC RID: 12780 RVA: 0x000D8E90 File Offset: 0x000D7090
		public void AddSceneAsync(string sceneName, Action<SceneLoadingArgs> finishedCallback = null)
		{
			this.AddSceneAsyncInternal(sceneName, true, finishedCallback);
		}

		// Token: 0x060031ED RID: 12781 RVA: 0x000D8E9C File Offset: 0x000D709C
		public void AddSceneAsyncWaitActivation(string sceneName, Action<SceneLoadingArgs> finishedCallback)
		{
			this.AddSceneAsyncInternal(sceneName, false, finishedCallback);
		}

		// Token: 0x060031EE RID: 12782 RVA: 0x000D8EA8 File Offset: 0x000D70A8
		public void ChangeSceneTo(string sceneName, Action<SceneLoadingArgs> finishedCallback = null)
		{
			SceneLoadingArgs sceneLoadingArgs = new SceneLoadingArgs(sceneName, false, false, finishedCallback);
			base.PrintLog("Start {0}", new object[]
			{
				sceneLoadingArgs
			});
			this.OnSceneWillLoad(sceneLoadingArgs);
			Application.LoadLevel(sceneLoadingArgs.SceneName);
			base.StartCoroutine(this.WaitOneFrameUntilSceneIsAvailableCO(sceneLoadingArgs));
		}

		// Token: 0x060031EF RID: 12783 RVA: 0x000D8EF4 File Offset: 0x000D70F4
		public void ChangeSceneToAsync(string sceneName, bool activateOnLoad, Action<SceneLoadingArgs> finishedCallback)
		{
			SceneLoadingArgs sceneLoadingArgs = new SceneLoadingArgs(sceneName, false, true, finishedCallback);
			base.PrintLog("Start {0}", new object[]
			{
				sceneLoadingArgs
			});
			this.OnSceneWillLoad(sceneLoadingArgs);
			base.StartCoroutine(this.LoadLevelAsyncCO(activateOnLoad));
		}

		// Token: 0x060031F0 RID: 12784 RVA: 0x000D8F38 File Offset: 0x000D7138
		public bool IsThisSceneLoaded(string sceneName)
		{
			return this._loadedScenes.Contains(sceneName);
		}

		// Token: 0x060031F1 RID: 12785 RVA: 0x000D8F48 File Offset: 0x000D7148
		protected override void SingletonAwakened()
		{
			this._initialSceneName = Application.loadedLevelName;
			this._initialSceneIndex = Application.loadedLevel;
			this._loadedScenes.Add(this._initialSceneName);
			base.PrintLog("Game started with scene {0}", new object[]
			{
				this._initialSceneName
			});
		}

		// Token: 0x060031F2 RID: 12786 RVA: 0x000D8F98 File Offset: 0x000D7198
		private void AddSceneAsyncInternal(string sceneName, bool activateOnLoad, Action<SceneLoadingArgs> finishedCallback)
		{
			SceneLoadingArgs sceneLoadingArgs = new SceneLoadingArgs(sceneName, true, true, finishedCallback);
			base.PrintLog("Start {0}", new object[]
			{
				sceneLoadingArgs
			});
			this.OnSceneWillLoad(sceneLoadingArgs);
			base.StartCoroutine(this.LoadLevelAsyncCO(activateOnLoad));
		}

		// Token: 0x060031F3 RID: 12787 RVA: 0x000D8FDC File Offset: 0x000D71DC
		private IEnumerator LoadLevelAsyncCO(bool activateOnLoad)
		{
			AsyncOperation asyncOp = (!this.CurrentlyLoadingSceneArgs.IsSceneLoadedAdditive) ? Application.LoadLevelAsync(this.CurrentlyLoadingSceneArgs.SceneName) : Application.LoadLevelAdditiveAsync(this.CurrentlyLoadingSceneArgs.SceneName);
			asyncOp.allowSceneActivation = activateOnLoad;
			this.CurrentlyLoadingSceneArgs.SaveAsyncOperationReference(asyncOp);
			while (!this.IsSceneLoaded(asyncOp))
			{
				this.CurrentlyLoadingSceneArgs.NotifySceneLoadingProgress(asyncOp.progress);
				yield return null;
			}
			if (!asyncOp.allowSceneActivation)
			{
				this.CurrentlyLoadingSceneArgs.NotifySceneLoaded();
			}
			while (!asyncOp.allowSceneActivation)
			{
				yield return null;
			}
			this.OnSceneDidLoad();
			yield break;
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x000D9008 File Offset: 0x000D7208
		private bool IsSceneLoaded(AsyncOperation asyncOp)
		{
			if (!asyncOp.allowSceneActivation)
			{
				return asyncOp.progress >= this.PercentTriggerSceneLoaded;
			}
			return asyncOp.isDone;
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x000D9030 File Offset: 0x000D7230
		private IEnumerator WaitOneFrameUntilSceneIsAvailableCO(SceneLoadingArgs eventArgs)
		{
			yield return null;
			this.OnSceneDidLoad();
			yield break;
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x000D904C File Offset: 0x000D724C
		private void OnSceneDidLoad()
		{
			if (!this.CurrentlyLoadingSceneArgs.IsSceneLoadedAdditive)
			{
				this._loadedScenes.Clear();
			}
			this._loadedScenes.Add(this.CurrentlyLoadingSceneArgs.SceneName);
			SceneLoadingArgs currentlyLoadingSceneArgs = this.CurrentlyLoadingSceneArgs;
			this.CurrentlyLoadingSceneArgs = null;
			currentlyLoadingSceneArgs.NotifySceneLoadedAndActive();
			if (this.SceneDidLoad != null)
			{
				this.SceneDidLoad(this, currentlyLoadingSceneArgs);
			}
			base.PrintLog("Loaded {0}", new object[]
			{
				currentlyLoadingSceneArgs
			});
		}

		// Token: 0x060031F7 RID: 12791 RVA: 0x000D90CC File Offset: 0x000D72CC
		private void OnSceneWillLoad(SceneLoadingArgs args)
		{
			if (this.IsLoadingScene)
			{
				throw new Exception(string.Format("Could not load {0}: Already loading {1}", args, this.CurrentlyLoadingSceneArgs));
			}
			this.CurrentlyLoadingSceneArgs = args;
			if (this.SceneWillLoad != null)
			{
				this.SceneWillLoad(this, this.CurrentlyLoadingSceneArgs);
			}
		}

		// Token: 0x04002298 RID: 8856
		[Range(0.8f, 1f)]
		public float PercentTriggerSceneLoaded = 0.9f;

		// Token: 0x04002299 RID: 8857
		private string _initialSceneName;

		// Token: 0x0400229A RID: 8858
		private int _initialSceneIndex;

		// Token: 0x0400229B RID: 8859
		private List<string> _loadedScenes = new List<string>();
	}
}
