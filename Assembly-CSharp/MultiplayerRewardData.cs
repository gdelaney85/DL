using System;

// Token: 0x02000B4C RID: 2892
public class MultiplayerRewardData
{
	// Token: 0x060056ED RID: 22253 RVA: 0x0018912C File Offset: 0x0018732C
	public MultiplayerRewardData(int position, ResourceData reward, int points, float gemsRatio)
	{
		this.Position = position;
		this.RewardResource = reward;
		this.Points = points;
		this.GemsRatio = gemsRatio;
	}

	// Token: 0x17000A78 RID: 2680
	// (get) Token: 0x060056EE RID: 22254 RVA: 0x0018915C File Offset: 0x0018735C
	// (set) Token: 0x060056EF RID: 22255 RVA: 0x00189164 File Offset: 0x00187364
	public int Position { get; private set; }

	// Token: 0x17000A79 RID: 2681
	// (get) Token: 0x060056F0 RID: 22256 RVA: 0x00189170 File Offset: 0x00187370
	// (set) Token: 0x060056F1 RID: 22257 RVA: 0x00189178 File Offset: 0x00187378
	public ResourceData RewardResource { get; private set; }

	// Token: 0x17000A7A RID: 2682
	// (get) Token: 0x060056F2 RID: 22258 RVA: 0x00189184 File Offset: 0x00187384
	// (set) Token: 0x060056F3 RID: 22259 RVA: 0x0018918C File Offset: 0x0018738C
	public int Points { get; private set; }

	// Token: 0x17000A7B RID: 2683
	// (get) Token: 0x060056F4 RID: 22260 RVA: 0x00189198 File Offset: 0x00187398
	// (set) Token: 0x060056F5 RID: 22261 RVA: 0x001891A0 File Offset: 0x001873A0
	public float GemsRatio { get; private set; }
}
