using System;

// Token: 0x02000D04 RID: 3332
public class NotificationOfferWall : InboxMessage
{
	// Token: 0x06006293 RID: 25235 RVA: 0x001CCAB8 File Offset: 0x001CACB8
	public override void ShowMessageElements()
	{
		this.ButtonAcceptLabel.SetKey("tid_notification_offerwall_button", false);
		this.MessageSubject.SetKey("tid_message_offerwall_title", false);
		this.MessageBody.SetKey("tid_notification_offerwall_description", false);
	}

	// Token: 0x06006294 RID: 25236 RVA: 0x001CCAF0 File Offset: 0x001CACF0
	public override void OnClickButtonAccept()
	{
		NodemapScenesController.Instance.commonElementsObj.settings.GOInboxFromOutsideSidePanel();
	}
}
