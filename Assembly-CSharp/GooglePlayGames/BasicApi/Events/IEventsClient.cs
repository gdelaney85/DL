using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Events
{
	// Token: 0x020000DE RID: 222
	public interface IEventsClient
	{
		// Token: 0x060007C9 RID: 1993
		void FetchAllEvents(DataSource source, Action<ResponseStatus, List<IEvent>> callback);

		// Token: 0x060007CA RID: 1994
		void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback);

		// Token: 0x060007CB RID: 1995
		void IncrementEvent(string eventId, uint stepsToIncrement);
	}
}
