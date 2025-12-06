using System;

// Token: 0x0200042C RID: 1068
public class SpineEvent : SpineAttributeBase
{
	// Token: 0x06002382 RID: 9090 RVA: 0x000AAD8C File Offset: 0x000A8F8C
	public SpineEvent(string startsWith = "", string dataField = "")
	{
		this.startsWith = startsWith;
		this.dataField = dataField;
	}
}
