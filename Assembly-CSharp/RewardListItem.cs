using System;
using UnityEngine;

// Token: 0x02000D35 RID: 3381
public class RewardListItem : MonoBehaviour
{
	// Token: 0x06006469 RID: 25705 RVA: 0x001D8410 File Offset: 0x001D6610
	public void SetValues(string iconName, string amountName, string resourceName)
	{
		if (this.IsDragon(iconName))
		{
			this.iconDragonFrame.gameObject.SetActive(true);
			this.icon.gameObject.SetActive(false);
			this.dragonFace.SetSkinDragon(iconName);
		}
		else
		{
			this.iconDragonFrame.gameObject.SetActive(false);
			this.icon.gameObject.SetActive(true);
			Texture texture = Resources.Load(iconName) as Texture;
			if (texture != null)
			{
				if (this.IsIAP(iconName))
				{
					this.icon.height = 100;
				}
				else
				{
					this.icon.height = 75;
				}
				this.icon.mainTexture = texture;
			}
		}
		this.amount.SetKey(amountName, false);
		this.resource.SetKey(resourceName, false);
	}

	// Token: 0x0600646A RID: 25706 RVA: 0x001D84E8 File Offset: 0x001D66E8
	private bool IsIAP(string iconName)
	{
		return iconName.Contains("IAP");
	}

	// Token: 0x0600646B RID: 25707 RVA: 0x001D84F8 File Offset: 0x001D66F8
	private bool IsDragon(string iconName)
	{
		return iconName.Contains("dragon");
	}

	// Token: 0x04005622 RID: 22050
	public UISprite iconDragonFrame;

	// Token: 0x04005623 RID: 22051
	public UITexture icon;

	// Token: 0x04005624 RID: 22052
	public DragonIconController dragonFace;

	// Token: 0x04005625 RID: 22053
	public UILabel amount;

	// Token: 0x04005626 RID: 22054
	public UILabel resource;
}
