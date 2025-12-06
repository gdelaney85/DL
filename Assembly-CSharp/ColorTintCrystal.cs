using System;
using UnityEngine;

// Token: 0x02000A24 RID: 2596
public class ColorTintCrystal : MonoBehaviour
{
	// Token: 0x06004CF7 RID: 19703 RVA: 0x00159B3C File Offset: 0x00157D3C
	private void Start()
	{
		CampaignPhaseData currentCampaign = GameData.Instance.GetCurrentCampaign();
		this.SetTintColor(currentCampaign);
	}

	// Token: 0x06004CF8 RID: 19704 RVA: 0x00159B5C File Offset: 0x00157D5C
	public void TintCrystal(string episodeCampaign)
	{
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(episodeCampaign);
		this.SetTintColor(campaign);
	}

	// Token: 0x06004CF9 RID: 19705 RVA: 0x00159B7C File Offset: 0x00157D7C
	private void SetTintColor(CampaignPhaseData campaign)
	{
		if (campaign != null && this.RenderMesh != null)
		{
			this.RenderMesh.material.SetColor("_RimColor", campaign.CrystalColor);
			this.RenderMesh.material.SetColor("_Color", campaign.CrystalColor);
		}
	}

	// Token: 0x04003C4E RID: 15438
	public MeshRenderer RenderMesh;
}
