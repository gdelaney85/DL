using System;

// Token: 0x02000B13 RID: 2835
public class ElementData
{
	// Token: 0x060053F0 RID: 21488 RVA: 0x00180434 File Offset: 0x0017E634
	public ElementData(int id, string name, string namePrefabGUI, string namePrefabGame)
	{
		this.IdElement = id;
		this.Name = name;
		this.NamePrefabGUI = namePrefabGUI;
		this.NamePrefabGame = namePrefabGame;
	}

	// Token: 0x170009A4 RID: 2468
	// (get) Token: 0x060053F1 RID: 21489 RVA: 0x00180464 File Offset: 0x0017E664
	// (set) Token: 0x060053F2 RID: 21490 RVA: 0x0018046C File Offset: 0x0017E66C
	public int IdElement { get; private set; }

	// Token: 0x170009A5 RID: 2469
	// (get) Token: 0x060053F3 RID: 21491 RVA: 0x00180478 File Offset: 0x0017E678
	// (set) Token: 0x060053F4 RID: 21492 RVA: 0x00180480 File Offset: 0x0017E680
	public string Name { get; private set; }

	// Token: 0x170009A6 RID: 2470
	// (get) Token: 0x060053F5 RID: 21493 RVA: 0x0018048C File Offset: 0x0017E68C
	// (set) Token: 0x060053F6 RID: 21494 RVA: 0x00180494 File Offset: 0x0017E694
	public string NamePrefabGUI { get; private set; }

	// Token: 0x170009A7 RID: 2471
	// (get) Token: 0x060053F7 RID: 21495 RVA: 0x001804A0 File Offset: 0x0017E6A0
	// (set) Token: 0x060053F8 RID: 21496 RVA: 0x001804A8 File Offset: 0x0017E6A8
	public string NamePrefabGame { get; private set; }
}
