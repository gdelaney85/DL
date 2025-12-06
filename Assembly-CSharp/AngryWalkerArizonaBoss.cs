using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000971 RID: 2417
public class AngryWalkerArizonaBoss : EnemyBehavior
{
	// Token: 0x060046BE RID: 18110 RVA: 0x00135A14 File Offset: 0x00133C14
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._timeCounter = 0f;
		MasterAudio.PlaySoundAndForget("GPEnemyAlert", 1f, null, 0f, null);
		this._movement = Vector3.zero;
		this.ChangeCoreoState(AngryWalkerArizonaBoss.Coreography.JUMP);
		this._startScale = this._baseEnemy.EnemyVisual.transform.localScale;
		this._twisters = new List<GameObject>();
		this._basePos = base.transform.position;
		GUIMain.Instance.ActivateBoss(this._baseEnemy, "ic-enemy-walkerbattleship");
	}

	// Token: 0x060046BF RID: 18111 RVA: 0x00135AB0 File Offset: 0x00133CB0
	public override Vector3 GetFrameOrientation()
	{
		return this._player.GetDragon().transform.position - base.transform.position;
	}

	// Token: 0x060046C0 RID: 18112 RVA: 0x00135AE4 File Offset: 0x00133CE4
	private void FixedUpdate()
	{
		switch (this._coreo)
		{
		case AngryWalkerArizonaBoss.Coreography.JUMP:
			this.UpdateJump();
			break;
		case AngryWalkerArizonaBoss.Coreography.BOMBS:
			this.UpdateBombs();
			break;
		case AngryWalkerArizonaBoss.Coreography.TWISTERS:
			this.UpdateTwisters();
			break;
		}
	}

	// Token: 0x060046C1 RID: 18113 RVA: 0x00135B30 File Offset: 0x00133D30
	private void UpdateJump()
	{
		this._timeCounter += Time.deltaTime;
		if (this._preparingJump)
		{
			Vector3 startScale = this._startScale;
			startScale.y = Mathf.Lerp(this._startScale.y, this._startScale.y / 2f, this._timeCounter / this.JumpPreparation);
			this._baseEnemy.EnemyVisual.transform.localScale = startScale;
			if (this._timeCounter > this.JumpPreparation)
			{
				this._timeCounter = 0f;
				this._preparingJump = false;
				this._baseEnemy.EnemyVisual.transform.localScale = this._startScale;
				MasterAudio.PlaySoundAndForget("GPBossJump", 1f, null, 0f, null);
			}
		}
		else
		{
			Vector3 basePos = this._basePos;
			float num;
			if (this._timeCounter < this.JumpDuration / 2f)
			{
				float f = this._timeCounter / (this.JumpDuration / 2f);
				num = Mathf.Lerp(0f, 1f, Mathf.Pow(f, 0.33333334f));
			}
			else
			{
				float num2 = (this._timeCounter - this.JumpDuration / 2f) / (this.JumpDuration / 2f);
				num = Mathf.Lerp(1f, 0f, num2 * num2 * num2);
			}
			basePos.y += num * this.JumpHeight;
			base.GetComponent<Rigidbody>().MovePosition(basePos);
			if (this._timeCounter > this.JumpDuration)
			{
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle log smash"), base.transform.position + Vector3.up * 0.1f, base.transform.rotation), 2f);
				this.ChangeCoreoState(AngryWalkerArizonaBoss.Coreography.BOMBS);
				MasterAudio.PlaySoundAndForget("GPBossStomp", 1f, null, 0f, null);
			}
		}
	}

	// Token: 0x060046C2 RID: 18114 RVA: 0x00135D3C File Offset: 0x00133F3C
	private void UpdateBombs()
	{
		this._timeCounter += Time.deltaTime;
		if (this._timeCounter >= this.TimeBTWBombs)
		{
			if (this._bombCoutner < this.Bombs)
			{
				this.SpawnBomb();
				this._bombCoutner++;
				this._timeCounter = 0f;
			}
			else if (this._timeCounter > this.TimeBTWBombs + this.TimeBeforeTwisters)
			{
				this.ChangeCoreoState(AngryWalkerArizonaBoss.Coreography.TWISTERS);
			}
		}
	}

	// Token: 0x060046C3 RID: 18115 RVA: 0x00135DC0 File Offset: 0x00133FC0
	private void UpdateTwisters()
	{
		this._timeCounter += Time.deltaTime;
		if (this._twisters.Count < this.Twisters)
		{
			MasterAudio.PlaySoundAndForget("GPElementTwister", 1f, null, 0f, null);
			for (int i = this._twisters.Count; i < this.Twisters; i++)
			{
				this.SpawnTwister();
			}
		}
		for (int j = 0; j < this._twisters.Count; j++)
		{
			float num = 360f / (float)this._twisters.Count * (float)j;
			num += this._timeCounter * this.TwistersAngularSpeed;
			Vector3 position = base.transform.position;
			position.x += Mathf.Sin(num * 0.017453292f) * this.TwistersRadius;
			position.z += Mathf.Cos(num * 0.017453292f) * this.TwistersRadius;
			this._twisters[j].transform.position = position;
			Vector3 localScale = this._twisters[j].transform.localScale;
			if (this._timeCounter < this.TwistersTime / 2f)
			{
				localScale.y = Mathf.Lerp(0f, 1f, this._timeCounter / 2f);
			}
			else
			{
				localScale.y = Mathf.Lerp(0f, 1f, (this.TwistersTime - this._timeCounter) / 2f);
			}
			this._twisters[j].transform.localScale = localScale;
		}
		if (this._timeCounter >= this.TwistersTime)
		{
			for (int k = 0; k < this._twisters.Count; k++)
			{
				UnityEngine.Object.Destroy(this._twisters[k]);
			}
			this._twisters.Clear();
			this.ChangeCoreoState(AngryWalkerArizonaBoss.Coreography.JUMP);
		}
	}

	// Token: 0x060046C4 RID: 18116 RVA: 0x00135FD0 File Offset: 0x001341D0
	private void ChangeCoreoState(AngryWalkerArizonaBoss.Coreography coreo)
	{
		this._coreo = coreo;
		this._timeCounter = 0f;
		this._bombCoutner = 0;
	}

	// Token: 0x060046C5 RID: 18117 RVA: 0x00135FEC File Offset: 0x001341EC
	private void SpawnBomb()
	{
		MasterAudio.PlaySoundAndForget("GPElementWallCannon", 1f, null, 0f, null);
		Vector3 position = this._player.GetDragon().transform.position + this._player.GetDragon().transform.forward * this._player.GetDragon().DragonMovementController.GetMovementVector().magnitude * this._player.GetDragon().DragonMovementController.GetMovementSpeed();
		position.y = base.transform.position.y + 20f;
		position.x += UnityEngine.Random.Range(-this.BombRadius, this.BombRadius);
		position.z += UnityEngine.Random.Range(-this.BombRadius, this.BombRadius);
		GameObject gameObject = UnityEngine.Object.Instantiate(this.BombPrefab, position, Quaternion.LookRotation(Vector3.down)) as GameObject;
		gameObject.SetActive(true);
	}

	// Token: 0x060046C6 RID: 18118 RVA: 0x00136108 File Offset: 0x00134308
	private void SpawnTwister()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.TwisterPrefab);
		gameObject.SetActive(true);
		this._twisters.Add(gameObject);
	}

	// Token: 0x060046C7 RID: 18119 RVA: 0x00136134 File Offset: 0x00134334
	private void OnDestroy()
	{
		if (this._twisters != null)
		{
			for (int i = 0; i < this._twisters.Count; i++)
			{
				UnityEngine.Object.Destroy(this._twisters[i]);
			}
		}
	}

	// Token: 0x060046C8 RID: 18120 RVA: 0x0013617C File Offset: 0x0013437C
	public override void TakesDamage(int damage)
	{
		if (this._coreo == AngryWalkerArizonaBoss.Coreography.TWISTERS)
		{
			this._timeCounter = Mathf.Max(this._timeCounter, this.TwistersTime - 2f);
		}
		DragonCharacterController dragon = this._player.GetDragon();
		Vector3 repelDir = dragon.transform.position - base.transform.position;
		repelDir.y = 0f;
		repelDir = repelDir.normalized * 40f;
		dragon.DragonMovementController.AddRepelDirection(repelDir);
		dragon.DragonMovementController.SetYSpeed(1f);
		if (this._baseEnemy.GetLifePercent() <= 0.25f)
		{
			this.Twisters = 2;
			this.TwistersTime = 6f;
			this.Bombs = 12;
			this.TimeBTWBombs = 0.5f;
			this.BombRadius = 0.5f;
		}
		else if (this._baseEnemy.GetLifePercent() <= 0.5f)
		{
			this.Twisters = 3;
			this.TwistersTime = 7f;
			this.Bombs = 9;
			this.TimeBTWBombs = 0.75f;
			this.BombRadius = 1.5f;
		}
		else if (this._baseEnemy.GetLifePercent() <= 0.75f)
		{
			this.Twisters = 4;
			this.TwistersTime = 8f;
			this.Bombs = 6;
			this.TimeBTWBombs = 1f;
			this.BombRadius = 2.5f;
		}
	}

	// Token: 0x040036BC RID: 14012
	public float JumpPreparation = 1f;

	// Token: 0x040036BD RID: 14013
	public float JumpDuration = 1f;

	// Token: 0x040036BE RID: 14014
	public float JumpHeight = 2f;

	// Token: 0x040036BF RID: 14015
	public int Bombs = 10;

	// Token: 0x040036C0 RID: 14016
	public float BombRadius = 3f;

	// Token: 0x040036C1 RID: 14017
	public float TimeBTWBombs = 0.5f;

	// Token: 0x040036C2 RID: 14018
	public float TimeBeforeTwisters = 3f;

	// Token: 0x040036C3 RID: 14019
	public float TwistersRadius = 3f;

	// Token: 0x040036C4 RID: 14020
	public float TwistersTime = 10f;

	// Token: 0x040036C5 RID: 14021
	public int Twisters = 4;

	// Token: 0x040036C6 RID: 14022
	public float TwistersAngularSpeed = 60f;

	// Token: 0x040036C7 RID: 14023
	public GameObject BombPrefab;

	// Token: 0x040036C8 RID: 14024
	public GameObject TwisterPrefab;

	// Token: 0x040036C9 RID: 14025
	private AngryWalkerArizonaBoss.Coreography _coreo;

	// Token: 0x040036CA RID: 14026
	private Vector3 _basePos;

	// Token: 0x040036CB RID: 14027
	private bool _preparingJump = true;

	// Token: 0x040036CC RID: 14028
	private float _timeCounter;

	// Token: 0x040036CD RID: 14029
	private int _bombCoutner;

	// Token: 0x040036CE RID: 14030
	private Vector3 _startScale;

	// Token: 0x040036CF RID: 14031
	private GameObject _dustParticles;

	// Token: 0x040036D0 RID: 14032
	private List<GameObject> _twisters;

	// Token: 0x02000972 RID: 2418
	private enum Coreography
	{
		// Token: 0x040036D2 RID: 14034
		JUMP,
		// Token: 0x040036D3 RID: 14035
		BOMBS,
		// Token: 0x040036D4 RID: 14036
		TWISTERS
	}
}
