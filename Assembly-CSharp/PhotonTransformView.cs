using System;
using UnityEngine;

// Token: 0x02000395 RID: 917
[RequireComponent(typeof(PhotonView))]
[AddComponentMenu("Photon Networking/Photon Transform View")]
public class PhotonTransformView : MonoBehaviour, IPunObservable
{
	// Token: 0x06001ED2 RID: 7890 RVA: 0x000926F4 File Offset: 0x000908F4
	private void Awake()
	{
		this.m_PhotonView = base.GetComponent<PhotonView>();
		this.m_PositionControl = new PhotonTransformViewPositionControl(this.m_PositionModel);
		this.m_RotationControl = new PhotonTransformViewRotationControl(this.m_RotationModel);
		this.m_ScaleControl = new PhotonTransformViewScaleControl(this.m_ScaleModel);
	}

	// Token: 0x06001ED3 RID: 7891 RVA: 0x00092740 File Offset: 0x00090940
	private void Update()
	{
		if (this.m_PhotonView == null || this.m_PhotonView.isMine || !PhotonNetwork.connected)
		{
			return;
		}
		this.UpdatePosition();
		this.UpdateRotation();
		this.UpdateScale();
	}

	// Token: 0x06001ED4 RID: 7892 RVA: 0x0009278C File Offset: 0x0009098C
	private void UpdatePosition()
	{
		if (!this.m_PositionModel.SynchronizeEnabled || !this.m_ReceivedNetworkUpdate)
		{
			return;
		}
		base.transform.localPosition = this.m_PositionControl.UpdatePosition(base.transform.localPosition);
	}

	// Token: 0x06001ED5 RID: 7893 RVA: 0x000927D8 File Offset: 0x000909D8
	private void UpdateRotation()
	{
		if (!this.m_RotationModel.SynchronizeEnabled || !this.m_ReceivedNetworkUpdate)
		{
			return;
		}
		base.transform.localRotation = this.m_RotationControl.GetRotation(base.transform.localRotation);
	}

	// Token: 0x06001ED6 RID: 7894 RVA: 0x00092824 File Offset: 0x00090A24
	private void UpdateScale()
	{
		if (!this.m_ScaleModel.SynchronizeEnabled || !this.m_ReceivedNetworkUpdate)
		{
			return;
		}
		base.transform.localScale = this.m_ScaleControl.GetScale(base.transform.localScale);
	}

	// Token: 0x06001ED7 RID: 7895 RVA: 0x00092870 File Offset: 0x00090A70
	public void SetSynchronizedValues(Vector3 speed, float turnSpeed)
	{
		this.m_PositionControl.SetSynchronizedValues(speed, turnSpeed);
	}

	// Token: 0x06001ED8 RID: 7896 RVA: 0x00092880 File Offset: 0x00090A80
	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		this.m_PositionControl.OnPhotonSerializeView(base.transform.localPosition, stream, info);
		this.m_RotationControl.OnPhotonSerializeView(base.transform.localRotation, stream, info);
		this.m_ScaleControl.OnPhotonSerializeView(base.transform.localScale, stream, info);
		if (!this.m_PhotonView.isMine && this.m_PositionModel.DrawErrorGizmo)
		{
			this.DoDrawEstimatedPositionError();
		}
		if (stream.isReading)
		{
			this.m_ReceivedNetworkUpdate = true;
		}
	}

	// Token: 0x06001ED9 RID: 7897 RVA: 0x00092910 File Offset: 0x00090B10
	private void DoDrawEstimatedPositionError()
	{
		Vector3 networkPosition = this.m_PositionControl.GetNetworkPosition();
		Debug.DrawLine(networkPosition, base.transform.position, Color.red, 2f);
		Debug.DrawLine(base.transform.position, base.transform.position + Vector3.up, Color.green, 2f);
		Debug.DrawLine(networkPosition, networkPosition + Vector3.up, Color.red, 2f);
	}

	// Token: 0x0400175C RID: 5980
	[SerializeField]
	private PhotonTransformViewPositionModel m_PositionModel = new PhotonTransformViewPositionModel();

	// Token: 0x0400175D RID: 5981
	[SerializeField]
	private PhotonTransformViewRotationModel m_RotationModel = new PhotonTransformViewRotationModel();

	// Token: 0x0400175E RID: 5982
	[SerializeField]
	private PhotonTransformViewScaleModel m_ScaleModel = new PhotonTransformViewScaleModel();

	// Token: 0x0400175F RID: 5983
	private PhotonTransformViewPositionControl m_PositionControl;

	// Token: 0x04001760 RID: 5984
	private PhotonTransformViewRotationControl m_RotationControl;

	// Token: 0x04001761 RID: 5985
	private PhotonTransformViewScaleControl m_ScaleControl;

	// Token: 0x04001762 RID: 5986
	private PhotonView m_PhotonView;

	// Token: 0x04001763 RID: 5987
	private bool m_ReceivedNetworkUpdate;
}
