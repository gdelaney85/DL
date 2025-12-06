using System;
using UnityEngine;

// Token: 0x02000A55 RID: 2645
public class ButtonUpgradeController : MonoBehaviour
{
	// Token: 0x06004DE6 RID: 19942 RVA: 0x0015E210 File Offset: 0x0015C410
	public void ReloadButton(int idDragon)
	{
		if (UserState.Instance.IsDragonEvolving(idDragon) && GameData.Instance.GetGlobalSettingsByKeyBool("use_speed_up", false))
		{
			this.background.spriteName = "bt-blue_70";
			this.coins.spriteName = GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.GEMS, 0);
			this.coins.gameObject.SetActive(true);
			this.separator.gameObject.SetActive(true);
			this.exp.gameObject.SetActive(false);
			this.SpeedUpLabel.gameObject.SetActive(true);
			this.coinsLabel.gameObject.SetActive(false);
			this.SpeedGemsUpLabel.gameObject.SetActive(true);
			this.UpgradeLabel.gameObject.SetActive(false);
		}
		else if (GameData.Instance.MaxTierDragonEvolution(idDragon) && GameData.Instance.GetGlobalSettingsByKeyBool("use_speed_up", false))
		{
			this.background.spriteName = "bt-blue_70";
			this.coins.gameObject.SetActive(false);
			this.separator.gameObject.SetActive(false);
			this.exp.gameObject.SetActive(false);
			this.SpeedUpLabel.gameObject.SetActive(false);
			this.coinsLabel.gameObject.SetActive(false);
			this.SpeedGemsUpLabel.gameObject.SetActive(false);
			this.UpgradeLabel.gameObject.SetActive(true);
		}
		else if (GameData.Instance.MaxTierDragonEvolution(idDragon))
		{
			if (!TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
			{
				TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.EVOLVE, null);
			}
			this.background.spriteName = "bt-blue_70";
			this.coins.spriteName = GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.GEMS, 0);
			this.coins.gameObject.SetActive(true);
			this.separator.gameObject.SetActive(true);
			this.exp.gameObject.SetActive(false);
			this.SpeedUpLabel.gameObject.SetActive(true);
			this.coinsLabel.gameObject.SetActive(false);
			this.SpeedGemsUpLabel.gameObject.SetActive(true);
			this.UpgradeLabel.gameObject.SetActive(false);
			this.ReloadGemsInfo(idDragon);
		}
		else
		{
			this.background.spriteName = "bt-orange_70";
			this.coins.spriteName = GameResourcesManager.GetIconResource(GameResourcesManager.ResourceType.GOLD, 0);
			this.coins.gameObject.SetActive(true);
			this.separator.gameObject.SetActive(true);
			this.SpeedUpLabel.gameObject.SetActive(false);
			this.exp.gameObject.SetActive(true);
			this.coinsLabel.gameObject.SetActive(true);
			this.SpeedGemsUpLabel.gameObject.SetActive(false);
			this.UpgradeLabel.gameObject.SetActive(false);
		}
	}

	// Token: 0x06004DE7 RID: 19943 RVA: 0x0015E500 File Offset: 0x0015C700
	public void ReloadGemsInfo(int idDragon)
	{
		if (GameData.Instance.GetGlobalSettingsByKeyBool("use_speed_up", false))
		{
			this.SpeedGemsUpLabel.SetText(GameData.Instance.GetGemsCostForSpeedUp(idDragon).ToString(), false);
		}
		else
		{
			this.SpeedGemsUpLabel.SetText(GameData.Instance.GetCostByDragon(idDragon).ToString(), false);
		}
	}

	// Token: 0x04003D1F RID: 15647
	public UISprite coins;

	// Token: 0x04003D20 RID: 15648
	public UISprite separator;

	// Token: 0x04003D21 RID: 15649
	public UILabel exp;

	// Token: 0x04003D22 RID: 15650
	public UILabel coinsLabel;

	// Token: 0x04003D23 RID: 15651
	public UILabel UpgradeLabel;

	// Token: 0x04003D24 RID: 15652
	public UILabel SpeedUpLabel;

	// Token: 0x04003D25 RID: 15653
	public UILabel SpeedGemsUpLabel;

	// Token: 0x04003D26 RID: 15654
	public UISprite background;
}
