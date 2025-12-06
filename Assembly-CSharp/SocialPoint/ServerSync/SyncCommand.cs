using System;
using SocialPoint.Attributes;

namespace SocialPoint.ServerSync
{
	// Token: 0x0200056A RID: 1386
	public class SyncCommand : Command
	{
		// Token: 0x06002F6C RID: 12140 RVA: 0x000D3C14 File Offset: 0x000D1E14
		public SyncCommand(Attr value) : this(SyncCommand.DefaultKey, value)
		{
		}

		// Token: 0x06002F6D RID: 12141 RVA: 0x000D3C24 File Offset: 0x000D1E24
		public SyncCommand(byte[] value) : this(SyncCommand.DefaultKey, value)
		{
		}

		// Token: 0x06002F6E RID: 12142 RVA: 0x000D3C34 File Offset: 0x000D1E34
		public SyncCommand(string value) : this(SyncCommand.DefaultKey, value)
		{
		}

		// Token: 0x06002F6F RID: 12143 RVA: 0x000D3C44 File Offset: 0x000D1E44
		public SyncCommand(string key, Attr value) : base(SyncCommand.TypeName, null, false, true)
		{
			AttrDic attrDic = this.Init(key);
			attrDic.Set(SyncCommand.ValueKey, value);
		}

		// Token: 0x06002F70 RID: 12144 RVA: 0x000D3C74 File Offset: 0x000D1E74
		public SyncCommand(string key, string value) : base(SyncCommand.TypeName, null, false, true)
		{
			AttrDic attrDic = this.Init(key);
			attrDic.SetValue(SyncCommand.ValueKey, value);
		}

		// Token: 0x06002F71 RID: 12145 RVA: 0x000D3CA4 File Offset: 0x000D1EA4
		public SyncCommand(string key, byte[] value) : base(SyncCommand.TypeName, null, false, true)
		{
			AttrDic attrDic = this.Init(key);
			attrDic.SetValue(SyncCommand.ValueKey, Convert.ToBase64String(value));
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x000D3D14 File Offset: 0x000D1F14
		private AttrDic Init(string key)
		{
			this.Unique = true;
			this.Atomic = true;
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue(SyncCommand.KeyKey, key);
			this.Arguments = attrDic;
			return attrDic;
		}

		// Token: 0x040021A5 RID: 8613
		private static readonly string DefaultKey = "data";

		// Token: 0x040021A6 RID: 8614
		private static readonly string TypeName = "sync";

		// Token: 0x040021A7 RID: 8615
		private static readonly string KeyKey = "key";

		// Token: 0x040021A8 RID: 8616
		private static readonly string ValueKey = "value";
	}
}
