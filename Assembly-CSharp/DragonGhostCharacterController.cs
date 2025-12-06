using System;
using UnityEngine;

// Token: 0x020009BC RID: 2492
public class DragonGhostCharacterController : MonoBehaviour
{
	// Token: 0x06004945 RID: 18757 RVA: 0x001442FC File Offset: 0x001424FC
	private void Start()
	{
		this.LoadAnimator();
	}

	// Token: 0x06004946 RID: 18758 RVA: 0x00144304 File Offset: 0x00142504
	public void Init(Transform route, bool sendTracker)
	{
		this._route = route;
		this.NextPoint();
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventAppearShadowTutorialClimb);
	}

	// Token: 0x06004947 RID: 18759 RVA: 0x00144324 File Offset: 0x00142524
	private void NextPoint()
	{
		this._currentNode = this._route.GetChild(this._idNode % this._route.childCount);
		this._nextNode = this._route.GetChild((this._idNode + 1) % this._route.childCount);
		this._idNode++;
		this._maxTime = this._currentNode.GetComponent<GhostPath>().time;
		this._stateGhost = this._currentNode.GetComponent<GhostPath>().State;
		this.UpdateAnimator();
		base.transform.position = this._currentNode.position;
		base.transform.rotation = this._currentNode.rotation;
	}

	// Token: 0x06004948 RID: 18760 RVA: 0x001443E8 File Offset: 0x001425E8
	private void Update()
	{
		if (this._route == null || this._animator == null)
		{
			return;
		}
		this.UpdateTime();
		this.UpdateState();
	}

	// Token: 0x06004949 RID: 18761 RVA: 0x0014441C File Offset: 0x0014261C
	private void UpdateTime()
	{
		this._time += Time.deltaTime;
	}

	// Token: 0x0600494A RID: 18762 RVA: 0x00144430 File Offset: 0x00142630
	private void UpdateMovement()
	{
		base.transform.position = Vector3.Lerp(this._currentNode.position, this._nextNode.position, this._time / this._maxTime);
	}

	// Token: 0x0600494B RID: 18763 RVA: 0x00144470 File Offset: 0x00142670
	private void UpdateNextPoint()
	{
		if (this._time > this._maxTime)
		{
			this._time = 0f;
			this.NextPoint();
		}
	}

	// Token: 0x0600494C RID: 18764 RVA: 0x001444A0 File Offset: 0x001426A0
	private void UpdateStateWait()
	{
		this.UpdateNextPoint();
	}

	// Token: 0x0600494D RID: 18765 RVA: 0x001444A8 File Offset: 0x001426A8
	private void UpdateStateWalk()
	{
		this.UpdateNextPoint();
		this.UpdateMovement();
	}

	// Token: 0x0600494E RID: 18766 RVA: 0x001444B8 File Offset: 0x001426B8
	private void UpdateStateJump()
	{
		this.UpdateNextPoint();
		this.UpdateMovement();
	}

	// Token: 0x0600494F RID: 18767 RVA: 0x001444C8 File Offset: 0x001426C8
	private void UpdateStateClimb()
	{
		this.UpdateNextPoint();
		this.UpdateMovement();
	}

	// Token: 0x06004950 RID: 18768 RVA: 0x001444D8 File Offset: 0x001426D8
	private void UpdateStateExitClimb()
	{
		this.UpdateNextPoint();
		this.UpdateMovement();
	}

	// Token: 0x06004951 RID: 18769 RVA: 0x001444E8 File Offset: 0x001426E8
	private void UpdateStateInAir()
	{
		this.UpdateNextPoint();
		this.UpdateMovement();
	}

	// Token: 0x06004952 RID: 18770 RVA: 0x001444F8 File Offset: 0x001426F8
	private void UpdateStateEnd()
	{
		this.UpdateNextPoint();
	}

	// Token: 0x06004953 RID: 18771 RVA: 0x00144500 File Offset: 0x00142700
	private void UpdateState()
	{
		switch (this._stateGhost)
		{
		case GhostPath.StateGhost.WAIT_START:
			this.UpdateStateWait();
			break;
		case GhostPath.StateGhost.WALK:
			this.UpdateStateWalk();
			break;
		case GhostPath.StateGhost.WAIT:
			this.UpdateWait();
			break;
		case GhostPath.StateGhost.JUMP:
			this.UpdateStateJump();
			break;
		case GhostPath.StateGhost.CLIMB:
			this.UpdateStateClimb();
			break;
		case GhostPath.StateGhost.EXIT_CLIMB:
			this.UpdateStateExitClimb();
			break;
		case GhostPath.StateGhost.IN_AIR:
			this.UpdateStateInAir();
			break;
		case GhostPath.StateGhost.END:
			this.UpdateStateEnd();
			break;
		}
	}

	// Token: 0x06004954 RID: 18772 RVA: 0x00144598 File Offset: 0x00142798
	private void UpdateWait()
	{
		this.UpdateNextPoint();
	}

	// Token: 0x06004955 RID: 18773 RVA: 0x001445A0 File Offset: 0x001427A0
	private void UpdateAnimator()
	{
		switch (this._stateGhost)
		{
		case GhostPath.StateGhost.WAIT_START:
			base.transform.localScale = Vector3.one;
			this._animator.SetFloat("Speed", 0f);
			break;
		case GhostPath.StateGhost.WALK:
			this._animator.SetFloat("Speed", 4f);
			break;
		case GhostPath.StateGhost.WAIT:
			this._animator.SetFloat("Speed", 0f);
			break;
		case GhostPath.StateGhost.JUMP:
			this._animator.SetFloat("Speed", 0f);
			this._animator.SetTrigger("Jump");
			break;
		case GhostPath.StateGhost.CLIMB:
			this._animator.SetFloat("Speed", 4f);
			break;
		case GhostPath.StateGhost.EXIT_CLIMB:
			this._animator.SetFloat("Speed", 4f);
			break;
		case GhostPath.StateGhost.END:
			base.transform.localScale = Vector3.zero;
			this._animator.SetFloat("Speed", 0f);
			break;
		}
	}

	// Token: 0x06004956 RID: 18774 RVA: 0x001446CC File Offset: 0x001428CC
	private void LoadAnimator()
	{
		this._animator = base.GetComponentInChildren<Animator>();
	}

	// Token: 0x04003961 RID: 14689
	private Animator _animator;

	// Token: 0x04003962 RID: 14690
	private GhostPath.StateGhost _stateGhost;

	// Token: 0x04003963 RID: 14691
	private Transform _route;

	// Token: 0x04003964 RID: 14692
	private Transform _currentNode;

	// Token: 0x04003965 RID: 14693
	private Transform _nextNode;

	// Token: 0x04003966 RID: 14694
	private float _time;

	// Token: 0x04003967 RID: 14695
	private float _maxTime;

	// Token: 0x04003968 RID: 14696
	private int _idNode;
}
