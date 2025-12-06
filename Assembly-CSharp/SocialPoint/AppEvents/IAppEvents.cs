using System;

namespace SocialPoint.AppEvents
{
	// Token: 0x02000441 RID: 1089
	public interface IAppEvents : IDisposable
	{
		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06002428 RID: 9256
		// (remove) Token: 0x06002429 RID: 9257
		event Action WasOnBackground;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x0600242A RID: 9258
		// (remove) Token: 0x0600242B RID: 9259
		event Action WasCovered;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x0600242C RID: 9260
		// (remove) Token: 0x0600242D RID: 9261
		event Action ReceivedMemoryWarning;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x0600242E RID: 9262
		// (remove) Token: 0x0600242F RID: 9263
		event Action<AppSource> OpenedFromSource;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06002430 RID: 9264
		// (remove) Token: 0x06002431 RID: 9265
		event Action ApplicationQuit;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06002432 RID: 9266
		// (remove) Token: 0x06002433 RID: 9267
		event Action<int> LevelWasLoaded;

		// Token: 0x06002434 RID: 9268
		void RegisterWillGoBackground(int priority, Action action);

		// Token: 0x06002435 RID: 9269
		void UnregisterWillGoBackground(Action action);

		// Token: 0x06002436 RID: 9270
		void RegisterGameWasLoaded(int priority, Action action);

		// Token: 0x06002437 RID: 9271
		void UnregisterGameWasLoaded(Action action);

		// Token: 0x06002438 RID: 9272
		void RegisterMainTutorialFinished(int priority, Action action);

		// Token: 0x06002439 RID: 9273
		void UnregisterMainTutorialFinished(Action action);

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x0600243A RID: 9274
		AppSource Source { get; }

		// Token: 0x0600243B RID: 9275
		void TriggerMemoryWarning();

		// Token: 0x0600243C RID: 9276
		void TriggerWillGoBackground();

		// Token: 0x0600243D RID: 9277
		void TriggerGameWasLoaded();

		// Token: 0x0600243E RID: 9278
		void TriggerApplicationQuit();

		// Token: 0x0600243F RID: 9279
		void TriggerMainTutorialFinished();
	}
}
