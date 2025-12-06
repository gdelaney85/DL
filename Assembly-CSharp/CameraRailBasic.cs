using System;
using UnityEngine;

// Token: 0x020008F1 RID: 2289
public class CameraRailBasic : CameraDragonLand
{
	// Token: 0x060040A3 RID: 16547 RVA: 0x001189A8 File Offset: 0x00116BA8
	private void Start()
	{
		this._distanceInHeightCameraDragon = Mathf.Abs(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y - Camera.main.transform.position.y);
	}

	// Token: 0x060040A4 RID: 16548 RVA: 0x001189FC File Offset: 0x00116BFC
	public void ConfigureParameters(float newZoom, float newElasticity, float xAxisCamera, float timeTransition, Transform triggerCamera, bool lockY, float elasticityHeight)
	{
		if (this._previousTrigger == triggerCamera)
		{
			return;
		}
		this._lockY = lockY;
		this._lockYHeight = false;
		this._elasticityHeight = elasticityHeight;
		if (triggerCamera.childCount > 0)
		{
			if (this._distanceInHeightCameraDragon == 0f)
			{
				this._distanceInHeightCameraDragon = Mathf.Abs(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y - Camera.main.transform.position.y);
			}
			this._heightOffsetDragonInGround = triggerCamera.GetChild(0).position.y + this._distanceInHeightCameraDragon;
		}
		else
		{
			this._heightOffsetDragonInGround = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y + this._distanceInHeightCameraDragon;
		}
		this._makeTransitionZoom = (this._previousTrigger != triggerCamera);
		this._makeTransition = (this._previousTrigger != triggerCamera);
		this._maxTimeTransition = timeTransition;
		this._previousTrigger = triggerCamera;
		this._forwardToRotate = base.transform.forward;
		float d = xAxisCamera - base.transform.rotation.eulerAngles.x;
		this._forwardToRotate = Quaternion.Euler(base.transform.right * d) * this._forwardToRotate;
		this._deltaTimeTransition = 0f;
		this._elasticity = newElasticity;
		this._xAxisCameraCurrent = Camera.main.transform.rotation.eulerAngles.x;
		this._xAxisCamera = xAxisCamera;
		if (this._first)
		{
			this._first = false;
			this._localZoom = 0f;
		}
		else
		{
			this._localZoom = newZoom - this._zoomProgresive;
			this._endZoom = newZoom;
		}
	}

	// Token: 0x060040A5 RID: 16549 RVA: 0x00118BF0 File Offset: 0x00116DF0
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
					this._zoomProgresive = this._endZoom;
				}
				this._makeTransition = false;
				this._makeTransitionZoom = false;
				Camera.main.transform.rotation.eulerAngles.x = this._xAxisCamera;
			}
			else
			{
				float num = this._deltaTimeTransition / this._maxTimeTransition;
				float t = num * num * (3f - 2f * num);
				this._zoomProgresive += this._localZoom / this._maxTimeTransition * Time.deltaTime;
				float y = base.transform.position.y;
				base.transform.position += this._forwardToRotate * (this._localZoom / this._maxTimeTransition) * Time.deltaTime;
				this._distanceInHeightCameraDragon += base.transform.position.y - y;
				Vector3 eulerAngles = Camera.main.transform.rotation.eulerAngles;
				eulerAngles.x = Mathf.Lerp(this._xAxisCameraCurrent, this._xAxisCamera, t);
				base.transform.rotation = Quaternion.Euler(eulerAngles);
			}
		}
	}

	// Token: 0x060040A6 RID: 16550 RVA: 0x00118D7C File Offset: 0x00116F7C
	private void UpdateCameraFixed()
	{
		float y = base.transform.position.y;
		Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
		Vector3 position2 = Camera.main.transform.position;
		position2.y = position.y;
		Vector3 vector = position - position2;
		Vector3 b = Vector3.Project(vector, Camera.main.transform.right);
		position2 = Camera.main.transform.position;
		Vector3 vector2 = base.transform.position + b;
		vector2.y = this._distanceInHeightCameraDragon + position.y;
		Vector3 position3 = Vector3.Lerp(position2, vector2, this._elasticity);
		position3.y = Mathf.Lerp(position2.y, vector2.y, this._elasticityHeight);
		base.transform.position = position3;
		vector2 = base.transform.position;
		if ((this._lockY && Mathf.Abs(base.transform.position.y - this._heightOffsetDragonInGround) < 0.1f) || this._lockYHeight)
		{
			if (!this._lockYHeight)
			{
				this._lockYHeight = true;
			}
			vector2.y = y;
			base.transform.position = vector2;
		}
	}

	// Token: 0x060040A7 RID: 16551 RVA: 0x00118EE0 File Offset: 0x001170E0
	private void FixedUpdate()
	{
		if (IGameController.IGCInstance.PlayerControllerProxyRef != null)
		{
			this.CheckTransitionZoom();
			this.UpdateCameraFixed();
		}
	}

	// Token: 0x04003355 RID: 13141
	private float _zoomProgresive;

	// Token: 0x04003356 RID: 13142
	private float _localZoom;

	// Token: 0x04003357 RID: 13143
	private float _endZoom;

	// Token: 0x04003358 RID: 13144
	private float _elasticity = 0.1f;

	// Token: 0x04003359 RID: 13145
	private float _elasticityHeight = 0.05f;

	// Token: 0x0400335A RID: 13146
	private float _deltaTimeTransition;

	// Token: 0x0400335B RID: 13147
	private float _maxTimeTransition = 2f;

	// Token: 0x0400335C RID: 13148
	private float _xAxisCameraCurrent;

	// Token: 0x0400335D RID: 13149
	private float _heightOffsetDragonInGround;

	// Token: 0x0400335E RID: 13150
	private float _distanceInHeightCameraDragon;

	// Token: 0x0400335F RID: 13151
	private float _xAxisCamera = 33f;

	// Token: 0x04003360 RID: 13152
	private Vector3 _forwardToRotate = Vector3.zero;

	// Token: 0x04003361 RID: 13153
	private bool _makeTransition;

	// Token: 0x04003362 RID: 13154
	private bool _makeTransitionZoom;

	// Token: 0x04003363 RID: 13155
	private Transform _previousTrigger;

	// Token: 0x04003364 RID: 13156
	private bool _first = true;

	// Token: 0x04003365 RID: 13157
	private bool _lockY;

	// Token: 0x04003366 RID: 13158
	private bool _lockYHeight;
}
