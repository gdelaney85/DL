using System;
using UnityEngine;

// Token: 0x02000C75 RID: 3189
public class InitializeBooster : MonoBehaviour
{
	// Token: 0x06005F43 RID: 24387 RVA: 0x001B7C10 File Offset: 0x001B5E10
	public void SetUse(InitializeBooster.BoosterUse use, PowerUpItem item = null)
	{
		if (use != InitializeBooster.BoosterUse.INGAME)
		{
			if (use == InitializeBooster.BoosterUse.GUI)
			{
				this.InGameCode.SetRecursiveActive(false);
				this.Particles.SetRecursiveActive(false);
			}
		}
		else
		{
			this.InGameCode.SetRecursiveActive(true);
			this.Particles.SetRecursiveActive(true);
		}
	}

	// Token: 0x04004FF1 RID: 20465
	public GameObject RendererObject;

	// Token: 0x04004FF2 RID: 20466
	public GameObject InGameCode;

	// Token: 0x04004FF3 RID: 20467
	public GameObject Particles;

	// Token: 0x02000C76 RID: 3190
	public enum BoosterUse
	{
		// Token: 0x04004FF5 RID: 20469
		INGAME,
		// Token: 0x04004FF6 RID: 20470
		GUI
	}
}
