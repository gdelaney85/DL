using System;
using UnityEngine;

// Token: 0x02000A51 RID: 2641
public class BadgePotionExpController : MonoBehaviour
{
	// Token: 0x06004DCD RID: 19917 RVA: 0x0015D634 File Offset: 0x0015B834
	private void OnEnable()
	{
		if (this.place == PlaceBadgePotion.DRAGON_BUTTON)
		{
			this.badge.SetActive(UserState.Instance.CheckAnyDragonCanUpgrade());
		}
	}

	// Token: 0x06004DCE RID: 19918 RVA: 0x0015D664 File Offset: 0x0015B864
	public void AskBadge(int dragonID)
	{
		this.badge.SetActive(UserState.Instance.CheckDragonCanUpgrade(dragonID));
	}

	// Token: 0x04003D09 RID: 15625
	public PlaceBadgePotion place;

	// Token: 0x04003D0A RID: 15626
	public GameObject badge;
}
