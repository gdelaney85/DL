using System;

// Token: 0x02000CF6 RID: 3318
public class InboxMessageJoinMultiplayerRequest : InboxMessage
{
	// Token: 0x0600625E RID: 25182 RVA: 0x001CB7F4 File Offset: 0x001C99F4
	public override void ShowMessageElements()
	{
		this.TextureImage = "gr-silouette";
		this.GetMessagePicture();
		this.MessageSubject.SetText(string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_message_join_multiplayer_title", null), this.element.senderName) + base.GetFacebookName(true), false);
		this.MessageBody.SetKey("tid_message_join_multiplayer_description", false);
		this.ButtonAcceptLabel.SetKey("tid_message_join_multiplayer_button", false);
	}

	// Token: 0x0600625F RID: 25183 RVA: 0x001CB874 File Offset: 0x001C9A74
	public override void OnClickButtonAccept()
	{
		this.AcceptEffect();
	}

	// Token: 0x06006260 RID: 25184 RVA: 0x001CB87C File Offset: 0x001C9A7C
	public override void AcceptEffect()
	{
		this.DisableButtons();
		if (UserState.Instance.HasNoLives)
		{
			if (EmergentNotificationsController.IsValid)
			{
				GameData.Instance.GetMessageData().RemoveNotificationMessage(this.element);
				EmergentNotificationsController.Instance.ForceRemoveVisualGO();
			}
			UIController.Instance.Push(POPUP_TYPE.NO_LIVES, true);
		}
		else
		{
			this.SetAcceptCommand();
			this.element.isBeingRemoved = true;
			InboxMessageCenter.Instance.JoinMultiplayer(this.element);
		}
	}
}
