using System;
using UnityEngine;

// Token: 0x02000CF2 RID: 3314
public class InboxMessage : MonoBehaviour
{
	// Token: 0x06006223 RID: 25123 RVA: 0x001CA9B8 File Offset: 0x001C8BB8
	public virtual void Init(MessageElement _element)
	{
		this.element = _element;
		this.ShowMessageElements();
	}

	// Token: 0x06006224 RID: 25124 RVA: 0x001CA9C8 File Offset: 0x001C8BC8
	public virtual void ShowMessageElements()
	{
	}

	// Token: 0x06006225 RID: 25125 RVA: 0x001CA9CC File Offset: 0x001C8BCC
	public virtual void RemoveMessage()
	{
		this.SetAcceptCommand();
		InboxMessageCenter.Instance.RemoveMessageFromMessageCenterPopup(this.element, null);
	}

	// Token: 0x06006226 RID: 25126 RVA: 0x001CA9E8 File Offset: 0x001C8BE8
	public virtual void OnErrorRequest()
	{
		this.EnableButtons();
	}

	// Token: 0x06006227 RID: 25127 RVA: 0x001CA9F0 File Offset: 0x001C8BF0
	public virtual void OnClickButtonAccept()
	{
		this.DisableButtons();
		this.AcceptEffect();
		this.RemoveMessage();
	}

	// Token: 0x06006228 RID: 25128 RVA: 0x001CAA04 File Offset: 0x001C8C04
	public virtual void AcceptEffect()
	{
	}

	// Token: 0x06006229 RID: 25129 RVA: 0x001CAA08 File Offset: 0x001C8C08
	public virtual void EnableButtons()
	{
		if (this.ButtonAcceptLabel != null)
		{
			UIButton component = this.ButtonAcceptLabel.parent.GetComponent<UIButton>();
			if (component != null)
			{
				component.isEnabled = true;
				component.SetState(UIButtonColor.State.Normal, true);
			}
		}
	}

	// Token: 0x0600622A RID: 25130 RVA: 0x001CAA54 File Offset: 0x001C8C54
	public virtual void DisableButtons()
	{
		if (this.ButtonAcceptLabel != null)
		{
			UIButton component = this.ButtonAcceptLabel.parent.GetComponent<UIButton>();
			if (component != null)
			{
				component.isEnabled = false;
				component.SetState(UIButtonColor.State.Disabled, true);
			}
		}
	}

	// Token: 0x0600622B RID: 25131 RVA: 0x001CAAA0 File Offset: 0x001C8CA0
	protected void SetFacebookPicture(Texture texture)
	{
		this.MessageImage.mainTexture = texture;
	}

	// Token: 0x0600622C RID: 25132 RVA: 0x001CAAB0 File Offset: 0x001C8CB0
	public virtual void GetMessagePicture()
	{
		if (HttpConnectionManager.Instance.FacebookIsConnected())
		{
			if (this.friendPortrait != null)
			{
				UserState.SocialFriend socialFriend = UserState.Instance.GetSocialFriend(this.element.senderId.ToString());
				if (socialFriend != null)
				{
					this.friendPortrait.SetFriend(socialFriend);
				}
				else
				{
					this.MessageImage.mainTexture = (ResourcesEx.Load(this.TextureImage) as Texture);
				}
			}
		}
		else
		{
			this.MessageImage.mainTexture = (ResourcesEx.Load(this.TextureImage) as Texture);
		}
	}

	// Token: 0x0600622D RID: 25133 RVA: 0x001CAB4C File Offset: 0x001C8D4C
	protected string GetFacebookName(bool parent = false)
	{
		if (HttpConnectionManager.Instance.FacebookIsConnected())
		{
			string friendAlias = UserState.Instance.getFriendAlias(this.element.senderId.ToString());
			if (!string.IsNullOrEmpty(friendAlias))
			{
				if (parent)
				{
					return " (" + friendAlias + ")";
				}
				return friendAlias;
			}
		}
		return string.Empty;
	}

	// Token: 0x0600622E RID: 25134 RVA: 0x001CABAC File Offset: 0x001C8DAC
	public virtual void SetAcceptCommand()
	{
		CommandHelper.AddSentMessage(this.element.messageId);
		CommandHelper.ProcessingBackendMessageCommand(this.element.receiverId, this.element.messageId, true);
	}

	// Token: 0x0600622F RID: 25135 RVA: 0x001CABE8 File Offset: 0x001C8DE8
	public virtual void SetCancelCommand()
	{
		CommandHelper.AddSentMessage(this.element.messageId);
		CommandHelper.ProcessingBackendMessageCommand(this.element.receiverId, this.element.messageId, false);
	}

	// Token: 0x040053E0 RID: 21472
	public UITexture MessageImage;

	// Token: 0x040053E1 RID: 21473
	public UILabel MessageSubject;

	// Token: 0x040053E2 RID: 21474
	public UILabel MessageBody;

	// Token: 0x040053E3 RID: 21475
	public UILabel ButtonAcceptLabel;

	// Token: 0x040053E4 RID: 21476
	public UIPanel ParticleSpawnPoint;

	// Token: 0x040053E5 RID: 21477
	[HideInInspector]
	public int ElementNumber;

	// Token: 0x040053E6 RID: 21478
	[HideInInspector]
	public MessageElement element;

	// Token: 0x040053E7 RID: 21479
	[HideInInspector]
	public string ElementSpriteName;

	// Token: 0x040053E8 RID: 21480
	[HideInInspector]
	public bool IsEmergentNotification;

	// Token: 0x040053E9 RID: 21481
	[HideInInspector]
	public string TextureImage = string.Empty;

	// Token: 0x040053EA RID: 21482
	public FriendPortrait friendPortrait;
}
