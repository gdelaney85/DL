using System;
using UnityEngine;

// Token: 0x02000394 RID: 916
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PhotonView))]
[AddComponentMenu("Photon Networking/Photon Rigidbody View")]
public class PhotonRigidbodyView : MonoBehaviour
{
	// Token: 0x06001ECF RID: 7887 RVA: 0x00092614 File Offset: 0x00090814
	private void Awake()
	{
		this.m_Body = base.GetComponent<Rigidbody>();
	}

	// Token: 0x06001ED0 RID: 7888 RVA: 0x00092624 File Offset: 0x00090824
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
				this.m_Body.velocity = (Vector3)stream.ReceiveNext();
			}
			if (this.m_SynchronizeAngularVelocity)
			{
				this.m_Body.angularVelocity = (Vector3)stream.ReceiveNext();
			}
		}
	}

	// Token: 0x04001759 RID: 5977
	[SerializeField]
	private bool m_SynchronizeVelocity = true;

	// Token: 0x0400175A RID: 5978
	[SerializeField]
	private bool m_SynchronizeAngularVelocity = true;

	// Token: 0x0400175B RID: 5979
	private Rigidbody m_Body;
}
