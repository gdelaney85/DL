using System;
using SocialPoint.Attributes;
using SocialPoint.Base;

namespace SocialPoint.ServerSync
{
	// Token: 0x02000563 RID: 1379
	public class EmptyCommandQueue : IDisposable, ICommandQueue
	{
		// Token: 0x17000785 RID: 1925
		// (set) Token: 0x06002F3D RID: 12093 RVA: 0x000D3594 File Offset: 0x000D1794
		public SyncDelegate AutoSync
		{
			set
			{
			}
		}

		// Token: 0x17000786 RID: 1926
		// (set) Token: 0x06002F3E RID: 12094 RVA: 0x000D3598 File Offset: 0x000D1798
		public bool AutoSyncEnabled
		{
			set
			{
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06002F3F RID: 12095 RVA: 0x000D359C File Offset: 0x000D179C
		public bool Synced
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x000D35A0 File Offset: 0x000D17A0
		public void Start()
		{
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x000D35A4 File Offset: 0x000D17A4
		public void Stop()
		{
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x000D35A8 File Offset: 0x000D17A8
		public void Reset()
		{
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x000D35AC File Offset: 0x000D17AC
		public void Dispose()
		{
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x000D35B0 File Offset: 0x000D17B0
		public void Add(Command cmd, Action<Error, AttrDic> callback)
		{
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x000D35B4 File Offset: 0x000D17B4
		public void Add(Command cmd, CommandErrorDelegate callback = null)
		{
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x000D35B8 File Offset: 0x000D17B8
		public int Remove(Packet.FilterDelegate callback = null)
		{
			return 0;
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x000D35BC File Offset: 0x000D17BC
		public void Flush(Action callback)
		{
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x000D35C0 File Offset: 0x000D17C0
		public void Flush(Packet.FinishDelegate callback = null)
		{
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x000D35C4 File Offset: 0x000D17C4
		public void Send(Action finish = null)
		{
		}
	}
}
