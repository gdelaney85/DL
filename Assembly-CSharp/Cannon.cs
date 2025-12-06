using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C45 RID: 3141
public class Cannon : MonoBehaviour
{
	// Token: 0x06005E4F RID: 24143 RVA: 0x001B0E7C File Offset: 0x001AF07C
	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.CANNON);
		this._dummyCamera = base.transform.FindChild("DummyLookAt");
		this._forward = this.EndRotation.transform.up;
		this._endRotationBase = this.EndRotation.transform;
		this.baseMesh = base.transform.FindChild("RotateBase");
		this._startRotationBase = this.baseMesh.rotation;
		this._objectToRotate = base.transform.FindChild("ObjectToRotate");
		this._startRotationC = this._objectToRotate.rotation;
		this._endRotation = this.EndRotation.transform.rotation;
	}

	// Token: 0x06005E50 RID: 24144 RVA: 0x001B0F38 File Offset: 0x001AF138
	private void Update()
	{
		if (this._rotate == Cannon.PhaseMovement.Throw)
		{
			this._deltaRotate += Time.deltaTime;
			if (this._deltaRotate > this.TimeBeforeThrow + 0.1f)
			{
				this._deltaRotate = 0f;
				this.applyCanon();
			}
			else
			{
				this._objectToRotate.rotation = Quaternion.Lerp(this._startRotationC, this._endRotation, this._deltaRotate / this.TimeBeforeThrow);
				this.baseMesh.rotation = Quaternion.Lerp(this._startRotationBase, this._endRotationBase.rotation, this._deltaRotate / this.TimeBeforeThrow);
				Vector3 eulerAngles = this.baseMesh.rotation.eulerAngles;
				eulerAngles.x = 0f;
				eulerAngles.z = 0f;
				this.baseMesh.rotation = Quaternion.Euler(eulerAngles);
				if (!this._finishRotate)
				{
					this.RotateCamera();
				}
			}
		}
		else if (this._rotate == Cannon.PhaseMovement.Retrocess)
		{
			this._deltaRotate += Time.deltaTime;
			if (this._deltaRotate > this.TimeLookAtAfterShoot)
			{
				this._rotate = Cannon.PhaseMovement.InAir;
				this._deltaRotate = 0f;
			}
			if (this._deltaRotate > this.TimeBeforeThrow + 0.1f)
			{
				this._objectToRotate.rotation = this._startRotation;
			}
			else
			{
				this._objectToRotate.rotation = Quaternion.Lerp(this._startRotationC, this._endRotation, 1f - this._deltaRotate / this.TimeBeforeThrow);
				this.baseMesh.rotation = Quaternion.Lerp(this._startRotationBase, this._endRotationBase.rotation, 1f - this._deltaRotate / this.TimeBeforeThrow);
				Vector3 eulerAngles2 = this.baseMesh.rotation.eulerAngles;
				eulerAngles2.x = 0f;
				eulerAngles2.z = 0f;
				this.baseMesh.rotation = Quaternion.Euler(eulerAngles2);
			}
		}
	}

	// Token: 0x06005E51 RID: 24145 RVA: 0x001B1148 File Offset: 0x001AF348
	private void RotateCamera()
	{
		Vector3 up = this.EndRotation.transform.up;
		Vector3 forward = Camera.main.transform.forward;
		float num = Vector2.Angle(new Vector2(up.x, up.z), new Vector2(forward.x, forward.z));
		if (IGameController.IGCInstance.Is2DLevel)
		{
			this._finishRotate = true;
		}
		else if (this._canRotateCamera)
		{
			if (num > 0.5f)
			{
				Camera.main.transform.RotateAround(this.DCC.GetDragon().transform.position, Vector3.up, this._angleRotation * Time.deltaTime / this.TimeBeforeThrow);
			}
			else
			{
				this._canRotateCamera = false;
				Camera.main.transform.RotateAround(this.DCC.GetDragon().transform.position, Vector3.up, num * Time.deltaTime / this.TimeBeforeThrow);
			}
		}
		if (this._deltaRotate > this.TimeBeforeThrow)
		{
			this._finishRotate = true;
			this._canRotateCamera = true;
		}
		else
		{
			Vector3 eulerAngles = Camera.main.transform.eulerAngles;
			eulerAngles.x = Mathf.Lerp(this._startRotationAngleX, -22f, this._deltaRotate / this.TimeBeforeThrow);
			Camera.main.transform.rotation = Quaternion.Euler(eulerAngles);
		}
	}

	// Token: 0x06005E52 RID: 24146 RVA: 0x001B12C0 File Offset: 0x001AF4C0
	private void FixedUpdate()
	{
		if (this._rotate == Cannon.PhaseMovement.InAir)
		{
			this._deltaRotate += Time.deltaTime;
			if (this.DCC != null && !this.DCC.GetDragon().IsGrounded)
			{
				if (this._dummyCamera == null)
				{
					Vector3 eulerAngles = Camera.main.transform.eulerAngles;
					eulerAngles.x = Mathf.Lerp(this._startRotationAngleX, -22f, 1f - this._deltaRotate / 3f);
					Camera.main.transform.rotation = Quaternion.Euler(eulerAngles);
				}
				else
				{
					Quaternion rotation = Camera.main.transform.rotation;
					Camera.main.transform.LookAt(this._dummyCamera);
					Camera.main.transform.rotation = Quaternion.Lerp(rotation, Camera.main.transform.rotation, Time.deltaTime * 2.8f);
				}
			}
			if (this._deltaRotate >= 3f)
			{
				this._deltaRotate = 0f;
				this._rotate = Cannon.PhaseMovement.None;
				if (!this.activateCannon)
				{
					this._deltaRotate = 0f;
					this.DCC = null;
				}
			}
		}
	}

	// Token: 0x06005E53 RID: 24147 RVA: 0x001B1404 File Offset: 0x001AF604
	private void LateUpdate()
	{
		if (this.DCC != null)
		{
			DragonCharacterController dragon = this.DCC.GetDragon();
			if (this.activateCannon && IGameController.IGCInstance.Is2DLevel && !dragon.IsGrounded)
			{
				dragon.transform.forward = base.transform.forward;
			}
			if (dragon.IsGrounded && this.activateCannon)
			{
				Camera.main.GetComponent<CameraOrientativeTrigger>().CanApplyKinematic = true;
				CameraHelper.UpdateTriggersCamera(true);
				dragon.GetInputController().IgnoreInput = false;
				dragon.GetInputController().IgnoreJump = false;
				dragon.GetInputController().GetJoystickController().EnableGlideButton();
				dragon.GetInputController().GetJoystickController().EnableJumpButton();
				dragon.ChangeAnimationGrounded(true);
				if (UserState.Instance.CurrentDragonID == 1 && dragon.PowerUpDragonController.HasPowerUpAttack())
				{
					dragon.GetInputController().GetJoystickController().EnableAttackButton();
				}
				UIController.Instance.HideBlockScreen();
				dragon.GetGamePlayController().DisableForce();
				this.activateCannon = false;
				if (this._rotate == Cannon.PhaseMovement.None)
				{
					this.DCC = null;
					this._deltaRotate = 0f;
				}
			}
		}
	}

	// Token: 0x06005E54 RID: 24148 RVA: 0x001B1538 File Offset: 0x001AF738
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._canThrow)
		{
			UIController.Instance.ShowBlockScreen(false);
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			this.DCC = IGameController.IGCInstance.GetProxyPlayer(component);
			if (this.CinematicMode)
			{
				GameController.instance.GuiMain.EnableKinematic(false);
			}
			this._startRotationAngleX = Camera.main.transform.eulerAngles.x;
			component.GetComponent<DragonCollisionController>().IsInmune = true;
			base.StartCoroutine(this.rotateCannon());
			component.GetInputController().IgnoreInput = true;
			Vector3 eulerAngles = base.transform.rotation.eulerAngles;
			eulerAngles.x = 0f;
			this._deltaRotate = 0f;
			this._startRotation = this._objectToRotate.rotation;
			Camera.main.GetComponent<CameraOrientativeTrigger>().CanApplyKinematic = false;
			if (Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled)
			{
				Camera.main.GetComponent<CameraThirdPerson>().setKinematic(true);
			}
			CameraHelper.UpdateTriggersCamera(false);
			this._finishRotate = false;
			this._canThrow = false;
			component.transform.rotation = Quaternion.Euler(eulerAngles);
			this._defaultScale = component.transform.localScale;
			component.transform.localScale = Vector3.zero;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 2.25f, -1);
			component.GetInputController().GetJoystickController().DisableGlideButton();
			component.GetInputController().GetJoystickController().DisableJumpButton();
			if (UserState.Instance.CurrentDragonID == 1 && component.PowerUpDragonController.HasPowerUpAttack())
			{
				component.GetInputController().GetJoystickController().DisableAttackButton();
			}
		}
	}

	// Token: 0x06005E55 RID: 24149 RVA: 0x001B172C File Offset: 0x001AF92C
	private void ThrowParticle()
	{
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 2.25f, -1);
		gameObject.transform.parent = this.ObjectToRotate.transform.FindChild("pivotMortar");
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.forward = this.ObjectToRotate.transform.up;
		gameObject.transform.localScale *= 2f;
	}

	// Token: 0x06005E56 RID: 24150 RVA: 0x001B17DC File Offset: 0x001AF9DC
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
		Vector3 up = this._objectToRotate.up;
		dragon.GetGamePlayController().ThrowCannon(up, this.force, this.ElasticityCurve, this.multiplyElasticity, this.velocity, this.gravity);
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
		yield return new WaitForSeconds(this.TimeActivateInputs);
		this._rotate = Cannon.PhaseMovement.Retrocess;
		this.activateCannon = true;
		this._canThrow = true;
		yield break;
	}

	// Token: 0x06005E57 RID: 24151 RVA: 0x001B17F8 File Offset: 0x001AF9F8
	private IEnumerator rotateCannon()
	{
		yield return new WaitForSeconds(0.5f);
		this._rotate = Cannon.PhaseMovement.Throw;
		Vector3 forwardCannon = this.EndRotation.transform.up;
		Vector3 forwardCamera = Camera.main.transform.forward;
		float angle = Vector2.Angle(new Vector2(forwardCannon.x, forwardCannon.z), new Vector2(forwardCamera.x, forwardCamera.z));
		int signCross = (Vector3.Cross(forwardCannon, forwardCamera).y >= 0f) ? -1 : 1;
		this._angleRotation = angle * (float)signCross;
		yield break;
	}

	// Token: 0x06005E58 RID: 24152 RVA: 0x001B1814 File Offset: 0x001AFA14
	private void applyCanon()
	{
		base.StartCoroutine(this.throwDragon());
	}

	// Token: 0x06005E59 RID: 24153 RVA: 0x001B1824 File Offset: 0x001AFA24
	private void OnDrawGizmos()
	{
		if (this.DrawTrajectory)
		{
			if (this.notMoveTrajectory)
			{
				this._forward = this.EndRotation.transform.up;
			}
			Vector3 a = base.transform.position;
			Vector3 from = base.transform.position;
			Vector3 a2 = this.force * this._forward;
			int num = 0;
			Vector3 b = a2 * this.multiplyElasticity;
			bool flag = this.force >= 0f && this.force <= 1000000f;
			bool flag2 = this.ElasticityCurve >= 0f && this.ElasticityCurve <= 10000f;
			bool flag3 = this.velocity >= 0f && this.velocity <= 100000f;
			bool flag4 = this.gravity >= -10f && this.gravity <= -0.5f;
			bool flag5 = flag && flag2 && flag4 && flag3;
			if (flag5)
			{
				while (a.y > base.transform.position.y - 0.01f)
				{
					a2 = Vector3.Lerp(a2, b, this.ElasticityCurve);
					a2.y += this.gravity * Time.fixedDeltaTime;
					Vector3 vector = a + a2 * this.velocity * Time.fixedDeltaTime;
					if (num % 5 == 0 || vector.y <= base.transform.position.y - 0.01f)
					{
						Gizmos.DrawLine(from, vector);
						from = vector;
					}
					a = vector;
					num++;
				}
			}
		}
	}

	// Token: 0x04004EC1 RID: 20161
	private const float kLerpElasticity = 2.8f;

	// Token: 0x04004EC2 RID: 20162
	private const float kRotateXAxis = -22f;

	// Token: 0x04004EC3 RID: 20163
	private const float kTimeMaxRotateReturn = 3f;

	// Token: 0x04004EC4 RID: 20164
	private const float kRelativeError = 0.5f;

	// Token: 0x04004EC5 RID: 20165
	public float force = 9f;

	// Token: 0x04004EC6 RID: 20166
	public float TimeActivateInputs;

	// Token: 0x04004EC7 RID: 20167
	public float TimeLookAtAfterShoot = 1f;

	// Token: 0x04004EC8 RID: 20168
	public float TimeBeforeThrow;

	// Token: 0x04004EC9 RID: 20169
	public GameObject ObjectToRotate;

	// Token: 0x04004ECA RID: 20170
	public bool DrawTrajectory;

	// Token: 0x04004ECB RID: 20171
	public float ElasticityCurve = 0.01f;

	// Token: 0x04004ECC RID: 20172
	public float velocity = 7f;

	// Token: 0x04004ECD RID: 20173
	public float gravity = -16f;

	// Token: 0x04004ECE RID: 20174
	public bool CinematicMode;

	// Token: 0x04004ECF RID: 20175
	[HideInInspector]
	public float multiplyElasticity = 0.01f;

	// Token: 0x04004ED0 RID: 20176
	public GameObject EndRotation;

	// Token: 0x04004ED1 RID: 20177
	private float _startRotationAngleX = 22f;

	// Token: 0x04004ED2 RID: 20178
	public bool notMoveTrajectory = true;

	// Token: 0x04004ED3 RID: 20179
	private ProxyPlayer DCC;

	// Token: 0x04004ED4 RID: 20180
	private bool activateCannon;

	// Token: 0x04004ED5 RID: 20181
	private Quaternion _startRotation;

	// Token: 0x04004ED6 RID: 20182
	private Cannon.PhaseMovement _rotate;

	// Token: 0x04004ED7 RID: 20183
	private float _deltaRotate;

	// Token: 0x04004ED8 RID: 20184
	private float _angleRotation;

	// Token: 0x04004ED9 RID: 20185
	private bool _finishRotate;

	// Token: 0x04004EDA RID: 20186
	private Quaternion _startRotationC;

	// Token: 0x04004EDB RID: 20187
	private Quaternion _endRotation;

	// Token: 0x04004EDC RID: 20188
	private Quaternion _startRotationBase;

	// Token: 0x04004EDD RID: 20189
	private Transform baseMesh;

	// Token: 0x04004EDE RID: 20190
	private Transform _endRotationBase;

	// Token: 0x04004EDF RID: 20191
	private Transform _objectToRotate;

	// Token: 0x04004EE0 RID: 20192
	private Transform _dummyCamera;

	// Token: 0x04004EE1 RID: 20193
	private Vector3 _forward;

	// Token: 0x04004EE2 RID: 20194
	private Vector3 _defaultScale;

	// Token: 0x04004EE3 RID: 20195
	private bool _canThrow = true;

	// Token: 0x04004EE4 RID: 20196
	private bool _canRotateCamera = true;

	// Token: 0x02000C46 RID: 3142
	private enum PhaseMovement
	{
		// Token: 0x04004EE6 RID: 20198
		None,
		// Token: 0x04004EE7 RID: 20199
		Throw,
		// Token: 0x04004EE8 RID: 20200
		Retrocess,
		// Token: 0x04004EE9 RID: 20201
		InAir
	}
}
