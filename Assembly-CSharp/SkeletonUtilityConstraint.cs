using System;
using UnityEngine;

// Token: 0x02000425 RID: 1061
[RequireComponent(typeof(SkeletonUtilityBone))]
[ExecuteInEditMode]
public abstract class SkeletonUtilityConstraint : MonoBehaviour
{
	// Token: 0x0600236E RID: 9070 RVA: 0x000AA218 File Offset: 0x000A8418
	protected virtual void OnEnable()
	{
		this.utilBone = base.GetComponent<SkeletonUtilityBone>();
		this.skeletonUtility = SkeletonUtility.GetInParent<SkeletonUtility>(base.transform);
		this.skeletonUtility.RegisterConstraint(this);
	}

	// Token: 0x0600236F RID: 9071 RVA: 0x000AA244 File Offset: 0x000A8444
	protected virtual void OnDisable()
	{
		this.skeletonUtility.UnregisterConstraint(this);
	}

	// Token: 0x06002370 RID: 9072
	public abstract void DoUpdate();

	// Token: 0x04001A97 RID: 6807
	protected SkeletonUtilityBone utilBone;

	// Token: 0x04001A98 RID: 6808
	protected SkeletonUtility skeletonUtility;
}
