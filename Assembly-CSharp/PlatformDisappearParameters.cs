using System;
using UnityEngine;

// Token: 0x02000CC7 RID: 3271
public class PlatformDisappearParameters : MonoBehaviour
{
	// Token: 0x0400524F RID: 21071
	public bool HaveTriggerAsigned;

	// Token: 0x04005250 RID: 21072
	public float time = 2f;

	// Token: 0x04005251 RID: 21073
	public Transform parentPath;

	// Token: 0x04005252 RID: 21074
	public bool PlayerCanPositioned = true;

	// Token: 0x04005253 RID: 21075
	public BoxCollider PlatformCollider;

	// Token: 0x04005254 RID: 21076
	public Vector3 shakePosition;

	// Token: 0x04005255 RID: 21077
	public float timeWaitingBeforeDisappearPlatform;

	// Token: 0x04005256 RID: 21078
	public float timeShaking;

	// Token: 0x04005257 RID: 21079
	public float DelayTimeAppear = 2f;
}
