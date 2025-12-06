using System;
using UnityEngine;

// Token: 0x02000A44 RID: 2628
public class MovePlatformOnDestroy : MonoBehaviour
{
	// Token: 0x06004D94 RID: 19860 RVA: 0x0015C914 File Offset: 0x0015AB14
	private void OnDestroy()
	{
		this.Platform.Quiet = false;
		EventController.instance.EventPlatformActivate(this.Platform);
	}

	// Token: 0x04003CDE RID: 15582
	public MovingPlatform Platform;
}
