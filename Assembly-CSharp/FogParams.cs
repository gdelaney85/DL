using System;
using UnityEngine;

// Token: 0x02000A2B RID: 2603
public class FogParams : MonoBehaviour
{
	// Token: 0x06004D18 RID: 19736 RVA: 0x0015A55C File Offset: 0x0015875C
	public void ApplyFogSettings()
	{
		RenderSettings.fog = true;
		RenderSettings.fogColor = new Color(this.FogColorRed, this.FogColorGreen, this.FogColorBlue);
		RenderSettings.fogMode = this.Mode;
		if (this.Mode == FogMode.Linear)
		{
			RenderSettings.fogStartDistance = this.LinearStartDistance;
			RenderSettings.fogEndDistance = this.LinearEndDistance;
		}
		else
		{
			RenderSettings.fogDensity = this.ExponentialDensity;
		}
	}

	// Token: 0x04003C6D RID: 15469
	public float FogColorRed;

	// Token: 0x04003C6E RID: 15470
	public float FogColorGreen;

	// Token: 0x04003C6F RID: 15471
	public float FogColorBlue;

	// Token: 0x04003C70 RID: 15472
	public FogMode Mode;

	// Token: 0x04003C71 RID: 15473
	public float LinearStartDistance;

	// Token: 0x04003C72 RID: 15474
	public float LinearEndDistance;

	// Token: 0x04003C73 RID: 15475
	public float ExponentialDensity;
}
