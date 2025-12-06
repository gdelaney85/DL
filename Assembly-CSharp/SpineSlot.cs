using System;

// Token: 0x0200042B RID: 1067
public class SpineSlot : SpineAttributeBase
{
	// Token: 0x06002381 RID: 9089 RVA: 0x000AAD6C File Offset: 0x000A8F6C
	public SpineSlot(string startsWith = "", string dataField = "", bool containsBoundingBoxes = false)
	{
		this.startsWith = startsWith;
		this.dataField = dataField;
		this.containsBoundingBoxes = containsBoundingBoxes;
	}

	// Token: 0x04001AB8 RID: 6840
	public bool containsBoundingBoxes;
}
