using System;

// Token: 0x02000CFD RID: 3325
public class InboxMessageSystemNewsReward : InboxMessage
{
	// Token: 0x06006279 RID: 25209 RVA: 0x001CC040 File Offset: 0x001CA240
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
		if (this.element.resource != null)
		{
			InboxMessageType messageType = this.element.messageType;
			if (messageType != InboxMessageType.upgrade_reward)
			{
				if (messageType == InboxMessageType.add_resource)
				{
					this.MessageSubject.SetKey(this.element.newsSubject, false);
					this.MessageBody.SetKey(this.element.newsBody, false);
				}
			}
			else
			{
				this.MessageSubject.SetKey("tid_message_newsupgrade_title", false);
				this.MessageBody.SetKey("tid_message_newsupgrade_body", false);
				this.ButtonAcceptLabel.SetKey("tid_message_newsupgrade_button", false);
			}
		}
		this.ButtonAcceptLabel.SetKey("tid_message_newsupgrade_button", false);
	}

	// Token: 0x0600627A RID: 25210 RVA: 0x001CC190 File Offset: 0x001CA390
	public override void AcceptEffect()
	{
		InboxMessageCenter.Instance.ShowAcceptElementEffect(this);
		if (this.element.resource != null)
		{
			InboxMessageType messageType = this.element.messageType;
			if (messageType != InboxMessageType.upgrade_reward)
			{
				if (messageType == InboxMessageType.add_resource)
				{
					UserState.Instance.AddResource(this.element.resource, "CustomerSupportReward", string.Empty, true, false);
				}
			}
			else
			{
				UserState.Instance.AddResource(this.element.resource, "AppUpgrade", string.Empty, true, false);
			}
		}
	}

	// Token: 0x0400540E RID: 21518
	public UISprite MessageSpriteExtra;

	// Token: 0x0400540F RID: 21519
	public UILabel MessageTextExtra;
}
