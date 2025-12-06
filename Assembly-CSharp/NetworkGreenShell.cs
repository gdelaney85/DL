using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C0B RID: 3083
public class NetworkGreenShell : MonoBehaviour
{
	// Token: 0x06005C3A RID: 23610 RVA: 0x001A391C File Offset: 0x001A1B1C
	private void Start()
	{
		this._photonView = base.GetComponent<PhotonView>();
		this._direction = base.transform.forward;
		this._direction.y = 0f;
		this._direction.Normalize();
	}

	// Token: 0x06005C3B RID: 23611 RVA: 0x001A3964 File Offset: 0x001A1B64
	private void FixedUpdate()
	{
		if (this._photonView.isMine)
		{
			this._timeCounter += Time.fixedDeltaTime;
			if (this._timeCounter < 5f && !this._exploded)
			{
				Vector3 vector = base.transform.position;
				this._direction.y = 0f;
				this._direction.Normalize();
				vector += this._direction * 15f * Time.fixedDeltaTime;
				vector += Vector3.up * this._currentVerticalSpeed * Time.fixedDeltaTime;
				PrototypeHelper.MovementProjectile(base.transform, vector);
				this._currentVerticalSpeed += -10f * Time.fixedDeltaTime;
				this.ProjectileMesh.transform.Rotate(this.ProjectileMesh.transform.right * 20f);
			}
			else
			{
				this._photonView.RPC("Explode", PhotonTargets.All, null);
			}
		}
		else
		{
			this._updateLerpFraction = this._updateLerpFraction * 1f + Time.deltaTime * 3.5f;
			base.transform.position = Vector3.Lerp(base.transform.position, this._correctShellPos, this._updateLerpFraction);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, this._correctShellRot, Time.deltaTime * 5f);
		}
	}

	// Token: 0x06005C3C RID: 23612 RVA: 0x001A3AF4 File Offset: 0x001A1CF4
	private void OnCollisionEnter(Collision collision)
	{
		if (this._photonView.isMine)
		{
			bool flag = false;
			foreach (ContactPoint contactPoint in collision.contacts)
			{
				if (collision.collider.tag != "Player")
				{
					float num = Vector3.Angle(contactPoint.normal, Vector3.up);
					if (num < 5f)
					{
						this._currentVerticalSpeed = 3f;
						flag = true;
					}
					else
					{
						float num2 = Vector3.Angle(this._direction, -contactPoint.normal);
						if (num2 < 90f)
						{
							Vector3 vector = Vector3.Reflect(this._direction, contactPoint.normal);
							if (Vector3.Angle(contactPoint.normal, vector) < 90f)
							{
								this._direction = vector;
								this._direction.y = 0f;
								this._direction.Normalize();
								this.ProjectileMesh.transform.rotation = Quaternion.LookRotation(this._direction);
								flag = true;
							}
						}
					}
				}
			}
			if (flag)
			{
				this._bounceCount++;
				if ((float)this._bounceCount > 6f)
				{
					this._photonView.RPC("Explode", PhotonTargets.All, null);
				}
			}
		}
	}

	// Token: 0x06005C3D RID: 23613 RVA: 0x001A3C50 File Offset: 0x001A1E50
	private void OnCollisionStay(Collision collision)
	{
		foreach (ContactPoint contactPoint in collision.contacts)
		{
			if (collision.collider.tag != "Player")
			{
				float num = Vector3.Angle(contactPoint.normal, Vector3.up);
				if (num < 5f)
				{
					Debug.Log("Collision STAY UP");
					this._currentVerticalSpeed = 3f;
				}
				else
				{
					float num2 = Vector3.Angle(this._direction, -contactPoint.normal);
					if (num2 < 90f)
					{
						Vector3 vector = Vector3.Reflect(this._direction, contactPoint.normal);
						if (Vector3.Angle(contactPoint.normal, vector) < 90f)
						{
							Debug.Log("Collision STAY FORWARD");
							this._direction = vector;
							this._direction.y = 0f;
							this._direction.Normalize();
							this.ProjectileMesh.transform.rotation = Quaternion.LookRotation(this._direction);
						}
					}
				}
			}
		}
	}

	// Token: 0x06005C3E RID: 23614 RVA: 0x001A3D70 File Offset: 0x001A1F70
	private void OnTriggerEnter(Collider other)
	{
		if (this._photonView.isMine)
		{
			if (!other.isTrigger && other.tag.Contains("Player"))
			{
				DragonCharacterController component = other.GetComponent<DragonCharacterController>();
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
				if (component.GetComponent<PhotonView>().isMine)
				{
					if (!component.IsBot)
					{
						GUIMultiplayerMessages.instance.ShowBadNotification(this.tid_key);
					}
					MultiplayerGameController.instance.SlowPlayer(proxyPlayer, this.timeToStop);
					this._photonView.RPC("Explode", PhotonTargets.All, null);
				}
			}
			else if (other.GetComponent<ResetPlayer>() != null)
			{
				this._photonView.RPC("Explode", PhotonTargets.All, null);
			}
		}
	}

	// Token: 0x06005C3F RID: 23615 RVA: 0x001A3E38 File Offset: 0x001A2038
	[PunRPC]
	private void Explode()
	{
		if (!this._exploded)
		{
			this._exploded = true;
			MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position, 1f, null, 0f, null);
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_MISSILE_EXPLOSION, base.transform.position, Quaternion.LookRotation(Vector3.up), -1);
			if (this._photonView.isMine)
			{
				PhotonNetwork.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x06005C40 RID: 23616 RVA: 0x001A3EC0 File Offset: 0x001A20C0
	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			stream.SendNext(base.transform.position);
			stream.SendNext(base.transform.rotation);
		}
		else
		{
			this._updateLerpFraction = 0.1f;
			this._correctShellPos = (Vector3)stream.ReceiveNext();
			this._correctShellRot = (Quaternion)stream.ReceiveNext();
		}
	}

	// Token: 0x06005C41 RID: 23617 RVA: 0x001A3F38 File Offset: 0x001A2138
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.white;
		Gizmos.DrawLine(base.transform.position, base.transform.position + this._direction * 3f + Vector3.up * this._currentVerticalSpeed);
	}

	// Token: 0x04004CED RID: 19693
	private const float kHorizontalSpeed = 15f;

	// Token: 0x04004CEE RID: 19694
	private const float CustomGravity = -10f;

	// Token: 0x04004CEF RID: 19695
	private const float kBounceSpeedLoss = 1f;

	// Token: 0x04004CF0 RID: 19696
	private const float kVerticalSpeedUp = 3f;

	// Token: 0x04004CF1 RID: 19697
	private const float kExplodeTime = 5f;

	// Token: 0x04004CF2 RID: 19698
	private const float kMaxBounces = 6f;

	// Token: 0x04004CF3 RID: 19699
	private const float StartFraction = 0.1f;

	// Token: 0x04004CF4 RID: 19700
	private const float FractionMultiplier = 1f;

	// Token: 0x04004CF5 RID: 19701
	private const float TimeMultiplier = 3.5f;

	// Token: 0x04004CF6 RID: 19702
	public GameObject ProjectileMesh;

	// Token: 0x04004CF7 RID: 19703
	public SphereCollider Collider;

	// Token: 0x04004CF8 RID: 19704
	public SphereCollider Trigger;

	// Token: 0x04004CF9 RID: 19705
	private PhotonView _photonView;

	// Token: 0x04004CFA RID: 19706
	public Vector3 _direction;

	// Token: 0x04004CFB RID: 19707
	public float _currentVerticalSpeed = 3f;

	// Token: 0x04004CFC RID: 19708
	private float _timeCounter;

	// Token: 0x04004CFD RID: 19709
	private bool _exploded;

	// Token: 0x04004CFE RID: 19710
	private int _bounceCount;

	// Token: 0x04004CFF RID: 19711
	private float _updateLerpFraction;

	// Token: 0x04004D00 RID: 19712
	private Vector3 _correctShellPos;

	// Token: 0x04004D01 RID: 19713
	private Quaternion _correctShellRot;

	// Token: 0x04004D02 RID: 19714
	private string tid_key = "tid_struck_by_greenshell";

	// Token: 0x04004D03 RID: 19715
	private float timeToStop = 2f;

	// Token: 0x04004D04 RID: 19716
	private ProxyPlayer pP;

	// Token: 0x04004D05 RID: 19717
	private DragonCharacterController dragon;
}
