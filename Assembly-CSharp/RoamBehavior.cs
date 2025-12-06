using System;
using UnityEngine;

// Token: 0x0200098F RID: 2447
public class RoamBehavior : EnemyBehavior
{
	// Token: 0x14000093 RID: 147
	// (add) Token: 0x0600479A RID: 18330 RVA: 0x0013A4C0 File Offset: 0x001386C0
	// (remove) Token: 0x0600479B RID: 18331 RVA: 0x0013A4DC File Offset: 0x001386DC
	public event EventHandler<RoamRandomPos> EventNewRandomPos;

	// Token: 0x1700089A RID: 2202
	// (get) Token: 0x0600479C RID: 18332 RVA: 0x0013A4F8 File Offset: 0x001386F8
	// (set) Token: 0x0600479D RID: 18333 RVA: 0x0013A500 File Offset: 0x00138700
	public bool IsFollowing
	{
		get
		{
			return this._isFollowing;
		}
		set
		{
			this._isFollowing = value;
		}
	}

	// Token: 0x1700089B RID: 2203
	// (get) Token: 0x0600479E RID: 18334 RVA: 0x0013A50C File Offset: 0x0013870C
	// (set) Token: 0x0600479F RID: 18335 RVA: 0x0013A514 File Offset: 0x00138714
	public int CurrentRoamDest
	{
		get
		{
			return this._currentRoamDest;
		}
		set
		{
			this._currentRoamDest = value;
		}
	}

	// Token: 0x1700089C RID: 2204
	// (get) Token: 0x060047A0 RID: 18336 RVA: 0x0013A520 File Offset: 0x00138720
	// (set) Token: 0x060047A1 RID: 18337 RVA: 0x0013A528 File Offset: 0x00138728
	public BehaviourRoamState State
	{
		get
		{
			return this._state;
		}
		set
		{
			this._state = value;
		}
	}

	// Token: 0x060047A2 RID: 18338 RVA: 0x0013A534 File Offset: 0x00138734
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this.RefreshRoamLogic();
	}

	// Token: 0x060047A3 RID: 18339 RVA: 0x0013A544 File Offset: 0x00138744
	public void RefreshRoamLogic()
	{
		this._state = BehaviourRoamState.START;
		this._randomRoam = false;
		if (this.RoamPositions == null)
		{
			this.RoamPositions = new GameObject("Route").transform;
		}
		if (this.RoamPositions.childCount == 0)
		{
			this.RoamPositions = new GameObject
			{
				transform = 
				{
					position = this.RoamPositions.transform.position,
					rotation = this.RoamPositions.transform.rotation,
					parent = this.RoamPositions.transform.parent,
					name = this.RoamPositions.transform.name + "_" + base.gameObject.name
				}
			}.transform;
			this._randomRoam = true;
			if (this.RoamArround)
			{
				this.RoamArround = new GameObject
				{
					transform = 
					{
						position = this.RoamArround.transform.position
					}
				};
				this.RoamArround.transform.SetParent(this.RoamPositions.transform);
			}
			else
			{
				GameObject gameObject = new GameObject("Roam Position");
				if (base.transform.parent != null)
				{
					gameObject.transform.parent = base.transform.parent;
				}
				gameObject.transform.position = base.transform.position;
				gameObject.transform.SetParent(this.RoamPositions);
			}
		}
		if (this.RoamPositions.childCount == 1 && this.RoamArround == null)
		{
			this.RoamPositions.transform.GetChild(0).position = base.transform.position;
		}
		else if (!this.IsFlying && (this.RoamPositions == null || this.RoamPositions.childCount == 0))
		{
			return;
		}
	}

	// Token: 0x060047A4 RID: 18340 RVA: 0x0013A75C File Offset: 0x0013895C
	private void Start()
	{
		if (!this.IsFlying)
		{
			this.PlaceElementsOnFloor();
		}
	}

	// Token: 0x060047A5 RID: 18341 RVA: 0x0013A770 File Offset: 0x00138970
	private void OnEnable()
	{
		this._waiting = false;
	}

	// Token: 0x060047A6 RID: 18342 RVA: 0x0013A77C File Offset: 0x0013897C
	private void FixedUpdate()
	{
		Vector3 vector = this._baseEnemy.GetAndResetExternalMovement();
		if (base.CanMove())
		{
			this._movement = Vector3.zero;
			if (!this._waiting)
			{
				if (!this._goToFollow)
				{
					this.GetRoamPointToFollow();
				}
				if (this._goToFollow)
				{
					vector += this.GoToNextPosition();
					this._state = BehaviourRoamState.MOVING;
					this.CheckDestination();
				}
			}
			else
			{
				this._waitCounter += Time.fixedDeltaTime;
				if (this._waitCounter >= this.WaitTime)
				{
					this._waitCounter = 0f;
					this._waiting = false;
				}
				else
				{
					this._state = BehaviourRoamState.WAITING;
				}
			}
		}
		if (vector != Vector3.zero)
		{
			base.GetComponent<Rigidbody>().MovePosition(base.GetComponent<Rigidbody>().position + vector);
		}
	}

	// Token: 0x060047A7 RID: 18343 RVA: 0x0013A868 File Offset: 0x00138A68
	protected virtual Vector3 GoToNextPosition()
	{
		if (this._goToFollow)
		{
			Vector3 a = this._goToFollow.transform.position - base.transform.position;
			a.Normalize();
			this._movement = a * this.RoamSpeed;
			if (!this.IsFlying)
			{
				this._movement.y = 0f;
			}
			float d = (!(this._baseEnemy != null)) ? 1f : this._baseEnemy.GetSpeedModifierFactor();
			return this._movement * Time.deltaTime * d;
		}
		return Vector3.zero;
	}

	// Token: 0x060047A8 RID: 18344 RVA: 0x0013A920 File Offset: 0x00138B20
	protected virtual void CheckDestination()
	{
		if (Vector3.SqrMagnitude(base.transform.position - this._goToFollow.transform.position) < 0.5f)
		{
			if (this._randomRoam || this.RoamPositions.childCount == 1)
			{
				UnityEngine.Object.Destroy(this._goToFollow);
			}
			this._goToFollow = null;
			this._waiting = true;
			this._waitCounter = 0f;
		}
	}

	// Token: 0x060047A9 RID: 18345 RVA: 0x0013A99C File Offset: 0x00138B9C
	private bool IsFirstRoamNode()
	{
		return this._currentRoamDest <= 0;
	}

	// Token: 0x060047AA RID: 18346 RVA: 0x0013A9AC File Offset: 0x00138BAC
	private bool IsLastRoamNode()
	{
		return this._currentRoamDest >= this.RoamPositions.childCount;
	}

	// Token: 0x060047AB RID: 18347 RVA: 0x0013A9C4 File Offset: 0x00138BC4
	protected virtual void GetRandomNode()
	{
		if (this._goToFollow != null)
		{
			UnityEngine.Object.Destroy(this._goToFollow);
		}
		this._goToFollow = new GameObject("Roam Position");
		Vector3 position = this.RoamPositions.GetChild(0).position;
		position.x += UnityEngine.Random.Range(-this.RoamRadius, this.RoamRadius);
		if (!IGameController.IGCInstance.Is2DLevel)
		{
			position.z += UnityEngine.Random.Range(-this.RoamRadius, this.RoamRadius);
		}
		this._goToFollow.transform.position = position;
		this._goToFollow.transform.parent = this.RoamPositions.transform;
	}

	// Token: 0x060047AC RID: 18348 RVA: 0x0013AA8C File Offset: 0x00138C8C
	private void NextNodePingPong()
	{
		if (this._goUpPingPong)
		{
			this._currentRoamDest++;
		}
		else
		{
			this._currentRoamDest--;
		}
	}

	// Token: 0x060047AD RID: 18349 RVA: 0x0013AAC8 File Offset: 0x00138CC8
	private void GetRoamPointToFollow()
	{
		if (this._randomRoam || this.RoamPositions.childCount == 1)
		{
			this.GetRandomNode();
		}
		else if (this.RoamPositions.childCount > 1)
		{
			if (!this.RandomPath)
			{
				if (this.BehaviourRoamType == BehaviourRoamType.PINGPONG)
				{
					this.NextNodePingPong();
					if (this.IsLastRoamNode())
					{
						this._goUpPingPong = false;
					}
					else if (this.IsFirstRoamNode())
					{
						this._goUpPingPong = true;
					}
				}
				else
				{
					this._currentRoamDest++;
					if (this.BehaviourRoamType == BehaviourRoamType.FINISH && this.IsLastRoamNode())
					{
						this.GetRandomNode();
						return;
					}
				}
				this._goToFollow = this.RoamPositions.GetChild(this._currentRoamDest % this.RoamPositions.childCount).gameObject;
			}
			else
			{
				this._goToFollow = this.RoamPositions.GetChild(UnityEngine.Random.Range(0, this.RoamPositions.childCount)).gameObject;
			}
			if (this._baseEnemy.IsStackEnemy())
			{
				this._baseEnemy.StackableEnemy.CurrentRoamDest = this._currentRoamDest;
				this._baseEnemy.StackableEnemy.Roam_goToFollow = this._goToFollow;
			}
		}
		else
		{
			Debug.LogError("Couldn't get a ROAM path to follow");
			if (this.RoamPositions.childCount == 1)
			{
				UnityEngine.Object.Destroy(this._goToFollow);
			}
			this._goToFollow = null;
			if (this._baseEnemy.IsStackEnemy())
			{
				this._baseEnemy.StackableEnemy.Roam_goToFollow = this._goToFollow;
			}
		}
		if (this._goToFollow && this.EventNewRandomPos != null)
		{
			this.EventNewRandomPos(this, new RoamRandomPos(this._goToFollow.transform.position));
		}
	}

	// Token: 0x060047AE RID: 18350 RVA: 0x0013ACA8 File Offset: 0x00138EA8
	public void SetRoamPointToFollow(Vector3 roamPos)
	{
		this._goToFollow = new GameObject("Roam Position");
		this._goToFollow.transform.position = roamPos;
		this._waiting = false;
	}

	// Token: 0x060047AF RID: 18351 RVA: 0x0013ACE0 File Offset: 0x00138EE0
	private void PlaceElementsOnFloor()
	{
		if (this.RoamPositions == null)
		{
			return;
		}
		PrototypeHelper.PlaceElementOnFloor(base.gameObject);
		for (int i = 0; i < this.RoamPositions.childCount; i++)
		{
			PrototypeHelper.PlaceElementOnFloor(this.RoamPositions.GetChild(i).gameObject);
		}
	}

	// Token: 0x060047B0 RID: 18352 RVA: 0x0013AD3C File Offset: 0x00138F3C
	private void OnDrawGizmosSelected()
	{
	}

	// Token: 0x040037A4 RID: 14244
	public BehaviourRoamType BehaviourRoamType = BehaviourRoamType.LOOP;

	// Token: 0x040037A5 RID: 14245
	private bool _goUpPingPong = true;

	// Token: 0x040037A6 RID: 14246
	public Transform RoamPositions;

	// Token: 0x040037A7 RID: 14247
	public bool RandomPath;

	// Token: 0x040037A8 RID: 14248
	public bool IsFlying;

	// Token: 0x040037A9 RID: 14249
	public float RoamSpeed = 1.5f;

	// Token: 0x040037AA RID: 14250
	public float WaitTime = 1f;

	// Token: 0x040037AB RID: 14251
	public GameObject RoamArround;

	// Token: 0x040037AC RID: 14252
	public float RoamRadius = 3f;

	// Token: 0x040037AD RID: 14253
	public GameObject _goToFollow;

	// Token: 0x040037AE RID: 14254
	[HideInInspector]
	public bool ShowRoamRandomBehaviour = true;

	// Token: 0x040037AF RID: 14255
	private bool _waiting;

	// Token: 0x040037B0 RID: 14256
	private float _waitCounter;

	// Token: 0x040037B1 RID: 14257
	private bool _isFollowing;

	// Token: 0x040037B2 RID: 14258
	private bool _randomRoam;

	// Token: 0x040037B3 RID: 14259
	private int _currentRoamDest = -1;

	// Token: 0x040037B4 RID: 14260
	private BehaviourRoamState _state;
}
