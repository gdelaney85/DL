using System;
using UnityEngine;

namespace SocialPoint.AppEvents
{
	// Token: 0x02000445 RID: 1093
	public class SocialPointAppEvents : IDisposable, IAppEvents
	{
		// Token: 0x0600244A RID: 9290 RVA: 0x000AD400 File Offset: 0x000AB600
		public SocialPointAppEvents(MonoBehaviour behaviour = null)
		{
			if (behaviour != null)
			{
				this.Setup(behaviour.gameObject);
			}
			else
			{
				this.Setup(null);
			}
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x0600244B RID: 9291 RVA: 0x000AD438 File Offset: 0x000AB638
		// (remove) Token: 0x0600244C RID: 9292 RVA: 0x000AD458 File Offset: 0x000AB658
		public event Action WasOnBackground
		{
			add
			{
				if (this._appEvents == null)
				{
					return;
				}
				this._appEvents.WasOnBackground += value;
			}
			remove
			{
				if (this._appEvents == null)
				{
					return;
				}
				this._appEvents.WasOnBackground -= value;
			}
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x0600244D RID: 9293 RVA: 0x000AD478 File Offset: 0x000AB678
		// (remove) Token: 0x0600244E RID: 9294 RVA: 0x000AD498 File Offset: 0x000AB698
		public event Action WasCovered
		{
			add
			{
				if (this._appEvents == null)
				{
					return;
				}
				this._appEvents.WasCovered += value;
			}
			remove
			{
				if (this._appEvents == null)
				{
					return;
				}
				this._appEvents.WasOnBackground -= value;
			}
		}

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x0600244F RID: 9295 RVA: 0x000AD4B8 File Offset: 0x000AB6B8
		// (remove) Token: 0x06002450 RID: 9296 RVA: 0x000AD4D8 File Offset: 0x000AB6D8
		public event Action ReceivedMemoryWarning
		{
			add
			{
				if (this._appEvents == null)
				{
					return;
				}
				this._appEvents.ReceivedMemoryWarning += value;
			}
			remove
			{
				if (this._appEvents == null)
				{
					return;
				}
				this._appEvents.ReceivedMemoryWarning -= value;
			}
		}

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06002451 RID: 9297 RVA: 0x000AD4F8 File Offset: 0x000AB6F8
		// (remove) Token: 0x06002452 RID: 9298 RVA: 0x000AD518 File Offset: 0x000AB718
		public event Action<AppSource> OpenedFromSource
		{
			add
			{
				if (this._appEvents == null)
				{
					return;
				}
				this._appEvents.OpenedFromSource += value;
			}
			remove
			{
				if (this._appEvents == null)
				{
					return;
				}
				this._appEvents.OpenedFromSource -= value;
			}
		}

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06002453 RID: 9299 RVA: 0x000AD538 File Offset: 0x000AB738
		// (remove) Token: 0x06002454 RID: 9300 RVA: 0x000AD558 File Offset: 0x000AB758
		public event Action ApplicationQuit
		{
			add
			{
				if (this._appEvents == null)
				{
					return;
				}
				this._appEvents.ApplicationQuit += value;
			}
			remove
			{
				if (this._appEvents == null)
				{
					return;
				}
				this._appEvents.ApplicationQuit -= value;
			}
		}

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06002455 RID: 9301 RVA: 0x000AD578 File Offset: 0x000AB778
		// (remove) Token: 0x06002456 RID: 9302 RVA: 0x000AD598 File Offset: 0x000AB798
		public event Action<int> LevelWasLoaded
		{
			add
			{
				if (this._appEvents == null)
				{
					return;
				}
				this._appEvents.LevelWasLoaded += value;
			}
			remove
			{
				if (this._appEvents == null)
				{
					return;
				}
				this._appEvents.LevelWasLoaded -= value;
			}
		}

		// Token: 0x06002457 RID: 9303 RVA: 0x000AD5B8 File Offset: 0x000AB7B8
		public void Dispose()
		{
			this.DestroyAppEvents();
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x000AD5C0 File Offset: 0x000AB7C0
		private void Setup(GameObject go)
		{
			if (go == null)
			{
				go = new GameObject();
				go.name = "SocialPointAppEvents";
				UnityEngine.Object.DontDestroyOnLoad(go);
			}
			this.DestroyAppEvents();
			this._appEvents = go.AddComponent<AndroidAppEvents>();
		}

		// Token: 0x06002459 RID: 9305 RVA: 0x000AD604 File Offset: 0x000AB804
		private void DestroyAppEvents()
		{
			if (this._appEvents != null)
			{
				UnityEngine.Object.Destroy(this._appEvents);
				this._appEvents = null;
			}
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x000AD62C File Offset: 0x000AB82C
		public void TriggerMemoryWarning()
		{
			if (this._appEvents == null)
			{
				return;
			}
			this._appEvents.TriggerMemoryWarning();
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x000AD64C File Offset: 0x000AB84C
		public void TriggerWillGoBackground()
		{
			if (this._appEvents == null)
			{
				return;
			}
			this._appEvents.TriggerWillGoBackground();
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x000AD66C File Offset: 0x000AB86C
		public void TriggerGameWasLoaded()
		{
			if (this._appEvents == null)
			{
				return;
			}
			this._appEvents.TriggerGameWasLoaded();
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x000AD68C File Offset: 0x000AB88C
		public void TriggerMainTutorialFinished()
		{
			if (this._appEvents == null)
			{
				return;
			}
			this._appEvents.TriggerMainTutorialFinished();
		}

		// Token: 0x0600245E RID: 9310 RVA: 0x000AD6AC File Offset: 0x000AB8AC
		public void TriggerApplicationQuit()
		{
			if (this._appEvents == null)
			{
				return;
			}
			this._appEvents.TriggerApplicationQuit();
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x000AD6CC File Offset: 0x000AB8CC
		public void RegisterWillGoBackground(int priority, Action action)
		{
			if (this._appEvents == null)
			{
				return;
			}
			this._appEvents.RegisterWillGoBackground(priority, action);
		}

		// Token: 0x06002460 RID: 9312 RVA: 0x000AD6F0 File Offset: 0x000AB8F0
		public void UnregisterWillGoBackground(Action action)
		{
			if (this._appEvents == null)
			{
				return;
			}
			this._appEvents.UnregisterWillGoBackground(action);
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x000AD710 File Offset: 0x000AB910
		public void RegisterGameWasLoaded(int priority, Action action)
		{
			if (this._appEvents == null)
			{
				return;
			}
			this._appEvents.RegisterGameWasLoaded(priority, action);
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x000AD734 File Offset: 0x000AB934
		public void UnregisterGameWasLoaded(Action action)
		{
			if (this._appEvents == null)
			{
				return;
			}
			this._appEvents.UnregisterGameWasLoaded(action);
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x000AD754 File Offset: 0x000AB954
		public void RegisterMainTutorialFinished(int priority, Action action)
		{
			if (this._appEvents == null)
			{
				return;
			}
			this._appEvents.RegisterMainTutorialFinished(priority, action);
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x000AD778 File Offset: 0x000AB978
		public void UnregisterMainTutorialFinished(Action action)
		{
			if (this._appEvents == null)
			{
				return;
			}
			this._appEvents.UnregisterMainTutorialFinished(action);
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06002465 RID: 9317 RVA: 0x000AD798 File Offset: 0x000AB998
		public AppSource Source
		{
			get
			{
				if (this._appEvents == null)
				{
					return null;
				}
				return this._appEvents.Source;
			}
		}

		// Token: 0x04001B30 RID: 6960
		private const string GameObjectName = "SocialPointAppEvents";

		// Token: 0x04001B31 RID: 6961
		private BaseAppEvents _appEvents;
	}
}
