using System;

// Token: 0x02000D00 RID: 3328
public class InboxMessageTournamentEndReward : InboxMessage
{
	// Token: 0x06006280 RID: 25216 RVA: 0x001CC32C File Offset: 0x001CA52C
	public override void ShowMessageElements()
	{
		this.MessageBody.SetKey("tid_message_tournament_end_OK_description", false, new string[]
		{
			PrototypeHelper.FormatValueWithPoints(this.element.position)
		});
		if (this.element.resource != null)
		{
			this.ElementSpriteName = GameResourcesManager.GetIconResource(this.element.resource);
			this.ElementNumber = this.element.resource.Value;
			this.MessageSpriteExtra.spriteName = this.ElementSpriteName;
			if (this.element.resource.TypeResource == GameResourcesManager.ResourceType.DRAGON)
			{
				if (this.element.resource.HasValidDragonOrSkin())
				{
					SkinsDragon dragonSkinsByUniqueSkinId = GameData.Instance.GetDragonSkinsByUniqueSkinId(this.element.resource.Type);
					DragonData dragonById = GameData.Instance.GetDragonById(dragonSkinsByUniqueSkinId.DragonID);
					string text = this.MessageBody.text + "\n" + string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_message_reward_dragon", null), ServiceLocator.Instance.LocalizationManager.GetWord(dragonById.Name, null));
					this.MessageBody.SetText(text, false);
				}
			}
			else if (this.element.resource.TypeResource == GameResourcesManager.ResourceType.SKIN && this.element.resource.HasValidDragonOrSkin())
			{
				SkinsDragon dragonSkinsByUniqueSkinId2 = GameData.Instance.GetDragonSkinsByUniqueSkinId(this.element.resource.Type);
				DragonData dragonById2 = GameData.Instance.GetDragonById(dragonSkinsByUniqueSkinId2.DragonID);
				string text2 = this.MessageBody.text + "\n" + string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_message_reward_skin", null), ServiceLocator.Instance.LocalizationManager.GetWord(dragonSkinsByUniqueSkinId2.Name, null), ServiceLocator.Instance.LocalizationManager.GetWord(dragonById2.Name, null));
				this.MessageBody.SetText(text2, false);
			}
			this.MessageTextExtra.SetText("+" + PrototypeHelper.FormatValueWithPoints(this.ElementNumber), false);
		}
		else
		{
			this.MessageSpriteExtra.gameObject.SetActive(false);
			this.MessageTextExtra.gameObject.SetActive(false);
		}
		this.MessageSubject.SetKey("tid_message_tournament_end_OK_title", false);
		this.ButtonAcceptLabel.SetKey("tid_message_tournament_end_OK_button", false);
	}

	// Token: 0x06006281 RID: 25217 RVA: 0x001CC590 File Offset: 0x001CA790
	public override void AcceptEffect()
	{
		InboxMessageCenter.Instance.ShowAcceptElementEffect(this);
		if (this.element.resource != null)
		{
			MPCategory category = this.element.category;
			EventTrackerHelper.TournamentEndReward(this.element.resource.TypeResource.ToString(), this.element.resource.Value, this.element.resource.Type.ToString(), category.ToString(), this.element.position);
			UserState.Instance.AddResource(this.element.resource, "Tournament", category.ToString(), true, false);
		}
	}

	// Token: 0x04005411 RID: 21521
	public UISprite MessageSpriteExtra;

	// Token: 0x04005412 RID: 21522
	public UILabel MessageTextExtra;
}
