using System;

// Token: 0x02000AF6 RID: 2806
public class CampaignDynamicBalancingData
{
	// Token: 0x060052FD RID: 21245 RVA: 0x0017E928 File Offset: 0x0017CB28
	public CampaignDynamicBalancingData(bool enabled, ResourceData resource, float normalReplacementValue, float inDangerReplacementValue, int minNodeToEnableFeature)
	{
		this.Enabled = enabled;
		this.Resource = resource;
		this.NormalReplacementValue = normalReplacementValue;
		this.InDangerReplacementValue = inDangerReplacementValue;
		this.MinNodeToEnableFeature = minNodeToEnableFeature;
	}

	// Token: 0x1700092B RID: 2347
	// (get) Token: 0x060052FE RID: 21246 RVA: 0x0017E960 File Offset: 0x0017CB60
	// (set) Token: 0x060052FF RID: 21247 RVA: 0x0017E968 File Offset: 0x0017CB68
	public bool Enabled { get; private set; }

	// Token: 0x1700092C RID: 2348
	// (get) Token: 0x06005300 RID: 21248 RVA: 0x0017E974 File Offset: 0x0017CB74
	// (set) Token: 0x06005301 RID: 21249 RVA: 0x0017E97C File Offset: 0x0017CB7C
	public ResourceData Resource { get; private set; }

	// Token: 0x1700092D RID: 2349
	// (get) Token: 0x06005302 RID: 21250 RVA: 0x0017E988 File Offset: 0x0017CB88
	// (set) Token: 0x06005303 RID: 21251 RVA: 0x0017E990 File Offset: 0x0017CB90
	public float NormalReplacementValue { get; private set; }

	// Token: 0x1700092E RID: 2350
	// (get) Token: 0x06005304 RID: 21252 RVA: 0x0017E99C File Offset: 0x0017CB9C
	// (set) Token: 0x06005305 RID: 21253 RVA: 0x0017E9A4 File Offset: 0x0017CBA4
	public float InDangerReplacementValue { get; private set; }

	// Token: 0x1700092F RID: 2351
	// (get) Token: 0x06005306 RID: 21254 RVA: 0x0017E9B0 File Offset: 0x0017CBB0
	// (set) Token: 0x06005307 RID: 21255 RVA: 0x0017E9B8 File Offset: 0x0017CBB8
	public int MinNodeToEnableFeature { get; private set; }
}
