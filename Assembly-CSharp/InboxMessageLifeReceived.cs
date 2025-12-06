using System;

// Token: 0x02000CF8 RID: 3320
public class InboxMessageLifeReceived : InboxMessage
{
	// Token: 0x06006267 RID: 25191 RVA: 0x001CBA7C File Offset: 0x001C9C7C
	public override void ShowMessageElements()
	{
		InboxMessageType messageType = this.element.messageType;
		if (messageType != InboxMessageType.send_life)
		{
			if (messageType == InboxMessageType.ENERGY_RECEIVED)
			{
				this.ShowMessageElementsEnergyReceived();
			}
		}
		else
		{
			this.ShowMessageElementsLifeReceived();
		}
	}

	// Token: 0x06006268 RID: 25192 RVA: 0x001CBAC0 File Offset: 0x001C9CC0
	public void ShowMessageElementsLifeReceived()
	{
		this.element.resource = new ResourceData(GameResourcesManager.ResourceType.LIVES, 1, 0, 0);
		this.GetMessagePicture();
		this.ElementSpriteName = GameResourcesManager.GetIconResource(this.element.resource);
		this.ElementNumber = this.element.resource.Value;
		this.MessageSubject.SetKey("tid_message_life_title", false, new string[]
		{
			base.GetFacebookName(false)
		});
		this.MessageBody.SetKey("tid_message_body_life_received", false);
		this.ButtonAcceptLabel.SetKey("tid_message_life_button", false);
		this.MessageTextExtra.SetText("+" + PrototypeHelper.FormatValueWithPoints(this.ElementNumber), false);
		this.MessageSpriteExtra.spriteName = this.ElementSpriteName;
	}

	// Token: 0x06006269 RID: 25193 RVA: 0x001CBB88 File Offset: 0x001C9D88
	public void ShowMessageElementsEnergyReceived()
	{
		this.element.resource = new ResourceData(GameResourcesManager.ResourceType.ENERGY, 1, 0, 0);
		this.GetMessagePicture();
		this.ElementSpriteName = GameResourcesManager.GetIconResource(this.element.resource);
		this.ElementNumber = this.element.resource.Value;
		this.MessageSubject.SetKey("tid_message_energy_title", false, new string[]
		{
			base.GetFacebookName(false)
		});
		this.MessageBody.SetKey("tid_message_body_life_received", false);
		this.ButtonAcceptLabel.SetKey("tid_message_energy_button", false);
		this.MessageTextExtra.SetText("+" + PrototypeHelper.FormatValueWithPoints(this.ElementNumber), false);
		this.MessageSpriteExtra.spriteName = this.ElementSpriteName;
	}

	// Token: 0x0600626A RID: 25194 RVA: 0x001CBC50 File Offset: 0x001C9E50
	public override void AcceptEffect()
	{
		InboxMessageCenter.Instance.ShowAcceptElementEffect(this);
		if (this.element.resource != null)
		{
			UserState.Instance.AddResource(this.element.resource, "FaceBookFriend", string.Empty, true, false);
		}
	}

	// Token: 0x04005408 RID: 21512
	public UISprite MessageSpriteExtra;

	// Token: 0x04005409 RID: 21513
	public UILabel MessageTextExtra;
}
