using System;
using System.Collections.Generic;

// Token: 0x02000B02 RID: 2818
public class DialogsLevelBossesData
{
	// Token: 0x06005372 RID: 21362 RVA: 0x0017F820 File Offset: 0x0017DA20
	public DialogsLevelBossesData(int id, string nameBoss, float scaleFactor)
	{
		this.IdLevel = id;
		this.NameBoss = nameBoss;
		this.ScaleFactor = scaleFactor;
	}

	// Token: 0x1700095B RID: 2395
	// (get) Token: 0x06005373 RID: 21363 RVA: 0x0017F854 File Offset: 0x0017DA54
	// (set) Token: 0x06005374 RID: 21364 RVA: 0x0017F85C File Offset: 0x0017DA5C
	public int IdLevel { get; private set; }

	// Token: 0x1700095C RID: 2396
	// (get) Token: 0x06005375 RID: 21365 RVA: 0x0017F868 File Offset: 0x0017DA68
	// (set) Token: 0x06005376 RID: 21366 RVA: 0x0017F870 File Offset: 0x0017DA70
	public string NameBoss { get; private set; }

	// Token: 0x1700095D RID: 2397
	// (get) Token: 0x06005377 RID: 21367 RVA: 0x0017F87C File Offset: 0x0017DA7C
	// (set) Token: 0x06005378 RID: 21368 RVA: 0x0017F884 File Offset: 0x0017DA84
	public float ScaleFactor { get; private set; }

	// Token: 0x06005379 RID: 21369 RVA: 0x0017F890 File Offset: 0x0017DA90
	public void AddDialog(string speakerS, string text)
	{
		this.DialogsBoss.Add(new DialogBoss(speakerS, text));
	}

	// Token: 0x1700095E RID: 2398
	// (get) Token: 0x0600537A RID: 21370 RVA: 0x0017F8A4 File Offset: 0x0017DAA4
	public int CountDialogsBoss
	{
		get
		{
			return this.DialogsBoss.Count;
		}
	}

	// Token: 0x0600537B RID: 21371 RVA: 0x0017F8B4 File Offset: 0x0017DAB4
	public DialogBoss GetDialogBoss(int id)
	{
		if (id >= this.DialogsBoss.Count)
		{
			return null;
		}
		return this.DialogsBoss[id];
	}

	// Token: 0x040043E3 RID: 17379
	private List<DialogBoss> DialogsBoss = new List<DialogBoss>();
}
