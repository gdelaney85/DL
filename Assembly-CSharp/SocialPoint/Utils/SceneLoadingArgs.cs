using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x020005AB RID: 1451
	public class SceneLoadingArgs : EventArgs
	{
		// Token: 0x060031C7 RID: 12743 RVA: 0x000D8A0C File Offset: 0x000D6C0C
		public SceneLoadingArgs(string sceneName, bool loadAdditive, bool loadAsync, Action<SceneLoadingArgs> loadSceneStepCallback)
		{
			if (string.IsNullOrEmpty(sceneName))
			{
				throw new ArgumentNullException("sceneName");
			}
			this._id = SceneLoadingArgs.NextId++;
			this._startTime = DateTime.Now.Ticks / 10000L;
			this._loadSceneStepCallback = loadSceneStepCallback;
			this.SceneName = sceneName;
			this.IsSceneLoadedAdditive = loadAdditive;
			this.IsSceneLoadedAsync = loadAsync;
		}

		// Token: 0x060031C9 RID: 12745 RVA: 0x000D8A88 File Offset: 0x000D6C88
		internal void SaveAsyncOperationReference(AsyncOperation asyncOp)
		{
			this._asyncOp = asyncOp;
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x060031CA RID: 12746 RVA: 0x000D8A94 File Offset: 0x000D6C94
		// (set) Token: 0x060031CB RID: 12747 RVA: 0x000D8A9C File Offset: 0x000D6C9C
		public string SceneName { get; private set; }

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x060031CC RID: 12748 RVA: 0x000D8AA8 File Offset: 0x000D6CA8
		// (set) Token: 0x060031CD RID: 12749 RVA: 0x000D8AB0 File Offset: 0x000D6CB0
		public bool IsSceneLoadedAdditive { get; private set; }

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x060031CE RID: 12750 RVA: 0x000D8ABC File Offset: 0x000D6CBC
		// (set) Token: 0x060031CF RID: 12751 RVA: 0x000D8AC4 File Offset: 0x000D6CC4
		public bool IsSceneLoadedAsync { get; private set; }

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x060031D0 RID: 12752 RVA: 0x000D8AD0 File Offset: 0x000D6CD0
		// (set) Token: 0x060031D1 RID: 12753 RVA: 0x000D8AD8 File Offset: 0x000D6CD8
		public float LoadingProgress { get; private set; }

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x060031D2 RID: 12754 RVA: 0x000D8AE4 File Offset: 0x000D6CE4
		// (set) Token: 0x060031D3 RID: 12755 RVA: 0x000D8AEC File Offset: 0x000D6CEC
		public bool IsSceneLoaded { get; private set; }

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x060031D4 RID: 12756 RVA: 0x000D8AF8 File Offset: 0x000D6CF8
		// (set) Token: 0x060031D5 RID: 12757 RVA: 0x000D8B00 File Offset: 0x000D6D00
		public bool IsSceneActivated { get; private set; }

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x060031D6 RID: 12758 RVA: 0x000D8B0C File Offset: 0x000D6D0C
		public bool IsSceneActivatedOnLoad
		{
			get
			{
				return this._asyncOp == null || this._asyncOp.allowSceneActivation;
			}
		}

		// Token: 0x060031D7 RID: 12759 RVA: 0x000D8B2C File Offset: 0x000D6D2C
		public void ActivateScene()
		{
			if (this._asyncOp == null)
			{
				return;
			}
			this._asyncOp.allowSceneActivation = true;
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x060031D8 RID: 12760 RVA: 0x000D8B48 File Offset: 0x000D6D48
		public long ElapsedMsecs
		{
			get
			{
				if (this.IsSceneLoaded)
				{
					return this._endTime - this._startTime;
				}
				return DateTime.Now.Ticks / 10000L - this._startTime;
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x060031D9 RID: 12761 RVA: 0x000D8B8C File Offset: 0x000D6D8C
		public long EndTime
		{
			get
			{
				return (!this.IsSceneLoaded) ? 0L : this._endTime;
			}
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x000D8BA8 File Offset: 0x000D6DA8
		internal void NotifySceneLoadingProgress(float progress)
		{
			if (this.IsSceneLoaded)
			{
				throw new Exception("Scene load finished, Progress update not allowed");
			}
			this.LoadingProgress = progress;
			if (this._loadSceneStepCallback != null)
			{
				this._loadSceneStepCallback(this);
			}
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x000D8BEC File Offset: 0x000D6DEC
		internal void NotifySceneLoaded()
		{
			this.IsSceneLoaded = true;
			this.LoadingProgress = 1f;
			if (this._loadSceneStepCallback != null)
			{
				this._loadSceneStepCallback(this);
			}
		}

		// Token: 0x060031DC RID: 12764 RVA: 0x000D8C18 File Offset: 0x000D6E18
		internal void NotifySceneLoadedAndActive()
		{
			if (this.IsSceneLoaded)
			{
				return;
			}
			this.IsSceneLoaded = true;
			this.IsSceneActivated = true;
			this.LoadingProgress = 1f;
			this._endTime = DateTime.Now.Ticks / 10000L;
			this._asyncOp = null;
			if (this._loadSceneStepCallback != null)
			{
				this._loadSceneStepCallback(this);
			}
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x000D8C84 File Offset: 0x000D6E84
		public override string ToString()
		{
			return string.Format("Scene \"{0}\"{1}{2} Id:{3}", new object[]
			{
				this.SceneName,
				(!this.IsSceneLoadedAdditive) ? string.Empty : " Additive",
				(!this.IsSceneLoadedAsync) ? string.Empty : " Async",
				this._id
			});
		}

		// Token: 0x0400228C RID: 8844
		private long _startTime;

		// Token: 0x0400228D RID: 8845
		private long _endTime;

		// Token: 0x0400228E RID: 8846
		private static int NextId = 1;

		// Token: 0x0400228F RID: 8847
		private int _id;

		// Token: 0x04002290 RID: 8848
		private Action<SceneLoadingArgs> _loadSceneStepCallback;

		// Token: 0x04002291 RID: 8849
		private AsyncOperation _asyncOp;
	}
}
