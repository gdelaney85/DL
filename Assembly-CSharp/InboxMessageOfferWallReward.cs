using System;

// Token: 0x02000CF9 RID: 3321
public class InboxMessageOfferWallReward : InboxMessage
{
	// Token: 0x0600626C RID: 25196 RVA: 0x001CBCA4 File Offset: 0x001C9EA4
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
		this.MessageSubject.SetKey(this.element.newsSubject, false);
		this.MessageBody.SetKey(this.element.newsBody, false);
		this.ButtonAcceptLabel.SetKey("tid_message_offerwall_button", false);
	}

	// Token: 0x0600626D RID: 25197 RVA: 0x001CBD88 File Offset: 0x001C9F88
	public override void AcceptEffect()
	{
		InboxMessageCenter.Instance.ShowAcceptElementEffect(this);
		if (this.element.resource != null)
		{
			UserState.Instance.AddResource(this.element.resource, "OfferWall", string.Empty, true, false);
		}
	}

	// Token: 0x0400540A RID: 21514
	public UISprite MessageSpriteExtra;

	// Token: 0x0400540B RID: 21515
	public UILabel MessageTextExtra;
}
