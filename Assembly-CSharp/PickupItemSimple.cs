using System;
using Photon;
using UnityEngine;

// Token: 0x020003B0 RID: 944
[RequireComponent(typeof(PhotonView))]
public class PickupItemSimple : Photon.MonoBehaviour
{
	// Token: 0x06001F38 RID: 7992 RVA: 0x00094534 File Offset: 0x00092734
	public void OnTriggerEnter(Collider other)
	{
		PhotonView component = other.GetComponent<PhotonView>();
		if (this.PickupOnCollide && component != null && component.isMine)
		{
			this.Pickup();
		}
	}

	// Token: 0x06001F39 RID: 7993 RVA: 0x00094570 File Offset: 0x00092770
	public void Pickup()
	{
		if (this.SentPickup)
		{
			return;
		}
		this.SentPickup = true;
		base.photonView.RPC("PunPickupSimple", PhotonTargets.AllViaServer, new object[0]);
	}

	// Token: 0x06001F3A RID: 7994 RVA: 0x000945A8 File Offset: 0x000927A8
	[PunRPC]
	public void PunPickupSimple(PhotonMessageInfo msgInfo)
	{
		if (!this.SentPickup || !msgInfo.sender.isLocal || base.gameObject.GetActive())
		{
		}
		this.SentPickup = false;
		if (!base.gameObject.GetActive())
		{
			Debug.Log("Ignored PU RPC, cause item is inactive. " + base.gameObject);
			return;
		}
		double num = PhotonNetwork.time - msgInfo.timestamp;
		float num2 = this.SecondsBeforeRespawn - (float)num;
		if (num2 > 0f)
		{
			base.gameObject.SetActive(false);
			base.Invoke("RespawnAfter", num2);
		}
	}

	// Token: 0x06001F3B RID: 7995 RVA: 0x0009464C File Offset: 0x0009284C
	public void RespawnAfter()
	{
		if (base.gameObject != null)
		{
			base.gameObject.SetActive(true);
		}
	}

	// Token: 0x040017D1 RID: 6097
	public float SecondsBeforeRespawn = 2f;

	// Token: 0x040017D2 RID: 6098
	public bool PickupOnCollide;

	// Token: 0x040017D3 RID: 6099
	public bool SentPickup;
}
