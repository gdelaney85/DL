using System;

// Token: 0x02000B2D RID: 2861
public class GoalsData
{
	// Token: 0x06005591 RID: 21905 RVA: 0x00185C80 File Offset: 0x00183E80
	public GoalsData(int id, string text, string spriteName)
	{
		this.Id = id;
		this.SpriteName = ((!(spriteName == "-")) ? spriteName : string.Empty);
		this.Text = ((!(text == "-")) ? text : string.Empty);
	}

	// Token: 0x170009E8 RID: 2536
	// (get) Token: 0x06005592 RID: 21906 RVA: 0x00185CDC File Offset: 0x00183EDC
	// (set) Token: 0x06005593 RID: 21907 RVA: 0x00185CE4 File Offset: 0x00183EE4
	public int Id { get; private set; }

	// Token: 0x170009E9 RID: 2537
	// (get) Token: 0x06005594 RID: 21908 RVA: 0x00185CF0 File Offset: 0x00183EF0
	// (set) Token: 0x06005595 RID: 21909 RVA: 0x00185CF8 File Offset: 0x00183EF8
	public string Text { get; private set; }

	// Token: 0x170009EA RID: 2538
	// (get) Token: 0x06005596 RID: 21910 RVA: 0x00185D04 File Offset: 0x00183F04
	// (set) Token: 0x06005597 RID: 21911 RVA: 0x00185D0C File Offset: 0x00183F0C
	public string SpriteName { get; private set; }
}
