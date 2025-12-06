using System;
using UnityEngine;

// Token: 0x020008ED RID: 2285
public class CameraOrientativeTrigger : CameraDragonLand
{
	// Token: 0x17000855 RID: 2133
	// (get) Token: 0x06004064 RID: 16484 RVA: 0x00116114 File Offset: 0x00114314
	// (set) Token: 0x06004065 RID: 16485 RVA: 0x0011611C File Offset: 0x0011431C
	public bool ActivateTriggers
	{
		get
		{
			return this._activateTriggers;
		}
		set
		{
			this._activateTriggers = value;
		}
	}

	// Token: 0x17000856 RID: 2134
	// (get) Token: 0x06004066 RID: 16486 RVA: 0x00116128 File Offset: 0x00114328
	// (set) Token: 0x06004067 RID: 16487 RVA: 0x00116130 File Offset: 0x00114330
	public bool CanApplyKinematic
	{
		get
		{
			return this._canApplyKinematic;
		}
		set
		{
			this._canApplyKinematic = value;
		}
	}

	// Token: 0x17000857 RID: 2135
	// (get) Token: 0x06004068 RID: 16488 RVA: 0x0011613C File Offset: 0x0011433C
	public Transform CameraVolume
	{
		get
		{
			return this._cameraVolume;
		}
	}

	// Token: 0x06004069 RID: 16489 RVA: 0x00116144 File Offset: 0x00114344
	private void Start()
	{
		this._offsetCameraEnd = this.StartOffsetCamera;
	}

	// Token: 0x0600406A RID: 16490 RVA: 0x00116154 File Offset: 0x00114354
	private void OnEnable()
	{
	}

	// Token: 0x0600406B RID: 16491 RVA: 0x00116158 File Offset: 0x00114358
	private void OnDisable()
	{
	}

	// Token: 0x0600406C RID: 16492 RVA: 0x0011615C File Offset: 0x0011435C
	public void ConfigureParameters(float newZoom, float newElasticity, float elasticityTransition, Vector3 offsetCamera, float speed, float speedX, Transform triggerCamera, float timeZoom, GameObject pivot, Vector3 pivotOffset, CameraOrientativeThirdPerson cameraObject)
	{
		this._kinematicActive = (!GameController.instance || !GameController.instance.Is2DLevel);
		this._maxTimeZoom = timeZoom;
		if (triggerCamera.childCount > 0)
		{
			this._triggerCamera = triggerCamera.GetChild(0);
		}
		else if (triggerCamera.parent != null)
		{
			this._triggerCamera = triggerCamera.parent;
		}
		else
		{
			this._triggerCamera = triggerCamera;
		}
		this._speed = speed;
		this._speedX = speedX;
		this.StartOffsetCamera = this._localOffsetCamera;
		this._offsetCameraEnd = offsetCamera;
		this._makeTransition = true;
		if ((GameController.instance && IGameController.IGCInstance.Is2DLevel) || NetworkGameController.instance)
		{
			this._localOffsetCamera = this._offsetCameraEnd;
		}
		this._localElasticity = elasticityTransition;
		this._elasticityAfterTransition = newElasticity;
		if (this._firstTrigger)
		{
			this._localZoom = newZoom;
			this._firstTrigger = false;
		}
		this._deltaTimeVelocity = (this._deltaTimeVelocitySpeedX = 0f);
		this._zoomStart = this._localZoom;
		this._zoomEnd = newZoom;
		int num = (Vector3.Cross(base.transform.forward, this._triggerCamera.forward).y >= 0f) ? 1 : -1;
		this._angle = Vector2.Angle(new Vector2(this._triggerCamera.forward.x, this._triggerCamera.forward.z), new Vector2(base.transform.forward.x, base.transform.forward.z)) * (float)num;
		this._pivot = pivot;
		this._pivotOffset = pivotOffset;
		if (this._pivot)
		{
			this._currentOrientation = this._pivot.transform.position + this._pivotOffset;
		}
		this._cameraVolume = cameraObject.transform;
	}

	// Token: 0x0600406D RID: 16493 RVA: 0x00116380 File Offset: 0x00114580
	private void UpdateAccelerationRotate()
	{
		if (this._deltaTimeVelocity / (1f / this._speed) < 0.7f)
		{
			this._acceleration += Time.deltaTime * this._speed;
			this._acceleration = Mathf.Min(this._acceleration, this._speed);
		}
		else
		{
			this._acceleration -= Time.deltaTime * this._speed;
			this._acceleration = Mathf.Max(this._acceleration, 0.1f);
		}
		this._deltaTimeVelocity += Time.deltaTime * (this._acceleration / this._speed);
	}

	// Token: 0x0600406E RID: 16494 RVA: 0x00116430 File Offset: 0x00114630
	private void UpdateRotationX()
	{
		if (this._deltaTimeVelocitySpeedX / (1f / this._speedX) < 0.7f)
		{
			this._accelerationX += Time.deltaTime * this._speedX;
			this._accelerationX = Mathf.Min(this._accelerationX, this._speedX);
		}
		else
		{
			this._accelerationX -= Time.deltaTime * this._speedX;
			this._accelerationX = Mathf.Max(this._accelerationX, 0.1f);
		}
		this._deltaTimeVelocitySpeedX += Time.deltaTime * (this._accelerationX / this._speedX);
	}

	// Token: 0x0600406F RID: 16495 RVA: 0x001164E0 File Offset: 0x001146E0
	private void UpdateRotationCamera()
	{
		if (!this._triggerCamera || base.GetDragon() == null)
		{
			return;
		}
		float num = Vector2.Angle(new Vector2(this._triggerCamera.forward.x, this._triggerCamera.forward.z), new Vector2(base.transform.forward.x, base.transform.forward.z));
		float relativeError = this._relativeError;
		if (num > relativeError)
		{
			this.UpdateAccelerationRotate();
			base.transform.RotateAround(base.GetDragon().transform.position, Vector3.up, this._angle * Time.deltaTime * this._acceleration);
			this._localOffsetCamera = Vector3.Lerp(this.StartOffsetCamera, this._offsetCameraEnd, this._deltaTimeVelocity / (this._speed * 10f));
		}
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		this.UpdateRotationX();
		float num2 = Mathf.Lerp(eulerAngles.x, this._triggerCamera.rotation.eulerAngles.x, this._deltaTimeVelocitySpeedX / this._speedX);
		eulerAngles.x = num2;
		base.transform.rotation = Quaternion.Euler(eulerAngles);
		int num3 = (Vector3.Cross(base.transform.forward, this._triggerCamera.forward).y >= 0f) ? 1 : -1;
		bool flag = Mathf.Sign((float)num3) == Mathf.Sign(this._angle);
		if ((num <= relativeError || !flag) && Mathf.Abs(num2 - this._triggerCamera.rotation.eulerAngles.x) < 0.61f)
		{
			Vector3 eulerAngles2 = base.transform.rotation.eulerAngles;
			eulerAngles2.y = this._triggerCamera.rotation.eulerAngles.y;
			base.transform.rotation = Quaternion.Euler(eulerAngles2);
			this._kinematicActive = false;
			this._localElasticity = this._elasticityAfterTransition;
			this._acceleration = (this._deltaTimeLerp = (this._deltaTimeVelocity = (this._accelerationX = (this._deltaTimeVelocitySpeedX = 0f))));
		}
	}

	// Token: 0x06004070 RID: 16496 RVA: 0x00116778 File Offset: 0x00114978
	private void UpdateRotationCameraPivot()
	{
		if (!this._triggerCamera || base.GetDragon() == null)
		{
			return;
		}
		Vector3 target = this._pivot.transform.position + this._pivotOffset;
		this._currentOrientation = Vector3.MoveTowards(this._currentOrientation, target, this._speed * Time.deltaTime);
		base.transform.LookAt(this._currentOrientation);
	}

	// Token: 0x06004071 RID: 16497 RVA: 0x001167F4 File Offset: 0x001149F4
	public override void ForceEndPosition(ref Vector3 outPosition, ref Quaternion rotation)
	{
		if (this._triggerCamera != null)
		{
			this._kinematicActive = false;
			this._localZoom = this._zoomEnd;
			this._localElasticity = this._elasticityAfterTransition;
			this._acceleration = (this._deltaTimeLerp = (this._deltaTimeVelocity = (this._accelerationX = (this._deltaTimeVelocitySpeedX = 0f))));
			outPosition = base.GetDragon().transform.position + -this._triggerCamera.forward * this._localZoom + Vector3.up;
			rotation = this._triggerCamera.rotation;
		}
		if (this._pivot != null)
		{
			Vector3 forward = this._pivot.transform.position + this._pivotOffset - outPosition;
			rotation = Quaternion.LookRotation(forward);
		}
	}

	// Token: 0x06004072 RID: 16498 RVA: 0x001168F8 File Offset: 0x00114AF8
	public void SetElasticity(float elasticity)
	{
		this._localElasticity = elasticity;
	}

	// Token: 0x06004073 RID: 16499 RVA: 0x00116904 File Offset: 0x00114B04
	public float GetElasticity()
	{
		return this._localElasticity;
	}

	// Token: 0x06004074 RID: 16500 RVA: 0x0011690C File Offset: 0x00114B0C
	private void Update()
	{
		if (!this._pivot && this._kinematicActive && this._canApplyKinematic)
		{
			this._deltaTimeLerp += Time.deltaTime;
			this.UpdateRotationCamera();
		}
		else if (this._pivot)
		{
			this._deltaTimeLerp += Time.deltaTime;
			this.UpdateRotationCameraPivot();
		}
	}

	// Token: 0x06004075 RID: 16501 RVA: 0x00116984 File Offset: 0x00114B84
	private void CheckTransitionZoom()
	{
		if (this._makeTransition)
		{
			this._deltaTimeTransitionZoom += Time.deltaTime;
			if (this._deltaTimeTransitionZoom > this._maxTimeZoom)
			{
				this._deltaTimeTransitionZoom = 0f;
				this._localZoom = this._zoomEnd;
				this._makeTransition = false;
			}
			else
			{
				this._localZoom = Mathf.Lerp(this._zoomStart, this._zoomEnd, this._deltaTimeTransitionZoom / this._maxTimeZoom);
			}
		}
	}

	// Token: 0x06004076 RID: 16502 RVA: 0x00116A08 File Offset: 0x00114C08
	public void SetFreezeCamera(bool freezeCamera)
	{
		this._freezeCamera = freezeCamera;
	}

	// Token: 0x06004077 RID: 16503 RVA: 0x00116A14 File Offset: 0x00114C14
	private void FixedUpdate()
	{
		if (this._freezeCamera || !base.GetDragon())
		{
			return;
		}
		this.CheckTransitionZoom();
		float num = (!ScreenResolution.Instance.IsAspectRatioBaseMobile) ? 1f : 0.7f;
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		Vector3 vector3 = Vector3.zero;
		if (!this._pivot)
		{
			vector += this._localOffsetCamera.x * base.transform.right;
			vector += this._localOffsetCamera.y * base.transform.up;
			vector += this._localOffsetCamera.z * base.transform.forward;
			vector2 = base.transform.position - vector;
			Vector3 forward = base.transform.forward;
			vector3 = -base.transform.forward * this._localZoom * num + base.GetDragon().transform.position + Vector3.up * (1f / num) - forward * this._offsetDistanceBackward;
			float num2 = Vector3.Distance(base.GetDragon().transform.position, vector2 + forward * this._offsetDistanceBackward - Vector3.up * (1f / num));
			if (num2 + 0.1f < (this._localZoom * num * base.transform.forward).magnitude)
			{
				float num3 = Vector2.Angle(new Vector2(base.GetDragon().transform.forward.x, base.GetDragon().transform.forward.z), new Vector2(base.transform.forward.x, base.transform.forward.z));
				float globalSettingsByKey = GameData.Instance.GetGlobalSettingsByKey("max_angle_camera_backward_dragon", 180f);
				float globalSettingsByKey2 = GameData.Instance.GetGlobalSettingsByKey("min_angle_camera_backward_dragon", 135f);
				num3 = (num3 - globalSettingsByKey2) / (globalSettingsByKey - globalSettingsByKey2);
				num3 = Mathf.Clamp(num3, 0.05f, 1f);
				num3 *= num3;
				this._currentElasticity = Mathf.Min(this._currentElasticity + Time.deltaTime * GameData.Instance.GetGlobalSettingsByKey("velocity_increment_backward_camera", 0.5f) * num3, GameData.Instance.GetGlobalSettingsByKey("max_velocity_increment_backward_camera", 1.2f) * num3);
				this._offsetDistanceBackward += Time.deltaTime * GameData.Instance.GetGlobalSettingsByKey("velocity_increment_backward_camera", 0.5f) * num3;
				this._offsetDistanceBackward = Mathf.Min(this._offsetDistanceBackward, GameData.Instance.GetGlobalSettingsByKey("max_offset_backward_camera", 2f));
			}
			else
			{
				this._currentElasticity = Mathf.Max(this._currentElasticity - Time.deltaTime * 1f, 0f);
				this._offsetDistanceBackward -= Time.deltaTime * GameData.Instance.GetGlobalSettingsByKey("velocity_decrement_backward_camera", 1f);
				this._offsetDistanceBackward = Mathf.Max(this._offsetDistanceBackward, 0f);
			}
			if (base.GetDragon().DragonMovementController.IsClimbing())
			{
				float num4 = Vector3.Angle(base.transform.forward, base.GetDragon().transform.up);
				if (num4 > 80f && num4 < 100f)
				{
					vector3 += base.GetDragon().transform.up * 1f;
				}
			}
			if (this._waterCamera && !IGameController.IGCInstance.Is2DLevel)
			{
				vector3 = this._waterDeadPos + PrototypeHelper.HorizontalComponents(-base.transform.forward).normalized * 7f + Vector3.up * 3f;
			}
			else if (this._waterCamera && IGameController.IGCInstance.Is2DLevel)
			{
				vector3 = vector2;
			}
			base.transform.position = Vector3.Lerp(vector2, vector3, Mathf.Min(this._localElasticity + this._currentElasticity, 1f)) + vector;
		}
		else
		{
			vector2 = base.transform.position;
			Vector3 a = base.GetDragon().transform.position - (this._pivot.transform.position + this._pivotOffset);
			a.y = 0f;
			a.Normalize();
			float num5;
			for (num5 = this._triggerCamera.localEulerAngles.x; num5 < 0f; num5 += 360f)
			{
			}
			vector3 = base.GetDragon().transform.position + a * this._localZoom * num + Vector3.up * this._localZoom * num * Mathf.Tan(num5 * 0.017453292f);
			base.transform.position = Vector3.Lerp(vector2, vector3, this._localElasticity) + vector;
		}
	}

	// Token: 0x06004078 RID: 16504 RVA: 0x00116FAC File Offset: 0x001151AC
	public void SetWaterCamera(ProxyPlayer player, bool enabled)
	{
		if (IGameController.IGCInstance && player.GetDragon() == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			this._waterCamera = enabled;
			if (enabled)
			{
				this._waterDeadPos = player.GetDragon().transform.position;
			}
		}
	}

	// Token: 0x040032F1 RID: 13041
	private const float kThresholdBackward = 0.1f;

	// Token: 0x040032F2 RID: 13042
	private const float kVelocityIncrement = 0.5f;

	// Token: 0x040032F3 RID: 13043
	private const float kVelocityDecrement = 1f;

	// Token: 0x040032F4 RID: 13044
	private const float kMaxVelocityIncrement = 1.2f;

	// Token: 0x040032F5 RID: 13045
	private const float kMaxOffsetBackward = 2f;

	// Token: 0x040032F6 RID: 13046
	private const float kMinAngleCameraDragon = 135f;

	// Token: 0x040032F7 RID: 13047
	private const float kMaxAngleCameraDragon = 180f;

	// Token: 0x040032F8 RID: 13048
	[HideInInspector]
	public Vector3 StartOffsetCamera = Vector3.zero;

	// Token: 0x040032F9 RID: 13049
	private float _zoomStart = 6.68f;

	// Token: 0x040032FA RID: 13050
	private float _zoomEnd = 6.68f;

	// Token: 0x040032FB RID: 13051
	private float _localZoom = 6.68f;

	// Token: 0x040032FC RID: 13052
	private bool _firstTrigger = true;

	// Token: 0x040032FD RID: 13053
	private float _localElasticity = 0.15f;

	// Token: 0x040032FE RID: 13054
	private float _currentElasticity;

	// Token: 0x040032FF RID: 13055
	private float _offsetDistanceBackward;

	// Token: 0x04003300 RID: 13056
	private float _elasticityAfterTransition = 0.1f;

	// Token: 0x04003301 RID: 13057
	private float _angle;

	// Token: 0x04003302 RID: 13058
	private float _acceleration;

	// Token: 0x04003303 RID: 13059
	private float _accelerationX;

	// Token: 0x04003304 RID: 13060
	private float _deltaTimeLerp;

	// Token: 0x04003305 RID: 13061
	private float _deltaTimeVelocity;

	// Token: 0x04003306 RID: 13062
	private float _deltaTimeVelocitySpeedX;

	// Token: 0x04003307 RID: 13063
	private float _deltaTimeTransitionZoom;

	// Token: 0x04003308 RID: 13064
	private float _relativeError = 0.1f;

	// Token: 0x04003309 RID: 13065
	private float _speed = 0.5f;

	// Token: 0x0400330A RID: 13066
	private float _speedX = 4f;

	// Token: 0x0400330B RID: 13067
	private float _maxTimeZoom = 2f;

	// Token: 0x0400330C RID: 13068
	private bool _canApplyKinematic = true;

	// Token: 0x0400330D RID: 13069
	private bool _kinematicActive;

	// Token: 0x0400330E RID: 13070
	private bool _activateTriggers;

	// Token: 0x0400330F RID: 13071
	private Vector3 _offsetCameraEnd = Vector3.zero;

	// Token: 0x04003310 RID: 13072
	private Vector3 _localOffsetCamera = Vector3.zero;

	// Token: 0x04003311 RID: 13073
	private Transform _triggerCamera;

	// Token: 0x04003312 RID: 13074
	private Transform _cameraVolume;

	// Token: 0x04003313 RID: 13075
	private bool _makeTransition;

	// Token: 0x04003314 RID: 13076
	private GameObject _pivot;

	// Token: 0x04003315 RID: 13077
	private Vector3 _pivotOffset;

	// Token: 0x04003316 RID: 13078
	private Vector3 _currentOrientation;

	// Token: 0x04003317 RID: 13079
	private bool _waterCamera;

	// Token: 0x04003318 RID: 13080
	private Vector3 _waterDeadPos;

	// Token: 0x04003319 RID: 13081
	private bool _freezeCamera;
}
