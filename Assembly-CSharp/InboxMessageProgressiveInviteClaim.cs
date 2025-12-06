using System;

// Token: 0x02000CFB RID: 3323
public class InboxMessageProgressiveInviteClaim : InboxMessage
{
	// Token: 0x06006271 RID: 25201 RVA: 0x001CBE50 File Offset: 0x001CA050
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
		this.MessageSubject.SetKey("tid_message_center_invited_friend_title", false);
		this.MessageBody.SetKey("tid_message_center_invited_friend_text", false, new string[]
		{
			this.element.senderName
		});
		this.ButtonAcceptLabel.SetKey("tid_message_center_invited_friend_button", false);
		try
		{
			this.GetMessagePicture();
		}
		catch (Exception e)
		{
			ServiceLocator.Instance.CrashReporter.ReportHandledException(e);
		}
	}

	// Token: 0x06006272 RID: 25202 RVA: 0x001CBF78 File Offset: 0x001CA178
	public PopUpEffectInboxMessageCenter.CloseResult CloseWithResult()
	{
		return PopUpEffectInboxMessageCenter.CloseResult.LobbyProgressiveInvite;
	}

	// Token: 0x06006273 RID: 25203 RVA: 0x001CBF7C File Offset: 0x001CA17C
	public override void RemoveMessage()
	{
		this.SetAcceptCommand();
		InboxMessageCenter.Instance.RemoveMessageFromMessageCenterPopup(this.element, new PopUpEffectInboxMessageCenter.CloseWithResult(this.CloseWithResult));
	}

	// Token: 0x0400540C RID: 21516
	public UISprite MessageSpriteExtra;

	// Token: 0x0400540D RID: 21517
	public UILabel MessageTextExtra;
}
