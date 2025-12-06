using System;
using UnityEngine;

// Token: 0x020008FA RID: 2298
public class CameraThirdPerson : MonoBehaviour
{
	// Token: 0x060040C1 RID: 16577 RVA: 0x001197A4 File Offset: 0x001179A4
	public Vector3 getLastOrientation()
	{
		return this._lastOrientation;
	}

	// Token: 0x060040C2 RID: 16578 RVA: 0x001197AC File Offset: 0x001179AC
	private void Start()
	{
		if (!base.gameObject.GetComponent<LayerCullDistance>())
		{
			base.gameObject.AddComponent<LayerCullDistance>();
		}
		this.changeToCameraTrigger = (IGameController.IGCInstance != null && !IGameController.IGCInstance.CameraFree);
		this.Init();
	}

	// Token: 0x060040C3 RID: 16579 RVA: 0x00119808 File Offset: 0x00117A08
	private void Update()
	{
		if (!this._joysticController)
		{
			this._joysticController = UnityEngine.Object.FindObjectOfType<JoystickController>();
		}
		if (!this._joysticController)
		{
			return;
		}
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef.IsValidDragon() && this._joysticController)
		{
			bool userMovesCamera = this._userMovesCamera;
			bool userZoomsCamera = this._userZoomsCamera;
			this._userMovesCamera = false;
			this._userZoomsCamera = false;
			Vector2 vector = Vector3.zero;
			float num = 0f;
			if (this.PanZoomEnabled)
			{
			}
			if (this._userMovesCamera)
			{
				if (!userMovesCamera && this._joysticController)
				{
					this._joysticController.DeactivateCurrentJoystick(false);
				}
				if (userMovesCamera)
				{
					this._deltaCameraPivot = vector - this._movingCameraPivot;
				}
				else
				{
					this._deltaCameraPivot = Vector2.zero;
				}
				if (userZoomsCamera)
				{
					this._deltaDistanceFingers = num - this._distanceBetweenFingers;
				}
				else
				{
					this._deltaDistanceFingers = 0f;
				}
				this._movingCameraPivot = vector;
				this._distanceBetweenFingers = num;
			}
			else if (userMovesCamera && !this._userMovesCamera)
			{
				this._joysticController.ActivateCurrentJoystick(false);
			}
		}
	}

	// Token: 0x060040C4 RID: 16580 RVA: 0x00119958 File Offset: 0x00117B58
	private void FixedUpdate()
	{
		if (IGameController.IGCInstance == null || IGameController.IGCInstance.PlayerControllerProxyRef == null || !IGameController.IGCInstance.PlayerControllerProxyRef.IsValidDragon())
		{
			return;
		}
		if (!this._kinematicCamera)
		{
			CameraThirdPerson.Disposition disposition;
			if (this._userMovesCamera)
			{
				disposition = this.UpdateCameraUserDisposition();
			}
			else if (this._reset)
			{
				disposition = this.UpdateCameraThirdPersonToDefault();
			}
			else if (!this._playerMoving)
			{
				disposition = this.TurnArroundToIdealPosition();
			}
			else
			{
				disposition = this.UpdateCameraThirdPersonIdeal();
			}
			CameraThirdPerson.Disposition disposition2 = this.LerpDisposition(disposition);
			GameObject gameObject = GameObject.FindGameObjectWithTag("water");
			if (gameObject == null || (gameObject && IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y - gameObject.transform.position.y >= 1.5f))
			{
				base.transform.position = disposition2.position;
			}
			this._lastOrientation = disposition2.orientation;
			base.transform.LookAt(disposition2.orientation);
		}
		else if (this._kinematicCameraAround)
		{
			this.rotateAround();
		}
	}

	// Token: 0x060040C5 RID: 16581 RVA: 0x00119AA4 File Offset: 0x00117CA4
	public void Init()
	{
		if (!this._initialized && IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null && IGameController.IGCInstance.PlayerControllerProxyRef.IsValidDragon())
		{
			GameObject gameObject = GameObject.Find("SpawnPlayer");
			if (GameController.instance && IGameController.IGCInstance.Is2DLevel)
			{
				base.transform.position = gameObject.transform.position + gameObject.transform.right * 10f + Vector3.up * 4f;
			}
			else
			{
				base.transform.position = this.GetCameraIdealPositionQuietKinematic();
			}
			base.transform.LookAt(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position);
			this._lastOrientation = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
			this._playerMoving = false;
			this._initialized = true;
		}
	}

	// Token: 0x060040C6 RID: 16582 RVA: 0x00119BC4 File Offset: 0x00117DC4
	public void ResetCamera()
	{
		this._reset = true;
	}

	// Token: 0x060040C7 RID: 16583 RVA: 0x00119BD0 File Offset: 0x00117DD0
	public void SetPlayerMoving(bool moving)
	{
		this._playerMoving = moving;
	}

	// Token: 0x060040C8 RID: 16584 RVA: 0x00119BDC File Offset: 0x00117DDC
	private Vector3 GetCameraIdealPositionMoving()
	{
		Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
		Vector3 vector = base.transform.position - position;
		Vector3 a = Vector3.Normalize(new Vector3(vector.x, 0f, vector.z));
		Vector3 a2 = position;
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		a2.y = Mathf.Min(dragon.transform.position.y, Mathf.Lerp(dragon.DragonMovementController.GetLastGroundedHeight().y, dragon.transform.position.y, 0.5f));
		return a2 + a * 6f + Vector3.up * 3.5f;
	}

	// Token: 0x060040C9 RID: 16585 RVA: 0x00119CC4 File Offset: 0x00117EC4
	public Vector3 GetCameraIdealPositionQuiet()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		Vector3 a = dragon.transform.position;
		a += -dragon.transform.forward * 6f;
		return a + Vector3.up * 3.5f;
	}

	// Token: 0x060040CA RID: 16586 RVA: 0x00119D28 File Offset: 0x00117F28
	private Vector3 GetCameraIdealPositionQuietKinematic()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		GameObject gameObject = dragon.gameObject;
		Vector3 a = dragon.transform.position;
		if (GameController.instance && IGameController.IGCInstance.Is2DLevel)
		{
			a += gameObject.transform.right * 6f;
		}
		else
		{
			a += gameObject.transform.forward * 6f;
		}
		return a + Vector3.up * 3.5f;
	}

	// Token: 0x060040CB RID: 16587 RVA: 0x00119DCC File Offset: 0x00117FCC
	private CameraThirdPerson.Disposition LerpDisposition(CameraThirdPerson.Disposition disposition)
	{
		return new CameraThirdPerson.Disposition
		{
			position = Vector3.Lerp(base.transform.position, disposition.position, 0.1f / disposition.elasticityFactor),
			orientation = Vector3.Lerp(this._lastOrientation, disposition.orientation, 0.1f / disposition.elasticityFactor)
		};
	}

	// Token: 0x060040CC RID: 16588 RVA: 0x00119E34 File Offset: 0x00118034
	private Vector3 LookAtPlayer()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		Vector3 position = dragon.transform.position;
		position.y = dragon.transform.position.y + Vector3.up.y;
		return position;
	}

	// Token: 0x060040CD RID: 16589 RVA: 0x00119E88 File Offset: 0x00118088
	private Vector3 RotatePointAround(Vector3 point, Vector3 center, Vector3 axis, float angle)
	{
		Quaternion rotation = Quaternion.AngleAxis(angle, axis);
		Vector3 vector = point - center;
		vector = rotation * vector;
		return center + vector;
	}

	// Token: 0x060040CE RID: 16590 RVA: 0x00119EBC File Offset: 0x001180BC
	private CameraThirdPerson.Disposition UpdateCameraUserDisposition()
	{
		CameraThirdPerson.Disposition result = default(CameraThirdPerson.Disposition);
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (base.transform.position.y < dragon.transform.position.y + 1f)
		{
			this._deltaCameraPivot.y = Mathf.Min(this._deltaCameraPivot.y, 0f);
		}
		float num = Vector3.Angle(base.transform.position - dragon.transform.position, dragon.transform.up);
		if (num < 5f)
		{
			this._deltaCameraPivot.y = Mathf.Max(this._deltaCameraPivot.y, 0f);
		}
		Vector3 axis = base.transform.right * -this._deltaCameraPivot.y + base.transform.up * this._deltaCameraPivot.x;
		Vector3 vector = this.RotatePointAround(base.transform.position, dragon.transform.position, axis, this._deltaCameraPivot.magnitude * 0.1f);
		if (Vector3.Distance(base.transform.position, dragon.transform.position) < 3f)
		{
			this._deltaDistanceFingers = Mathf.Min(this._deltaDistanceFingers, 0f);
		}
		vector += base.transform.forward * this._deltaDistanceFingers * 0.02f;
		result.position = this.CheckFreeWay(vector);
		result.orientation = this.LookAtPlayer();
		result.elasticityFactor = 0f;
		return result;
	}

	// Token: 0x060040CF RID: 16591 RVA: 0x0011A088 File Offset: 0x00118288
	private CameraThirdPerson.Disposition TurnArroundToIdealPosition()
	{
		CameraThirdPerson.Disposition result = default(CameraThirdPerson.Disposition);
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		Vector3 vector = -dragon.transform.forward;
		vector.y = 0f;
		Vector3 vector2 = base.transform.position - dragon.transform.position;
		vector2.y = 0f;
		float num = Vector3.Angle(vector, vector2);
		if (num > 1f)
		{
			float num2 = (Vector3.Cross(vector2, vector).y <= 0f) ? -1f : 1f;
			float num3 = 1f;
			if (num < 30f)
			{
				num3 = num / 30f;
			}
			result.position = this.RotatePointAround(base.transform.position, dragon.transform.position, Vector3.up, Mathf.Min(num, 60f * Time.deltaTime * num3 / 0.1f) * num2);
		}
		else
		{
			result.position = base.transform.position;
		}
		Vector3 vector3 = PrototypeHelper.HorizontalComponents(dragon.transform.position);
		Vector3 vector4 = this.CheckFreeWay(this.GetCameraIdealPositionQuiet());
		Vector3 b = PrototypeHelper.HorizontalComponents(vector4);
		Vector3 vector5 = PrototypeHelper.HorizontalComponents(result.position);
		float d = Vector3.Distance(vector3, b) / Vector3.Distance(vector3, vector5);
		result.position = vector3 + (vector5 - vector3) * d;
		result.position.y = Mathf.Lerp(dragon.transform.position.y + 1f, vector4.y, Vector3.Distance(vector3, result.position) / 6f);
		result.position = this.CheckFreeWay(result.position);
		result.orientation = this.LookAtPlayer();
		result.elasticityFactor = 1f;
		return result;
	}

	// Token: 0x060040D0 RID: 16592 RVA: 0x0011A28C File Offset: 0x0011848C
	private Vector3 CheckFreeWay(Vector3 desiredPosition)
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		Vector3 direction = desiredPosition - dragon.center;
		int defaultCollisionLayer = PhysicsHelper.GetDefaultCollisionLayer();
		RaycastHit raycastHit;
		if (Physics.Raycast(dragon.center, direction, out raycastHit, Vector3.Distance(dragon.center, desiredPosition), defaultCollisionLayer))
		{
			Vector3 result = raycastHit.point + raycastHit.normal.normalized;
			result.y = desiredPosition.y;
			return result;
		}
		return desiredPosition;
	}

	// Token: 0x060040D1 RID: 16593 RVA: 0x0011A30C File Offset: 0x0011850C
	private CameraThirdPerson.Disposition UpdateCameraThirdPersonIdeal()
	{
		Vector3 cameraIdealPositionMoving = this.GetCameraIdealPositionMoving();
		Vector3 vector = this.CheckFreeWay(cameraIdealPositionMoving);
		CameraThirdPerson.Disposition result;
		if (vector != cameraIdealPositionMoving)
		{
			result.elasticityFactor = 3f;
		}
		else
		{
			result.elasticityFactor = 1f;
		}
		result.position = vector;
		result.orientation = this.LookAtPlayer();
		return result;
	}

	// Token: 0x060040D2 RID: 16594 RVA: 0x0011A368 File Offset: 0x00118568
	private Vector3 GetCameraDefaultPosition()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		Vector3 position = dragon.transform.position;
		position.y = dragon.DragonMovementController.GetLastGroundedHeight().y;
		return position + dragon.transform.forward * -6f + Vector3.up * 3.5f;
	}

	// Token: 0x060040D3 RID: 16595 RVA: 0x0011A3DC File Offset: 0x001185DC
	private CameraThirdPerson.Disposition UpdateCameraThirdPersonToDefault()
	{
		CameraThirdPerson.Disposition result = default(CameraThirdPerson.Disposition);
		Vector3 cameraDefaultPosition = this.GetCameraDefaultPosition();
		if (Vector3.Distance(cameraDefaultPosition, base.transform.position) < 0.5f)
		{
			result.position = cameraDefaultPosition;
			this._reset = false;
		}
		else
		{
			Vector3 vector = (cameraDefaultPosition - base.transform.position).normalized;
			vector *= 0.5f;
			result.position = base.transform.position + vector;
		}
		result.orientation = this.LookAtPlayer();
		return result;
	}

	// Token: 0x060040D4 RID: 16596 RVA: 0x0011A474 File Offset: 0x00118674
	private void rotateAround()
	{
		if (this._kinematicCameraAround)
		{
			if (GameController.instance && IGameController.IGCInstance.Is2DLevel)
			{
				this.StartTriggerCamera();
			}
			else
			{
				if (this._accelerating)
				{
					this._accelCameraMovement -= Time.fixedDeltaTime;
					this._accelCameraMovement = Mathf.Max(this._accelCameraMovement, 0.75f);
					if (this._accelCameraMovement == 0.75f)
					{
						this._accelerating = false;
					}
				}
				else
				{
					this._accelCameraMovement += Time.fixedDeltaTime;
					this._accelCameraMovement = Mathf.Min(this._accelCameraMovement, 5f);
				}
				this._deltaTimeCamera += Time.fixedDeltaTime / this._accelCameraMovement;
				if (this._deltaTimeCamera >= 2f)
				{
					this.StartTriggerCamera();
				}
				else
				{
					base.transform.RotateAround(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position, Vector3.up, 180f / (2f * this._accelCameraMovement) * Time.deltaTime);
					if (base.transform.rotation.eulerAngles.x > 22f)
					{
						base.transform.Rotate(-Vector3.right * 7f / 1.5f * Time.fixedDeltaTime);
						Vector3 eulerAngles = base.transform.rotation.eulerAngles;
						if (eulerAngles.x < 22.61f)
						{
							eulerAngles.x = 22.61f;
							base.transform.rotation = Quaternion.Euler(eulerAngles);
						}
					}
				}
				this._lastOrientation = this.LookAtPlayer();
			}
		}
	}

	// Token: 0x060040D5 RID: 16597 RVA: 0x0011A648 File Offset: 0x00118848
	private void StartTriggerCamera()
	{
		this._kinematicCameraAround = false;
		this._kinematicCamera = false;
		if (GameController.instance != null && GameController.instance.GameMode.GetGameMode() != IGameMode.GameModeType.RACE && GameController.instance.GameMode.GetGameMode() != IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE)
		{
			GameController.instance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		}
		if (Camera.main.GetComponent<CameraOrientativeTrigger>() && this.changeToCameraTrigger)
		{
			this.changeCameraToOrientativeTrigger();
		}
		if (Camera.main.GetComponent<CameraRail>() && this.changeToCameraTrigger)
		{
			this.ChangeCameraToBlockedForwardTrigger();
		}
		if (this._loadTutorial != null)
		{
			this._loadTutorial();
		}
	}

	// Token: 0x060040D6 RID: 16598 RVA: 0x0011A718 File Offset: 0x00118918
	public void changeCameraToOrientativeTrigger()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		CameraHelper.UpdateTriggersCamera(true);
	}

	// Token: 0x060040D7 RID: 16599 RVA: 0x0011A75C File Offset: 0x0011895C
	public void ChangeCameraToBlockedForwardTrigger()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		CameraHelper.UpdateTriggersCamera(true);
	}

	// Token: 0x060040D8 RID: 16600 RVA: 0x0011A774 File Offset: 0x00118974
	public void setKinematic(bool isKinematic)
	{
		this._kinematicCamera = isKinematic;
	}

	// Token: 0x060040D9 RID: 16601 RVA: 0x0011A780 File Offset: 0x00118980
	public bool getKinematicAround()
	{
		return this._kinematicCameraAround;
	}

	// Token: 0x060040DA RID: 16602 RVA: 0x0011A788 File Offset: 0x00118988
	public void setKinematicAround(bool isKinematicAround, Action load)
	{
		this._kinematicCameraAround = isKinematicAround;
		if (this._kinematicCameraAround)
		{
			if (IGameController.IGCInstance.PlayerControllerProxyRef.IsValidDragon())
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
			}
			this._loadTutorial = load;
		}
	}

	// Token: 0x0400338D RID: 13197
	private const float kFutureTime = 1f;

	// Token: 0x0400338E RID: 13198
	private const float kDefaultDistanceHorizontal = 6f;

	// Token: 0x0400338F RID: 13199
	private const float kDefaultDistanceVertical = 3.5f;

	// Token: 0x04003390 RID: 13200
	private const float kDefaultThreshold = 0.5f;

	// Token: 0x04003391 RID: 13201
	private const float kCameraPositionElasticity = 0.1f;

	// Token: 0x04003392 RID: 13202
	private const float kCameraRotationElasticity = 0.1f;

	// Token: 0x04003393 RID: 13203
	public bool changeToCameraTrigger = true;

	// Token: 0x04003394 RID: 13204
	public bool PanZoomEnabled;

	// Token: 0x04003395 RID: 13205
	private Action _loadTutorial;

	// Token: 0x04003396 RID: 13206
	private Quaternion _rotation;

	// Token: 0x04003397 RID: 13207
	private float _zoom;

	// Token: 0x04003398 RID: 13208
	private Vector3 _lastOrientation;

	// Token: 0x04003399 RID: 13209
	private bool _reset;

	// Token: 0x0400339A RID: 13210
	private bool _initialized;

	// Token: 0x0400339B RID: 13211
	private bool _kinematicCamera = true;

	// Token: 0x0400339C RID: 13212
	private bool _kinematicCameraAround;

	// Token: 0x0400339D RID: 13213
	private bool _playerMoving;

	// Token: 0x0400339E RID: 13214
	private bool _accelerating = true;

	// Token: 0x0400339F RID: 13215
	private bool _userMovesCamera;

	// Token: 0x040033A0 RID: 13216
	private bool _userZoomsCamera;

	// Token: 0x040033A1 RID: 13217
	private Vector2 _movingCameraPivot = Vector2.zero;

	// Token: 0x040033A2 RID: 13218
	private Vector2 _deltaCameraPivot = Vector2.zero;

	// Token: 0x040033A3 RID: 13219
	private float _distanceBetweenFingers;

	// Token: 0x040033A4 RID: 13220
	private float _deltaDistanceFingers;

	// Token: 0x040033A5 RID: 13221
	private float _accelCameraMovement = 2f;

	// Token: 0x040033A6 RID: 13222
	private float _deltaTimeCamera;

	// Token: 0x040033A7 RID: 13223
	private JoystickController _joysticController;

	// Token: 0x020008FB RID: 2299
	private struct Disposition
	{
		// Token: 0x040033A8 RID: 13224
		public Vector3 position;

		// Token: 0x040033A9 RID: 13225
		public Vector3 orientation;

		// Token: 0x040033AA RID: 13226
		public float elasticityFactor;
	}
}
