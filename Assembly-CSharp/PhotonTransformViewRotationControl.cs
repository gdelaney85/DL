using System;
using UnityEngine;

// Token: 0x0200039A RID: 922
public class PhotonTransformViewRotationControl
{
	// Token: 0x06001EE4 RID: 7908 RVA: 0x00092F04 File Offset: 0x00091104
	public PhotonTransformViewRotationControl(PhotonTransformViewRotationModel model)
	{
		this.m_Model = model;
	}

	// Token: 0x06001EE5 RID: 7909 RVA: 0x00092F14 File Offset: 0x00091114
	public Quaternion GetRotation(Quaternion currentRotation)
	{
		switch (this.m_Model.InterpolateOption)
		{
		default:
			return this.m_NetworkRotation;
		case PhotonTransformViewRotationModel.InterpolateOptions.RotateTowards:
			return Quaternion.RotateTowards(currentRotation, this.m_NetworkRotation, this.m_Model.InterpolateRotateTowardsSpeed * Time.deltaTime);
		case PhotonTransformViewRotationModel.InterpolateOptions.Lerp:
			return Quaternion.Lerp(currentRotation, this.m_NetworkRotation, this.m_Model.InterpolateLerpSpeed * Time.deltaTime);
		}
	}

	// Token: 0x06001EE6 RID: 7910 RVA: 0x00092F88 File Offset: 0x00091188
	public void OnPhotonSerializeView(Quaternion currentRotation, PhotonStream stream, PhotonMessageInfo info)
	{
		if (!this.m_Model.SynchronizeEnabled)
		{
			return;
		}
		if (stream.isWriting)
		{
			stream.SendNext(currentRotation);
			this.m_NetworkRotation = currentRotation;
		}
		else
		{
			this.m_NetworkRotation = (Quaternion)stream.ReceiveNext();
		}
	}

	// Token: 0x04001785 RID: 6021
	private PhotonTransformViewRotationModel m_Model;

	// Token: 0x04001786 RID: 6022
	private Quaternion m_NetworkRotation;
}
