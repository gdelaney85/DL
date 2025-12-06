using System;
using System.Collections.Generic;
using Photon;
using UnityEngine;

// Token: 0x020003AF RID: 943
[RequireComponent(typeof(PhotonView))]
public class PickupItem : Photon.MonoBehaviour, IPunObservable
{
	// Token: 0x1700048A RID: 1162
	// (get) Token: 0x06001F2D RID: 7981 RVA: 0x000941D4 File Offset: 0x000923D4
	public int ViewID
	{
		get
		{
			return base.photonView.viewID;
		}
	}

	// Token: 0x06001F2E RID: 7982 RVA: 0x000941E4 File Offset: 0x000923E4
	public void OnTriggerEnter(Collider other)
	{
		PhotonView component = other.GetComponent<PhotonView>();
		if (this.PickupOnTrigger && component != null && component.isMine)
		{
			this.Pickup();
		}
	}

	// Token: 0x06001F2F RID: 7983 RVA: 0x00094220 File Offset: 0x00092420
	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting && this.SecondsBeforeRespawn <= 0f)
		{
			stream.SendNext(base.gameObject.transform.position);
		}
		else
		{
			Vector3 position = (Vector3)stream.ReceiveNext();
			base.gameObject.transform.position = position;
		}
	}

	// Token: 0x06001F30 RID: 7984 RVA: 0x00094288 File Offset: 0x00092488
	public void Pickup()
	{
		if (this.SentPickup)
		{
			return;
		}
		this.SentPickup = true;
		base.photonView.RPC("PunPickup", PhotonTargets.AllViaServer, new object[0]);
	}

	// Token: 0x06001F31 RID: 7985 RVA: 0x000942C0 File Offset: 0x000924C0
	public void Drop()
	{
		if (this.PickupIsMine)
		{
			base.photonView.RPC("PunRespawn", PhotonTargets.AllViaServer, new object[0]);
		}
	}

	// Token: 0x06001F32 RID: 7986 RVA: 0x000942F0 File Offset: 0x000924F0
	public void Drop(Vector3 newPosition)
	{
		if (this.PickupIsMine)
		{
			base.photonView.RPC("PunRespawn", PhotonTargets.AllViaServer, new object[]
			{
				newPosition
			});
		}
	}

	// Token: 0x06001F33 RID: 7987 RVA: 0x00094328 File Offset: 0x00092528
	[PunRPC]
	public void PunPickup(PhotonMessageInfo msgInfo)
	{
		if (msgInfo.sender.isLocal)
		{
			this.SentPickup = false;
		}
		if (!base.gameObject.GetActive())
		{
			Debug.Log(string.Concat(new object[]
			{
				"Ignored PU RPC, cause item is inactive. ",
				base.gameObject,
				" SecondsBeforeRespawn: ",
				this.SecondsBeforeRespawn,
				" TimeOfRespawn: ",
				this.TimeOfRespawn,
				" respawn in future: ",
				this.TimeOfRespawn > PhotonNetwork.time
			}));
			return;
		}
		this.PickupIsMine = msgInfo.sender.isLocal;
		if (this.OnPickedUpCall != null)
		{
			this.OnPickedUpCall.SendMessage("OnPickedUp", this);
		}
		if (this.SecondsBeforeRespawn <= 0f)
		{
			this.PickedUp(0f);
		}
		else
		{
			double num = PhotonNetwork.time - msgInfo.timestamp;
			double num2 = (double)this.SecondsBeforeRespawn - num;
			if (num2 > 0.0)
			{
				this.PickedUp((float)num2);
			}
		}
	}

	// Token: 0x06001F34 RID: 7988 RVA: 0x00094448 File Offset: 0x00092648
	internal void PickedUp(float timeUntilRespawn)
	{
		base.gameObject.SetActive(false);
		PickupItem.DisabledPickupItems.Add(this);
		this.TimeOfRespawn = 0.0;
		if (timeUntilRespawn > 0f)
		{
			this.TimeOfRespawn = PhotonNetwork.time + (double)timeUntilRespawn;
			base.Invoke("PunRespawn", timeUntilRespawn);
		}
	}

	// Token: 0x06001F35 RID: 7989 RVA: 0x000944A4 File Offset: 0x000926A4
	[PunRPC]
	internal void PunRespawn(Vector3 pos)
	{
		Debug.Log("PunRespawn with Position.");
		this.PunRespawn();
		base.gameObject.transform.position = pos;
	}

	// Token: 0x06001F36 RID: 7990 RVA: 0x000944D4 File Offset: 0x000926D4
	[PunRPC]
	internal void PunRespawn()
	{
		PickupItem.DisabledPickupItems.Remove(this);
		this.TimeOfRespawn = 0.0;
		this.PickupIsMine = false;
		if (base.gameObject != null)
		{
			base.gameObject.SetActive(true);
		}
	}

	// Token: 0x040017CA RID: 6090
	public float SecondsBeforeRespawn = 2f;

	// Token: 0x040017CB RID: 6091
	public bool PickupOnTrigger;

	// Token: 0x040017CC RID: 6092
	public bool PickupIsMine;

	// Token: 0x040017CD RID: 6093
	public UnityEngine.MonoBehaviour OnPickedUpCall;

	// Token: 0x040017CE RID: 6094
	public bool SentPickup;

	// Token: 0x040017CF RID: 6095
	public double TimeOfRespawn;

	// Token: 0x040017D0 RID: 6096
	public static HashSet<PickupItem> DisabledPickupItems = new HashSet<PickupItem>();
}
