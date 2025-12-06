using System;
using UnityEngine;

// Token: 0x02000A8F RID: 2703
public class GachaCounter : MonoBehaviour
{
	// Token: 0x06004FF7 RID: 20471 RVA: 0x0016C6C0 File Offset: 0x0016A8C0
	private void Update()
	{
		if (UserState.Instance.FreeGachaIsUnlocked)
		{
			this.spriteCounter.gameObject.SetActive(true);
			if (UserState.Instance.FreeGachaAvailable || UserState.Instance.ViralGachaAvailable)
			{
				this.labelCounter.SetKey("tid_gifting_gift_ready", false);
			}
			else
			{
				this.labelCounter.SetText(PrototypeHelper.FormatTimeHourMinSec(UserState.Instance.FreeGachaAvailableTimeLeft), false);
			}
		}
		else
		{
			this.spriteCounter.gameObject.SetActive(false);
		}
	}

	// Token: 0x04003FB6 RID: 16310
	public UISprite spriteCounter;

	// Token: 0x04003FB7 RID: 16311
	public UILabel labelCounter;

	// Token: 0x04003FB8 RID: 16312
	public CrystalButtonAnimationController crbac;
}
