using System;

// Token: 0x02000CFF RID: 3327
public class InboxMessageTournamentEnd : InboxMessage
{
	// Token: 0x0600627E RID: 25214 RVA: 0x001CC2B8 File Offset: 0x001CA4B8
	public override void ShowMessageElements()
	{
		this.MessageSubject.SetKey("tid_message_tournament_end_KO_title", false);
		this.MessageBody.SetKey("tid_message_tournament_end_KO_description", false, new string[]
		{
			PrototypeHelper.FormatValueWithPoints(this.element.position),
			PrototypeHelper.FormatValueWithPoints(this.element.points)
		});
		this.ButtonAcceptLabel.SetKey("tid_message_tournament_end_KO_button", false);
	}
}
