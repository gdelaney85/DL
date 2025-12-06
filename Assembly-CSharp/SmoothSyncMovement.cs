using System;
using Photon;
using UnityEngine;

// Token: 0x020003BC RID: 956
public class SmoothSyncMovement : Photon.MonoBehaviour
{
	// Token: 0x06001F5B RID: 8027 RVA: 0x000951AC File Offset: 0x000933AC
	public void Awake()
	{
		if (base.photonView == null || base.photonView.observed != this)
		{
			Debug.LogWarning(this + " is not observed by this object's photonView! OnPhotonSerializeView() in this class won't be used.");
		}
	}

	// Token: 0x06001F5C RID: 8028 RVA: 0x000951F0 File Offset: 0x000933F0
	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			stream.SendNext(base.transform.position);
			stream.SendNext(base.transform.rotation);
		}
		else
		{
			this.correctPlayerPos = (Vector3)stream.ReceiveNext();
			this.correctPlayerRot = (Quaternion)stream.ReceiveNext();
		}
	}

	// Token: 0x06001F5D RID: 8029 RVA: 0x0009525C File Offset: 0x0009345C
	public void Update()
	{
		if (!base.photonView.isMine)
		{
			base.transform.position = Vector3.Lerp(base.transform.position, this.correctPlayerPos, Time.deltaTime * this.SmoothingDelay);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, this.correctPlayerRot, Time.deltaTime * this.SmoothingDelay);
		}
	}

	// Token: 0x040017E3 RID: 6115
	public float SmoothingDelay = 5f;

	// Token: 0x040017E4 RID: 6116
	private Vector3 correctPlayerPos = Vector3.zero;

	// Token: 0x040017E5 RID: 6117
	private Quaternion correctPlayerRot = Quaternion.identity;
}
