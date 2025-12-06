using System;
using System.Collections;
using Photon;
using UnityEngine;

// Token: 0x020003A9 RID: 937
[RequireComponent(typeof(PhotonView))]
public class OnClickDestroy : Photon.MonoBehaviour
{
	// Token: 0x06001F20 RID: 7968 RVA: 0x00093EF0 File Offset: 0x000920F0
	public void OnClick()
	{
		if (!this.DestroyByRpc)
		{
			PhotonNetwork.Destroy(base.gameObject);
		}
		else
		{
			base.photonView.RPC("DestroyRpc", PhotonTargets.AllBuffered, new object[0]);
		}
	}

	// Token: 0x06001F21 RID: 7969 RVA: 0x00093F30 File Offset: 0x00092130
	[PunRPC]
	public IEnumerator DestroyRpc()
	{
		UnityEngine.Object.Destroy(base.gameObject);
		yield return 0;
		PhotonNetwork.UnAllocateViewID(base.photonView.viewID);
		yield break;
	}

	// Token: 0x040017BD RID: 6077
	public bool DestroyByRpc;
}
