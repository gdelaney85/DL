using System;
using UnityEngine;

// Token: 0x020008DB RID: 2267
public class GhostPath : MonoBehaviour
{
	// Token: 0x06003FD4 RID: 16340 RVA: 0x001129B8 File Offset: 0x00110BB8
	private void Start()
	{
	}

	// Token: 0x04003256 RID: 12886
	public GhostPath.StateGhost State;

	// Token: 0x04003257 RID: 12887
	public float time = 2f;

	// Token: 0x020008DC RID: 2268
	public enum StateGhost
	{
		// Token: 0x04003259 RID: 12889
		WAIT_START,
		// Token: 0x0400325A RID: 12890
		WALK,
		// Token: 0x0400325B RID: 12891
		WAIT,
		// Token: 0x0400325C RID: 12892
		JUMP,
		// Token: 0x0400325D RID: 12893
		CLIMB,
		// Token: 0x0400325E RID: 12894
		EXIT_CLIMB,
		// Token: 0x0400325F RID: 12895
		IN_AIR,
		// Token: 0x04003260 RID: 12896
		END
	}
}
