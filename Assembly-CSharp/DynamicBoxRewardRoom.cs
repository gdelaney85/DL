using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000B7D RID: 2941
public class DynamicBoxRewardRoom : Box
{
	// Token: 0x060058D4 RID: 22740 RVA: 0x00193848 File Offset: 0x00191A48
	private void Start()
	{
		this.IdBox = Box.TypeBox.Dynamic;
		if (this.HasMagnet)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("BoxMagnetZone", ResourcesFolderPathHelper.BOXES)), base.transform.parent.position, base.transform.parent.rotation) as GameObject;
			gameObject.transform.parent = base.transform.parent;
			gameObject.transform.position -= Vector3.up * 2f;
		}
	}

	// Token: 0x060058D5 RID: 22741 RVA: 0x001938E4 File Offset: 0x00191AE4
	public void InitAnimation(int id)
	{
		base.StartCoroutine(this.OnInitAnimation(id));
	}

	// Token: 0x060058D6 RID: 22742 RVA: 0x001938F4 File Offset: 0x00191AF4
	private IEnumerator OnInitAnimation(int id)
	{
		yield return new WaitForSeconds((float)id * 0.2f);
		yield break;
	}

	// Token: 0x060058D7 RID: 22743 RVA: 0x00193918 File Offset: 0x00191B18
	protected override void OnHit()
	{
		if (this._destroyed)
		{
			return;
		}
		base.OnHit();
		base.Init();
		if (this._targetHit != null && base.transform.up.y < 0f)
		{
			this._targetHit.GetDragon().GetComponent<DragonCharacterController>().DragonMovementController.JumpInstant(this._targetHit.GetDragon().GetComponent<DragonCharacterController>().DragonMovementController.kJumpSpeedInstant);
		}
		base.StartCoroutine(this.OnDestroyBox());
		base.StartCoroutine(this.OnSpawn());
	}

	// Token: 0x060058D8 RID: 22744 RVA: 0x001939B4 File Offset: 0x00191BB4
	private IEnumerator OnSpawn()
	{
		yield return new WaitForSeconds(this.timeRebount / 2f);
		GameRoomRewardController.instance.BreakBox(base.transform.position);
		yield break;
	}

	// Token: 0x060058D9 RID: 22745 RVA: 0x001939D0 File Offset: 0x00191BD0
	protected virtual IEnumerator OnDestroyBox()
	{
		yield return new WaitForSeconds(this.timeRebount);
		EventDelegate.Execute(this.OnBoxHit);
		MasterAudio.PlaySoundAndForget("GPElementBoxBreak", 1f, null, 0f, null);
		MasterAudio.PlaySoundAndForget("EFSmoke", 1f, null, 0f, null);
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle giftbox break"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_giftbox_appears"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 2f);
		UnityEngine.Object.Destroy(base.transform.parent.gameObject);
		yield break;
	}

	// Token: 0x060058DA RID: 22746 RVA: 0x001939EC File Offset: 0x00191BEC
	public override void InstantlyDestroy()
	{
		base.InstantlyDestroy();
		MasterAudio.PlaySoundAndForget("GPElementBoxBreak", 1f, null, 0f, null);
		MasterAudio.PlaySoundAndForget("EFSmoke", 1f, null, 0f, null);
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle giftbox break"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_giftbox_appears"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 2f);
		UnityEngine.Object.Destroy(base.transform.parent.gameObject);
	}

	// Token: 0x060058DB RID: 22747 RVA: 0x00193AB8 File Offset: 0x00191CB8
	private void FixedUpdate()
	{
		base.UpdatePhysicMovement();
	}

	// Token: 0x060058DC RID: 22748 RVA: 0x00193AC0 File Offset: 0x00191CC0
	private void OnTriggerEnter(Collider other)
	{
		if (!this._hit && other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (component.DragonMovementController.GetYSpeed() > 0f)
			{
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
				this._targetHit = proxyPlayer;
				this.OnHit();
			}
		}
	}

	// Token: 0x060058DD RID: 22749 RVA: 0x00193B20 File Offset: 0x00191D20
	public override void OnHitPlayer(bool isPhysicAttack = true)
	{
		this._targetHit = IGameController.IGCInstance.PlayerControllerProxyRef;
		this.OnHit();
	}

	// Token: 0x060058DE RID: 22750 RVA: 0x00193B38 File Offset: 0x00191D38
	protected override void OnFinishActionMovementBox()
	{
		this._targetHit = null;
	}

	// Token: 0x060058DF RID: 22751 RVA: 0x00193B44 File Offset: 0x00191D44
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") && base.transform.up.y > 0f)
		{
			other.GetComponent<DragonCharacterController>().DragonMovementController.ImpactForceHeight(0f, true);
		}
	}

	// Token: 0x04004A03 RID: 18947
	public bool HasMagnet = true;

	// Token: 0x04004A04 RID: 18948
	public Animator animator;

	// Token: 0x04004A05 RID: 18949
	private ProxyPlayer _targetHit;

	// Token: 0x04004A06 RID: 18950
	private ResourceData _resourceData;
}
