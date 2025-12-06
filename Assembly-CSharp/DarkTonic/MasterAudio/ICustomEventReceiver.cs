using System;
using System.Collections.Generic;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000225 RID: 549
	public interface ICustomEventReceiver
	{
		// Token: 0x06001147 RID: 4423
		void CheckForIllegalCustomEvents();

		// Token: 0x06001148 RID: 4424
		void ReceiveEvent(string customEventName, Vector3 originPoint);

		// Token: 0x06001149 RID: 4425
		bool SubscribesToEvent(string customEventName);

		// Token: 0x0600114A RID: 4426
		void RegisterReceiver();

		// Token: 0x0600114B RID: 4427
		void UnregisterReceiver();

		// Token: 0x0600114C RID: 4428
		IList<AudioEventGroup> GetAllEvents();
	}
}
