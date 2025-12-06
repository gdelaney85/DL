using System;
using SocialPoint.Attributes;

// Token: 0x02000B3B RID: 2875
public class DragonOverrideData
{
	// Token: 0x06005636 RID: 22070 RVA: 0x001874A8 File Offset: 0x001856A8
	public DragonOverrideData(int dragonId, int skinId)
	{
		this.DragonId = dragonId;
		this.SkinId = skinId;
	}

	// Token: 0x06005637 RID: 22071 RVA: 0x001874C0 File Offset: 0x001856C0
	public DragonOverrideData(AttrDic attr)
	{
		this.DragonId = attr["dragon"].AsValue.ToInt();
		this.SkinId = attr["skin"].AsValue.ToInt();
	}

	// Token: 0x17000A26 RID: 2598
	// (get) Token: 0x06005638 RID: 22072 RVA: 0x0018750C File Offset: 0x0018570C
	// (set) Token: 0x06005639 RID: 22073 RVA: 0x00187514 File Offset: 0x00185714
	public int DragonId { get; private set; }

	// Token: 0x17000A27 RID: 2599
	// (get) Token: 0x0600563A RID: 22074 RVA: 0x00187520 File Offset: 0x00185720
	// (set) Token: 0x0600563B RID: 22075 RVA: 0x00187528 File Offset: 0x00185728
	public int SkinId { get; private set; }

	// Token: 0x0400469F RID: 18079
	private const string DragonOverrideDataDragonIdAttrKey = "dragon";

	// Token: 0x040046A0 RID: 18080
	private const string DragonOverrideDataSkinIdAttrKey = "skin";
}
