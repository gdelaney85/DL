using System;
using UnityEngine;

// Token: 0x020008EA RID: 2282
public class CameraForwardElasticity : CameraDragonLand
{
	// Token: 0x0600403E RID: 16446 RVA: 0x00114ECC File Offset: 0x001130CC
	private void Start()
	{
	}

	// Token: 0x0600403F RID: 16447 RVA: 0x00114ED0 File Offset: 0x001130D0
	public void ConfigureParameters(float newZoom, float newElasticity, float xAxisCamera, float timeTransition, Transform triggerCamera, bool lockZ, float heightOffset, float elasticityInHeight, bool lockX, bool lockY)
	{
		this._makeTransitionZoom = (this._previousTrigger != triggerCamera);
		this._lockYHeight = false;
		this._lockZ = lockZ;
		this._lockX = lockX;
		this._lockY = lockY;
		this._maxTimeTransition = timeTransition;
		this._previousTrigger = triggerCamera;
		this._makeTransition = true;
		this._elasticityInHeight = elasticityInHeight;
		this._deltaTimeTransition = 0f;
		this._elasticity = newElasticity;
		this._xAxisCameraCurrent = Camera.main.transform.rotation.eulerAngles.x;
		this._xAxisCamera = xAxisCamera;
		this._zoomStart = this._localZoom;
		this._zoomEnd = newZoom;
		this._heightOffset = heightOffset;
		if (this._lockY)
		{
			if (triggerCamera.childCount > 0)
			{
				if (this._distanceToLockAxisYCameraDragon == 0f)
				{
					this._distanceToLockAxisYCameraDragon = Mathf.Abs(base.GetDragon().transform.position.y - Camera.main.transform.position.y);
				}
				this._heightOffsetDragonGround = triggerCamera.GetChild(0).position.y + this._distanceToLockAxisYCameraDragon + this._heightOffset;
			}
			else
			{
				this._heightOffsetDragonGround = base.GetDragon().transform.position.y + this._distanceToLockAxisYCameraDragon + this._heightOffset;
			}
		}
	}

	// Token: 0x06004040 RID: 16448 RVA: 0x00115048 File Offset: 0x00113248
	private void CheckTransitionZoom()
	{
		if (this._makeTransition)
		{
			this._deltaTimeTransition += Time.deltaTime;
			if (this._deltaTimeTransition > this._maxTimeTransition)
			{
				this._deltaTimeTransition = 0f;
				if (this._makeTransitionZoom)
				{
					this._localZoom = this._zoomEnd;
				}
				this._previousDistanceToRestoreCamera = 0f;
				this._makeTransition = false;
				this._makeTransitionZoom = false;
				this._restorePosition = false;
				Camera.main.transform.rotation.eulerAngles.x = this._xAxisCamera;
			}
			else
			{
				float num = this._deltaTimeTransition / this._maxTimeTransition;
				float t = num * num * (3f - 2f * num);
				if (this._makeTransitionZoom)
				{
					this._localZoom = Mathf.Lerp(this._zoomStart, this._zoomEnd, t);
				}
				if (this._restorePosition)
				{
					Camera.main.transform.position += -Camera.main.transform.forward * (this._previousDistanceToRestoreCamera / this._maxTimeTransition) * Time.deltaTime;
					Vector3 position = base.GetDragon().transform.position;
					Vector3 position2 = Camera.main.transform.position;
					position2.y = position.y;
					Vector3 vector = position - position2;
					Vector3 b = Vector3.Project(vector, Camera.main.transform.right);
					position2 = Camera.main.transform.position;
					Vector3 vector2 = Camera.main.transform.position + b;
					vector2.y = this._distanceInHeightCameraDragon + position.y + this._heightOffset;
					float y = Mathf.Lerp(position2.y, vector2.y, this._elasticity);
					position2.y = y;
					Camera.main.transform.position = position2;
				}
				Vector3 eulerAngles = Camera.main.transform.rotation.eulerAngles;
				eulerAngles.x = Mathf.Lerp(this._xAxisCameraCurrent, this._xAxisCamera, t);
				Camera.main.transform.rotation = Quaternion.Euler(eulerAngles);
			}
		}
	}

	// Token: 0x06004041 RID: 16449 RVA: 0x001152A0 File Offset: 0x001134A0
	public float AddOffsetHeight(float height)
	{
		this._heightOffset += height;
		return this._heightOffset;
	}

	// Token: 0x06004042 RID: 16450 RVA: 0x001152B8 File Offset: 0x001134B8
	private void CheckLockY(ref Vector3 toPosition)
	{
		if ((this._lockY && Mathf.Abs(base.transform.position.y - this._heightOffsetDragonGround) < 0.1f) || this._lockYHeight)
		{
			if (!this._lockYHeight)
			{
				this._lockYHeight = true;
			}
			toPosition.y = base.transform.position.y;
		}
	}

	// Token: 0x06004043 RID: 16451 RVA: 0x00115330 File Offset: 0x00113530
	private void UpdateCameraForward()
	{
		float num = (!ScreenResolution.Instance.IsAspectRatioBaseMobile) ? 1f : 0.7f;
		Vector3 position = Camera.main.transform.position;
		Vector3 b = -Camera.main.transform.forward * this._localZoom * num + IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position + Vector3.up * (1f / num) + this._heightOffset * Vector3.up;
		this.CheckLockY(ref b);
		Camera.main.transform.position = Vector3.Lerp(position, b, this._currentElasticity);
	}

	// Token: 0x06004044 RID: 16452 RVA: 0x00115400 File Offset: 0x00113600
	private void UpdateCameraFixed()
	{
		Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
		Vector3 position2 = Camera.main.transform.position;
		position2.y = position.y;
		Vector3 vector = position - position2;
		Vector3 vector2 = Vector3.zero;
		if (this._lockX)
		{
			vector2 = Vector3.Project(vector, this._previousTrigger.transform.forward);
			vector2 += -base.transform.forward * this._localZoom;
		}
		else
		{
			vector2 = Vector3.Project(vector, base.transform.right);
		}
		position2 = Camera.main.transform.position;
		Vector3 b = Camera.main.transform.position + vector2;
		b.y = this._distanceInHeightCameraDragon + position.y;
		if (this._lockZ || this._lockX)
		{
			b.y += this._heightOffset;
		}
		this.CheckLockY(ref b);
		Vector3 position3 = Vector3.Lerp(position2, b, this._elasticity);
		position3.y = Mathf.Lerp(position2.y, b.y, this._elasticityInHeight);
		base.transform.position = position3;
	}

	// Token: 0x06004045 RID: 16453 RVA: 0x0011555C File Offset: 0x0011375C
	public void RotationXAxis(float timeTransition, float xAxis)
	{
		this._makeTransition = true;
		this._maxTimeTransition = timeTransition;
		this._deltaTimeTransition = 0f;
		this._xAxisCamera = xAxis;
		this._xAxisCameraCurrent = Camera.main.transform.rotation.eulerAngles.x;
	}

	// Token: 0x06004046 RID: 16454 RVA: 0x001155B0 File Offset: 0x001137B0
	public void SetDistanceInHeightCameraDragon()
	{
		Vector3 vector = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position - Camera.main.transform.position;
		this._distanceInHeightCameraDragon = Vector3.Project(vector, Vector3.down).magnitude;
	}

	// Token: 0x06004047 RID: 16455 RVA: 0x00115604 File Offset: 0x00113804
	public void ResetCurrentElasticity()
	{
		this._currentElasticity = 0f;
	}

	// Token: 0x06004048 RID: 16456 RVA: 0x00115614 File Offset: 0x00113814
	public void RestoreCamera(float timeTransition, float xAxis, float zoom, Transform trigger)
	{
		if (trigger == this._previousTrigger)
		{
			return;
		}
		this._restorePosition = true;
		this._makeTransition = true;
		this._maxTimeTransition = timeTransition;
		this._deltaTimeTransition = 0f;
		this._xAxisCamera = xAxis;
		this._xAxisCameraCurrent = Camera.main.transform.rotation.eulerAngles.x;
		this._previousDistanceToRestoreCamera = zoom;
	}

	// Token: 0x06004049 RID: 16457 RVA: 0x00115688 File Offset: 0x00113888
	public Vector3 GetPointForwardToPlayer()
	{
		return IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
	}

	// Token: 0x0600404A RID: 16458 RVA: 0x001156B0 File Offset: 0x001138B0
	private void FixedUpdate()
	{
		if (IGameController.IGCInstance.PlayerControllerProxyRef != null)
		{
			this.CheckTransitionZoom();
			if (CameraController.Instance.DragonIsInside() && !this._lockZ && !this._lockX)
			{
				if (this._currentElasticity < this._elasticity)
				{
					this._currentElasticity += Time.deltaTime * this._elasticity * 4f;
				}
				else
				{
					this._currentElasticity = this._elasticity;
				}
				this.UpdateCameraForward();
			}
			else if (this._currentElasticity > 0.25f)
			{
				this._currentElasticity -= Time.deltaTime * this._elasticity * 4f;
				this.UpdateCameraForward();
			}
			else
			{
				this._currentElasticity = 0f;
				this.UpdateCameraFixed();
			}
		}
	}

	// Token: 0x040032CE RID: 13006
	private float _zoomStart = 10f;

	// Token: 0x040032CF RID: 13007
	private float _zoomEnd = 6.68f;

	// Token: 0x040032D0 RID: 13008
	private float _localZoom = 10f;

	// Token: 0x040032D1 RID: 13009
	private float _elasticity = 0.1f;

	// Token: 0x040032D2 RID: 13010
	private float _elasticityInHeight = 0.05f;

	// Token: 0x040032D3 RID: 13011
	private float _deltaTimeTransition;

	// Token: 0x040032D4 RID: 13012
	private float _maxTimeTransition = 2f;

	// Token: 0x040032D5 RID: 13013
	private float _xAxisCameraCurrent;

	// Token: 0x040032D6 RID: 13014
	private float _heightOffset = -1f;

	// Token: 0x040032D7 RID: 13015
	private float _distanceInHeightCameraDragon;

	// Token: 0x040032D8 RID: 13016
	private float _previousDistanceToRestoreCamera;

	// Token: 0x040032D9 RID: 13017
	private float _xAxisCamera = 33f;

	// Token: 0x040032DA RID: 13018
	private bool _lockZ;

	// Token: 0x040032DB RID: 13019
	private bool _lockX;

	// Token: 0x040032DC RID: 13020
	private bool _lockY;

	// Token: 0x040032DD RID: 13021
	private bool _makeTransition;

	// Token: 0x040032DE RID: 13022
	private bool _makeTransitionZoom;

	// Token: 0x040032DF RID: 13023
	private bool _restorePosition;

	// Token: 0x040032E0 RID: 13024
	private Transform _previousTrigger;

	// Token: 0x040032E1 RID: 13025
	private float _currentElasticity;

	// Token: 0x040032E2 RID: 13026
	private float _distanceToLockAxisYCameraDragon;

	// Token: 0x040032E3 RID: 13027
	private float _heightOffsetDragonGround;

	// Token: 0x040032E4 RID: 13028
	private bool _lockYHeight;
}
