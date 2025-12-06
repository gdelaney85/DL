using System;

// Token: 0x02000D01 RID: 3329
public class InboxMessageTournamentPromotion : InboxMessage
{
	// Token: 0x06006283 RID: 25219 RVA: 0x001CC650 File Offset: 0x001CA850
	public override void ShowMessageElements()
	{
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_tournament_category_name_" + this.element.category.ToString().ToLower(), null);
		this.MessageSubject.SetKey("tid_message_tournament_promotion_title", false);
		this.MessageBody.text = string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_message_tournament_promotion_description", null), word);
		this.ButtonAcceptLabel.SetKey("tid_message_tournament_promotion_button", false);
	}

	// Token: 0x04005413 RID: 21523
	private UISprite spriteChange;
}
