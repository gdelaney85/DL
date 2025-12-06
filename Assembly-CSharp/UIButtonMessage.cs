using System;
using UnityEngine;

// Token: 0x020002AC RID: 684
[AddComponentMenu("NGUI/Interaction/Button Message (Legacy)")]
public class UIButtonMessage : MonoBehaviour
{
	// Token: 0x0600159D RID: 5533 RVA: 0x000500C4 File Offset: 0x0004E2C4
	private void Start()
	{
		this.mStarted = true;
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x000500D0 File Offset: 0x0004E2D0
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x0600159F RID: 5535 RVA: 0x000500F0 File Offset: 0x0004E2F0
	private void OnHover(bool isOver)
	{
		if (base.enabled && ((isOver && this.trigger == UIButtonMessage.Trigger.OnMouseOver) || (!isOver && this.trigger == UIButtonMessage.Trigger.OnMouseOut)))
		{
			this.Send();
		}
	}

	// Token: 0x060015A0 RID: 5536 RVA: 0x00050128 File Offset: 0x0004E328
	private void OnPress(bool isPressed)
	{
		if (base.enabled && ((isPressed && this.trigger == UIButtonMessage.Trigger.OnPress) || (!isPressed && this.trigger == UIButtonMessage.Trigger.OnRelease)))
		{
			this.Send();
		}
	}

	// Token: 0x060015A1 RID: 5537 RVA: 0x00050160 File Offset: 0x0004E360
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x060015A2 RID: 5538 RVA: 0x00050188 File Offset: 0x0004E388
	private void OnClick()
	{
		if (base.enabled && this.trigger == UIButtonMessage.Trigger.OnClick)
		{
			this.Send();
		}
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x000501A8 File Offset: 0x0004E3A8
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == UIButtonMessage.Trigger.OnDoubleClick)
		{
			this.Send();
		}
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x000501C8 File Offset: 0x0004E3C8
	private void Send()
	{
		if (string.IsNullOrEmpty(this.functionName))
		{
			return;
		}
		if (this.target == null)
		{
			this.target = base.gameObject;
		}
		if (this.includeChildren)
		{
			Transform[] componentsInChildren = this.target.GetComponentsInChildren<Transform>();
			int i = 0;
			int num = componentsInChildren.Length;
			while (i < num)
			{
				Transform transform = componentsInChildren[i];
				transform.gameObject.SendMessage(this.functionName, base.gameObject, SendMessageOptions.DontRequireReceiver);
				i++;
			}
		}
		else
		{
			this.target.SendMessage(this.functionName, base.gameObject, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x04000F6E RID: 3950
	public GameObject target;

	// Token: 0x04000F6F RID: 3951
	public string functionName;

	// Token: 0x04000F70 RID: 3952
	public UIButtonMessage.Trigger trigger;

	// Token: 0x04000F71 RID: 3953
	public bool includeChildren;

	// Token: 0x04000F72 RID: 3954
	private bool mStarted;

	// Token: 0x020002AD RID: 685
	public enum Trigger
	{
		// Token: 0x04000F74 RID: 3956
		OnClick,
		// Token: 0x04000F75 RID: 3957
		OnMouseOver,
		// Token: 0x04000F76 RID: 3958
		OnMouseOut,
		// Token: 0x04000F77 RID: 3959
		OnPress,
		// Token: 0x04000F78 RID: 3960
		OnRelease,
		// Token: 0x04000F79 RID: 3961
		OnDoubleClick
	}
}
