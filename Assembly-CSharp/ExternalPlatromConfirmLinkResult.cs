using System;

// Token: 0x02000D61 RID: 3425
public class ExternalPlatromConfirmLinkResult : EventArgs
{
	// Token: 0x0600662A RID: 26154 RVA: 0x001E02CC File Offset: 0x001DE4CC
	public ExternalPlatromConfirmLinkResult(bool result)
	{
		this.LinkExternalAccount = result;
	}

	// Token: 0x17000B6D RID: 2925
	// (get) Token: 0x0600662B RID: 26155 RVA: 0x001E02DC File Offset: 0x001DE4DC
	// (set) Token: 0x0600662C RID: 26156 RVA: 0x001E02E4 File Offset: 0x001DE4E4
	public bool LinkExternalAccount { get; private set; }
}
