using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AB2 RID: 2738
public class NodemapBossTip : MonoBehaviour
{
	// Token: 0x06005113 RID: 20755 RVA: 0x00174D94 File Offset: 0x00172F94
	public void Initialize(int levelID)
	{
		LevelData levelById = GameData.Instance.GetLevelById(levelID);
		Dictionary<GameResourcesManager.ResourceType, int> allPickedSpawnResourcesByEpisode = UserState.Instance.GetAllPickedSpawnResourcesByEpisode();
		int num = allPickedSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL];
		int num2 = 0;
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(GAMEMODE.EPISODE, levelById.CampaignId);
		if (campaign != null)
		{
			num2 = campaign.DefeatBossCrystals;
		}
		this._crystalsRest = num2 - num;
		this.ContainerFound.gameObject.SetActive(this.CanDefeatBoss());
		this.ContainerNotFound.gameObject.SetActive(!this.CanDefeatBoss());
		if (this.CanDefeatBoss())
		{
			this.ContainerFoundCrystalsLabel.SetKey("tid_powerup_remaining_uses", false, new string[]
			{
				num2.ToString(),
				num2.ToString()
			});
		}
		else
		{
			this.ContainerNotFoundCrystalsLabel.SetKey("tid_powerup_remaining_uses", false, new string[]
			{
				num.ToString(),
				num2.ToString()
			});
		}
	}

	// Token: 0x06005114 RID: 20756 RVA: 0x00174E84 File Offset: 0x00173084
	private bool CanDefeatBoss()
	{
		return this._crystalsRest <= 0;
	}

	// Token: 0x04004155 RID: 16725
	public UIWidget ContainerFound;

	// Token: 0x04004156 RID: 16726
	public UILabel ContainerFoundCrystalsLabel;

	// Token: 0x04004157 RID: 16727
	public UIWidget ContainerNotFound;

	// Token: 0x04004158 RID: 16728
	public UILabel ContainerNotFoundCrystalsLabel;

	// Token: 0x04004159 RID: 16729
	private int _crystalsRest;
}
