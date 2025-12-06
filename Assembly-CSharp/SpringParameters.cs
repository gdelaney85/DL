using System;
using UnityEngine;

// Token: 0x02000C9D RID: 3229
public class SpringParameters : MonoBehaviour
{
	// Token: 0x06005FE2 RID: 24546 RVA: 0x001BC3F0 File Offset: 0x001BA5F0
	private void OnDrawGizmos()
	{
		Spring[] componentsInChildren = base.transform.GetComponentsInChildren<Spring>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].FactorJump = this.FactorJump;
			componentsInChildren[i].DrawGizmo();
		}
	}

	// Token: 0x040050EC RID: 20716
	public Spring.VisualType VType;

	// Token: 0x040050ED RID: 20717
	public float FactorJump = 2.92f;

	// Token: 0x040050EE RID: 20718
	public float FactorForward = 2f;

	// Token: 0x040050EF RID: 20719
	public float WaitToActivateDoubleJump = 0.5f;

	// Token: 0x040050F0 RID: 20720
	public float ForceImpulseUpEnemyDeath = 50f;

	// Token: 0x040050F1 RID: 20721
	public float ForceImpulseForwardEnemyDeath = 50f;

	// Token: 0x040050F2 RID: 20722
	public bool DrawTrajectory = true;
}
