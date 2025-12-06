using System;
using UnityEngine;

// Token: 0x02000393 RID: 915
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PhotonView))]
[AddComponentMenu("Photon Networking/Photon Rigidbody 2D View")]
public class PhotonRigidbody2DView : MonoBehaviour
{
	// Token: 0x06001ECC RID: 7884 RVA: 0x00092548 File Offset: 0x00090748
	private void Awake()
	{
		this.m_Body = base.GetComponent<Rigidbody2D>();
	}

	// Token: 0x06001ECD RID: 7885 RVA: 0x00092558 File Offset: 0x00090758
	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			if (this.m_SynchronizeVelocity)
			{
				stream.SendNext(this.m_Body.velocity);
			}
			if (this.m_SynchronizeAngularVelocity)
			{
				stream.SendNext(this.m_Body.angularVelocity);
			}
		}
		else
		{
			if (this.m_SynchronizeVelocity)
			{
				this.m_Body.velocity = (Vector2)stream.ReceiveNext();
			}
			if (this.m_SynchronizeAngularVelocity)
			{
				this.m_Body.angularVelocity = (float)stream.ReceiveNext();
			}
		}
	}

	// Token: 0x04001756 RID: 5974
	[SerializeField]
	private bool m_SynchronizeVelocity = true;

	// Token: 0x04001757 RID: 5975
	[SerializeField]
	private bool m_SynchronizeAngularVelocity = true;

	// Token: 0x04001758 RID: 5976
	private Rigidbody2D m_Body;
}
