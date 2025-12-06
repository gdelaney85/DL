using System;
using System.Collections.Generic;
using System.Linq;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.Native.PInvoke;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native
{
	// Token: 0x02000189 RID: 393
	internal class NativeEventClient : IEventsClient
	{
		// Token: 0x06000C84 RID: 3204 RVA: 0x00028B54 File Offset: 0x00026D54
		internal NativeEventClient(EventManager manager)
		{
			this.mEventManager = Misc.CheckNotNull<EventManager>(manager);
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00028B68 File Offset: 0x00026D68
		public void FetchAllEvents(DataSource source, Action<ResponseStatus, List<IEvent>> callback)
		{
			Misc.CheckNotNull<Action<ResponseStatus, List<IEvent>>>(callback);
			callback = CallbackUtils.ToOnGameThread<ResponseStatus, List<IEvent>>(callback);
			this.mEventManager.FetchAll(ConversionUtils.AsDataSource(source), delegate(EventManager.FetchAllResponse response)
			{
				ResponseStatus arg = ConversionUtils.ConvertResponseStatus(response.ResponseStatus());
				if (!response.RequestSucceeded())
				{
					callback(arg, new List<IEvent>());
				}
				else
				{
					callback(arg, response.Data().Cast<IEvent>().ToList<IEvent>());
				}
			});
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00028BBC File Offset: 0x00026DBC
		public void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback)
		{
			Misc.CheckNotNull<string>(eventId);
			Misc.CheckNotNull<Action<ResponseStatus, IEvent>>(callback);
			this.mEventManager.Fetch(ConversionUtils.AsDataSource(source), eventId, delegate(EventManager.FetchResponse response)
			{
				ResponseStatus arg = ConversionUtils.ConvertResponseStatus(response.ResponseStatus());
				if (!response.RequestSucceeded())
				{
					callback(arg, null);
				}
				else
				{
					callback(arg, response.Data());
				}
			});
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x00028C08 File Offset: 0x00026E08
		public void IncrementEvent(string eventId, uint stepsToIncrement)
		{
			Misc.CheckNotNull<string>(eventId);
			this.mEventManager.Increment(eventId, stepsToIncrement);
		}

		// Token: 0x040008F1 RID: 2289
		private readonly EventManager mEventManager;
	}
}
