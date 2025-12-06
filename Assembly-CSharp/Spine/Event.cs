using System;

namespace Spine
{
	// Token: 0x020003F6 RID: 1014
	public class Event
	{
		// Token: 0x06002156 RID: 8534 RVA: 0x0009B544 File Offset: 0x00099744
		public Event(EventData data)
		{
			this.Data = data;
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x0009B554 File Offset: 0x00099754
		// (set) Token: 0x06002158 RID: 8536 RVA: 0x0009B55C File Offset: 0x0009975C
		public EventData Data { get; private set; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06002159 RID: 8537 RVA: 0x0009B568 File Offset: 0x00099768
		// (set) Token: 0x0600215A RID: 8538 RVA: 0x0009B570 File Offset: 0x00099770
		public int Int { get; set; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x0600215B RID: 8539 RVA: 0x0009B57C File Offset: 0x0009977C
		// (set) Token: 0x0600215C RID: 8540 RVA: 0x0009B584 File Offset: 0x00099784
		public float Float { get; set; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x0600215D RID: 8541 RVA: 0x0009B590 File Offset: 0x00099790
		// (set) Token: 0x0600215E RID: 8542 RVA: 0x0009B598 File Offset: 0x00099798
		public string String { get; set; }

		// Token: 0x0600215F RID: 8543 RVA: 0x0009B5A4 File Offset: 0x000997A4
		public override string ToString()
		{
			return this.Data.Name;
		}
	}
}
