using System;
using Photon;
using UnityEngine;

// Token: 0x02000C03 RID: 3075
public class NetworkEnemy : Photon.MonoBehaviour
{
	// Token: 0x06005C1D RID: 23581 RVA: 0x001A313C File Offset: 0x001A133C
	private void Start()
	{
		this._photonView = base.GetComponent<PhotonView>();
	}

	// Token: 0x06005C1E RID: 23582 RVA: 0x001A314C File Offset: 0x001A134C
	private void OnEnable()
	{
		this._iEnemy = base.GetComponent<IEnemy>();
		this._iEnemy.EventDeath += this.OnDeath;
		this._roamBehavior = base.GetComponent<RoamBehavior>();
		if (this._roamBehavior && PhotonNetwork.isMasterClient)
		{
			this._roamBehavior.EventNewRandomPos += this.OnNewRoamPosition;
		}
	}

	// Token: 0x06005C1F RID: 23583 RVA: 0x001A31BC File Offset: 0x001A13BC
	public void OnDeath(object sender, HitInfo info)
	{
		Debug.Log("Calling Death");
		this._iEnemy.EventDeath -= this.OnDeath;
		this._photonView.RPC("InstantDeath", PhotonTargets.Others, new object[0]);
	}

	// Token: 0x06005C20 RID: 23584 RVA: 0x001A3204 File Offset: 0x001A1404
	public void OnNewRoamPosition(object sender, RoamRandomPos pos)
	{
		this._photonView.RPC("NewRoamPosition", PhotonTargets.Others, new object[]
		{
			pos.Position
		});
	}

	// Token: 0x06005C21 RID: 23585 RVA: 0x001A3238 File Offset: 0x001A1438
	[PunRPC]
	private void InstantDeath()
	{
		Debug.Log("Recieving Death");
		this._iEnemy.EventDeath -= this.OnDeath;
		this._iEnemy.InstantDeath();
	}

	// Token: 0x06005C22 RID: 23586 RVA: 0x001A3274 File Offset: 0x001A1474
	[PunRPC]
	private void NewRoamPosition(Vector3 newPos)
	{
		this._roamBehavior.SetRoamPointToFollow(newPos);
	}

	// Token: 0x06005C23 RID: 23587 RVA: 0x001A3284 File Offset: 0x001A1484
	private void OnDisable()
	{
		this._iEnemy.EventDeath -= this.OnDeath;
		if (this._roamBehavior && PhotonNetwork.isMasterClient)
		{
			this._roamBehavior.EventNewRandomPos -= this.OnNewRoamPosition;
		}
	}

	// Token: 0x04004CC5 RID: 19653
	private PhotonView _photonView;

	// Token: 0x04004CC6 RID: 19654
	private IEnemy _iEnemy;

	// Token: 0x04004CC7 RID: 19655
	private RoamBehavior _roamBehavior;
}
