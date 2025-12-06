using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000975 RID: 2421
public class AngryWalkerExplosion : AngryWalkerBehavior
{
	// Token: 0x060046D8 RID: 18136 RVA: 0x001369EC File Offset: 0x00134BEC
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		base.StartCoroutine(this.OnStartToMove());
		this._anim = this._behaviorController.enVisual.GetComponent<Animator>();
		MasterAudio.PlaySoundAndForget("GPEnemyKamikazeAlert", 1f, null, 0f, null);
		this.PatcilesEffect.gameObject.SetActive(true);
	}

	// Token: 0x060046D9 RID: 18137 RVA: 0x00136A54 File Offset: 0x00134C54
	private IEnumerator OnStartToMove()
	{
		yield return new WaitForSeconds(1f);
		this.startToMove = true;
		yield break;
	}

	// Token: 0x060046DA RID: 18138 RVA: 0x00136A70 File Offset: 0x00134C70
	private void FixedUpdate()
	{
		Vector3 movement = this._movement;
		this._timeCounter += Time.deltaTime;
		Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		vector.Normalize();
		float num = Vector3.Angle(movement, vector);
		if (num > this.MaxRotation)
		{
			this._movement = Vector3.Lerp(movement.normalized, vector, this.MaxRotation / num).normalized * base.CurrentSpeed();
		}
		else
		{
			this._movement = vector * base.CurrentSpeed();
		}
		if ((!this._anim || !this._anim.GetBool("Die")) && this.startToMove)
		{
			base.GetComponent<Rigidbody>().MovePosition(base.GetComponent<Rigidbody>().position + this._movement * Time.fixedDeltaTime * this._baseEnemy.GetSpeedModifierFactor());
		}
		if (PhysicsHelper.HaveTurnAround(base.transform, this._behaviorController.CanFall, 0.5f) && base.transform.up.y > 0f)
		{
			base.transform.Rotate(Vector3.up * 180f);
			this._movement = -this._movement;
		}
	}

	// Token: 0x040036E3 RID: 14051
	public GameObject PatcilesEffect;

	// Token: 0x040036E4 RID: 14052
	private bool startToMove;

	// Token: 0x040036E5 RID: 14053
	private Animator _anim;
}
