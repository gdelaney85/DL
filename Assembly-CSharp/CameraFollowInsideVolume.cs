using System;
using UnityEngine;

// Token: 0x020008E7 RID: 2279
public class CameraFollowInsideVolume : CameraDragonLand
{
	// Token: 0x0600402B RID: 16427 RVA: 0x001147FC File Offset: 0x001129FC
	public void SetVolume(CameraFollowInsideVolumeTrigger volume)
	{
		this._lockY = volume.LockY;
		this._followX = volume.FollowX;
		this._offsetHeight = volume.OffsetHeight;
		this._volume = volume;
		Transform dummyPoint = CameraController.Instance.GetDummyPoint();
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (dummyPoint)
		{
			this._height = dummyPoint.position.y + this._offsetHeight;
			this._forwardDistance = Vector3.Distance(dummyPoint.position, dragon.transform.position);
			this._forwardToPlayer = (dragon.transform.position - dummyPoint.position).normalized;
			base.transform.rotation = dummyPoint.rotation;
			this._distanceCameraDragon = base.transform.position.y - dragon.transform.position.y;
		}
		else
		{
			this._height = base.transform.position.y + this._offsetHeight;
			this._forwardDistance = Vector3.Distance(base.transform.position, dragon.transform.position);
			this._forwardToPlayer = (dragon.transform.position - base.transform.position).normalized;
			this._distanceCameraDragon = base.transform.position.y - dragon.transform.position.y;
		}
	}

	// Token: 0x0600402C RID: 16428 RVA: 0x00114998 File Offset: 0x00112B98
	private void UpdateCameraFixed()
	{
		Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
		Vector3 position2 = Camera.main.transform.position;
		position2.y = position.y;
		Vector3 vector = position - position2;
		Vector3 b = Vector3.Project(vector, Camera.main.transform.right);
		position2 = Camera.main.transform.position;
		Vector3 b2 = Camera.main.transform.position + b;
		if (this._lockY)
		{
			b2.y = this._height;
		}
		else
		{
			b2.y = this._distanceCameraDragon + position.y + this._offsetHeight;
		}
		Vector3 position3 = Vector3.Lerp(position2, b2, this._elasticity);
		position3.y = Mathf.Lerp(position2.y, b2.y, this._elasticity);
		base.transform.position = position3;
	}

	// Token: 0x0600402D RID: 16429 RVA: 0x00114A98 File Offset: 0x00112C98
	private void UpdateCameraForward()
	{
		Vector3 position = Camera.main.transform.position;
		Vector3 b = -this._forwardToPlayer * this._forwardDistance + IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position + this._offsetHeight * Vector3.up;
		Vector3 position2 = Vector3.Lerp(position, b, this._elasticity);
		if (this._lockY)
		{
			position2.y = this._height;
		}
		base.transform.position = position2;
	}

	// Token: 0x0600402E RID: 16430 RVA: 0x00114B34 File Offset: 0x00112D34
	private void FixedUpdate()
	{
		if (this._volume)
		{
			if (this._volume.IsInside())
			{
				this.UpdateCameraForward();
			}
			else if (this._followX)
			{
				this.UpdateCameraFixed();
			}
		}
	}

	// Token: 0x040032B2 RID: 12978
	private float _elasticity = 0.1f;

	// Token: 0x040032B3 RID: 12979
	private CameraFollowInsideVolumeTrigger _volume;

	// Token: 0x040032B4 RID: 12980
	private float _height;

	// Token: 0x040032B5 RID: 12981
	private float _forwardDistance;

	// Token: 0x040032B6 RID: 12982
	private float _distanceCameraDragon;

	// Token: 0x040032B7 RID: 12983
	private float _offsetHeight;

	// Token: 0x040032B8 RID: 12984
	private bool _lockY;

	// Token: 0x040032B9 RID: 12985
	private bool _followX;

	// Token: 0x040032BA RID: 12986
	private Vector3 _forwardToPlayer = Vector3.zero;
}
