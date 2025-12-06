using System;

namespace ExitGames.Client.DemoParticle
{
	// Token: 0x020003BF RID: 959
	public class TimeKeeper
	{
		// Token: 0x06001F6D RID: 8045 RVA: 0x00095590 File Offset: 0x00093790
		public TimeKeeper(int interval)
		{
			this.IsEnabled = true;
			this.Interval = interval;
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x000955B4 File Offset: 0x000937B4
		// (set) Token: 0x06001F6F RID: 8047 RVA: 0x000955BC File Offset: 0x000937BC
		public int Interval { get; set; }

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x000955C8 File Offset: 0x000937C8
		// (set) Token: 0x06001F71 RID: 8049 RVA: 0x000955D0 File Offset: 0x000937D0
		public bool IsEnabled { get; set; }

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x000955DC File Offset: 0x000937DC
		// (set) Token: 0x06001F73 RID: 8051 RVA: 0x0009561C File Offset: 0x0009381C
		public bool ShouldExecute
		{
			get
			{
				return this.IsEnabled && (this.shouldExecute || Environment.TickCount - this.lastExecutionTime > this.Interval);
			}
			set
			{
				this.shouldExecute = value;
			}
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x00095628 File Offset: 0x00093828
		public void Reset()
		{
			this.shouldExecute = false;
			this.lastExecutionTime = Environment.TickCount;
		}

		// Token: 0x040017E8 RID: 6120
		private int lastExecutionTime = Environment.TickCount;

		// Token: 0x040017E9 RID: 6121
		private bool shouldExecute;
	}
}
