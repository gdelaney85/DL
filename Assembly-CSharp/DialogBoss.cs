using System;

// Token: 0x02000B00 RID: 2816
public class DialogBoss
{
	// Token: 0x0600536D RID: 21357 RVA: 0x0017F7B8 File Offset: 0x0017D9B8
	public DialogBoss(string speakerS, string text)
	{
		if (speakerS.CompareTo("p") == 0)
		{
			this.speaker = DialogBoss.Speaker.PLAYER;
		}
		else
		{
			this.speaker = DialogBoss.Speaker.BOSS;
		}
		this.TextDialog = text;
	}

	// Token: 0x17000959 RID: 2393
	// (get) Token: 0x0600536E RID: 21358 RVA: 0x0017F7F8 File Offset: 0x0017D9F8
	// (set) Token: 0x0600536F RID: 21359 RVA: 0x0017F800 File Offset: 0x0017DA00
	public DialogBoss.Speaker speaker { get; private set; }

	// Token: 0x1700095A RID: 2394
	// (get) Token: 0x06005370 RID: 21360 RVA: 0x0017F80C File Offset: 0x0017DA0C
	// (set) Token: 0x06005371 RID: 21361 RVA: 0x0017F814 File Offset: 0x0017DA14
	public string TextDialog { get; private set; }

	// Token: 0x02000B01 RID: 2817
	public enum Speaker
	{
		// Token: 0x040043E0 RID: 17376
		NONE,
		// Token: 0x040043E1 RID: 17377
		PLAYER,
		// Token: 0x040043E2 RID: 17378
		BOSS
	}
}
