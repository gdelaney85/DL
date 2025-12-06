using System;
using UnityEngine;

// Token: 0x02000901 RID: 2305
public class SecondCameraThirdPerson : CameraDragonLand
{
	// Token: 0x060040E8 RID: 16616 RVA: 0x0011AFE0 File Offset: 0x001191E0
	public Vector3 getLastOrientation()
	{
		return this._lastOrientation;
	}

	// Token: 0x060040E9 RID: 16617 RVA: 0x0011AFE8 File Offset: 0x001191E8
	private void Start()
	{
		this.Init();
	}

	// Token: 0x060040EA RID: 16618 RVA: 0x0011AFF0 File Offset: 0x001191F0
	private void Update()
	{
		if (!this._joysticController)
		{
			this._joysticController = UnityEngine.Object.FindObjectOfType<JoystickController>();
		}
		if (this._joysticController)
		{
			bool userMovesCamera = this._userMovesCamera;
			bool userZoomsCamera = this._userZoomsCamera;
			this._userMovesCamera = false;
			this._userZoomsCamera = false;
			Vector2 vector = Vector3.zero;
			float num = 0f;
			if (Input.touchCount == 2 && !this._joysticController.IsAnyButtonPressed() && Input.GetTouch(0).phase != TouchPhase.Began && Input.GetTouch(0).phase != TouchPhase.Ended && Input.GetTouch(1).phase != TouchPhase.Began && Input.GetTouch(1).phase != TouchPhase.Ended)
			{
				this._userMovesCamera = true;
				this._userZoomsCamera = true;
				vector = (Input.GetTouch(0).position + Input.GetTouch(1).position) / 2f;
				num = Vector2.Distance(Input.GetTouch(0).position, Input.GetTouch(1).position);
			}
			if (this._userMovesCamera)
			{
				this._joysticController.DeactivateCurrentJoystick(false);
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
			else
			{
				this._joysticController.ActivateCurrentJoystick(false);
			}
		}
	}

	// Token: 0x060040EB RID: 16619 RVA: 0x0011B1A4 File Offset: 0x001193A4
	private void FixedUpdate()
	{
		if (!this._kinematicCamera)
		{
			SecondCameraThirdPerson.Disposition disposition;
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
			SecondCameraThirdPerson.Disposition disposition2 = this.LerpDisposition(disposition);
			base.transform.position = disposition2.position;
			base.transform.LookAt(disposition2.orientation);
			this._lastOrientation = disposition2.orientation;
		}
	}

	// Token: 0x060040EC RID: 16620 RVA: 0x0011B244 File Offset: 0x00119444
	public void Init()
	{
		if (!this._initialized)
		{
			base.transform.position = this.GetCameraIdealPositionQuiet();
			base.transform.LookAt(base.GetDragon().transform.position);
			this._lastOrientation = base.GetDragon().transform.position;
			this._playerMoving = false;
			this._initialized = true;
		}
	}

	// Token: 0x060040ED RID: 16621 RVA: 0x0011B2AC File Offset: 0x001194AC
	public void ResetCamera()
	{
		this._reset = true;
	}

	// Token: 0x060040EE RID: 16622 RVA: 0x0011B2B8 File Offset: 0x001194B8
	public void SetPlayerMoving(bool moving)
	{
		this._playerMoving = moving;
	}

	// Token: 0x060040EF RID: 16623 RVA: 0x0011B2C4 File Offset: 0x001194C4
	private Vector3 GetCameraIdealPositionMoving()
	{
		DragonCharacterController dragon = base.GetDragon();
		Vector3 position = dragon.transform.position;
		Vector3 vector = base.transform.position - position;
		Vector3 a = Vector3.Normalize(new Vector3(vector.x, 0f, vector.z));
		Vector3 a2 = position;
		a2.y = Mathf.Min(dragon.transform.position.y, Mathf.Lerp(dragon.DragonMovementController.GetLastGroundedHeight().y, dragon.transform.position.y, 0.5f));
		Vector3 vector2 = a2 + a * 6f + Vector3.up * 3.5f;
		Vector3 vector3 = -dragon.transform.forward;
		vector3.y = 0f;
		Vector3 vector4 = vector2 - dragon.transform.position;
		vector4.y = 0f;
		float num = Vector3.Angle(vector3, vector4);
		if (num > 1f)
		{
			float num2 = (Vector3.Cross(vector4, vector3).y <= 0f) ? -1f : 1f;
			float num3 = 1f;
			if (num < 30f)
			{
				num3 = num / 30f;
			}
			vector2 = this.RotatePointAround(vector2, dragon.transform.position, Vector3.up, Mathf.Min(num, 15f * Time.fixedDeltaTime * num3 / 0.1f) * num2);
		}
		return vector2;
	}

	// Token: 0x060040F0 RID: 16624 RVA: 0x0011B46C File Offset: 0x0011966C
	private Vector3 GetCameraIdealPositionQuiet()
	{
		DragonCharacterController dragon = base.GetDragon();
		Vector3 a = dragon.transform.position;
		a += -dragon.transform.forward * 6f;
		return a + Vector3.up * 3.5f;
	}

	// Token: 0x060040F1 RID: 16625 RVA: 0x0011B4C4 File Offset: 0x001196C4
	private SecondCameraThirdPerson.Disposition LerpDisposition(SecondCameraThirdPerson.Disposition disposition)
	{
		return new SecondCameraThirdPerson.Disposition
		{
			position = Vector3.Lerp(base.transform.position, disposition.position, 0.1f / disposition.elasticityFactor),
			orientation = Vector3.Lerp(this._lastOrientation, disposition.orientation, 0.1f / disposition.elasticityFactor)
		};
	}

	// Token: 0x060040F2 RID: 16626 RVA: 0x0011B52C File Offset: 0x0011972C
	private Vector3 LookAtPlayer()
	{
		DragonCharacterController dragon = base.GetDragon();
		Vector3 position = dragon.transform.position;
		position.y = dragon.transform.position.y + Vector3.up.y;
		return position;
	}

	// Token: 0x060040F3 RID: 16627 RVA: 0x0011B578 File Offset: 0x00119778
	private Vector3 RotatePointAround(Vector3 point, Vector3 center, Vector3 axis, float angle)
	{
		Quaternion rotation = Quaternion.AngleAxis(angle, axis);
		Vector3 vector = point - center;
		vector = rotation * vector;
		return center + vector;
	}

	// Token: 0x060040F4 RID: 16628 RVA: 0x0011B5AC File Offset: 0x001197AC
	private SecondCameraThirdPerson.Disposition UpdateCameraUserDisposition()
	{
		SecondCameraThirdPerson.Disposition result = default(SecondCameraThirdPerson.Disposition);
		DragonCharacterController dragon = base.GetDragon();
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

	// Token: 0x060040F5 RID: 16629 RVA: 0x0011B76C File Offset: 0x0011996C
	private SecondCameraThirdPerson.Disposition TurnArroundToIdealPosition()
	{
		SecondCameraThirdPerson.Disposition result = default(SecondCameraThirdPerson.Disposition);
		DragonCharacterController dragon = base.GetDragon();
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
			result.position = this.RotatePointAround(base.transform.position, dragon.transform.position, Vector3.up, Mathf.Min(num, 60f * Time.fixedDeltaTime * num3 / 0.1f) * num2);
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

	// Token: 0x060040F6 RID: 16630 RVA: 0x0011B968 File Offset: 0x00119B68
	private Vector3 CheckFreeWay(Vector3 desiredPosition)
	{
		DragonCharacterController dragon = base.GetDragon();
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

	// Token: 0x060040F7 RID: 16631 RVA: 0x0011B9E0 File Offset: 0x00119BE0
	private SecondCameraThirdPerson.Disposition UpdateCameraThirdPersonIdeal()
	{
		Vector3 cameraIdealPositionMoving = this.GetCameraIdealPositionMoving();
		Vector3 vector = this.CheckFreeWay(cameraIdealPositionMoving);
		SecondCameraThirdPerson.Disposition result;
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

	// Token: 0x060040F8 RID: 16632 RVA: 0x0011BA3C File Offset: 0x00119C3C
	private Vector3 GetCameraDefaultPosition()
	{
		DragonCharacterController dragon = base.GetDragon();
		Vector3 position = dragon.transform.position;
		position.y = dragon.DragonMovementController.GetLastGroundedHeight().y;
		return position + dragon.transform.forward * -6f + Vector3.up * 3.5f;
	}

	// Token: 0x060040F9 RID: 16633 RVA: 0x0011BAA8 File Offset: 0x00119CA8
	private SecondCameraThirdPerson.Disposition UpdateCameraThirdPersonToDefault()
	{
		SecondCameraThirdPerson.Disposition result = default(SecondCameraThirdPerson.Disposition);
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

	// Token: 0x060040FA RID: 16634 RVA: 0x0011BB40 File Offset: 0x00119D40
	public void setKinematic(bool isKinematic)
	{
		this._kinematicCamera = isKinematic;
	}

	// Token: 0x040033D0 RID: 13264
	private const float kFutureTime = 1f;

	// Token: 0x040033D1 RID: 13265
	private const float kDefaultDistanceHorizontal = 6f;

	// Token: 0x040033D2 RID: 13266
	private const float kDefaultDistanceVertical = 3.5f;

	// Token: 0x040033D3 RID: 13267
	private const float kDefaultThreshold = 0.5f;

	// Token: 0x040033D4 RID: 13268
	private const float kCameraPositionElasticity = 0.1f;

	// Token: 0x040033D5 RID: 13269
	private const float kCameraRotationElasticity = 0.1f;

	// Token: 0x040033D6 RID: 13270
	private Quaternion _rotation;

	// Token: 0x040033D7 RID: 13271
	private float _zoom;

	// Token: 0x040033D8 RID: 13272
	private Vector3 _lastOrientation;

	// Token: 0x040033D9 RID: 13273
	private bool _reset;

	// Token: 0x040033DA RID: 13274
	private bool _initialized;

	// Token: 0x040033DB RID: 13275
	private bool _kinematicCamera;

	// Token: 0x040033DC RID: 13276
	private bool _playerMoving;

	// Token: 0x040033DD RID: 13277
	private bool _userMovesCamera;

	// Token: 0x040033DE RID: 13278
	private bool _userZoomsCamera;

	// Token: 0x040033DF RID: 13279
	private Vector2 _movingCameraPivot = Vector2.zero;

	// Token: 0x040033E0 RID: 13280
	private Vector2 _deltaCameraPivot = Vector2.zero;

	// Token: 0x040033E1 RID: 13281
	private float _distanceBetweenFingers;

	// Token: 0x040033E2 RID: 13282
	private float _deltaDistanceFingers;

	// Token: 0x040033E3 RID: 13283
	private JoystickController _joysticController;

	// Token: 0x02000902 RID: 2306
	private struct Disposition
	{
		// Token: 0x040033E4 RID: 13284
		public Vector3 position;

		// Token: 0x040033E5 RID: 13285
		public Vector3 orientation;

		// Token: 0x040033E6 RID: 13286
		public float elasticityFactor;
	}
}
