using System;

// Token: 0x02000B58 RID: 2904
public class PotionItem
{
	// Token: 0x060057BB RID: 22459 RVA: 0x0018F9E8 File Offset: 0x0018DBE8
	public PotionItem(int id, string name, int experience, string image, string prefab, ResourceData cost, bool inShop, string prefabGUI, string resourceImage)
	{
		this.ID = id;
		this.Name = name;
		this.Experience = experience;
		this.Image = image;
		this.Prefab = prefab;
		this.Cost = cost;
		this.InShop = inShop;
		this.PrefabGUI = prefabGUI;
		this.ResourceImage = resourceImage;
	}

	// Token: 0x060057BD RID: 22461 RVA: 0x0018FA68 File Offset: 0x0018DC68
	public static string GetPotionName(int potionId)
	{
		if (potionId < 0 || potionId > 2)
		{
			return string.Empty;
		}
		return PotionItem.PotionNames[potionId];
	}

	// Token: 0x17000AA1 RID: 2721
	// (get) Token: 0x060057BF RID: 22463 RVA: 0x0018FA94 File Offset: 0x0018DC94
	// (set) Token: 0x060057BE RID: 22462 RVA: 0x0018FA88 File Offset: 0x0018DC88
	public int ID { get; private set; }

	// Token: 0x17000AA2 RID: 2722
	// (get) Token: 0x060057C1 RID: 22465 RVA: 0x0018FAA8 File Offset: 0x0018DCA8
	// (set) Token: 0x060057C0 RID: 22464 RVA: 0x0018FA9C File Offset: 0x0018DC9C
	public string Name { get; private set; }

	// Token: 0x17000AA3 RID: 2723
	// (get) Token: 0x060057C3 RID: 22467 RVA: 0x0018FABC File Offset: 0x0018DCBC
	// (set) Token: 0x060057C2 RID: 22466 RVA: 0x0018FAB0 File Offset: 0x0018DCB0
	public int Experience { get; private set; }

	// Token: 0x17000AA4 RID: 2724
	// (get) Token: 0x060057C5 RID: 22469 RVA: 0x0018FAD0 File Offset: 0x0018DCD0
	// (set) Token: 0x060057C4 RID: 22468 RVA: 0x0018FAC4 File Offset: 0x0018DCC4
	public string Image { get; private set; }

	// Token: 0x17000AA5 RID: 2725
	// (get) Token: 0x060057C7 RID: 22471 RVA: 0x0018FAE4 File Offset: 0x0018DCE4
	// (set) Token: 0x060057C6 RID: 22470 RVA: 0x0018FAD8 File Offset: 0x0018DCD8
	public string Prefab { get; private set; }

	// Token: 0x17000AA6 RID: 2726
	// (get) Token: 0x060057C9 RID: 22473 RVA: 0x0018FAF8 File Offset: 0x0018DCF8
	// (set) Token: 0x060057C8 RID: 22472 RVA: 0x0018FAEC File Offset: 0x0018DCEC
	public ResourceData Cost { get; private set; }

	// Token: 0x17000AA7 RID: 2727
	// (get) Token: 0x060057CB RID: 22475 RVA: 0x0018FB0C File Offset: 0x0018DD0C
	// (set) Token: 0x060057CA RID: 22474 RVA: 0x0018FB00 File Offset: 0x0018DD00
	public bool InShop { get; private set; }

	// Token: 0x17000AA8 RID: 2728
	// (get) Token: 0x060057CD RID: 22477 RVA: 0x0018FB20 File Offset: 0x0018DD20
	// (set) Token: 0x060057CC RID: 22476 RVA: 0x0018FB14 File Offset: 0x0018DD14
	public string PrefabGUI { get; private set; }

	// Token: 0x17000AA9 RID: 2729
	// (get) Token: 0x060057CF RID: 22479 RVA: 0x0018FB34 File Offset: 0x0018DD34
	// (set) Token: 0x060057CE RID: 22478 RVA: 0x0018FB28 File Offset: 0x0018DD28
	public string ResourceImage { get; private set; }

	// Token: 0x04004928 RID: 18728
	public const int SmallPotionId = 0;

	// Token: 0x04004929 RID: 18729
	public const int MediumPotionId = 1;

	// Token: 0x0400492A RID: 18730
	public const int BigPotionId = 2;

	// Token: 0x0400492B RID: 18731
	private static readonly string[] PotionNames = new string[]
	{
		"xp1",
		"xp2",
		"xp3"
	};
}
