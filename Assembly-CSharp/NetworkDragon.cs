using System;
using Photon;
using UnityEngine;

// Token: 0x02000C01 RID: 3073
public class NetworkDragon : Photon.MonoBehaviour
{
	// Token: 0x06005C15 RID: 23573 RVA: 0x001A2DF4 File Offset: 0x001A0FF4
	private void Start()
	{
		this._correctPlayerPos = base.transform.position;
		this._correctPlayerRot = base.transform.rotation;
		this._animator = base.GetComponentInChildren<Animator>();
		this._photonView = base.GetComponent<PhotonView>();
		this._dragon = base.GetComponent<DragonCharacterController>();
	}

	// Token: 0x06005C16 RID: 23574 RVA: 0x001A2E48 File Offset: 0x001A1048
	private void FixedUpdate()
	{
		if (!this._photonView.isMine)
		{
			this._updateLerpFraction = this._updateLerpFraction * 1f + Time.deltaTime * 3.5f;
			base.transform.position = Vector3.Lerp(base.transform.position, this._correctPlayerPos, this._updateLerpFraction);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, this._correctPlayerRot, Time.deltaTime * 5f);
		}
	}

	// Token: 0x06005C17 RID: 23575 RVA: 0x001A2ED8 File Offset: 0x001A10D8
	public void setTriggerAnimation(NetworkDragon.TypeTriggerAnimation type)
	{
		this._typeTriggerAnimation = type;
	}

	// Token: 0x06005C18 RID: 23576 RVA: 0x001A2EE4 File Offset: 0x001A10E4
	private void checkTriggerAnimation(PhotonStream stream)
	{
		switch ((int)stream.ReceiveNext())
		{
		case 1:
			this._animator.SetTrigger("DoubleJump");
			break;
		case 2:
			this._animator.SetTrigger("Jump");
			break;
		case 3:
			this._animator.SetTrigger("Hit");
			break;
		}
	}

	// Token: 0x06005C19 RID: 23577 RVA: 0x001A2F58 File Offset: 0x001A1158
	[PunRPC]
	private void Attack()
	{
		base.GetComponent<PowerUpsDragonController>().Attack();
	}

	// Token: 0x06005C1A RID: 23578 RVA: 0x001A2F68 File Offset: 0x001A1168
	[PunRPC]
	private void UseBooster(int networkBoosterType)
	{
		NetworkPowerUp networkPowerUp = new NetworkPowerUp((NetworkBoosterType)networkBoosterType);
		if (IGameController.IGCInstance != null)
		{
			networkPowerUp.UsePowerUp(IGameController.IGCInstance.GetProxyPlayer(this._dragon));
		}
	}

	// Token: 0x06005C1B RID: 23579 RVA: 0x001A2FA4 File Offset: 0x001A11A4
	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			stream.SendNext(base.transform.position);
			stream.SendNext(base.transform.rotation);
			if (this._dragon)
			{
				stream.SendNext(this._dragon.DragonMovementController.GetAnimatorSpeedParams());
				stream.SendNext(this._dragon.IsGrounded);
				stream.SendNext(this._dragon.DragonMovementController.IsFlying());
				stream.SendNext(this._typeTriggerAnimation);
				if (this._typeTriggerAnimation != NetworkDragon.TypeTriggerAnimation.None)
				{
					this._typeTriggerAnimation = NetworkDragon.TypeTriggerAnimation.None;
				}
			}
		}
		else
		{
			this._updateLerpFraction = 0.1f;
			this._correctPlayerPos = (Vector3)stream.ReceiveNext();
			this._correctPlayerRot = (Quaternion)stream.ReceiveNext();
			if (this._animator)
			{
				Vector3 vector = (Vector3)stream.ReceiveNext();
				this._animator.SetFloat("Speed", vector.x);
				this._animator.SetFloat("SpeedVertical", vector.y);
				this._animator.speed = vector.z;
				this._animator.SetBool("Grounded", (bool)stream.ReceiveNext());
				this._animator.SetBool("Fly", (bool)stream.ReceiveNext());
				this.checkTriggerAnimation(stream);
			}
		}
	}

	// Token: 0x04004CB6 RID: 19638
	private const float StartFraction = 0.1f;

	// Token: 0x04004CB7 RID: 19639
	private const float FractionMultiplier = 1f;

	// Token: 0x04004CB8 RID: 19640
	private const float TimeMultiplier = 3.5f;

	// Token: 0x04004CB9 RID: 19641
	private float _updateLerpFraction;

	// Token: 0x04004CBA RID: 19642
	private Vector3 _correctPlayerPos;

	// Token: 0x04004CBB RID: 19643
	private Quaternion _correctPlayerRot;

	// Token: 0x04004CBC RID: 19644
	private PhotonView _photonView;

	// Token: 0x04004CBD RID: 19645
	private Animator _animator;

	// Token: 0x04004CBE RID: 19646
	private NetworkDragon.TypeTriggerAnimation _typeTriggerAnimation;

	// Token: 0x04004CBF RID: 19647
	private DragonCharacterController _dragon;

	// Token: 0x02000C02 RID: 3074
	public enum TypeTriggerAnimation
	{
		// Token: 0x04004CC1 RID: 19649
		None,
		// Token: 0x04004CC2 RID: 19650
		DoubleJump,
		// Token: 0x04004CC3 RID: 19651
		Jump,
		// Token: 0x04004CC4 RID: 19652
		Hit
	}
}
