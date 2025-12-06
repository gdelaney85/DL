using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C47 RID: 3143
public class Cannon2D : MonoBehaviour
{
	// Token: 0x06005E5B RID: 24155 RVA: 0x001B1A58 File Offset: 0x001AFC58
	private void Start()
	{
		this._forward = this.EndRotation.transform.up;
		this._endRotationBase = this.EndRotation.transform;
		this.baseMesh = base.transform.FindChild("RotateBase");
		this._startRotationBase = this.baseMesh.rotation;
		this._startRotationC = base.transform.FindChild("ObjectToRotate").rotation;
		this._endRotation = this.EndRotation.transform.rotation;
	}

	// Token: 0x06005E5C RID: 24156 RVA: 0x001B1AE4 File Offset: 0x001AFCE4
	private void Update()
	{
		if (this._rotate == Cannon2D.PhaseMovement.Throw)
		{
			this._deltaRotate += Time.deltaTime;
			if (this._deltaRotate > this.TimeBeforeThrow + 0.1f)
			{
				this._deltaRotate = 0f;
				this._rotate = Cannon2D.PhaseMovement.None;
				this.applyCanon();
			}
			else
			{
				Transform transform = base.transform.FindChild("ObjectToRotate");
				transform.rotation = Quaternion.Lerp(this._startRotationC, this._endRotation, this._deltaRotate / this.TimeBeforeThrow);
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
		else if (this._rotate == Cannon2D.PhaseMovement.Retrocess)
		{
			this._deltaRotate += Time.deltaTime;
			if (this._deltaRotate > this.TimeBeforeThrow + 0.1f)
			{
				this._deltaRotate = 0f;
				this._rotate = Cannon2D.PhaseMovement.None;
				Transform transform2 = base.transform.FindChild("ObjectToRotate");
				transform2.rotation = this._startRotation;
			}
			else
			{
				Transform transform3 = base.transform.FindChild("ObjectToRotate");
				transform3.rotation = Quaternion.Lerp(this._startRotationC, this._endRotation, 1f - this._deltaRotate / this.TimeBeforeThrow);
				this.baseMesh.rotation = Quaternion.Lerp(this._startRotationBase, this._endRotationBase.rotation, 1f - this._deltaRotate / this.TimeBeforeThrow);
				Vector3 eulerAngles2 = this.baseMesh.rotation.eulerAngles;
				eulerAngles2.x = 0f;
				eulerAngles2.z = 0f;
				this.baseMesh.rotation = Quaternion.Euler(eulerAngles2);
			}
		}
	}

	// Token: 0x06005E5D RID: 24157 RVA: 0x001B1D14 File Offset: 0x001AFF14
	private void RotateCamera()
	{
		Vector3 up = this.EndRotation.transform.up;
		Vector3 forward = Camera.main.transform.forward;
		float num = Vector2.Angle(new Vector2(up.x, up.z), new Vector2(forward.x, forward.z));
		if (IGameController.IGCInstance.Is2DLevel)
		{
			this._finishRotate = true;
		}
		else if (num > 0.5f)
		{
			Camera.main.transform.RotateAround(this.DCC.GetDragon().transform.position, Vector3.up, this._angleRotation * Time.deltaTime / this.TimeBeforeThrow);
		}
		else
		{
			Camera.main.transform.RotateAround(this.DCC.GetDragon().transform.position, Vector3.up, num * Time.deltaTime / this.TimeBeforeThrow);
			this._finishRotate = true;
		}
	}

	// Token: 0x06005E5E RID: 24158 RVA: 0x001B1E14 File Offset: 0x001B0014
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
				dragon.DragonMovementController.Apply2DMovementInDepth = true;
				dragon.GetInputController().IgnoreInput = false;
				dragon.GetInputController().IgnoreJump = false;
				dragon.GetInputController().GetJoystickController().EnableGlideButton();
				dragon.GetInputController().GetJoystickController().EnableJumpButton();
				if (UserState.Instance.CurrentDragonID == 1 && dragon.PowerUpDragonController.HasPowerUpAttack())
				{
					dragon.GetInputController().GetJoystickController().EnableAttackButton();
				}
				UIController.Instance.HideBlockScreen();
				dragon.GetGamePlayController().DisableForce();
				if (GameController.instance.Is2DLevel && !(dragon.transform.forward == Vector3.right) && !(dragon.transform.forward == Vector3.left))
				{
					dragon.transform.forward = Vector3.right;
				}
				this.DCC = null;
				this.activateCannon = false;
			}
		}
	}

	// Token: 0x06005E5F RID: 24159 RVA: 0x001B1F74 File Offset: 0x001B0174
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._canThrow)
		{
			UIController.Instance.ShowBlockScreen(false);
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			this.DCC = IGameController.IGCInstance.GetProxyPlayer(component);
			component.GetComponent<DragonCollisionController>().IsInmune = true;
			base.StartCoroutine(this.rotateCannon());
			component.GetInputController().IgnoreInput = true;
			Vector3 eulerAngles = base.transform.rotation.eulerAngles;
			eulerAngles.x = 0f;
			this._deltaRotate = 0f;
			Transform transform = base.transform.FindChild("ObjectToRotate");
			this._startRotation = transform.rotation;
			if (Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled)
			{
				Camera.main.GetComponent<CameraThirdPerson>().setKinematic(true);
			}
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

	// Token: 0x06005E60 RID: 24160 RVA: 0x001B2128 File Offset: 0x001B0328
	private void ThrowParticle()
	{
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 2.25f, -1);
		gameObject.transform.parent = this.ObjectToRotate.transform.FindChild("pivotMortar");
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.forward = this.ObjectToRotate.transform.up;
		gameObject.transform.localScale *= 2f;
	}

	// Token: 0x06005E61 RID: 24161 RVA: 0x001B21D8 File Offset: 0x001B03D8
	private IEnumerator throwDragon()
	{
		DragonCharacterController dragon = this.DCC.GetDragon();
		float elasticity = Camera.main.GetComponent<CameraOrientativeTrigger>().GetElasticity();
		Camera.main.GetComponent<CameraOrientativeTrigger>().SetElasticity(0f);
		this.ThrowParticle();
		dragon.transform.position = base.transform.FindChild("ObjectToRotate").position;
		dragon.GetInputController().IgnoreInput = false;
		dragon.GetInputController().IgnoreJump = true;
		Vector3 up = base.transform.FindChild("ObjectToRotate").up;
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
		this._rotate = Cannon2D.PhaseMovement.Retrocess;
		this.activateCannon = true;
		this._canThrow = true;
		yield break;
	}

	// Token: 0x06005E62 RID: 24162 RVA: 0x001B21F4 File Offset: 0x001B03F4
	private IEnumerator rotateCannon()
	{
		yield return new WaitForSeconds(0.5f);
		this._rotate = Cannon2D.PhaseMovement.Throw;
		Vector3 forwardCannon = this.EndRotation.transform.up;
		Vector3 forwardCamera = Camera.main.transform.forward;
		float angle = Vector2.Angle(new Vector2(forwardCannon.x, forwardCannon.z), new Vector2(forwardCamera.x, forwardCamera.z));
		int signCross = (Vector3.Cross(forwardCannon, forwardCamera).y >= 0f) ? -1 : 1;
		this._angleRotation = angle * (float)signCross;
		yield break;
	}

	// Token: 0x06005E63 RID: 24163 RVA: 0x001B2210 File Offset: 0x001B0410
	private void applyCanon()
	{
		base.StartCoroutine(this.throwDragon());
	}

	// Token: 0x06005E64 RID: 24164 RVA: 0x001B2220 File Offset: 0x001B0420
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

	// Token: 0x04004EEA RID: 20202
	private const float kRelativeError = 0.5f;

	// Token: 0x04004EEB RID: 20203
	public float force = 9f;

	// Token: 0x04004EEC RID: 20204
	public float TimeActivateInputs;

	// Token: 0x04004EED RID: 20205
	public float TimeBeforeThrow;

	// Token: 0x04004EEE RID: 20206
	public GameObject ObjectToRotate;

	// Token: 0x04004EEF RID: 20207
	public bool DrawTrajectory;

	// Token: 0x04004EF0 RID: 20208
	public float ElasticityCurve = 0.01f;

	// Token: 0x04004EF1 RID: 20209
	public float velocity = 7f;

	// Token: 0x04004EF2 RID: 20210
	public float gravity = -16f;

	// Token: 0x04004EF3 RID: 20211
	[HideInInspector]
	public float multiplyElasticity = 0.01f;

	// Token: 0x04004EF4 RID: 20212
	public GameObject EndRotation;

	// Token: 0x04004EF5 RID: 20213
	public bool notMoveTrajectory = true;

	// Token: 0x04004EF6 RID: 20214
	private ProxyPlayer DCC;

	// Token: 0x04004EF7 RID: 20215
	private bool activateCannon;

	// Token: 0x04004EF8 RID: 20216
	private Quaternion _startRotation;

	// Token: 0x04004EF9 RID: 20217
	private Cannon2D.PhaseMovement _rotate;

	// Token: 0x04004EFA RID: 20218
	private float _deltaRotate;

	// Token: 0x04004EFB RID: 20219
	private float _angleRotation;

	// Token: 0x04004EFC RID: 20220
	private bool _finishRotate;

	// Token: 0x04004EFD RID: 20221
	private Quaternion _startRotationC;

	// Token: 0x04004EFE RID: 20222
	private Quaternion _endRotation;

	// Token: 0x04004EFF RID: 20223
	private Quaternion _startRotationBase;

	// Token: 0x04004F00 RID: 20224
	private Transform baseMesh;

	// Token: 0x04004F01 RID: 20225
	private Transform _endRotationBase;

	// Token: 0x04004F02 RID: 20226
	private Vector3 _forward;

	// Token: 0x04004F03 RID: 20227
	private Vector3 _defaultScale;

	// Token: 0x04004F04 RID: 20228
	private bool _canThrow = true;

	// Token: 0x02000C48 RID: 3144
	private enum PhaseMovement
	{
		// Token: 0x04004F06 RID: 20230
		None,
		// Token: 0x04004F07 RID: 20231
		Throw,
		// Token: 0x04004F08 RID: 20232
		Retrocess
	}
}
