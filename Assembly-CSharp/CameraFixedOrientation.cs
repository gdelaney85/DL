using System;
using UnityEngine;

// Token: 0x020008E5 RID: 2277
public class CameraFixedOrientation : CameraDragonLand
{
	// Token: 0x06004023 RID: 16419 RVA: 0x001142A0 File Offset: 0x001124A0
	private void Start()
	{
		this.Init();
	}

	// Token: 0x06004024 RID: 16420 RVA: 0x001142A8 File Offset: 0x001124A8
	public void Init()
	{
		DragonCharacterController dragon = base.GetDragon();
		base.transform.position = dragon.transform.position + this.Offset;
		base.transform.LookAt(dragon.transform.position);
		this._lastOrientation = base.transform.rotation.eulerAngles;
	}

	// Token: 0x06004025 RID: 16421 RVA: 0x0011430C File Offset: 0x0011250C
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
			if (this.PanZoomEnabled && Input.touchCount == 2 && !this._joysticController.IsAnyButtonPressed() && Input.GetTouch(0).phase != TouchPhase.Began && Input.GetTouch(0).phase != TouchPhase.Ended && Input.GetTouch(1).phase != TouchPhase.Began && Input.GetTouch(1).phase != TouchPhase.Ended)
			{
				this._userMovesCamera = true;
				this._userZoomsCamera = true;
				vector = (Input.GetTouch(0).position + Input.GetTouch(1).position) / 2f;
				num = Vector2.Distance(Input.GetTouch(0).position, Input.GetTouch(1).position);
			}
			if (this._userMovesCamera)
			{
				if (this._joysticController)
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
			else
			{
				this._joysticController.ActivateCurrentJoystick(false);
			}
		}
	}

	// Token: 0x06004026 RID: 16422 RVA: 0x001144DC File Offset: 0x001126DC
	private void FixedUpdate()
	{
		ProxyPlayer proxyDragon = base.GetProxyDragon();
		if (proxyDragon != null)
		{
			if (this._userMovesCamera)
			{
				this.UpdateCameraUserDisposition(proxyDragon);
			}
			else
			{
				this.UpdateCameraThirdPerson(proxyDragon);
			}
		}
	}

	// Token: 0x06004027 RID: 16423 RVA: 0x00114514 File Offset: 0x00112714
	private void UpdateCameraThirdPerson(ProxyPlayer dcc)
	{
		base.transform.position = Vector3.Lerp(base.transform.position, dcc.GetDragon().transform.position + this.Offset, this.Elasticity);
		Vector3 position = dcc.GetDragon().transform.position;
		Vector3 euler = Vector3.Lerp(this._lastOrientation, position, 0.1f);
		euler.y = (euler.z = 0f);
		base.transform.rotation = Quaternion.Euler(euler);
	}

	// Token: 0x06004028 RID: 16424 RVA: 0x001145A8 File Offset: 0x001127A8
	private void UpdateCameraUserDisposition(ProxyPlayer proxyPlayer)
	{
		CameraFixedOrientation.Disposition disposition = default(CameraFixedOrientation.Disposition);
		if (base.transform.position.y < proxyPlayer.GetDragon().transform.position.y + 1f)
		{
			this._deltaCameraPivot.y = Mathf.Min(this._deltaCameraPivot.y, 0f);
		}
		float num = Vector3.Angle(base.transform.position - proxyPlayer.GetDragon().transform.position, proxyPlayer.GetDragon().transform.up);
		if (num < 5f)
		{
			this._deltaCameraPivot.y = Mathf.Max(this._deltaCameraPivot.y, 0f);
		}
		Vector3 axis = base.transform.right * -this._deltaCameraPivot.y + base.transform.up * this._deltaCameraPivot.x;
		Vector3 vector = this.RotatePointAround(base.transform.position, proxyPlayer.GetDragon().transform.position, axis, this._deltaCameraPivot.magnitude * 0.1f);
		if (Vector3.Distance(base.transform.position, proxyPlayer.GetDragon().transform.position) < 3f)
		{
			this._deltaDistanceFingers = Mathf.Min(this._deltaDistanceFingers, 0f);
		}
		vector += base.transform.forward * this._deltaDistanceFingers * 0.02f;
		disposition.position = vector;
		disposition.orientation = proxyPlayer.GetDragon().transform.position;
		disposition.elasticityFactor = 0f;
		base.transform.position = disposition.position;
		base.transform.LookAt(proxyPlayer.GetDragon().transform.position);
	}

	// Token: 0x06004029 RID: 16425 RVA: 0x001147A8 File Offset: 0x001129A8
	private Vector3 RotatePointAround(Vector3 point, Vector3 center, Vector3 axis, float angle)
	{
		Quaternion rotation = Quaternion.AngleAxis(angle, axis);
		Vector3 vector = point - center;
		vector = rotation * vector;
		return center + vector;
	}

	// Token: 0x040032A4 RID: 12964
	public float Elasticity = 0.1f;

	// Token: 0x040032A5 RID: 12965
	public bool PanZoomEnabled;

	// Token: 0x040032A6 RID: 12966
	private Vector3 Offset = new Vector3(0f, 7f, -7f);

	// Token: 0x040032A7 RID: 12967
	private Vector3 _lastOrientation;

	// Token: 0x040032A8 RID: 12968
	private bool _userMovesCamera;

	// Token: 0x040032A9 RID: 12969
	private bool _userZoomsCamera;

	// Token: 0x040032AA RID: 12970
	private Vector2 _movingCameraPivot = Vector2.zero;

	// Token: 0x040032AB RID: 12971
	private Vector2 _deltaCameraPivot = Vector2.zero;

	// Token: 0x040032AC RID: 12972
	private float _distanceBetweenFingers;

	// Token: 0x040032AD RID: 12973
	private float _deltaDistanceFingers;

	// Token: 0x040032AE RID: 12974
	private JoystickController _joysticController;

	// Token: 0x020008E6 RID: 2278
	private struct Disposition
	{
		// Token: 0x040032AF RID: 12975
		public Vector3 position;

		// Token: 0x040032B0 RID: 12976
		public Vector3 orientation;

		// Token: 0x040032B1 RID: 12977
		public float elasticityFactor;
	}
}
