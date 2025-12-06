using System;
using SocialPoint.Attributes;
using SocialPoint.ServerSync;

// Token: 0x02000D5D RID: 3421
public class DLSyncCommand : SyncCommand
{
	// Token: 0x06006599 RID: 26009 RVA: 0x001DCB24 File Offset: 0x001DAD24
	public DLSyncCommand(Attr value) : base(value)
	{
	}

	// Token: 0x0600659A RID: 26010 RVA: 0x001DCB30 File Offset: 0x001DAD30
	public DLSyncCommand(byte[] value) : base(value)
	{
	}

	// Token: 0x0600659B RID: 26011 RVA: 0x001DCB3C File Offset: 0x001DAD3C
	public DLSyncCommand(string value) : base(value)
	{
	}
}
