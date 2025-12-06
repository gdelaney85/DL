using System;
using SocialPoint.Attributes;
using SocialPoint.ServerSync;

// Token: 0x02000D5C RID: 3420
public class DLCommand : Command
{
	// Token: 0x06006598 RID: 26008 RVA: 0x001DCB14 File Offset: 0x001DAD14
	public DLCommand(string name, Attr args = null, bool unique = false, bool atomic = true) : base(name, args, unique, atomic)
	{
	}
}
