using System;
using UnityEngine;

// Token: 0x020002D8 RID: 728
public class UIShowControlScheme : MonoBehaviour
{
	// Token: 0x06001703 RID: 5891 RVA: 0x0005A2E4 File Offset: 0x000584E4
	private void OnEnable()
	{
		UICamera.onSchemeChange = (UICamera.OnSchemeChange)Delegate.Combine(UICamera.onSchemeChange, new UICamera.OnSchemeChange(this.OnScheme));
		this.OnScheme();
	}

	// Token: 0x06001704 RID: 5892 RVA: 0x0005A318 File Offset: 0x00058518
	private void OnDisable()
	{
		UICamera.onSchemeChange = (UICamera.OnSchemeChange)Delegate.Remove(UICamera.onSchemeChange, new UICamera.OnSchemeChange(this.OnScheme));
	}

	// Token: 0x06001705 RID: 5893 RVA: 0x0005A348 File Offset: 0x00058548
	private void OnScheme()
	{
		if (this.target != null)
		{
			UICamera.ControlScheme currentScheme = UICamera.currentScheme;
			if (currentScheme == UICamera.ControlScheme.Mouse)
			{
				this.target.SetActive(this.mouse);
			}
			else if (currentScheme == UICamera.ControlScheme.Touch)
			{
				this.target.SetActive(this.touch);
			}
			else if (currentScheme == UICamera.ControlScheme.Controller)
			{
				this.target.SetActive(this.controller);
			}
		}
	}

	// Token: 0x040010EF RID: 4335
	public GameObject target;

	// Token: 0x040010F0 RID: 4336
	public bool mouse;

	// Token: 0x040010F1 RID: 4337
	public bool touch;

	// Token: 0x040010F2 RID: 4338
	public bool controller = true;
}
