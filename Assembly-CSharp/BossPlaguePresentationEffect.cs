using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000A20 RID: 2592
public class BossPlaguePresentationEffect : MonoBehaviour
{
	// Token: 0x06004CD8 RID: 19672 RVA: 0x00159254 File Offset: 0x00157454
	public void DisappearBossPlague()
	{
		base.StartCoroutine(this.DisappearBossPlagueAfter(0.2f));
	}

	// Token: 0x06004CD9 RID: 19673 RVA: 0x00159268 File Offset: 0x00157468
	public void ActivateBossPlague()
	{
		this.BossPlague.GetComponent<AngryShooterBOSSPlagueBehavior>().SetPaused(false);
	}

	// Token: 0x06004CDA RID: 19674 RVA: 0x0015927C File Offset: 0x0015747C
	private IEnumerator DisappearBossPlagueAfter(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		this.BossPlague._behaviorController.BlockAllStates = false;
		this.BossPlague.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
		this.BossPlague.GetComponent<AngryShooterBOSSPlagueBehavior>().SetPaused(true);
		yield break;
	}

	// Token: 0x04003C32 RID: 15410
	public IEnemy BossPlague;
}
