using System;

// Token: 0x0200039E RID: 926
[Serializable]
public class PhotonTransformViewScaleModel
{
	// Token: 0x04001791 RID: 6033
	public bool SynchronizeEnabled;

	// Token: 0x04001792 RID: 6034
	public PhotonTransformViewScaleModel.InterpolateOptions InterpolateOption;

	// Token: 0x04001793 RID: 6035
	public float InterpolateMoveTowardsSpeed = 1f;

	// Token: 0x04001794 RID: 6036
	public float InterpolateLerpSpeed;

	// Token: 0x0200039F RID: 927
	public enum InterpolateOptions
	{
		// Token: 0x04001796 RID: 6038
		Disabled,
		// Token: 0x04001797 RID: 6039
		MoveTowards,
		// Token: 0x04001798 RID: 6040
		Lerp
	}
}
