using System;
using SocialPoint.Attributes;
using SocialPoint.Base;

namespace SocialPoint.ServerSync
{
	// Token: 0x02000565 RID: 1381
	public interface ICommandQueue : IDisposable
	{
		// Token: 0x17000788 RID: 1928
		// (set) Token: 0x06002F4C RID: 12108
		SyncDelegate AutoSync { set; }

		// Token: 0x17000789 RID: 1929
		// (set) Token: 0x06002F4D RID: 12109
		bool AutoSyncEnabled { set; }

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06002F4E RID: 12110
		bool Synced { get; }

		// Token: 0x06002F4F RID: 12111
		void Start();

		// Token: 0x06002F50 RID: 12112
		void Stop();

		// Token: 0x06002F51 RID: 12113
		void Reset();

		// Token: 0x06002F52 RID: 12114
		void Add(Command cmd, Action<Error, AttrDic> callback);

		// Token: 0x06002F53 RID: 12115
		void Add(Command cmd, CommandErrorDelegate callback = null);

		// Token: 0x06002F54 RID: 12116
		int Remove(Packet.FilterDelegate callback = null);

		// Token: 0x06002F55 RID: 12117
		void Flush(Action callback);

		// Token: 0x06002F56 RID: 12118
		void Flush(Packet.FinishDelegate callback = null);

		// Token: 0x06002F57 RID: 12119
		void Send(Action finish = null);
	}
}
