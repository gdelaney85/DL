using System;
using UnityEngine;

// Token: 0x02000A67 RID: 2663
public class FacebookGiftController : MonoBehaviour
{
	// Token: 0x06004E5C RID: 20060 RVA: 0x001617E4 File Offset: 0x0015F9E4
	public void Init(ResourceData rd)
	{
		if (rd == null)
		{
			base.gameObject.SetActive(false);
		}
		else
		{
			GameResourcesManager.ResourceType typeResource = rd.TypeResource;
			switch (typeResource)
			{
			case GameResourcesManager.ResourceType.GEMS:
				this.SpriteReward.gameObject.SetActive(false);
				this.TextureReward.gameObject.SetActive(true);
				this.TextureReward.mainTexture = (Resources.Load("ic_gem3d") as Texture2D);
				break;
			default:
				if (typeResource == GameResourcesManager.ResourceType.RED_CRYSTAL)
				{
					this.SpriteReward.gameObject.SetActive(false);
					this.TextureReward.gameObject.SetActive(true);
					this.TextureReward.mainTexture = (Resources.Load("ic_crystal_red3d") as Texture2D);
				}
				break;
			case GameResourcesManager.ResourceType.LIVES:
				this.SpriteReward.gameObject.SetActive(true);
				this.TextureReward.gameObject.SetActive(false);
				break;
			}
			this.AmountLabel.SetText("x" + rd.Value, false);
		}
	}

	// Token: 0x04003DC7 RID: 15815
	public UISprite SpriteReward;

	// Token: 0x04003DC8 RID: 15816
	public UITexture TextureReward;

	// Token: 0x04003DC9 RID: 15817
	public UILabel AmountLabel;
}
