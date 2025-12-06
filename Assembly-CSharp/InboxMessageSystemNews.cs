using System;

// Token: 0x02000CFC RID: 3324
public class InboxMessageSystemNews : InboxMessage
{
	// Token: 0x06006275 RID: 25205 RVA: 0x001CBFB4 File Offset: 0x001CA1B4
	public override void ShowMessageElements()
	{
		this.MessageSubject.SetKey(this.element.newsSubject, false);
		this.MessageBody.SetKey(this.element.newsBody, false);
		this.ButtonAcceptLabel.SetKey("tid_message_news_button", false);
	}

	// Token: 0x06006276 RID: 25206 RVA: 0x001CC000 File Offset: 0x001CA200
	public override void OnClickButtonAccept()
	{
		this.DisableButtons();
		this.AcceptEffect();
	}

	// Token: 0x06006277 RID: 25207 RVA: 0x001CC010 File Offset: 0x001CA210
	public override void AcceptEffect()
	{
		InboxMessageCenter.Instance.NewsMessage = this;
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.MessageCenterNews);
	}
}
