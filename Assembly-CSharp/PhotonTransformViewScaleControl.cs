using System;
using UnityEngine;

// Token: 0x0200039D RID: 925
public class PhotonTransformViewScaleControl
{
	// Token: 0x06001EE8 RID: 7912 RVA: 0x00093004 File Offset: 0x00091204
	public PhotonTransformViewScaleControl(PhotonTransformViewScaleModel model)
	{
		this.m_Model = model;
	}

	// Token: 0x06001EE9 RID: 7913 RVA: 0x00093020 File Offset: 0x00091220
	public Vector3 GetScale(Vector3 currentScale)
	{
		switch (this.m_Model.InterpolateOption)
		{
		default:
			return this.m_NetworkScale;
		case PhotonTransformViewScaleModel.InterpolateOptions.MoveTowards:
			return Vector3.MoveTowards(currentScale, this.m_NetworkScale, this.m_Model.InterpolateMoveTowardsSpeed * Time.deltaTime);
		case PhotonTransformViewScaleModel.InterpolateOptions.Lerp:
			return Vector3.Lerp(currentScale, this.m_NetworkScale, this.m_Model.InterpolateLerpSpeed * Time.deltaTime);
		}
	}

	// Token: 0x06001EEA RID: 7914 RVA: 0x00093094 File Offset: 0x00091294
	public void OnPhotonSerializeView(Vector3 currentScale, PhotonStream stream, PhotonMessageInfo info)
	{
		if (!this.m_Model.SynchronizeEnabled)
		{
			return;
		}
		if (stream.isWriting)
		{
			stream.SendNext(currentScale);
			this.m_NetworkScale = currentScale;
		}
		else
		{
			this.m_NetworkScale = (Vector3)stream.ReceiveNext();
		}
	}

	// Token: 0x0400178F RID: 6031
	private PhotonTransformViewScaleModel m_Model;

	// Token: 0x04001790 RID: 6032
	private Vector3 m_NetworkScale = Vector3.one;
}
