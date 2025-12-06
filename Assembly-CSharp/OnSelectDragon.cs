using System;

// Token: 0x02000C24 RID: 3108
public class OnSelectDragon : EventArgs
{
	// Token: 0x06005CF5 RID: 23797 RVA: 0x001A8FB4 File Offset: 0x001A71B4
	public OnSelectDragon(int id)
	{
		this.Id = id;
	}

	// Token: 0x17000B1B RID: 2843
	// (get) Token: 0x06005CF6 RID: 23798 RVA: 0x001A8FC4 File Offset: 0x001A71C4
	// (set) Token: 0x06005CF7 RID: 23799 RVA: 0x001A8FCC File Offset: 0x001A71CC
	public int Id { get; set; }
}
