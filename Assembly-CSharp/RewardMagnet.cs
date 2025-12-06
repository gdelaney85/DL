using System;
using UnityEngine;

// Token: 0x02000C84 RID: 3204
public class RewardMagnet : MonoBehaviour
{
	// Token: 0x06005F86 RID: 24454 RVA: 0x001B9B10 File Offset: 0x001B7D10
	private void Start()
	{
		Shadow shadow = base.gameObject.AddComponent<Shadow>();
		shadow.Scale = 0.5f;
		shadow.HaveToUpdateFloor = true;
		shadow.AttachToParent = true;
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.COIN, base.transform.position, -1);
		this._startPosition = base.transform.position;
		this._localScale = base.transform.localScale;
	}

	// Token: 0x06005F87 RID: 24455 RVA: 0x001B9B7C File Offset: 0x001B7D7C
	private void UpdateWaiting()
	{
		this._time += Time.deltaTime;
		if (this._time > 0.5f)
		{
			this._time = 0f;
			this._phase = RewardMagnet.PhaseMovement.BOUNCING_DOWN;
			this._startPosition = base.transform.position;
		}
	}

	// Token: 0x06005F88 RID: 24456 RVA: 0x001B9BD0 File Offset: 0x001B7DD0
	private void UpdateBouncingDown()
	{
		this._time += Time.deltaTime;
		if (this._time > 0.25f)
		{
			this._time = 0f;
			this._phase = RewardMagnet.PhaseMovement.BOUNCING_UP;
			this._startPosition = base.transform.position;
		}
		else
		{
			Vector3 position = Vector3.Lerp(this._startPosition, this._startPosition + Vector3.up * -0.25f, this._time / 0.25f * (this._time / 0.25f));
			base.transform.position = position;
			this._accelerationRotation += Time.deltaTime;
			base.transform.Rotate(Vector3.up * Mathf.Min(this._accelerationRotation * this._accelerationRotation * this._accelerationRotation, 1f) * 3600f * Time.deltaTime);
		}
	}

	// Token: 0x06005F89 RID: 24457 RVA: 0x001B9CCC File Offset: 0x001B7ECC
	private void UpdateBouncingUp()
	{
		this._time += Time.deltaTime;
		if (this._time > 0.25f)
		{
			this._time = 0f;
			this._phase = RewardMagnet.PhaseMovement.GO_TARGET;
			this._startPosition = base.transform.position;
		}
		else
		{
			Vector3 position = Vector3.Lerp(this._startPosition, this._startPosition + Vector3.up * 1f, this._time / 0.25f * (this._time / 0.25f));
			base.transform.position = position;
			this._accelerationRotation += Time.deltaTime;
			base.transform.Rotate(Vector3.up * Mathf.Min(this._accelerationRotation * this._accelerationRotation * this._accelerationRotation, 1f) * 3600f * Time.deltaTime);
		}
	}

	// Token: 0x06005F8A RID: 24458 RVA: 0x001B9DC8 File Offset: 0x001B7FC8
	private void UpdateGoTarget()
	{
		Vector3 b = Mathf.Sin(3.1415927f * this._time / 0.5f) * Vector3.up * 2f;
		Vector3 a = Vector3.Lerp(this._startPosition, IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position, this._time / 0.5f);
		base.transform.position = a + b;
		base.transform.localScale = Vector3.Lerp(this._localScale, Vector3.zero, this._time / 0.5f * (this._time / 0.5f));
		this._accelerationRotation += Time.deltaTime;
		base.transform.Rotate(Vector3.up * Mathf.Min(this._accelerationRotation * this._accelerationRotation * this._accelerationRotation, 1f) * 3600f * Time.deltaTime);
		if (this._time < 0.5f)
		{
			this._time += Time.deltaTime;
		}
		else
		{
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_giftbox_take"), base.transform.position, Quaternion.identity), 3f);
			this._phase = RewardMagnet.PhaseMovement.END;
			if (this.CallbackEnd != null)
			{
				this.CallbackEnd();
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06005F8B RID: 24459 RVA: 0x001B9F4C File Offset: 0x001B814C
	private void UpdateState()
	{
		switch (this._phase)
		{
		case RewardMagnet.PhaseMovement.WAIT:
			this.UpdateWaiting();
			break;
		case RewardMagnet.PhaseMovement.BOUNCING_DOWN:
			this.UpdateBouncingDown();
			break;
		case RewardMagnet.PhaseMovement.BOUNCING_UP:
			this.UpdateBouncingUp();
			break;
		case RewardMagnet.PhaseMovement.GO_TARGET:
			this.UpdateGoTarget();
			break;
		}
	}

	// Token: 0x06005F8C RID: 24460 RVA: 0x001B9FB0 File Offset: 0x001B81B0
	private void Update()
	{
		if (this._phase == RewardMagnet.PhaseMovement.END)
		{
			return;
		}
		this.UpdateState();
	}

	// Token: 0x04005073 RID: 20595
	private const float kTimeMoveToPlayer = 0.5f;

	// Token: 0x04005074 RID: 20596
	private const float kTimeWaiting = 0.5f;

	// Token: 0x04005075 RID: 20597
	private const float kTimeBouncingDown = 0.25f;

	// Token: 0x04005076 RID: 20598
	private const float kTimeBouncingUp = 0.25f;

	// Token: 0x04005077 RID: 20599
	private const float kOffsetParabole = 2f;

	// Token: 0x04005078 RID: 20600
	private const float kOffsetBouncingDown = -0.25f;

	// Token: 0x04005079 RID: 20601
	private const float kOffsetBouncingUp = 1f;

	// Token: 0x0400507A RID: 20602
	private const float kVelocityRotation = 3600f;

	// Token: 0x0400507B RID: 20603
	private const float kMaxAccelRotation = 1f;

	// Token: 0x0400507C RID: 20604
	private float _time;

	// Token: 0x0400507D RID: 20605
	private RewardMagnet.PhaseMovement _phase;

	// Token: 0x0400507E RID: 20606
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x0400507F RID: 20607
	private Vector3 _localScale = Vector3.zero;

	// Token: 0x04005080 RID: 20608
	private float _accelerationRotation;

	// Token: 0x04005081 RID: 20609
	public Action CallbackEnd;

	// Token: 0x02000C85 RID: 3205
	private enum PhaseMovement
	{
		// Token: 0x04005083 RID: 20611
		WAIT,
		// Token: 0x04005084 RID: 20612
		BOUNCING_DOWN,
		// Token: 0x04005085 RID: 20613
		BOUNCING_UP,
		// Token: 0x04005086 RID: 20614
		GO_TARGET,
		// Token: 0x04005087 RID: 20615
		END
	}
}
