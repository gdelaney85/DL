using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000B86 RID: 2950
public class MortarShooter : BaseActionTriggered
{
	// Token: 0x0600590E RID: 22798 RVA: 0x00194D44 File Offset: 0x00192F44
	private void Start()
	{
		this._startRotation = this.Cannon.transform.rotation;
		this._endRotation = this.EndPointRotation.transform.rotation;
		if (this.ButtonActivateMortar != null)
		{
			this.ButtonActivateMortar.CallbackAction = new Action(this.PreparingShoot);
		}
		this.Ball = (Resources.Load(ResourcesFolderPathHelper.GetFullPath(this.NameObjectToShoot, ResourcesFolderPathHelper.PROJECTILES)) as GameObject);
		this.Ball.CreatePool(1);
		if (this.ObjectToMove != null)
		{
			this._startPointMovement = this.StartPoint.transform.position;
			this._endPointMovement = this.ObjectToMove.transform.position;
			if (!this.StartInInitPosition)
			{
				this.ObjectToMove.transform.position = this._startPointMovement;
			}
		}
	}

	// Token: 0x0600590F RID: 22799 RVA: 0x00194E30 File Offset: 0x00193030
	public void AddCallbackFromBoss(MoonBoss.CheckBlocksCallback callback)
	{
		this._callbackFromBoss = callback;
	}

	// Token: 0x06005910 RID: 22800 RVA: 0x00194E3C File Offset: 0x0019303C
	private void Update()
	{
		this.UpdateStates();
	}

	// Token: 0x06005911 RID: 22801 RVA: 0x00194E44 File Offset: 0x00193044
	public override bool ThrowEvent()
	{
		bool result = false;
		if (this._state == MortarShooter.STATE.ROTATING || this._state == MortarShooter.STATE.RETROCESS || this._state == MortarShooter.STATE.NONE)
		{
			this.ThrowProjectile(true);
		}
		if (this._state == MortarShooter.STATE.IDLE || this._state == MortarShooter.STATE.WAITING)
		{
			this._state = MortarShooter.STATE.THROWING;
			this._deltaTime = 0f;
			result = true;
		}
		else if (this._state == MortarShooter.STATE.ROTATING)
		{
			this.Release();
			this._deltaTime = 0f;
		}
		return result;
	}

	// Token: 0x06005912 RID: 22802 RVA: 0x00194ECC File Offset: 0x001930CC
	private void UpdateStates()
	{
		switch (this._state)
		{
		case MortarShooter.STATE.ROTATING:
			this.UpdateMovementToShoot();
			break;
		case MortarShooter.STATE.THROWING:
			this.ThrowProjectile(false);
			break;
		case MortarShooter.STATE.RETROCESS:
			this.UpdateRetrocess();
			break;
		case MortarShooter.STATE.WAITING:
			this.Waiting();
			break;
		}
	}

	// Token: 0x06005913 RID: 22803 RVA: 0x00194F34 File Offset: 0x00193134
	private void UpdateRetrocess()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this.kTimeMovementCannon)
		{
			this._deltaTime = 0f;
			this._state = MortarShooter.STATE.NONE;
			this._canShoot = true;
			this.SetPosition(this._startRotation);
		}
		else
		{
			this.LerpPosition(this._localRotation, this._startRotation, this._endPointMovement, this._startPointMovement);
		}
	}

	// Token: 0x06005914 RID: 22804 RVA: 0x00194FAC File Offset: 0x001931AC
	private void UpdateMovementToShoot()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this.kTimeMovementCannon)
		{
			this._deltaTime = 0f;
			this._canShoot = true;
			this.CheckDisableTime();
			this.SetPosition(this._endRotation);
		}
		else
		{
			this.LerpPosition(this._localRotation, this._endRotation, this._startPointMovement, this._endPointMovement);
		}
	}

	// Token: 0x06005915 RID: 22805 RVA: 0x00195024 File Offset: 0x00193224
	private void CheckDisableTime()
	{
		this._state = ((!this.DisableWithTime) ? MortarShooter.STATE.IDLE : MortarShooter.STATE.WAITING);
	}

	// Token: 0x06005916 RID: 22806 RVA: 0x00195040 File Offset: 0x00193240
	private void LerpPosition(Quaternion startRotation, Quaternion endRotation, Vector3 startPointToMovement, Vector3 endPointToMovement)
	{
		float lerpLinear = HelperEaseCurves.GetLerpLinear(this._deltaTime, this.kTimeMovementCannon);
		this.Cannon.transform.rotation = Quaternion.Slerp(startRotation, endRotation, lerpLinear);
		if (this.ObjectToMove)
		{
			this.ObjectToMove.transform.position = HelperEaseCurves.GetLerpEaseInOutElastic(startPointToMovement, endPointToMovement, this._deltaTime, this.kTimeMovementCannon);
		}
	}

	// Token: 0x06005917 RID: 22807 RVA: 0x001950AC File Offset: 0x001932AC
	private void SetInitPosition()
	{
		this._localRotation = this.Cannon.transform.rotation;
	}

	// Token: 0x06005918 RID: 22808 RVA: 0x001950C4 File Offset: 0x001932C4
	private void PreparingShoot()
	{
		if (this._state == MortarShooter.STATE.NONE)
		{
			this._state = MortarShooter.STATE.ROTATING;
			if (this.ObjectToMove != null)
			{
				MasterAudio.PlaySoundAndForget("GPERaiseCannon", 1f, null, 0f, null);
			}
			if (this._activateStateButtonCallback != null)
			{
				this._activateStateButtonCallback();
			}
			this.ButtonActivateMortar.PressButton();
			this.SetInitPosition();
		}
	}

	// Token: 0x06005919 RID: 22809 RVA: 0x0019513C File Offset: 0x0019333C
	private void Waiting()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this.TimeWaiting)
		{
			this.Release();
			this._deltaTime = 0f;
		}
	}

	// Token: 0x0600591A RID: 22810 RVA: 0x00195180 File Offset: 0x00193380
	private void SetPosition(Quaternion rotation)
	{
		this.Cannon.transform.rotation = rotation;
	}

	// Token: 0x0600591B RID: 22811 RVA: 0x00195194 File Offset: 0x00193394
	private void ThrowProjectile(bool isFake)
	{
		if (!this._canShoot)
		{
			return;
		}
		MasterAudio.PlaySoundAndForget("GPElementWallCannon", 1f, null, 0f, null);
		this._canShoot = true;
		GameObject gameObject = this.Ball.Spawn(this.PivotToShoot.transform.position);
		MortarBall component = gameObject.GetComponent<MortarBall>();
		MortarBallBoss component2 = gameObject.GetComponent<MortarBallBoss>();
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN_SHORT, this.PivotToShoot.transform.position, Quaternion.LookRotation(this.PivotToShoot.transform.up), -1);
		if (component && this.EndPointBall)
		{
			component.gameObject.SetActive(true);
			Vector3 targetPoint = this.EndPointBall.transform.position;
			if (isFake)
			{
				targetPoint = this.PivotToShoot.transform.position + 30f * this.PivotToShoot.transform.forward;
			}
			component.Init(this.TimeMovementBall, (!isFake) ? this.Height : 0f, (!isFake) ? this.BlastRadius : 0f, targetPoint, this.PivotToShoot.transform.position);
		}
		if (this._state == MortarShooter.STATE.THROWING)
		{
			if (component2)
			{
				component2.Init(this.TimeMovementBall * 0.35f, this._callbackFromBoss);
				component2.enabled = true;
			}
			this.Release();
		}
	}

	// Token: 0x0600591C RID: 22812 RVA: 0x00195324 File Offset: 0x00193524
	private void Release()
	{
		this.SetInitPosition();
		this._state = MortarShooter.STATE.RETROCESS;
		this.ButtonActivateMortar.ReleaseButton();
	}

	// Token: 0x04004A47 RID: 19015
	private const float kDistanceFake = 30f;

	// Token: 0x04004A48 RID: 19016
	private const float kInvalidShootParameter = 0f;

	// Token: 0x04004A49 RID: 19017
	private const float kFactorAnticipateBall = 0.35f;

	// Token: 0x04004A4A RID: 19018
	public float kTimeMovementCannon = 1f;

	// Token: 0x04004A4B RID: 19019
	public bool Simulate = true;

	// Token: 0x04004A4C RID: 19020
	public int NumberGizmos = 20;

	// Token: 0x04004A4D RID: 19021
	public float BlastRadius = 3f;

	// Token: 0x04004A4E RID: 19022
	public bool StartInInitPosition;

	// Token: 0x04004A4F RID: 19023
	public GameObject EndPointBall;

	// Token: 0x04004A50 RID: 19024
	public GameObject StartPoint;

	// Token: 0x04004A51 RID: 19025
	public GameObject ObjectToMove;

	// Token: 0x04004A52 RID: 19026
	public GameObject EndPointRotation;

	// Token: 0x04004A53 RID: 19027
	public GameObject Cannon;

	// Token: 0x04004A54 RID: 19028
	public GameObject PivotToShoot;

	// Token: 0x04004A55 RID: 19029
	public ButtonAction ButtonActivateMortar;

	// Token: 0x04004A56 RID: 19030
	public bool DisableWithTime;

	// Token: 0x04004A57 RID: 19031
	public float TimeWaiting = 2f;

	// Token: 0x04004A58 RID: 19032
	public string NameObjectToShoot = "MortarBall";

	// Token: 0x04004A59 RID: 19033
	public float TimeMovementBall = 3f;

	// Token: 0x04004A5A RID: 19034
	public float Height = 5f;

	// Token: 0x04004A5B RID: 19035
	private bool _canShoot = true;

	// Token: 0x04004A5C RID: 19036
	private Quaternion _startRotation = Quaternion.identity;

	// Token: 0x04004A5D RID: 19037
	private Quaternion _endRotation = Quaternion.identity;

	// Token: 0x04004A5E RID: 19038
	private Quaternion _localRotation = Quaternion.identity;

	// Token: 0x04004A5F RID: 19039
	private MortarShooter.STATE _state;

	// Token: 0x04004A60 RID: 19040
	private float _deltaTime;

	// Token: 0x04004A61 RID: 19041
	private MoonBoss.CheckBlocksCallback _callbackFromBoss;

	// Token: 0x04004A62 RID: 19042
	private Vector3 _startPointMovement = Vector3.zero;

	// Token: 0x04004A63 RID: 19043
	private Vector3 _endPointMovement = Vector3.zero;

	// Token: 0x04004A64 RID: 19044
	private GameObject Ball;

	// Token: 0x02000B87 RID: 2951
	private enum STATE
	{
		// Token: 0x04004A66 RID: 19046
		NONE,
		// Token: 0x04004A67 RID: 19047
		ROTATING,
		// Token: 0x04004A68 RID: 19048
		IDLE,
		// Token: 0x04004A69 RID: 19049
		THROWING,
		// Token: 0x04004A6A RID: 19050
		RETROCESS,
		// Token: 0x04004A6B RID: 19051
		WAITING
	}
}
