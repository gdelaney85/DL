using System;
using Photon;
using UnityEngine;

// Token: 0x020003A8 RID: 936
[RequireComponent(typeof(PhotonView))]
public class OnAwakeUsePhotonView : Photon.MonoBehaviour
{
	// Token: 0x06001F1B RID: 7963 RVA: 0x00093E18 File Offset: 0x00092018
	private void Awake()
	{
		if (!base.photonView.isMine)
		{
			return;
		}
		base.photonView.RPC("OnAwakeRPC", PhotonTargets.All, new object[0]);
	}

	// Token: 0x06001F1C RID: 7964 RVA: 0x00093E50 File Offset: 0x00092050
	private void Start()
	{
		if (!base.photonView.isMine)
		{
			return;
		}
		base.photonView.RPC("OnAwakeRPC", PhotonTargets.All, new object[]
		{
			1
		});
	}

	// Token: 0x06001F1D RID: 7965 RVA: 0x00093E90 File Offset: 0x00092090
	[PunRPC]
	public void OnAwakeRPC()
	{
		Debug.Log("RPC: 'OnAwakeRPC' PhotonView: " + base.photonView);
	}

	// Token: 0x06001F1E RID: 7966 RVA: 0x00093EA8 File Offset: 0x000920A8
	[PunRPC]
	public void OnAwakeRPC(byte myParameter)
	{
		Debug.Log(string.Concat(new object[]
		{
			"RPC: 'OnAwakeRPC' Parameter: ",
			myParameter,
			" PhotonView: ",
			base.photonView
		}));
	}
}
