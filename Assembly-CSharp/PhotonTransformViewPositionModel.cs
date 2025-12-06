using System;
using UnityEngine;

// Token: 0x02000397 RID: 919
[Serializable]
public class PhotonTransformViewPositionModel
{
	// Token: 0x0400176C RID: 5996
	public bool SynchronizeEnabled;

	// Token: 0x0400176D RID: 5997
	public bool TeleportEnabled = true;

	// Token: 0x0400176E RID: 5998
	public float TeleportIfDistanceGreaterThan = 3f;

	// Token: 0x0400176F RID: 5999
	public PhotonTransformViewPositionModel.InterpolateOptions InterpolateOption = PhotonTransformViewPositionModel.InterpolateOptions.EstimatedSpeed;

	// Token: 0x04001770 RID: 6000
	public float InterpolateMoveTowardsSpeed = 1f;

	// Token: 0x04001771 RID: 6001
	public float InterpolateLerpSpeed = 1f;

	// Token: 0x04001772 RID: 6002
	public float InterpolateMoveTowardsAcceleration = 2f;

	// Token: 0x04001773 RID: 6003
	public float InterpolateMoveTowardsDeceleration = 2f;

	// Token: 0x04001774 RID: 6004
	public AnimationCurve InterpolateSpeedCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(-1f, 0f, 0f, float.PositiveInfinity),
		new Keyframe(0f, 1f, 0f, 0f),
		new Keyframe(1f, 1f, 0f, 1f),
		new Keyframe(4f, 4f, 1f, 0f)
	});

	// Token: 0x04001775 RID: 6005
	public PhotonTransformViewPositionModel.ExtrapolateOptions ExtrapolateOption;

	// Token: 0x04001776 RID: 6006
	public float ExtrapolateSpeed = 1f;

	// Token: 0x04001777 RID: 6007
	public bool ExtrapolateIncludingRoundTripTime = true;

	// Token: 0x04001778 RID: 6008
	public int ExtrapolateNumberOfStoredPositions = 1;

	// Token: 0x04001779 RID: 6009
	public bool DrawErrorGizmo = true;

	// Token: 0x02000398 RID: 920
	public enum InterpolateOptions
	{
		// Token: 0x0400177B RID: 6011
		Disabled,
		// Token: 0x0400177C RID: 6012
		FixedSpeed,
		// Token: 0x0400177D RID: 6013
		EstimatedSpeed,
		// Token: 0x0400177E RID: 6014
		SynchronizeValues,
		// Token: 0x0400177F RID: 6015
		Lerp
	}

	// Token: 0x02000399 RID: 921
	public enum ExtrapolateOptions
	{
		// Token: 0x04001781 RID: 6017
		Disabled,
		// Token: 0x04001782 RID: 6018
		SynchronizeValues,
		// Token: 0x04001783 RID: 6019
		EstimateSpeedAndTurn,
		// Token: 0x04001784 RID: 6020
		FixedSpeed
	}
}
