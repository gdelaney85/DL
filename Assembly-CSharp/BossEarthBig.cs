using System;
using System.Collections;
using UnityEngine;

// Token: 0x020009AA RID: 2474
public class BossEarthBig : MonoBehaviour
{
	// Token: 0x0600486A RID: 18538 RVA: 0x0013F74C File Offset: 0x0013D94C
	private void Awake()
	{
		this._particleFollow = (UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("admiracion", ResourcesFolderPathHelper.ENEMY_PARTICLES))) as GameObject);
		this._particleFollow.transform.parent = base.transform;
		this._particleFollow.transform.localPosition = Vector3.zero + Vector3.up * 3f;
		this._particleFollow.SetActive(false);
	}

	// Token: 0x0600486B RID: 18539 RVA: 0x0013F7C8 File Offset: 0x0013D9C8
	private void Start()
	{
		this._charController = base.GetComponent<CharacterController>();
		this._tailHitbox = base.transform.FindChild("TailHitbox").GetComponent<AttackHitbox>();
		this._tailHitbox._enemy = base.gameObject;
		this._currentDest = this.RoamCenter.position;
		this._quiet = false;
	}

	// Token: 0x0600486C RID: 18540 RVA: 0x0013F828 File Offset: 0x0013DA28
	private void Update()
	{
		if (!this._quiet && !this._dead)
		{
			if (this._following)
			{
				this.checkFollowPlayer();
				if (!this._following)
				{
					base.GetComponent<Animator>().SetFloat("Speed", 1f);
					base.GetComponent<Animator>().SetTrigger("Alert");
					this.GetSurprised();
				}
			}
			if (!this._following)
			{
				this.checkFollowPlayer();
				if (this._following)
				{
					base.GetComponent<Animator>().SetTrigger("Alert");
					base.GetComponent<Animator>().SetFloat("Speed", 10f);
					this.GetSurprised();
					this._particleFollow.SetActive(true);
				}
			}
			this.checkFollowPlayer();
			if (!this._following)
			{
				this.goNextRoamPoint();
				float num = Vector2.Distance(new Vector2(base.transform.position.x, base.transform.position.z), new Vector2(this._currentDest.x, this._currentDest.z));
				if (num < 0.35f)
				{
					base.StartCoroutine(this.changeRoamDest());
				}
			}
			else
			{
				this.followPlayer();
			}
		}
		this.UpdateCharacterAnimation();
		this._charController.Move(Vector3.down);
	}

	// Token: 0x0600486D RID: 18541 RVA: 0x0013F984 File Offset: 0x0013DB84
	private void GetSurprised()
	{
		this._surprised = true;
		base.StartCoroutine(this.NotSurprised(0.72f));
	}

	// Token: 0x0600486E RID: 18542 RVA: 0x0013F9A0 File Offset: 0x0013DBA0
	private IEnumerator NotSurprised(float surpriseTime)
	{
		yield return new WaitForSeconds(surpriseTime);
		this._surprised = false;
		this._particleFollow.SetActive(false);
		yield break;
	}

	// Token: 0x0600486F RID: 18543 RVA: 0x0013F9CC File Offset: 0x0013DBCC
	private IEnumerator NotAttacking(float attackTime)
	{
		yield return new WaitForSeconds(attackTime);
		this._attacking = false;
		this._particleFollow.SetActive(false);
		yield break;
	}

	// Token: 0x06004870 RID: 18544 RVA: 0x0013F9F8 File Offset: 0x0013DBF8
	private void checkFollowPlayer()
	{
		if (this.findPlayer())
		{
			Vector3 vector = this._player.GetDragon().transform.position - base.transform.position;
			float num = Vector3.Distance(Vector3.zero, vector);
			float num2 = Vector3.Angle(base.transform.forward, vector);
			if (num < 2f || (num < 10f && num2 < 60f))
			{
				this._following = true;
			}
			else
			{
				this._following = false;
			}
		}
	}

	// Token: 0x06004871 RID: 18545 RVA: 0x0013FA88 File Offset: 0x0013DC88
	private void followPlayer()
	{
		if (this._surprised || this._attacking)
		{
			return;
		}
		float num = Vector3.Distance(base.transform.position, this._player.GetDragon().transform.position);
		if (num < 2f)
		{
			this.AttackTail();
		}
		else
		{
			Vector3 a = this._player.GetDragon().transform.position - base.transform.position;
			a.y = 0f;
			a.Normalize();
			this._movementVector = a * 3f * Time.deltaTime;
			this._charController.Move(this._movementVector);
		}
	}

	// Token: 0x06004872 RID: 18546 RVA: 0x0013FB50 File Offset: 0x0013DD50
	private bool findPlayer()
	{
		if (this._player != null)
		{
			GameObject exists = GameObject.FindGameObjectWithTag("Player");
			if (exists)
			{
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(GameObject.FindGameObjectWithTag("Player").GetComponent<DragonCharacterController>());
				this._player = proxyPlayer;
			}
		}
		return this._player != null;
	}

	// Token: 0x06004873 RID: 18547 RVA: 0x0013FBAC File Offset: 0x0013DDAC
	private void goNextRoamPoint()
	{
		if (this._surprised)
		{
			return;
		}
		Vector3 a = this._currentDest - base.transform.position;
		a.Normalize();
		this._movementVector = a * 1f * Time.deltaTime;
		this._charController.Move(this._movementVector);
	}

	// Token: 0x06004874 RID: 18548 RVA: 0x0013FC10 File Offset: 0x0013DE10
	public void OnHitByJumpOver(Collider other)
	{
		if (!this._dead && other.gameObject.tag == "Player")
		{
			this._hitPoints--;
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitEnemy(null);
			if (this._hitPoints > 0)
			{
				base.GetComponent<Animator>().SetTrigger("Hurt");
			}
			else
			{
				this._dead = true;
				base.GetComponent<Animator>().SetTrigger("Death");
				base.StartCoroutine(this.deathTrigger());
			}
		}
	}

	// Token: 0x06004875 RID: 18549 RVA: 0x0013FCA8 File Offset: 0x0013DEA8
	private IEnumerator deathTrigger()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position, Quaternion.identity, -1);
		yield return new WaitForSeconds(2f);
		CreatureBlink eyes = base.GetComponent<CreatureBlink>();
		if (eyes)
		{
			eyes.OpenEyes = false;
			UnityEngine.Object.Destroy(eyes);
		}
		for (int i = 0; i < this.RewardCoins; i++)
		{
			GameObject coin = CherryPrefab.Spawn(base.transform.position + Vector3.up / 3f, false, null, null);
			ChestItemThrowPhysics citp = coin.gameObject.AddComponent<ChestItemThrowPhysics>();
			citp.TimeBeforeSpawning = (float)i * 0.1f;
			citp.RewardRadius = 3f;
		}
		yield break;
	}

	// Token: 0x06004876 RID: 18550 RVA: 0x0013FCC4 File Offset: 0x0013DEC4
	private void UpdateCharacterAnimation()
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		Vector2 movementVector = new Vector2(this._movementVector.x, this._movementVector.z);
		base.transform.rotation = Quaternion.Euler(eulerAngles.x, Mathf.Lerp(eulerAngles.y, this.GetDesiredYRotation(movementVector), 2.5f * movementVector.magnitude), eulerAngles.z);
	}

	// Token: 0x06004877 RID: 18551 RVA: 0x0013FD40 File Offset: 0x0013DF40
	private float GetDesiredYRotation(Vector2 movementVector)
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		if (movementVector != Vector2.zero)
		{
			float num = Mathf.Atan2(movementVector.x, movementVector.y) * 57.29578f;
			if (eulerAngles.y - num > 180f)
			{
				num += 360f;
			}
			if (num - eulerAngles.y > 180f)
			{
				eulerAngles.y += 360f;
			}
			return num;
		}
		return eulerAngles.y;
	}

	// Token: 0x06004878 RID: 18552 RVA: 0x0013FDD8 File Offset: 0x0013DFD8
	private IEnumerator changeRoamDest()
	{
		this._quiet = true;
		base.GetComponent<Animator>().SetFloat("Speed", 0f);
		yield return new WaitForSeconds(UnityEngine.Random.Range(2f, 5f));
		float randAngle = UnityEngine.Random.Range(0f, 6.2831855f);
		float randomDistance = UnityEngine.Random.Range(0f, this.RoamRadius);
		this._currentDest.x = Mathf.Cos(randAngle) * randomDistance;
		this._currentDest.z = Mathf.Sin(randAngle) * randomDistance;
		this._quiet = false;
		base.GetComponent<Animator>().SetFloat("Speed", 1f);
		yield break;
	}

	// Token: 0x06004879 RID: 18553 RVA: 0x0013FDF4 File Offset: 0x0013DFF4
	private void AttackTail()
	{
		base.GetComponent<Animator>().SetTrigger("Attack");
		this._attacking = true;
		base.StartCoroutine(this.NotAttacking(2f));
		base.StartCoroutine(this.AttackTailHitboxHandler());
	}

	// Token: 0x0600487A RID: 18554 RVA: 0x0013FE38 File Offset: 0x0013E038
	private IEnumerator AttackTailHitboxHandler()
	{
		yield return new WaitForSeconds(0.7f);
		this._tailHitbox.gameObject.SetActive(true);
		yield return new WaitForSeconds(0.4f);
		this._tailHitbox.gameObject.SetActive(false);
		yield break;
	}

	// Token: 0x0600487B RID: 18555 RVA: 0x0013FE54 File Offset: 0x0013E054
	private void OnDrawGizmos()
	{
		if (this.RoamCenter)
		{
			Gizmos.DrawWireSphere(this.RoamCenter.position, this.RoamRadius);
		}
	}

	// Token: 0x04003886 RID: 14470
	private const float kThresholdDistance = 0.35f;

	// Token: 0x04003887 RID: 14471
	private const float roamSpeed = 1f;

	// Token: 0x04003888 RID: 14472
	private const float followSpeed = 3f;

	// Token: 0x04003889 RID: 14473
	private const float kRotationSmooth = 2.5f;

	// Token: 0x0400388A RID: 14474
	private const float VisionDistance = 10f;

	// Token: 0x0400388B RID: 14475
	private const float SenseDistance = 2f;

	// Token: 0x0400388C RID: 14476
	private const float kAttackTreshold = 2f;

	// Token: 0x0400388D RID: 14477
	public ProxyPlayer _player;

	// Token: 0x0400388E RID: 14478
	public Transform RoamCenter;

	// Token: 0x0400388F RID: 14479
	public float RoamRadius = 5f;

	// Token: 0x04003890 RID: 14480
	public int RewardCoins = 50;

	// Token: 0x04003891 RID: 14481
	private CharacterController _charController;

	// Token: 0x04003892 RID: 14482
	private Vector3 _currentDest;

	// Token: 0x04003893 RID: 14483
	private Vector3 _movementVector = Vector3.zero;

	// Token: 0x04003894 RID: 14484
	private bool _quiet = true;

	// Token: 0x04003895 RID: 14485
	private bool _dead;

	// Token: 0x04003896 RID: 14486
	private bool _following;

	// Token: 0x04003897 RID: 14487
	private bool _surprised;

	// Token: 0x04003898 RID: 14488
	private bool _attacking;

	// Token: 0x04003899 RID: 14489
	private GameObject _particleFollow;

	// Token: 0x0400389A RID: 14490
	private int _hitPoints = 5;

	// Token: 0x0400389B RID: 14491
	private AttackHitbox _tailHitbox;
}
