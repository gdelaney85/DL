using System;

// Token: 0x02000CFE RID: 3326
public class InboxMessageTournamentDemotion : InboxMessage
{
	// Token: 0x0600627C RID: 25212 RVA: 0x001CC22C File Offset: 0x001CA42C
	public override void ShowMessageElements()
	{
		MPCategory category = this.element.category;
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_tournament_category_name_" + category.ToString().ToLower(), null);
		this.MessageSubject.SetKey("tid_message_tournament_demotion_title", false);
		this.MessageBody.SetKey("tid_message_tournament_demotion_description", false, new string[]
		{
			word
		});
		this.ButtonAcceptLabel.SetKey("tid_message_tournament_demotion_button", false);
	}

	// Token: 0x04005410 RID: 21520
	private UISprite spriteChange;
}
