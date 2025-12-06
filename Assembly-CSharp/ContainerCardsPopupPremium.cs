using System;

// Token: 0x02000A5C RID: 2652
public class ContainerCardsPopupPremium : CardAssetReferenceComponent
{
	// Token: 0x06004DFC RID: 19964 RVA: 0x0015EA4C File Offset: 0x0015CC4C
	public void InitCards(CampaignPhaseUserState campaign, string episodeId, bool needUnlockCard)
	{
		CampaignPhaseData campaign2 = GameData.Instance.GetCampaign(episodeId);
		string text = campaign2.CardName;
		if (NodeMapHelper.IsPremiumEpisodeLock(campaign2.Id, campaign) && needUnlockCard)
		{
			text = NodeMapHelper.SetupPremiumEpisodeCardName(text);
		}
		base.SetupCardTexture(text, "card_little_coming_soon", false);
	}
}
