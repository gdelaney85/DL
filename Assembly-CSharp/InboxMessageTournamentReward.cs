using System;

// Token: 0x02000D02 RID: 3330
public class InboxMessageTournamentReward : InboxMessage
{
	// Token: 0x06006285 RID: 25221 RVA: 0x001CC6E4 File Offset: 0x001CA8E4
	public override void ShowMessageElements()
	{
		if (this.element.resource != null)
		{
			this.ElementSpriteName = GameResourcesManager.GetIconResource(this.element.resource);
			this.ElementNumber = this.element.resource.Value;
			this.MessageSpriteExtra.spriteName = this.ElementSpriteName;
			this.MessageTextExtra.SetText("+" + PrototypeHelper.FormatValueWithPoints(this.ElementNumber), false);
		}
		else
		{
			this.MessageSpriteExtra.gameObject.SetActive(false);
			this.MessageTextExtra.gameObject.SetActive(false);
		}
		this.MessageSubject.SetKey("tid_message_tournament_reward_title", false);
		this.MessageBody.SetKey("tid_message_tournament_reward_description", false);
		this.ButtonAcceptLabel.SetKey("tid_message_tournament_reward_button", false);
	}

	// Token: 0x06006286 RID: 25222 RVA: 0x001CC7BC File Offset: 0x001CA9BC
	public override void AcceptEffect()
	{
		InboxMessageCenter.Instance.ShowAcceptElementEffect(this);
		int id = -1;
		MPTournamentGoalData tournamentsGoalsById = GameData.Instance.GetTournamentsGoalsById(this.element.goalRewardId);
		if (tournamentsGoalsById != null)
		{
			id = tournamentsGoalsById.NumID;
		}
		if (this.element.resource != null)
		{
			EventTrackerHelper.GoalCompleted(id, "Tournament");
			UserState.Instance.AddResource(this.element.resource, "Tournament", string.Empty, true, false);
		}
	}

	// Token: 0x04005414 RID: 21524
	public UISprite MessageSpriteExtra;

	// Token: 0x04005415 RID: 21525
	public UILabel MessageTextExtra;
}
