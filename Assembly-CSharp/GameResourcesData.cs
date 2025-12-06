using System;

// Token: 0x02000B23 RID: 2851
public class GameResourcesData
{
	// Token: 0x0600554F RID: 21839 RVA: 0x00185234 File Offset: 0x00183434
	public GameResourcesData(string resourceType, string localizationStringSingular, string localizationStringPlural, string prefab, string prefabUI, string prefabGacha, string iconResource, float localScale, bool useLabelWhenCatch)
	{
		this.ResourceType = (GameResourcesManager.ResourceType)((int)Enum.Parse(typeof(GameResourcesManager.ResourceType), resourceType));
		this.LocalizationStringSingular = localizationStringSingular;
		this.LocalizationStringPlural = localizationStringPlural;
		this.Prefab = prefab;
		this.PrefabUI = prefabUI;
		this.PrefabGacha = prefabGacha;
		this.IconResource = iconResource;
		this.LocalScale = localScale;
		this.UseLabelWhenCatch = useLabelWhenCatch;
	}

	// Token: 0x170009D4 RID: 2516
	// (get) Token: 0x06005550 RID: 21840 RVA: 0x001852A0 File Offset: 0x001834A0
	// (set) Token: 0x06005551 RID: 21841 RVA: 0x001852A8 File Offset: 0x001834A8
	public GameResourcesManager.ResourceType ResourceType { get; private set; }

	// Token: 0x170009D5 RID: 2517
	// (get) Token: 0x06005552 RID: 21842 RVA: 0x001852B4 File Offset: 0x001834B4
	// (set) Token: 0x06005553 RID: 21843 RVA: 0x001852BC File Offset: 0x001834BC
	public string LocalizationStringSingular { get; private set; }

	// Token: 0x170009D6 RID: 2518
	// (get) Token: 0x06005554 RID: 21844 RVA: 0x001852C8 File Offset: 0x001834C8
	// (set) Token: 0x06005555 RID: 21845 RVA: 0x001852D0 File Offset: 0x001834D0
	public string LocalizationStringPlural { get; private set; }

	// Token: 0x170009D7 RID: 2519
	// (get) Token: 0x06005556 RID: 21846 RVA: 0x001852DC File Offset: 0x001834DC
	// (set) Token: 0x06005557 RID: 21847 RVA: 0x001852E4 File Offset: 0x001834E4
	public string Prefab { get; private set; }

	// Token: 0x170009D8 RID: 2520
	// (get) Token: 0x06005558 RID: 21848 RVA: 0x001852F0 File Offset: 0x001834F0
	// (set) Token: 0x06005559 RID: 21849 RVA: 0x001852F8 File Offset: 0x001834F8
	public string PrefabUI { get; private set; }

	// Token: 0x170009D9 RID: 2521
	// (get) Token: 0x0600555A RID: 21850 RVA: 0x00185304 File Offset: 0x00183504
	// (set) Token: 0x0600555B RID: 21851 RVA: 0x0018530C File Offset: 0x0018350C
	public string PrefabGacha { get; private set; }

	// Token: 0x170009DA RID: 2522
	// (get) Token: 0x0600555C RID: 21852 RVA: 0x00185318 File Offset: 0x00183518
	// (set) Token: 0x0600555D RID: 21853 RVA: 0x00185320 File Offset: 0x00183520
	public string IconResource { get; private set; }

	// Token: 0x170009DB RID: 2523
	// (get) Token: 0x0600555E RID: 21854 RVA: 0x0018532C File Offset: 0x0018352C
	// (set) Token: 0x0600555F RID: 21855 RVA: 0x00185334 File Offset: 0x00183534
	public float LocalScale { get; private set; }

	// Token: 0x170009DC RID: 2524
	// (get) Token: 0x06005560 RID: 21856 RVA: 0x00185340 File Offset: 0x00183540
	// (set) Token: 0x06005561 RID: 21857 RVA: 0x00185348 File Offset: 0x00183548
	public bool UseLabelWhenCatch { get; private set; }
}
