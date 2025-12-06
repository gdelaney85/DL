using System;

namespace DarkTonic.MasterAudio
{
	// Token: 0x0200021C RID: 540
	public class AudioScriptOrder : Attribute
	{
		// Token: 0x06001130 RID: 4400 RVA: 0x00037B8C File Offset: 0x00035D8C
		public AudioScriptOrder(int order)
		{
			this.Order = order;
		}

		// Token: 0x04000AD6 RID: 2774
		public int Order;
	}
}
