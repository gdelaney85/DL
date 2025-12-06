using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A89 RID: 2697
[Serializable]
public class TextureTutorialData
{
	// Token: 0x04003F73 RID: 16243
	public List<GameObject> texturesToPass = new List<GameObject>();

	// Token: 0x04003F74 RID: 16244
	public float MainImageTime = 0.75f;

	// Token: 0x04003F75 RID: 16245
	public float TimeBetweenImages = 0.75f;

	// Token: 0x04003F76 RID: 16246
	public float LastImageTime = 0.75f;
}
