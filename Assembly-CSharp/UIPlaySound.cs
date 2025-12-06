using System;
using UnityEngine;

// Token: 0x020002C9 RID: 713
[AddComponentMenu("NGUI/Interaction/Play Sound")]
public class UIPlaySound : MonoBehaviour
{
	// Token: 0x1700029D RID: 669
	// (get) Token: 0x0600166F RID: 5743 RVA: 0x000551B0 File Offset: 0x000533B0
	private bool canPlay
	{
		get
		{
			if (!base.enabled)
			{
				return false;
			}
			UIButton component = base.GetComponent<UIButton>();
			return component == null || component.isEnabled;
		}
	}

	// Token: 0x06001670 RID: 5744 RVA: 0x000551E8 File Offset: 0x000533E8
	private void OnEnable()
	{
		if (this.trigger == UIPlaySound.Trigger.OnEnable)
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x06001671 RID: 5745 RVA: 0x0005521C File Offset: 0x0005341C
	private void OnDisable()
	{
		if (this.trigger == UIPlaySound.Trigger.OnDisable)
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x06001672 RID: 5746 RVA: 0x00055250 File Offset: 0x00053450
	private void OnHover(bool isOver)
	{
		if (this.trigger == UIPlaySound.Trigger.OnMouseOver)
		{
			if (this.mIsOver == isOver)
			{
				return;
			}
			this.mIsOver = isOver;
		}
		if (this.canPlay && ((isOver && this.trigger == UIPlaySound.Trigger.OnMouseOver) || (!isOver && this.trigger == UIPlaySound.Trigger.OnMouseOut)))
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x000552C4 File Offset: 0x000534C4
	private void OnPress(bool isPressed)
	{
		if (this.trigger == UIPlaySound.Trigger.OnPress)
		{
			if (this.mIsOver == isPressed)
			{
				return;
			}
			this.mIsOver = isPressed;
		}
		if (this.canPlay && ((isPressed && this.trigger == UIPlaySound.Trigger.OnPress) || (!isPressed && this.trigger == UIPlaySound.Trigger.OnRelease)))
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x00055338 File Offset: 0x00053538
	private void OnClick()
	{
		if (this.canPlay && this.trigger == UIPlaySound.Trigger.OnClick)
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x00055374 File Offset: 0x00053574
	private void OnSelect(bool isSelected)
	{
		if (this.canPlay && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x06001676 RID: 5750 RVA: 0x0005539C File Offset: 0x0005359C
	public void Play()
	{
		NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
	}

	// Token: 0x0400104D RID: 4173
	public AudioClip audioClip;

	// Token: 0x0400104E RID: 4174
	public UIPlaySound.Trigger trigger;

	// Token: 0x0400104F RID: 4175
	[Range(0f, 1f)]
	public float volume = 1f;

	// Token: 0x04001050 RID: 4176
	[Range(0f, 2f)]
	public float pitch = 1f;

	// Token: 0x04001051 RID: 4177
	private bool mIsOver;

	// Token: 0x020002CA RID: 714
	public enum Trigger
	{
		// Token: 0x04001053 RID: 4179
		OnClick,
		// Token: 0x04001054 RID: 4180
		OnMouseOver,
		// Token: 0x04001055 RID: 4181
		OnMouseOut,
		// Token: 0x04001056 RID: 4182
		OnPress,
		// Token: 0x04001057 RID: 4183
		OnRelease,
		// Token: 0x04001058 RID: 4184
		Custom,
		// Token: 0x04001059 RID: 4185
		OnEnable,
		// Token: 0x0400105A RID: 4186
		OnDisable
	}
}
