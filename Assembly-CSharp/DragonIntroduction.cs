using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009D6 RID: 2518
public class DragonIntroduction : MonoBehaviour
{
	// Token: 0x06004A6B RID: 19051 RVA: 0x0014B650 File Offset: 0x00149850
	private void Start()
	{
		this._startPosition = base.transform.position;
		this._player = GameObject.FindGameObjectWithTag("Player");
	}

	// Token: 0x06004A6C RID: 19052 RVA: 0x0014B674 File Offset: 0x00149874
	public void InstantiateExclamation()
	{
		this.ChangeState(DragonIntroduction.PhaseDragonIntro.ROTATING);
		GameObject obj = UnityEngine.Object.Instantiate(Resources.Load("Exclamation"), base.transform.position + Vector3.up * 2f, Quaternion.identity) as GameObject;
		UnityEngine.Object.Destroy(obj, 2f);
	}

	// Token: 0x06004A6D RID: 19053 RVA: 0x0014B6CC File Offset: 0x001498CC
	public void ActivateKinematic()
	{
		base.transform.position += Vector3.up * 0.25f;
		this.ChangeState(DragonIntroduction.PhaseDragonIntro.MOVE_PING_PONG);
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("CageDragon_GUI"), base.transform.position - Vector3.up * 0.25f, Quaternion.identity) as GameObject;
		gameObject.transform.SetParent(base.transform.parent);
		UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn"), base.transform.position, Quaternion.identity);
	}

	// Token: 0x06004A6E RID: 19054 RVA: 0x0014B774 File Offset: 0x00149974
	public void ChangeState(DragonIntroduction.PhaseDragonIntro phase)
	{
		this._phase = phase;
		this._delta = 0f;
		if (this._animator != null)
		{
			this._animator.SetFloat("Speed", 0f);
			this._animator.speed = 1f;
		}
		this._startPosition = base.transform.position;
	}

	// Token: 0x06004A6F RID: 19055 RVA: 0x0014B7DC File Offset: 0x001499DC
	private void UpdateRoamPosition()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= this.kTimeMovement)
		{
			this._startPosition = base.transform.position;
			this._phase = DragonIntroduction.PhaseDragonIntro.WAIT;
			this._delta = 0f;
			if (this._animator != null)
			{
				this._animator.SetFloat("Speed", 0f);
				this._animator.speed = 1f;
			}
			if (this.MakeLevelUp && !this._makeLevelUp)
			{
				this._makeLevelUp = true;
				if (this._animator != null)
				{
					this._animator.SetTrigger("LevelUp");
					this._animator.speed = 1f;
				}
			}
			if (this.DontMove)
			{
				this._dontMoveLocal = true;
			}
		}
		else
		{
			base.transform.position = Vector3.Lerp(this._startPosition, this.DummyPosition[this._indexPoint % this.DummyPosition.Count].transform.position, this._delta / this.kTimeMovement);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, this._endRotation, 0.1f);
		}
	}

	// Token: 0x06004A70 RID: 19056 RVA: 0x0014B93C File Offset: 0x00149B3C
	private void UpdatePingPong()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= 0.25f)
		{
			this._isGoUp = !this._isGoUp;
			this._delta = 0f;
			if (this._isGoUp)
			{
				this._numberJumps++;
			}
			if (this._numberJumps >= 3)
			{
				this._phase = DragonIntroduction.PhaseDragonIntro.NONE;
			}
			base.transform.position = Vector3.Lerp(this._startPosition, this._startPosition + Vector3.up, (!this._isGoUp) ? 1f : 0f);
		}
		else if (this._numberJumps < 3)
		{
			base.transform.position = Vector3.Lerp(this._startPosition, this._startPosition + Vector3.up, (!this._isGoUp) ? (1f - this._delta / 0.25f) : (this._delta / 0.25f));
		}
	}

	// Token: 0x06004A71 RID: 19057 RVA: 0x0014BA58 File Offset: 0x00149C58
	private void UpdateRotating()
	{
		this._delta += Time.deltaTime;
		Quaternion b = Quaternion.LookRotation(this._player.transform.position - base.transform.position);
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, 0.1f);
		if (this._delta >= 0.5f)
		{
			this._phase = DragonIntroduction.PhaseDragonIntro.WAIT_BEFORE_BOSS;
			this._delta = 0f;
			this._isGoUp = true;
		}
	}

	// Token: 0x06004A72 RID: 19058 RVA: 0x0014BAE8 File Offset: 0x00149CE8
	private void UpdateWait()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= this.kTimeDelay && !this._dontMoveLocal && this._animator)
		{
			this._indexPoint++;
			this._phase = DragonIntroduction.PhaseDragonIntro.MOVE;
			this._endRotation = Quaternion.LookRotation((this.DummyPosition[this._indexPoint % this.DummyPosition.Count].transform.position - base.transform.position).normalized);
			this._delta = 0f;
			this._animator.SetFloat("Speed", 5f);
			this._animator.speed *= 2f;
		}
	}

	// Token: 0x06004A73 RID: 19059 RVA: 0x0014BBCC File Offset: 0x00149DCC
	private void UpdateWaitBeforeBoss()
	{
		this._delta += Time.deltaTime;
		if (this._delta >= 0.125f)
		{
			this._isGoUp = !this._isGoUp;
			this._delta = 0f;
			if (this._isGoUp)
			{
				this._phase = DragonIntroduction.PhaseDragonIntro.NONE;
			}
			base.transform.position = Vector3.Lerp(this._startPosition, this._startPosition + Vector3.up * 0.5f, (!this._isGoUp) ? 1f : 0f);
		}
		else
		{
			base.transform.position = Vector3.Lerp(this._startPosition, this._startPosition + Vector3.up * 0.5f, (!this._isGoUp) ? (1f - this._delta / 0.125f) : (this._delta / 0.125f));
		}
	}

	// Token: 0x06004A74 RID: 19060 RVA: 0x0014BCD4 File Offset: 0x00149ED4
	private void UpdateState()
	{
		switch (this._phase)
		{
		case DragonIntroduction.PhaseDragonIntro.WAIT:
			this.UpdateWait();
			break;
		case DragonIntroduction.PhaseDragonIntro.MOVE:
			this.UpdateRoamPosition();
			break;
		case DragonIntroduction.PhaseDragonIntro.WAIT_BEFORE_BOSS:
			this.UpdateWaitBeforeBoss();
			break;
		case DragonIntroduction.PhaseDragonIntro.ROTATING:
			this.UpdateRotating();
			break;
		case DragonIntroduction.PhaseDragonIntro.MOVE_PING_PONG:
			this.UpdatePingPong();
			break;
		}
	}

	// Token: 0x06004A75 RID: 19061 RVA: 0x0014BD40 File Offset: 0x00149F40
	private void Update()
	{
		if (!this._animator)
		{
			this._animator = base.transform.GetComponentInChildren<Animator>();
		}
		this.UpdateState();
	}

	// Token: 0x04003A10 RID: 14864
	private const float kTimePingPong = 0.25f;

	// Token: 0x04003A11 RID: 14865
	private const float kTimeRotation = 0.5f;

	// Token: 0x04003A12 RID: 14866
	private const float kTimeJump = 0.25f;

	// Token: 0x04003A13 RID: 14867
	public float kTimeDelay = 0.5f;

	// Token: 0x04003A14 RID: 14868
	public float kTimeMovement = 3f;

	// Token: 0x04003A15 RID: 14869
	public List<GameObject> DummyPosition;

	// Token: 0x04003A16 RID: 14870
	public bool MakeLevelUp;

	// Token: 0x04003A17 RID: 14871
	public bool DontMove;

	// Token: 0x04003A18 RID: 14872
	private bool _makeLevelUp;

	// Token: 0x04003A19 RID: 14873
	private bool _dontMoveLocal;

	// Token: 0x04003A1A RID: 14874
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x04003A1B RID: 14875
	private int _indexPoint;

	// Token: 0x04003A1C RID: 14876
	private float _delta;

	// Token: 0x04003A1D RID: 14877
	private DragonIntroduction.PhaseDragonIntro _phase = DragonIntroduction.PhaseDragonIntro.WAIT;

	// Token: 0x04003A1E RID: 14878
	private Quaternion _endRotation = Quaternion.identity;

	// Token: 0x04003A1F RID: 14879
	private bool _isGoUp = true;

	// Token: 0x04003A20 RID: 14880
	private GameObject _player;

	// Token: 0x04003A21 RID: 14881
	private int _numberJumps;

	// Token: 0x04003A22 RID: 14882
	private Animator _animator;

	// Token: 0x020009D7 RID: 2519
	public enum PhaseDragonIntro
	{
		// Token: 0x04003A24 RID: 14884
		NONE,
		// Token: 0x04003A25 RID: 14885
		WAIT,
		// Token: 0x04003A26 RID: 14886
		MOVE,
		// Token: 0x04003A27 RID: 14887
		WAIT_BEFORE_BOSS,
		// Token: 0x04003A28 RID: 14888
		ROTATING,
		// Token: 0x04003A29 RID: 14889
		MOVE_PING_PONG
	}
}
