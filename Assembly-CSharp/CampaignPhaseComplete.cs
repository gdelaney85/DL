using System;

// Token: 0x02000DAC RID: 3500
public class CampaignPhaseComplete
{
	// Token: 0x0600694C RID: 26956 RVA: 0x001ED0A0 File Offset: 0x001EB2A0
	public CampaignPhaseComplete(GAMEMODE gameMode, string campaignId)
	{
		this.GameMode = gameMode;
		this.CampaignId = campaignId;
	}

	// Token: 0x17000BCD RID: 3021
	// (get) Token: 0x0600694D RID: 26957 RVA: 0x001ED0B8 File Offset: 0x001EB2B8
	// (set) Token: 0x0600694E RID: 26958 RVA: 0x001ED0C0 File Offset: 0x001EB2C0
	public GAMEMODE GameMode { get; private set; }

	// Token: 0x17000BCE RID: 3022
	// (get) Token: 0x0600694F RID: 26959 RVA: 0x001ED0CC File Offset: 0x001EB2CC
	// (set) Token: 0x06006950 RID: 26960 RVA: 0x001ED0D4 File Offset: 0x001EB2D4
	public string CampaignId { get; private set; }

	// Token: 0x17000BCF RID: 3023
	// (get) Token: 0x06006951 RID: 26961 RVA: 0x001ED0E0 File Offset: 0x001EB2E0
	public bool IsValid
	{
		get
		{
			return this.GameMode != GAMEMODE.NONE && !string.IsNullOrEmpty(this.CampaignId);
		}
	}

	// Token: 0x06006952 RID: 26962 RVA: 0x001ED100 File Offset: 0x001EB300
	public void Process()
	{
		this.GameMode = GAMEMODE.NONE;
		this.CampaignId = string.Empty;
	}
}
