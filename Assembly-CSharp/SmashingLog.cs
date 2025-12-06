using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000B89 RID: 2953
public class SmashingLog : DamageObject
{
	// Token: 0x06005920 RID: 22816 RVA: 0x00195428 File Offset: 0x00193628
	public override void Start()
	{
		base.Start();
		this._myCollider = base.GetComponent<Collider>();
		this.DownPos = base.transform.position;
		this.UpPos = base.transform.position + Vector3.up * this.Height;
		this.InitStartPos();
	}

	// Token: 0x06005921 RID: 22817 RVA: 0x00195484 File Offset: 0x00193684
	private void OnEnable()
	{
		this.InitStartPos();
		if (!this.ActivationZoneTrigger && !NetworkGameController.instance)
		{
			base.StartCoroutine(this.WaitAndStart());
		}
	}

	// Token: 0x06005922 RID: 22818 RVA: 0x001954C4 File Offset: 0x001936C4
	private void OnDisable()
	{
		base.StopAllCoroutines();
	}

	// Token: 0x06005923 RID: 22819 RVA: 0x001954CC File Offset: 0x001936CC
	private void InitStartPos()
	{
		this.ChangeState(this.StartingState);
		if (this._state == SmashingLog.SmashingLogState.StateUp || this._state == SmashingLog.SmashingLogState.StateShaking || this._state == SmashingLog.SmashingLogState.StateMovingDown)
		{
			base.GetComponent<Rigidbody>().MovePosition(this.UpPos);
		}
		else
		{
			base.GetComponent<Rigidbody>().MovePosition(this.DownPos);
		}
		this._timeCounter = 0f;
	}

	// Token: 0x06005924 RID: 22820 RVA: 0x0019553C File Offset: 0x0019373C
	private void Update()
	{
		this.CheckTriggerOrCollision();
		if (!this._started && this.ActivationZoneTrigger != null && this.ActivationZoneTrigger.IsPlayerInside)
		{
			base.StartCoroutine(this.WaitAndStart());
		}
		if (!this._started && NetworkGameController.instance && !this._networkStarted && NetworkGameController.instance.LevelStarted)
		{
			base.StartCoroutine(this.WaitAndStart());
		}
		if (this._started && this.ShadowScale)
		{
			if (!this._shadow)
			{
				this._shadow = base.GetComponent<Shadow>().MyShadow;
				if (this._shadow)
				{
					this._shadowInitialScale = this._shadow.transform.localScale;
				}
			}
			if (this._shadow)
			{
				float num = Mathf.InverseLerp(this.UpPos.y, this.DownPos.y, base.GetComponent<Rigidbody>().position.y);
				this._shadow.transform.localScale = this._shadowInitialScale * (0.5f + num / 2f);
			}
		}
	}

	// Token: 0x06005925 RID: 22821 RVA: 0x00195690 File Offset: 0x00193890
	private void FixedUpdate()
	{
		if (this._started)
		{
			this._timeCounter += Time.deltaTime;
			if (this._state == SmashingLog.SmashingLogState.StateUp && this._timeCounter >= this.TimeUp)
			{
				this.ChangeState(SmashingLog.SmashingLogState.StateShaking);
			}
			else if (this._state == SmashingLog.SmashingLogState.StateShaking)
			{
				if (!this._shaking)
				{
					iTween.ShakePosition(this.LogMesh, iTween.Hash(new object[]
					{
						"amount",
						Vector3.one * 0.1f,
						"time",
						(double)this.ShakeTime - 0.05
					}));
					this._shaking = true;
				}
				if (this._timeCounter > this.ShakeTime)
				{
					this.ChangeState(SmashingLog.SmashingLogState.StateMovingDown);
					this._shaking = false;
				}
			}
			else if (this._state == SmashingLog.SmashingLogState.StateMovingDown)
			{
				if (this.AccelerateMovementDown)
				{
					float t = Mathf.Pow(this._timeCounter / this.TimeTransitionDown, 3f);
					base.GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(this.UpPos, this.DownPos, t));
				}
				else
				{
					base.GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(this.UpPos, this.DownPos, this._timeCounter / this.TimeTransitionDown));
				}
				if (this._timeCounter >= this.TimeTransitionDown)
				{
					MasterAudio.PlaySound3DAtVector3AndForget("GPElementWoodPillar", base.transform.position, 1f, null, 0f, null);
					if (this.SpawnParticles)
					{
						UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle log smash"), base.transform.position + Vector3.up * 0.1f, base.transform.rotation), 2f);
					}
					this.ChangeState(SmashingLog.SmashingLogState.StateDown);
				}
			}
			else if (this._state == SmashingLog.SmashingLogState.StateDown && this._timeCounter >= this.TimeDown)
			{
				this.ChangeState(SmashingLog.SmashingLogState.StateMovingUp);
			}
			else if (this._state == SmashingLog.SmashingLogState.StateMovingUp)
			{
				base.GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(this.DownPos, this.UpPos, this._timeCounter / this.TimeTransitionUp));
				if (this._timeCounter >= this.TimeTransitionUp)
				{
					this.ChangeState(SmashingLog.SmashingLogState.StateUp);
				}
			}
		}
	}

	// Token: 0x06005926 RID: 22822 RVA: 0x00195900 File Offset: 0x00193B00
	private void ChangeState(SmashingLog.SmashingLogState state)
	{
		if (this._state != SmashingLog.SmashingLogState.StateShaking && this.LogMesh != null)
		{
			this.LogMesh.transform.localPosition = Vector3.zero;
		}
		if (this.ActivationZoneTrigger != null && !this.ActivationZoneTrigger.IsPlayerInside && state == this.StartingState)
		{
			this._state = state;
			this._timeCounter = 0f;
			this._started = false;
			return;
		}
		this._state = state;
		this._timeCounter = 0f;
	}

	// Token: 0x06005927 RID: 22823 RVA: 0x00195998 File Offset: 0x00193B98
	private IEnumerator WaitAndStart()
	{
		yield return new WaitForSeconds(this.Delay);
		this._started = true;
		yield break;
	}

	// Token: 0x06005928 RID: 22824 RVA: 0x001959B4 File Offset: 0x00193BB4
	private void CheckTriggerOrCollision()
	{
		if (this._started)
		{
			if (this._state == SmashingLog.SmashingLogState.StateMovingDown)
			{
				this._myCollider.isTrigger = true;
			}
			else if (this._dragonsInside.Count == 0)
			{
				this._myCollider.isTrigger = false;
			}
		}
	}

	// Token: 0x06005929 RID: 22825 RVA: 0x00195A08 File Offset: 0x00193C08
	private void CheckHitPlayer(DragonCharacterController dcc)
	{
		if (this._state == SmashingLog.SmashingLogState.StateMovingDown || this._state == SmashingLog.SmashingLogState.StateDown)
		{
			dcc.DragonCollisionController.HitByTrap(base.transform.position, this.AttackPower, "SmashingLog", false, null);
		}
	}

	// Token: 0x0600592A RID: 22826 RVA: 0x00195A54 File Offset: 0x00193C54
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			this._dragonsInside.Add(component);
			this.CheckHitPlayer(component);
		}
		else if (other.CompareTag("Enemy") && other.GetComponent<IEnemy>())
		{
			other.GetComponent<IEnemy>().InstantDeath();
		}
	}

	// Token: 0x0600592B RID: 22827 RVA: 0x00195ABC File Offset: 0x00193CBC
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (this._dragonsInside.Contains(component))
			{
				this._dragonsInside.Remove(component);
			}
		}
	}

	// Token: 0x0600592C RID: 22828 RVA: 0x00195B00 File Offset: 0x00193D00
	public override void OnTriggerStay(Collider other)
	{
	}

	// Token: 0x0600592D RID: 22829 RVA: 0x00195B04 File Offset: 0x00193D04
	public override bool IsSafe()
	{
		return this._state == SmashingLog.SmashingLogState.StateMovingUp || this._state == SmashingLog.SmashingLogState.StateUp;
	}

	// Token: 0x04004A6D RID: 19053
	public SmashingLog.SmashingLogState StartingState;

	// Token: 0x04004A6E RID: 19054
	public GameObject LogMesh;

	// Token: 0x04004A6F RID: 19055
	public float Height = 5f;

	// Token: 0x04004A70 RID: 19056
	public float Delay;

	// Token: 0x04004A71 RID: 19057
	public float TimeUp = 2f;

	// Token: 0x04004A72 RID: 19058
	public float ShakeTime = 1f;

	// Token: 0x04004A73 RID: 19059
	public float TimeTransitionDown = 0.5f;

	// Token: 0x04004A74 RID: 19060
	public float TimeDown = 2f;

	// Token: 0x04004A75 RID: 19061
	public float TimeTransitionUp = 2f;

	// Token: 0x04004A76 RID: 19062
	public bool ShadowScale;

	// Token: 0x04004A77 RID: 19063
	public bool AccelerateMovementDown;

	// Token: 0x04004A78 RID: 19064
	public bool SpawnParticles = true;

	// Token: 0x04004A79 RID: 19065
	public PlayerTriggerZone ActivationZoneTrigger;

	// Token: 0x04004A7A RID: 19066
	private GameObject _shadow;

	// Token: 0x04004A7B RID: 19067
	private Vector3 _shadowInitialScale;

	// Token: 0x04004A7C RID: 19068
	private Collider _myCollider;

	// Token: 0x04004A7D RID: 19069
	private Vector3 DownPos;

	// Token: 0x04004A7E RID: 19070
	private Vector3 UpPos;

	// Token: 0x04004A7F RID: 19071
	private bool _shaking;

	// Token: 0x04004A80 RID: 19072
	private bool _networkStarted;

	// Token: 0x04004A81 RID: 19073
	private bool _started;

	// Token: 0x04004A82 RID: 19074
	private SmashingLog.SmashingLogState _state;

	// Token: 0x04004A83 RID: 19075
	private float _timeCounter;

	// Token: 0x04004A84 RID: 19076
	private List<DragonCharacterController> _dragonsInside = new List<DragonCharacterController>();

	// Token: 0x02000B8A RID: 2954
	public enum SmashingLogState
	{
		// Token: 0x04004A86 RID: 19078
		StateUp,
		// Token: 0x04004A87 RID: 19079
		StateShaking,
		// Token: 0x04004A88 RID: 19080
		StateMovingDown,
		// Token: 0x04004A89 RID: 19081
		StateDown,
		// Token: 0x04004A8A RID: 19082
		StateMovingUp
	}
}
