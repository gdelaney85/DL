using System;

// Token: 0x02000CFA RID: 3322
public class InboxMessageOnlineFriendRequest : InboxMessageTwoButtons
{
	// Token: 0x0600626F RID: 25199 RVA: 0x001CBDDC File Offset: 0x001C9FDC
	public override void ShowMessageElements()
	{
		this.TextureImage = "gr-silouette";
		this.GetMessagePicture();
		this.MessageSubject.SetText(string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_message_online_title", null), this.element.senderName) + base.GetFacebookName(true), false);
		this.MessageBody.SetKey("tid_message_online_description", false);
	}
}
