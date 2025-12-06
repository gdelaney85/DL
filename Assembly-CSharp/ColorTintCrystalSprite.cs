using System;
using UnityEngine;

// Token: 0x02000A25 RID: 2597
public class ColorTintCrystalSprite : MonoBehaviour
{
	// Token: 0x06004CFB RID: 19707 RVA: 0x00159BE8 File Offset: 0x00157DE8
	private void OnEnable()
	{
		if (this.ReloadOnEnable)
		{
			CampaignPhaseData currentCampaign = GameData.Instance.GetCurrentCampaign();
			this.SetTintColor(currentCampaign);
		}
	}

	// Token: 0x06004CFC RID: 19708 RVA: 0x00159C14 File Offset: 0x00157E14
	public void TintCrystal(string episode)
	{
		CampaignPhaseData episode2 = GameData.Instance.GetEpisode(episode);
		this.SetTintColor(episode2);
	}

	// Token: 0x06004CFD RID: 19709 RVA: 0x00159C34 File Offset: 0x00157E34
	private void SetTintColor(CampaignPhaseData campaign)
	{
		if (campaign != null && this.Sprite != null)
		{
			this.Sprite.color = campaign.CrystalColor;
		}
	}

	// Token: 0x04003C4F RID: 15439
	public UISprite Sprite;

	// Token: 0x04003C50 RID: 15440
	public bool ReloadOnEnable = true;
}
