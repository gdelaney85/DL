using System;
using System.Collections.Generic;

// Token: 0x02000CF7 RID: 3319
public class InboxMessageLifeHelpRequest : InboxMessage
{
	// Token: 0x06006262 RID: 25186 RVA: 0x001CB904 File Offset: 0x001C9B04
	public override void ShowMessageElements()
	{
		this.GetMessagePicture();
		this.MessageSubject.SetKey("tid_message_help_title", false, new string[]
		{
			base.GetFacebookName(false)
		});
		this.MessageBody.SetKey("tid_message_help_description", false);
		this.ButtonAcceptLabel.SetKey("tid_message_help_button", false);
	}

	// Token: 0x06006263 RID: 25187 RVA: 0x001CB95C File Offset: 0x001C9B5C
	public override void OnClickButtonAccept()
	{
		base.DisableButtons();
		if (UIController.Instance != null)
		{
			UIController.Instance.ShowTopBlockScreen();
		}
		string friendSocialId = UserState.Instance.getFriendSocialId(this.element.senderId.ToString());
		if (!string.IsNullOrEmpty(friendSocialId))
		{
			HttpConnectionManager.Instance.FacebookSendLives(new List<string>
			{
				friendSocialId
			}, new Action(this.RemoveMessage), new Action(this.OnErrorRequest));
			CommandHelper.SendLiveCommand(new List<long>
			{
				(long)this.element.senderId
			}, HttpConnectionManager.Instance.UserId);
		}
		else
		{
			this.OnErrorRequest();
		}
	}

	// Token: 0x06006264 RID: 25188 RVA: 0x001CBA14 File Offset: 0x001C9C14
	public override void RemoveMessage()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		base.RemoveMessage();
	}

	// Token: 0x06006265 RID: 25189 RVA: 0x001CBA44 File Offset: 0x001C9C44
	public override void OnErrorRequest()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		base.OnErrorRequest();
	}
}
