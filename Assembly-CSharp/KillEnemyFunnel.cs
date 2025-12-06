using System;
using UnityEngine;

// Token: 0x02000D59 RID: 3417
public class KillEnemyFunnel : MonoBehaviour
{
	// Token: 0x0600656B RID: 25963 RVA: 0x001DC018 File Offset: 0x001DA218
	private void OnDestroy()
	{
		EventTrackerHelper.Funnel("GameEvent", this.FunnelId);
	}

	// Token: 0x040056EE RID: 22254
	public string FunnelId = "10109";
}
