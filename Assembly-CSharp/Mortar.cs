using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C7A RID: 3194
public class Mortar : MonoBehaviour
{
	// Token: 0x06005F50 RID: 24400 RVA: 0x001B8158 File Offset: 0x001B6358
	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.CANNON);
		this._objectToRotate = base.transform.FindChild("ObjectToRotate");
		this._distance = Vector3.Distance(base.transform.position, this.dummyEndPoint.transform.position);
		this._time = this._distance / this.velocityDragon;
		this._objectToRotate.LookAt(this.dummyEndPoint.transform.position);
		Vector3 eulerAngles = this._objectToRotate.transform.rotation.eulerAngles;
		eulerAngles.x = (eulerAngles.z = 0f);
		this._startRotationDragon = eulerAngles;
		this._objectToRotate.transform.rotation = Quaternion.Euler(eulerAngles);
	}

	// Token: 0x06005F51 RID: 24401 RVA: 0x001B8228 File Offset: 0x001B6428
	private void RotationAroundMortar()
	{
		Vector3 eulerAngles = this._objectToRotate.rotation.eulerAngles;
		eulerAngles.x = Mathf.Lerp(0f, 45f, this._deltaRotate / 2f);
		this._objectToRotate.rotation = Quaternion.Euler(eulerAngles);
		if (!this._finishRotate)
		{
			this.RotateCamera();
		}
	}

	// Token: 0x06005F52 RID: 24402 RVA: 0x001B8290 File Offset: 0x001B6490
	private void Update()
	{
		if (this._rotate == Mortar.PhaseMovement.Throw)
		{
			this._deltaRotate += Time.deltaTime;
			if (this._deltaRotate > 2.1f)
			{
				this._deltaRotate = 0f;
				this.applyCanon();
			}
			else
			{
				this.RotationAroundMortar();
			}
		}
	}

	// Token: 0x06005F53 RID: 24403 RVA: 0x001B82E8 File Offset: 0x001B64E8
	private bool BlockRotationCamera()
	{
		return IGameController.IGCInstance.Is2DLevel || this.MortarForCave;
	}

	// Token: 0x06005F54 RID: 24404 RVA: 0x001B8304 File Offset: 0x001B6504
	private void RotateCamera()
	{
		Vector3 vector = Quaternion.AngleAxis(-30f, -base.transform.right) * base.transform.up;
		Vector3 forward = Camera.main.transform.forward;
		float num = Vector2.Angle(new Vector2(vector.x, vector.z), new Vector2(forward.x, forward.z));
		if (this.BlockRotationCamera())
		{
			this._finishRotate = true;
		}
		else if (this._canRotateCamera)
		{
			if (num > 0.5f)
			{
				Camera.main.transform.RotateAround(this.DCC.GetDragon().transform.position, Vector3.up, this._angleRotation * Time.deltaTime / 2f);
			}
			else
			{
				this._canRotateCamera = false;
				Camera.main.transform.RotateAround(this.DCC.GetDragon().transform.position, Vector3.up, num * Time.deltaTime / 2f);
			}
		}
		if (!this.BlockRotationCamera())
		{
			if (this._deltaRotate > 2f)
			{
				this._finishRotate = true;
				this._canRotateCamera = true;
			}
			else
			{
				Vector3 eulerAngles = Camera.main.transform.eulerAngles;
				eulerAngles.x = Mathf.Lerp(this._startRotationAngleX, -30f, this._deltaRotate / 2f);
				Camera.main.transform.rotation = Quaternion.Euler(eulerAngles);
			}
		}
	}

	// Token: 0x06005F55 RID: 24405 RVA: 0x001B8498 File Offset: 0x001B6698
	private void FixedUpdate()
	{
		if (this._rotate == Mortar.PhaseMovement.InAir)
		{
			this._deltaRotate += Time.deltaTime;
			if (this.DCC != null && !this.DCC.GetDragon().IsGrounded && !this.BlockRotationCamera())
			{
				Vector3 eulerAngles = Camera.main.transform.eulerAngles;
				eulerAngles.x = Mathf.Lerp(this._startRotationAngleX, -30f, 1f - this._deltaRotate / 3f);
				Camera.main.transform.rotation = Quaternion.Euler(eulerAngles);
			}
			Vector3 vector = Vector3.Lerp(this._startPosition, this.dummyEndPoint.transform.position, this._deltaRotate / this._time);
			vector += Mathf.Sin(3.1415927f * this._deltaRotate / this._time) * Vector3.up * this.MaxHeight;
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position = vector;
			if (this._deltaRotate > 3f)
			{
				this._objectToRotate.rotation = this._startRotation;
			}
			else if (this._deltaRotate > 1f)
			{
				Vector3 eulerAngles2 = this._objectToRotate.rotation.eulerAngles;
				eulerAngles2.x = Mathf.Lerp(0f, 45f, 1f - this._deltaRotate / 2f);
				this._objectToRotate.rotation = Quaternion.Euler(eulerAngles2);
			}
			if (this._deltaRotate >= this._time)
			{
				DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
				dragon.DragonMovementController.SetFreeze(false);
				dragon.ChangeAnimationGrounded(true);
				this._deltaRotate = 0f;
				this._rotate = Mortar.PhaseMovement.None;
				SharedDataDragon.Instance.CanOpenPopUpPause = true;
				Camera.main.GetComponent<CameraOrientativeTrigger>().CanApplyKinematic = true;
				CameraHelper.UpdateTriggersCamera(true);
				dragon.GetInputController().IgnoreInput = false;
				dragon.GetInputController().IgnoreJump = false;
				dragon.GetInputController().GetJoystickController().EnableGlideButton();
				dragon.GetInputController().GetJoystickController().EnableJumpButton();
				dragon.PowerUpDragonController.DisableForceMaxVelocityParticle();
				UIController.Instance.HideBlockScreen();
				if (UserState.Instance.CurrentDragonID == 1 && dragon.PowerUpDragonController.HasPowerUpAttack())
				{
					dragon.GetInputController().GetJoystickController().EnableAttackButton();
				}
				dragon.GetGamePlayController().DisableForce();
				this.activateCannon = false;
				this.DCC = null;
				this._deltaRotate = 0f;
			}
		}
	}

	// Token: 0x06005F56 RID: 24406 RVA: 0x001B8740 File Offset: 0x001B6940
	private void LateUpdate()
	{
		if (this.DCC != null)
		{
			DragonCharacterController dragon = this.DCC.GetDragon();
			if (this.activateCannon && IGameController.IGCInstance.Is2DLevel && !dragon.IsGrounded)
			{
				dragon.transform.rotation = Quaternion.Euler(this._startRotationDragon);
			}
		}
	}

	// Token: 0x06005F57 RID: 24407 RVA: 0x001B87A0 File Offset: 0x001B69A0
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && this._canThrow)
		{
			UIController.Instance.ShowBlockScreen(false);
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			this.DCC = IGameController.IGCInstance.GetProxyPlayer(component);
			if (this.CinematicMode)
			{
				GameController.instance.GuiMain.EnableKinematic(false);
			}
			this._startRotationAngleX = Camera.main.transform.eulerAngles.x;
			base.StartCoroutine(this.CalculateParametersToRotateCamera());
			this._deltaRotate = 0f;
			this._startRotation = this._objectToRotate.rotation;
			this.PrepareCamera();
			this._finishRotate = false;
			this._canThrow = false;
			this.PrepareDragon(component);
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 2.25f, -1);
		}
	}

	// Token: 0x06005F58 RID: 24408 RVA: 0x001B8894 File Offset: 0x001B6A94
	private void PrepareDragon(DragonCharacterController dragon)
	{
		dragon.GetInputController().IgnoreInput = true;
		dragon.GetComponent<DragonCollisionController>().IsInmune = true;
		Vector3 eulerAngles = this._objectToRotate.transform.rotation.eulerAngles;
		eulerAngles.x = (eulerAngles.z = 0f);
		dragon.transform.rotation = Quaternion.Euler(eulerAngles);
		this._defaultScale = dragon.transform.localScale;
		dragon.transform.localScale = Vector3.zero;
		dragon.GetInputController().GetJoystickController().DisableGlideButton();
		dragon.GetInputController().GetJoystickController().DisableJumpButton();
		if (UserState.Instance.CurrentDragonID == 1 && dragon.PowerUpDragonController.HasPowerUpAttack())
		{
			dragon.GetInputController().GetJoystickController().DisableAttackButton();
		}
	}

	// Token: 0x06005F59 RID: 24409 RVA: 0x001B896C File Offset: 0x001B6B6C
	private void PrepareCamera()
	{
		Camera.main.GetComponent<CameraOrientativeTrigger>().CanApplyKinematic = false;
		if (Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			Camera.main.GetComponent<CameraThirdPerson>().setKinematic(true);
		}
		CameraHelper.UpdateTriggersCamera(false);
	}

	// Token: 0x06005F5A RID: 24410 RVA: 0x001B89C8 File Offset: 0x001B6BC8
	private void ThrowParticle()
	{
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.EXPLOSION_CANNON, base.transform.position, -1);
		gameObject.transform.parent = this._objectToRotate.transform;
		gameObject.transform.localPosition = this._objectToRotate.transform.forward;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.forward = this._objectToRotate.transform.forward;
		gameObject.transform.localScale *= 2f;
	}

	// Token: 0x06005F5B RID: 24411 RVA: 0x001B8A68 File Offset: 0x001B6C68
	private IEnumerator throwDragon()
	{
		float elasticity = Camera.main.GetComponent<CameraOrientativeTrigger>().GetElasticity();
		Camera.main.GetComponent<CameraOrientativeTrigger>().SetElasticity(0f);
		this.ThrowParticle();
		DragonCharacterController dragon = this.DCC.GetDragon();
		if (this.CinematicMode)
		{
			GameController.instance.GuiMain.DisableKinematic(false);
		}
		dragon.transform.position = this._objectToRotate.position;
		dragon.GetComponent<DragonCollisionController>().IsInmune = false;
		if (Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			Camera.main.GetComponent<CameraThirdPerson>().setKinematic(false);
		}
		MasterAudio.PlaySoundAndForget("GPElementMortar", 1f, null, 0f, null);
		yield return new WaitForSeconds(0.2f);
		dragon.transform.localScale = this._defaultScale;
		Camera.main.GetComponent<CameraOrientativeTrigger>().SetElasticity(elasticity);
		MasterAudio.PlaySoundAndForget("GPElementMortarDragon", 1f, null, 0f, null);
		this._rotate = Mortar.PhaseMovement.InAir;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.ForceMaxVelocityParticle();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonMovementController.SetFreeze(true);
		this._startPosition = base.transform.position;
		this.activateCannon = true;
		yield return new WaitForSeconds(2f);
		this._canThrow = true;
		yield break;
	}

	// Token: 0x06005F5C RID: 24412 RVA: 0x001B8A84 File Offset: 0x001B6C84
	private IEnumerator CalculateParametersToRotateCamera()
	{
		yield return new WaitForSeconds(0.5f);
		this._rotate = Mortar.PhaseMovement.Throw;
		Vector3 forwardCannon = Quaternion.AngleAxis(-30f, -base.transform.right) * base.transform.up;
		Vector3 forwardCamera = Camera.main.transform.forward;
		float angle = Vector2.Angle(new Vector2(forwardCannon.x, forwardCannon.z), new Vector2(forwardCamera.x, forwardCamera.z));
		int signCross = (Vector3.Cross(forwardCannon, forwardCamera).y >= 0f) ? -1 : 1;
		this._angleRotation = angle * (float)signCross;
		yield break;
	}

	// Token: 0x06005F5D RID: 24413 RVA: 0x001B8AA0 File Offset: 0x001B6CA0
	private void applyCanon()
	{
		base.StartCoroutine(this.throwDragon());
	}

	// Token: 0x06005F5E RID: 24414 RVA: 0x001B8AB0 File Offset: 0x001B6CB0
	private void OnDrawGizmos()
	{
		if (this.DrawTrajectory && this.dummyEndPoint)
		{
			this._distance = Vector3.Distance(base.transform.position, this.dummyEndPoint.transform.position);
			this._time = this._distance / this.velocityDragon;
			if (this.ShowTimeTrajectory)
			{
				Debug.Log(this._time);
			}
			this._deltaTimeEditor = 0f;
			Vector3 to = base.transform.position;
			Vector3 vector = base.transform.position;
			while (this._deltaTimeEditor < this._time)
			{
				this._deltaTimeEditor += Time.fixedDeltaTime;
				to = vector;
				vector = Vector3.Lerp(base.transform.position, this.dummyEndPoint.transform.position, this._deltaTimeEditor / this._time);
				vector += Mathf.Sin(3.1415927f * this._deltaTimeEditor / this._time) * Vector3.up * this.MaxHeight;
				Gizmos.DrawLine(vector, to);
			}
		}
	}

	// Token: 0x04005007 RID: 20487
	private const float kRotationStart = 0f;

	// Token: 0x04005008 RID: 20488
	private const float kRotationEnd = 45f;

	// Token: 0x04005009 RID: 20489
	private const float kLerpElasticity = 2.8f;

	// Token: 0x0400500A RID: 20490
	private const float kTimeBeforeThrow = 2f;

	// Token: 0x0400500B RID: 20491
	private const float kTimeActivateInputs = 2f;

	// Token: 0x0400500C RID: 20492
	private const float kRotateXAxis = -30f;

	// Token: 0x0400500D RID: 20493
	private const float kTimeMaxRotateReturn = 3f;

	// Token: 0x0400500E RID: 20494
	private const float kRelativeError = 0.5f;

	// Token: 0x0400500F RID: 20495
	public float velocityDragon = 5f;

	// Token: 0x04005010 RID: 20496
	public float MaxHeight = 20f;

	// Token: 0x04005011 RID: 20497
	public bool DrawTrajectory;

	// Token: 0x04005012 RID: 20498
	public bool ShowTimeTrajectory;

	// Token: 0x04005013 RID: 20499
	public GameObject dummyEndPoint;

	// Token: 0x04005014 RID: 20500
	[Tooltip("This variable is not used at the moment, but in 2d level with depth, it will be necessary")]
	public bool MortarForCave;

	// Token: 0x04005015 RID: 20501
	public bool CinematicMode;

	// Token: 0x04005016 RID: 20502
	private float _startRotationAngleX = 22f;

	// Token: 0x04005017 RID: 20503
	private float _distance;

	// Token: 0x04005018 RID: 20504
	private float _time;

	// Token: 0x04005019 RID: 20505
	private ProxyPlayer DCC;

	// Token: 0x0400501A RID: 20506
	private bool activateCannon;

	// Token: 0x0400501B RID: 20507
	private Quaternion _startRotation;

	// Token: 0x0400501C RID: 20508
	private Mortar.PhaseMovement _rotate;

	// Token: 0x0400501D RID: 20509
	private float _deltaRotate;

	// Token: 0x0400501E RID: 20510
	private float _angleRotation;

	// Token: 0x0400501F RID: 20511
	private bool _finishRotate;

	// Token: 0x04005020 RID: 20512
	private Quaternion _endRotation;

	// Token: 0x04005021 RID: 20513
	private Quaternion _endRotationBase;

	// Token: 0x04005022 RID: 20514
	private Transform _objectToRotate;

	// Token: 0x04005023 RID: 20515
	private Vector3 _defaultScale;

	// Token: 0x04005024 RID: 20516
	private bool _canThrow = true;

	// Token: 0x04005025 RID: 20517
	private bool _canRotateCamera = true;

	// Token: 0x04005026 RID: 20518
	private float _deltaTimeEditor;

	// Token: 0x04005027 RID: 20519
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x04005028 RID: 20520
	private Vector3 _startRotationDragon = Vector3.zero;

	// Token: 0x02000C7B RID: 3195
	private enum PhaseMovement
	{
		// Token: 0x0400502A RID: 20522
		None,
		// Token: 0x0400502B RID: 20523
		Throw,
		// Token: 0x0400502C RID: 20524
		InAir
	}
}
