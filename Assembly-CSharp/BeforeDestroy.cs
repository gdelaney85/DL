using System;

// Token: 0x020009FE RID: 2558
public class BeforeDestroy : EventArgs
{
	// Token: 0x06004BA7 RID: 19367 RVA: 0x001536D4 File Offset: 0x001518D4
	public BeforeDestroy(IEnemy enemy)
	{
		this._enemy = enemy;
	}

	// Token: 0x170008CC RID: 2252
	// (get) Token: 0x06004BA8 RID: 19368 RVA: 0x001536E4 File Offset: 0x001518E4
	// (set) Token: 0x06004BA9 RID: 19369 RVA: 0x001536EC File Offset: 0x001518EC
	public IEnemy _enemy { get; set; }
}
