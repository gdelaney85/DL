using System;
using UnityEngine;

// Token: 0x020002C2 RID: 706
[AddComponentMenu("NGUI/UI/Image Button")]
public class UIImageButton : MonoBehaviour
{
	// Token: 0x17000299 RID: 665
	// (get) Token: 0x06001635 RID: 5685 RVA: 0x00053DAC File Offset: 0x00051FAC
	// (set) Token: 0x06001636 RID: 5686 RVA: 0x00053DDC File Offset: 0x00051FDC
	public bool isEnabled
	{
		get
		{
			Collider component = base.gameObject.GetComponent<Collider>();
			return component && component.enabled;
		}
		set
		{
			Collider component = base.gameObject.GetComponent<Collider>();
			if (!component)
			{
				return;
			}
			if (component.enabled != value)
			{
				component.enabled = value;
				this.UpdateImage();
			}
		}
	}

	// Token: 0x06001637 RID: 5687 RVA: 0x00053E1C File Offset: 0x0005201C
	private void OnEnable()
	{
		if (this.target == null)
		{
			this.target = base.GetComponentInChildren<UISprite>();
		}
		this.UpdateImage();
	}

	// Token: 0x06001638 RID: 5688 RVA: 0x00053E44 File Offset: 0x00052044
	private void OnValidate()
	{
		if (this.target != null)
		{
			if (string.IsNullOrEmpty(this.normalSprite))
			{
				this.normalSprite = this.target.spriteName;
			}
			if (string.IsNullOrEmpty(this.hoverSprite))
			{
				this.hoverSprite = this.target.spriteName;
			}
			if (string.IsNullOrEmpty(this.pressedSprite))
			{
				this.pressedSprite = this.target.spriteName;
			}
			if (string.IsNullOrEmpty(this.disabledSprite))
			{
				this.disabledSprite = this.target.spriteName;
			}
		}
	}

	// Token: 0x06001639 RID: 5689 RVA: 0x00053EE8 File Offset: 0x000520E8
	private void UpdateImage()
	{
		if (this.target != null)
		{
			if (this.isEnabled)
			{
				this.SetSprite((!UICamera.IsHighlighted(base.gameObject)) ? this.normalSprite : this.hoverSprite);
			}
			else
			{
				this.SetSprite(this.disabledSprite);
			}
		}
	}

	// Token: 0x0600163A RID: 5690 RVA: 0x00053F4C File Offset: 0x0005214C
	private void OnHover(bool isOver)
	{
		if (this.isEnabled && this.target != null)
		{
			this.SetSprite((!isOver) ? this.normalSprite : this.hoverSprite);
		}
	}

	// Token: 0x0600163B RID: 5691 RVA: 0x00053F88 File Offset: 0x00052188
	private void OnPress(bool pressed)
	{
		if (pressed)
		{
			this.SetSprite(this.pressedSprite);
		}
		else
		{
			this.UpdateImage();
		}
	}

	// Token: 0x0600163C RID: 5692 RVA: 0x00053FA8 File Offset: 0x000521A8
	private void SetSprite(string sprite)
	{
		if (this.target.atlas == null || this.target.atlas.GetSprite(sprite) == null)
		{
			return;
		}
		this.target.spriteName = sprite;
		if (this.pixelSnap)
		{
			this.target.MakePixelPerfect();
		}
	}

	// Token: 0x04001016 RID: 4118
	public UISprite target;

	// Token: 0x04001017 RID: 4119
	public string normalSprite;

	// Token: 0x04001018 RID: 4120
	public string hoverSprite;

	// Token: 0x04001019 RID: 4121
	public string pressedSprite;

	// Token: 0x0400101A RID: 4122
	public string disabledSprite;

	// Token: 0x0400101B RID: 4123
	public bool pixelSnap = true;
}
