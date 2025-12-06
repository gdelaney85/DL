using System;

// Token: 0x02000CF3 RID: 3315
public class InboxMessageTwoButtons : InboxMessage
{
	// Token: 0x06006231 RID: 25137 RVA: 0x001CAC2C File Offset: 0x001C8E2C
	public virtual void OnClickButtonCancel()
	{
		this.DisableButtons();
		this.CancelEffect();
		this.RemoveMessageCancel();
	}

	// Token: 0x06006232 RID: 25138 RVA: 0x001CAC40 File Offset: 0x001C8E40
	public virtual void CancelEffect()
	{
	}

	// Token: 0x06006233 RID: 25139 RVA: 0x001CAC44 File Offset: 0x001C8E44
	public virtual void RemoveMessageCancel()
	{
		this.SetCancelCommand();
		InboxMessageCenter.Instance.RemoveMessageFromMessageCenterPopup(this.element, null);
	}

	// Token: 0x06006234 RID: 25140 RVA: 0x001CAC60 File Offset: 0x001C8E60
	public override void DisableButtons()
	{
		if (this.ButtonAcceptLabel != null)
		{
			UIButton component = this.ButtonAcceptSprite.parent.GetComponent<UIButton>();
			if (component != null)
			{
				component.isEnabled = false;
				component.SetState(UIButtonColor.State.Disabled, true);
			}
		}
		if (this.ButtonCancelSprite != null)
		{
			UIButton component2 = this.ButtonCancelSprite.parent.GetComponent<UIButton>();
			if (component2 != null)
			{
				component2.isEnabled = false;
				component2.SetState(UIButtonColor.State.Disabled, true);
			}
		}
	}

	// Token: 0x040053EB RID: 21483
	public UISprite ButtonAcceptSprite;

	// Token: 0x040053EC RID: 21484
	public UISprite ButtonCancelSprite;
}
