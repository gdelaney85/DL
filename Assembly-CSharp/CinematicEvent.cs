using System;
using UnityEngine;

// Token: 0x020008B7 RID: 2231
[Serializable]
public class CinematicEvent
{
	// Token: 0x0400317C RID: 12668
	[SerializeField]
	public int ExecutionOrder;

	// Token: 0x0400317D RID: 12669
	[SerializeField]
	public CinematicEventController.TYPE_EVENT TypeEvent;

	// Token: 0x0400317E RID: 12670
	[SerializeField]
	public CinematicEventController.TYPE_ANIMATION TypeAnimation = CinematicEventController.TYPE_ANIMATION.TRIGGER;

	// Token: 0x0400317F RID: 12671
	[SerializeField]
	public GameObject Target;

	// Token: 0x04003180 RID: 12672
	[SerializeField]
	public GameObject StartPoint;

	// Token: 0x04003181 RID: 12673
	[SerializeField]
	public GameObject EndPoint;

	// Token: 0x04003182 RID: 12674
	[SerializeField]
	public string AnimationToTrigger = string.Empty;

	// Token: 0x04003183 RID: 12675
	[SerializeField]
	public string NamePrefabToInstantiate = string.Empty;

	// Token: 0x04003184 RID: 12676
	[SerializeField]
	public Animator TargetAnimator;

	// Token: 0x04003185 RID: 12677
	[SerializeField]
	public float DelayInit;

	// Token: 0x04003186 RID: 12678
	[SerializeField]
	public float TimeAction = 2f;

	// Token: 0x04003187 RID: 12679
	[SerializeField]
	public int IntValueAnimator;

	// Token: 0x04003188 RID: 12680
	[SerializeField]
	public bool BoolValueAnimator = true;

	// Token: 0x04003189 RID: 12681
	[SerializeField]
	public float FloatValueAnimator;

	// Token: 0x0400318A RID: 12682
	[SerializeField]
	public MeshRenderer Mesh;

	// Token: 0x0400318B RID: 12683
	[SerializeField]
	public Vector2 OffsetTile = Vector2.one;

	// Token: 0x0400318C RID: 12684
	[SerializeField]
	public CinematicEventController.EASE EaseType;

	// Token: 0x0400318D RID: 12685
	[SerializeField]
	public CinematicEventController.TYPE_SPAWN TypeSpawn;

	// Token: 0x0400318E RID: 12686
	[SerializeField]
	public CinematicEventController.TYPE_MOVEMENT TypeMovement;

	// Token: 0x0400318F RID: 12687
	[SerializeField]
	public CinematicEventController.TYPE_INIT_MOVEMENT TypeInitMovement;

	// Token: 0x04003190 RID: 12688
	[SerializeField]
	public string nameEvent = string.Empty;
}
