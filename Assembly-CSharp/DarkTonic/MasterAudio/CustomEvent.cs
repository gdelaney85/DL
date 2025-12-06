using System;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200021E RID: 542
	[Serializable]
	public class CustomEvent
	{
		// Token: 0x06001132 RID: 4402 RVA: 0x00037BAC File Offset: 0x00035DAC
		public CustomEvent(string eventName)
		{
			this.EventName = eventName;
			this.ProspectiveName = eventName;
		}

		// Token: 0x04000ADD RID: 2781
		public string EventName;

		// Token: 0x04000ADE RID: 2782
		public string ProspectiveName;

		// Token: 0x04000ADF RID: 2783
		public bool eventExpanded = true;

		// Token: 0x04000AE0 RID: 2784
		public MasterAudio.CustomEventReceiveMode eventReceiveMode;

		// Token: 0x04000AE1 RID: 2785
		public float distanceThreshold = 1f;

		// Token: 0x04000AE2 RID: 2786
		public int frameLastFired = -1;
	}
}
