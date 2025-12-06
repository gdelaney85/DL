using System;
using Photon;
using UnityEngine;

// Token: 0x02000C14 RID: 3092
public class NetworkPlatformAllDragons : Photon.MonoBehaviour
{
	// Token: 0x06005CA2 RID: 23714 RVA: 0x001A65E0 File Offset: 0x001A47E0
	private void Start()
	{
		this._dragons = UnityEngine.Object.FindObjectsOfType<DragonCharacterController>();
	}

	// Token: 0x06005CA3 RID: 23715 RVA: 0x001A65F0 File Offset: 0x001A47F0
	private void Update()
	{
		if (this._dragons.Length < 2)
		{
			this._dragons = UnityEngine.Object.FindObjectsOfType<DragonCharacterController>();
		}
	}

	// Token: 0x06005CA4 RID: 23716 RVA: 0x001A660C File Offset: 0x001A480C
	private void FixedUpdate()
	{
		if (this.activatePlatform && !this.finishMovement)
		{
			if (Vector3.Distance(base.transform.position, this._finalDistance) < 0.5f)
			{
				this.finishMovement = true;
				foreach (DragonCharacterController dragonCharacterController in this._dragons)
				{
					dragonCharacterController.GetInputController().IgnoreInput = false;
					dragonCharacterController.transform.parent = null;
				}
			}
			else
			{
				base.transform.position += Vector3.up * this._distance * Time.fixedDeltaTime * (1f / this._time);
			}
		}
	}

	// Token: 0x06005CA5 RID: 23717 RVA: 0x001A66D4 File Offset: 0x001A48D4
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !this.finishMovement)
		{
			if (other.name.Contains("Red"))
			{
				this.firstDragonInPlatform = true;
			}
			else
			{
				this.secondDragonInPlatform = true;
			}
		}
	}

	// Token: 0x06005CA6 RID: 23718 RVA: 0x001A672C File Offset: 0x001A492C
	private void LateUpdate()
	{
		if (this._dragons.Length == 2 && this.activatePlatform && !this.finishMovement)
		{
			int num = 0;
			if (!this._dragons[num].name.Contains("Fire"))
			{
				num = 1;
			}
			Vector3 position = this._dragons[num].transform.position;
			Vector3 position2 = this._dragons[(num + 1) % 2].transform.position;
			if (position.y > position2.y)
			{
				position2.y = position.y;
			}
			else
			{
				position.y = position2.y;
			}
			this._dragons[num].transform.position = position;
			this._dragons[(num + 1) % 2].transform.position = position2;
		}
	}

	// Token: 0x06005CA7 RID: 23719 RVA: 0x001A6808 File Offset: 0x001A4A08
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			if (other.name.Contains("Red"))
			{
				this.firstDragonInPlatform = false;
			}
			else
			{
				this.secondDragonInPlatform = false;
			}
		}
	}

	// Token: 0x06005CA8 RID: 23720 RVA: 0x001A6854 File Offset: 0x001A4A54
	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			if (this.firstDragonInPlatform && this.secondDragonInPlatform && !this.finishMovement)
			{
				stream.SendNext(true);
			}
		}
		else
		{
			this.activatePlatform = ((bool)stream.ReceiveNext() && this.firstDragonInPlatform && this.secondDragonInPlatform);
			if (this.activatePlatform)
			{
				this._finalDistance = base.transform.position + Vector3.up * this._distance;
				base.GetComponent<PhotonView>().RPC("activatePlatformInClients", PhotonTargets.Others, new object[0]);
				foreach (DragonCharacterController dragonCharacterController in this._dragons)
				{
					dragonCharacterController.GetInputController().IgnoreInput = true;
					dragonCharacterController.transform.parent = null;
					dragonCharacterController.transform.parent = base.transform;
				}
			}
		}
	}

	// Token: 0x06005CA9 RID: 23721 RVA: 0x001A6958 File Offset: 0x001A4B58
	[PunRPC]
	private void activatePlatformInClients()
	{
		this.activatePlatform = true;
		this._finalDistance = base.transform.position + Vector3.up * this._distance;
		foreach (DragonCharacterController dragonCharacterController in this._dragons)
		{
			dragonCharacterController.GetInputController().IgnoreInput = true;
			dragonCharacterController.transform.parent = null;
			dragonCharacterController.transform.parent = base.transform;
		}
	}

	// Token: 0x04004D53 RID: 19795
	private bool firstDragonInPlatform;

	// Token: 0x04004D54 RID: 19796
	private bool secondDragonInPlatform;

	// Token: 0x04004D55 RID: 19797
	private DragonCharacterController[] _dragons;

	// Token: 0x04004D56 RID: 19798
	private bool activatePlatform;

	// Token: 0x04004D57 RID: 19799
	private bool finishMovement;

	// Token: 0x04004D58 RID: 19800
	private Vector3 _finalDistance;

	// Token: 0x04004D59 RID: 19801
	private float _distance = 26.25f;

	// Token: 0x04004D5A RID: 19802
	private float _time = 10f;
}
