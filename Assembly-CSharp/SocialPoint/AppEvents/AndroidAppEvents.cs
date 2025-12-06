using System;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.AppEvents
{
	// Token: 0x0200043B RID: 1083
	public class AndroidAppEvents : BaseAppEvents
	{
		// Token: 0x060023DD RID: 9181 RVA: 0x000AC8F4 File Offset: 0x000AAAF4
		private void Awake()
		{
			AndroidContext.CurrentApplication.Call("registerActivityLifecycleCallbacks", new object[]
			{
				new AndroidAppEvents.ApplicationLifecycleDelegate(this)
			});
			AndroidContext.CurrentActivity.Call("registerComponentCallbacks", new object[]
			{
				new AndroidAppEvents.MemoryTrimListener(this)
			});
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x000AC940 File Offset: 0x000AAB40
		private void Start()
		{
			this.DispatchMainThread(new Action(this.StartDispatched));
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x000AC954 File Offset: 0x000AAB54
		private void StartDispatched()
		{
			this.UpdateSource();
			base.OnOpenedFromSource(this.Source);
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x000AC968 File Offset: 0x000AAB68
		private void UpdateSource()
		{
			string sourceString = AndroidContext.CurrentActivity.Call<string>("collectApplicationSource", new object[0]);
			base.Source = new AppSource(sourceString);
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x000AC998 File Offset: 0x000AAB98
		private void LateUpdate()
		{
			this.DispatchPending();
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x000AC9A0 File Offset: 0x000AABA0
		private void OnApplicationPause(bool pause)
		{
			this.DispatchPending();
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x000AC9A8 File Offset: 0x000AABA8
		private void DispatchPending()
		{
			if (this._dispatched != null)
			{
				this._dispatched();
				this._dispatched = null;
			}
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x000AC9C8 File Offset: 0x000AABC8
		private void DispatchMainThread(Action action)
		{
			this._dispatched = (Action)Delegate.Combine(this._dispatched, action);
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x000AC9E4 File Offset: 0x000AABE4
		public void OnActivityResumed(bool stopped)
		{
			this.DispatchMainThread(delegate
			{
				this.OnActivityResumedDispatched(stopped);
			});
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x000ACA18 File Offset: 0x000AAC18
		private void OnActivityResumedDispatched(bool stopped)
		{
			if (stopped)
			{
				base.OnWasOnBackground();
				this.UpdateSource();
				base.OnOpenedFromSource(this.Source);
			}
			else
			{
				base.OnWasCovered();
			}
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x000ACA50 File Offset: 0x000AAC50
		public void OnActivityPaused()
		{
			this.DispatchMainThread(new Action(this.OnActivityPausedDispatched));
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x000ACA64 File Offset: 0x000AAC64
		private void OnActivityPausedDispatched()
		{
			base.OnWillGoBackground();
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x000ACA6C File Offset: 0x000AAC6C
		public void OnMemoryWarning()
		{
			this.DispatchMainThread(new Action(base.OnReceivedMemoryWarning));
		}

		// Token: 0x04001B06 RID: 6918
		private Action _dispatched;

		// Token: 0x0200043C RID: 1084
		private class ApplicationLifecycleDelegate : AndroidJavaProxy
		{
			// Token: 0x060023EA RID: 9194 RVA: 0x000ACA80 File Offset: 0x000AAC80
			public ApplicationLifecycleDelegate(AndroidAppEvents appEvents) : base("android.app.Application$ActivityLifecycleCallbacks")
			{
				this._appEvents = appEvents;
			}

			// Token: 0x060023EB RID: 9195 RVA: 0x000ACA94 File Offset: 0x000AAC94
			public void onActivityCreated(AndroidJavaObject activity, AndroidJavaObject savedInstanceState)
			{
			}

			// Token: 0x060023EC RID: 9196 RVA: 0x000ACA98 File Offset: 0x000AAC98
			public void onActivityDestroyed(AndroidJavaObject activity)
			{
			}

			// Token: 0x060023ED RID: 9197 RVA: 0x000ACA9C File Offset: 0x000AAC9C
			public void onActivityPaused(AndroidJavaObject activity)
			{
				this._appEvents.OnActivityPaused();
			}

			// Token: 0x060023EE RID: 9198 RVA: 0x000ACAAC File Offset: 0x000AACAC
			public void onActivityResumed(AndroidJavaObject activity)
			{
				this._appEvents.OnActivityResumed(this.WasStopped);
				this.WasStopped = false;
			}

			// Token: 0x060023EF RID: 9199 RVA: 0x000ACAC8 File Offset: 0x000AACC8
			public void onActivitySaveInstanceState(AndroidJavaObject activity, AndroidJavaObject outState)
			{
			}

			// Token: 0x060023F0 RID: 9200 RVA: 0x000ACACC File Offset: 0x000AACCC
			public void onActivityStarted(AndroidJavaObject activity)
			{
			}

			// Token: 0x060023F1 RID: 9201 RVA: 0x000ACAD0 File Offset: 0x000AACD0
			public void onActivityStopped(AndroidJavaObject activity)
			{
				this.WasStopped = true;
			}

			// Token: 0x04001B07 RID: 6919
			private const string JavaInterface = "android.app.Application$ActivityLifecycleCallbacks";

			// Token: 0x04001B08 RID: 6920
			private AndroidAppEvents _appEvents;

			// Token: 0x04001B09 RID: 6921
			private bool WasStopped;
		}

		// Token: 0x0200043D RID: 1085
		private class MemoryTrimListener : AndroidJavaProxy
		{
			// Token: 0x060023F2 RID: 9202 RVA: 0x000ACADC File Offset: 0x000AACDC
			public MemoryTrimListener(AndroidAppEvents appEvents) : base("android.content.ComponentCallbacks2")
			{
				this._appEvents = appEvents;
				this.LevelMemoryComplete = new AndroidJavaClass("android.content.ComponentCallbacks2").GetStatic<int>("TRIM_MEMORY_COMPLETE");
			}

			// Token: 0x060023F3 RID: 9203 RVA: 0x000ACB18 File Offset: 0x000AAD18
			public void onConfigurationChanged(AndroidJavaObject newConfig)
			{
			}

			// Token: 0x060023F4 RID: 9204 RVA: 0x000ACB1C File Offset: 0x000AAD1C
			public void onTrimMemory(int level)
			{
				if (level == this.LevelMemoryComplete)
				{
					this._appEvents.OnMemoryWarning();
				}
			}

			// Token: 0x04001B0A RID: 6922
			private const string JavaInterface = "android.content.ComponentCallbacks2";

			// Token: 0x04001B0B RID: 6923
			private AndroidAppEvents _appEvents;

			// Token: 0x04001B0C RID: 6924
			private int LevelMemoryComplete;
		}
	}
}
