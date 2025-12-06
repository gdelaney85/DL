using System;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.AppEvents
{
	// Token: 0x0200043F RID: 1087
	public abstract class BaseAppEvents : MonoBehaviour, IDisposable, IAppEvents
	{
		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06002404 RID: 9220 RVA: 0x000ACED0 File Offset: 0x000AB0D0
		// (remove) Token: 0x06002405 RID: 9221 RVA: 0x000ACEEC File Offset: 0x000AB0EC
		public event Action WasOnBackground;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06002406 RID: 9222 RVA: 0x000ACF08 File Offset: 0x000AB108
		// (remove) Token: 0x06002407 RID: 9223 RVA: 0x000ACF24 File Offset: 0x000AB124
		public event Action WasCovered;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06002408 RID: 9224 RVA: 0x000ACF40 File Offset: 0x000AB140
		// (remove) Token: 0x06002409 RID: 9225 RVA: 0x000ACF5C File Offset: 0x000AB15C
		public event Action ReceivedMemoryWarning;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x0600240A RID: 9226 RVA: 0x000ACF78 File Offset: 0x000AB178
		// (remove) Token: 0x0600240B RID: 9227 RVA: 0x000ACF94 File Offset: 0x000AB194
		public event Action<AppSource> OpenedFromSource;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x0600240C RID: 9228 RVA: 0x000ACFB0 File Offset: 0x000AB1B0
		// (remove) Token: 0x0600240D RID: 9229 RVA: 0x000ACFCC File Offset: 0x000AB1CC
		public event Action ApplicationQuit;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x0600240E RID: 9230 RVA: 0x000ACFE8 File Offset: 0x000AB1E8
		// (remove) Token: 0x0600240F RID: 9231 RVA: 0x000AD004 File Offset: 0x000AB204
		public event Action<int> LevelWasLoaded;

		// Token: 0x06002410 RID: 9232 RVA: 0x000AD020 File Offset: 0x000AB220
		public void Dispose()
		{
			this.WasOnBackground = null;
			this.WasCovered = null;
			this.ReceivedMemoryWarning = null;
			this.OpenedFromSource = null;
			this.ApplicationQuit = null;
			this.LevelWasLoaded = null;
		}

		// Token: 0x06002411 RID: 9233 RVA: 0x000AD058 File Offset: 0x000AB258
		public void TriggerMemoryWarning()
		{
			this.OnReceivedMemoryWarning();
		}

		// Token: 0x06002412 RID: 9234 RVA: 0x000AD060 File Offset: 0x000AB260
		public void TriggerWillGoBackground()
		{
			this.OnWillGoBackground();
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x000AD068 File Offset: 0x000AB268
		public void TriggerGameWasLoaded()
		{
			this.OnGameWasLoaded();
		}

		// Token: 0x06002414 RID: 9236 RVA: 0x000AD070 File Offset: 0x000AB270
		public void TriggerMainTutorialFinished()
		{
			this.OnMainTutorialFinished();
		}

		// Token: 0x06002415 RID: 9237 RVA: 0x000AD078 File Offset: 0x000AB278
		public void TriggerApplicationQuit()
		{
			this.OnApplicationQuit();
		}

		// Token: 0x06002416 RID: 9238 RVA: 0x000AD080 File Offset: 0x000AB280
		public void RegisterWillGoBackground(int priority, Action action)
		{
			this._willGoBackground.Add(priority, action);
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x000AD090 File Offset: 0x000AB290
		public void UnregisterWillGoBackground(Action action)
		{
			this._willGoBackground.Remove(action);
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x000AD0A0 File Offset: 0x000AB2A0
		protected void OnWillGoBackground()
		{
			this._willGoBackground.Run();
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x000AD0B0 File Offset: 0x000AB2B0
		public void RegisterGameWasLoaded(int priority, Action action)
		{
			this._gameWasLoaded.Add(priority, action);
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x000AD0C0 File Offset: 0x000AB2C0
		public void UnregisterGameWasLoaded(Action action)
		{
			this._gameWasLoaded.Remove(action);
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x000AD0D0 File Offset: 0x000AB2D0
		public void RegisterMainTutorialFinished(int priority, Action action)
		{
			this._mainTutorialFinished.Add(priority, action);
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x000AD0E0 File Offset: 0x000AB2E0
		public void UnregisterMainTutorialFinished(Action action)
		{
			this._mainTutorialFinished.Remove(action);
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x000AD0F0 File Offset: 0x000AB2F0
		protected void OnGameWasLoaded()
		{
			this._gameWasLoaded.Run();
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x000AD100 File Offset: 0x000AB300
		protected void OnMainTutorialFinished()
		{
			this._mainTutorialFinished.Run();
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x000AD110 File Offset: 0x000AB310
		protected void OnWasOnBackground()
		{
			Action wasOnBackground = this.WasOnBackground;
			if (wasOnBackground != null)
			{
				wasOnBackground();
			}
		}

		// Token: 0x06002420 RID: 9248 RVA: 0x000AD130 File Offset: 0x000AB330
		protected void OnWasCovered()
		{
			Action wasCovered = this.WasCovered;
			if (wasCovered != null)
			{
				wasCovered();
			}
		}

		// Token: 0x06002421 RID: 9249 RVA: 0x000AD150 File Offset: 0x000AB350
		protected void OnReceivedMemoryWarning()
		{
			Action receivedMemoryWarning = this.ReceivedMemoryWarning;
			if (receivedMemoryWarning != null)
			{
				receivedMemoryWarning();
			}
		}

		// Token: 0x06002422 RID: 9250 RVA: 0x000AD170 File Offset: 0x000AB370
		protected void OnOpenedFromSource(AppSource source)
		{
			Action<AppSource> openedFromSource = this.OpenedFromSource;
			if (openedFromSource != null)
			{
				openedFromSource(source);
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06002423 RID: 9251 RVA: 0x000AD194 File Offset: 0x000AB394
		// (set) Token: 0x06002424 RID: 9252 RVA: 0x000AD19C File Offset: 0x000AB39C
		public AppSource Source { get; protected set; }

		// Token: 0x06002425 RID: 9253 RVA: 0x000AD1A8 File Offset: 0x000AB3A8
		private void OnApplicationQuit()
		{
			Action applicationQuit = this.ApplicationQuit;
			if (applicationQuit != null)
			{
				applicationQuit();
			}
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x000AD1C8 File Offset: 0x000AB3C8
		private void OnLevelWasLoaded(int level)
		{
			Action<int> levelWasLoaded = this.LevelWasLoaded;
			if (levelWasLoaded != null)
			{
				levelWasLoaded(level);
			}
		}

		// Token: 0x04001B1B RID: 6939
		private PriorityAction _willGoBackground = new PriorityAction();

		// Token: 0x04001B1C RID: 6940
		private PriorityAction _gameWasLoaded = new PriorityAction();

		// Token: 0x04001B1D RID: 6941
		private PriorityAction _mainTutorialFinished = new PriorityAction();
	}
}
