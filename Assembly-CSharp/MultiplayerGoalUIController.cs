using System;
using UnityEngine;

// Token: 0x02000AB0 RID: 2736
public class MultiplayerGoalUIController : MonoBehaviour
{
	// Token: 0x060050E6 RID: 20710 RVA: 0x00173BE4 File Offset: 0x00171DE4
	public void Init(MPTournamentGoalData data)
	{
		this.spriteBack.spriteName = ((!data.Achieved(UserState.Instance.CurrentTournamentCategoryType)) ? "green_background" : "greenDark_background");
		this.tick.gameObject.SetActive(data.Achieved(UserState.Instance.CurrentTournamentCategoryType));
		this.goalLabel.SetKey(data.GoalDescription, false);
		this.progresLabel.SetText(string.Concat(new string[]
		{
			"(",
			PrototypeHelper.FormatValueWithPoints(data.GoalProgress),
			"/",
			PrototypeHelper.FormatValueWithPoints(data.Requirements[UserState.Instance.CurrentTournamentCategoryType].Value),
			")"
		}), false);
		ResourceData resourceData = data.Rewards[UserState.Instance.CurrentTournamentCategoryType];
		this.amountReward.SetText(PrototypeHelper.FormatValueWithPoints(resourceData.Value), false);
		this.typeReward.spriteName = GameResourcesManager.GetIconResource(resourceData);
	}

	// Token: 0x04004125 RID: 16677
	public UILabel goalLabel;

	// Token: 0x04004126 RID: 16678
	public UILabel progresLabel;

	// Token: 0x04004127 RID: 16679
	public UILabel amountReward;

	// Token: 0x04004128 RID: 16680
	public UISprite typeReward;

	// Token: 0x04004129 RID: 16681
	public UISprite tick;

	// Token: 0x0400412A RID: 16682
	public UISprite spriteBack;
}
