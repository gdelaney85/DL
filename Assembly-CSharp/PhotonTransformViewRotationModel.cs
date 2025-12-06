using System;

// Token: 0x0200039B RID: 923
[Serializable]
public class PhotonTransformViewRotationModel
{
	// Token: 0x04001787 RID: 6023
	public bool SynchronizeEnabled;

	// Token: 0x04001788 RID: 6024
	public PhotonTransformViewRotationModel.InterpolateOptions InterpolateOption = PhotonTransformViewRotationModel.InterpolateOptions.RotateTowards;

	// Token: 0x04001789 RID: 6025
	public float InterpolateRotateTowardsSpeed = 180f;

	// Token: 0x0400178A RID: 6026
	public float InterpolateLerpSpeed = 5f;

	// Token: 0x0200039C RID: 924
	public enum InterpolateOptions
	{
		// Token: 0x0400178C RID: 6028
		Disabled,
		// Token: 0x0400178D RID: 6029
		RotateTowards,
		// Token: 0x0400178E RID: 6030
		Lerp
	}
}
