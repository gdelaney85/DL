using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C9F RID: 3231
public class SquareMovement : MonoBehaviour
{
	// Token: 0x06005FE7 RID: 24551 RVA: 0x001BC57C File Offset: 0x001BA77C
	private void Start()
	{
		this.lastPosition = base.transform.parent.transform.position;
		this._originalDistance = base.transform.parent.transform.position;
	}

	// Token: 0x06005FE8 RID: 24552 RVA: 0x001BC5C0 File Offset: 0x001BA7C0
	private void updateTime()
	{
		if (this._deltaDelayTime < this.delay && this._deltaTime == -1f)
		{
			this._deltaDelayTime += Time.fixedDeltaTime;
		}
		else if (this._deltaDelayTime >= this.delay && this._deltaTime == -1f)
		{
			this._deltaTime = 0f;
		}
		if (this._deltaTime >= 0f)
		{
			this._deltaTime += Time.fixedDeltaTime;
		}
		if (this._deltaTime >= this.time)
		{
			this._deltaTime = -1f;
			this._deltaDelayTime = 0f;
			this._originalDistance = base.transform.parent.transform.position;
			if (this.applyParticleContact && this.signMovement < 0f)
			{
				GameObject gameObject = ResourcesEx.Load("dustBig") as GameObject;
				Transform transform = base.transform.parent.transform.FindChild("positionDust");
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(gameObject, transform.position, gameObject.transform.rotation), 3f);
			}
			this.OnRotatePlatform();
		}
	}

	// Token: 0x06005FE9 RID: 24553 RVA: 0x001BC704 File Offset: 0x001BA904
	public void setParticle(GameObject particle)
	{
		this._particle = particle;
	}

	// Token: 0x06005FEA RID: 24554 RVA: 0x001BC710 File Offset: 0x001BA910
	private void Update()
	{
		this.lastPosition = base.transform.parent.position;
	}

	// Token: 0x06005FEB RID: 24555 RVA: 0x001BC728 File Offset: 0x001BA928
	private void FixedUpdate()
	{
		if (!this.triggerEnemies)
		{
			this.updateTime();
			Vector3 localPosition = this.getLocalPosition();
			if ((double)this._deltaTime != -1.0)
			{
				base.transform.parent.transform.position += localPosition * this.offsetPosition[this._indexMovement] * Time.deltaTime * (1f / this.time);
			}
		}
		if (this.displacement && this.applyForce && base.transform.parent)
		{
			this.player.GetComponent<CharacterController>().Move((base.transform.parent.position - this.lastPosition) * Time.deltaTime * this.forceApply);
		}
		this.lastPosition = base.transform.parent.position;
	}

	// Token: 0x06005FEC RID: 24556 RVA: 0x001BC838 File Offset: 0x001BAA38
	private void OnRotatePlatform()
	{
		this._indexMovement++;
		if (this.rotation)
		{
			base.transform.parent.Rotate(Vector3.right * 180f);
		}
		else if (this._indexMovement == this.movement.Count)
		{
			this.signMovement *= -1f;
		}
		if (this._indexMovement == this.movement.Count)
		{
			this._indexMovement = 0;
		}
	}

	// Token: 0x06005FED RID: 24557 RVA: 0x001BC8C8 File Offset: 0x001BAAC8
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			if (this.lostLife && other.GetComponent<LifePlayer>().GetHP() > 0)
			{
				other.GetComponent<LifePlayer>().TakesDamage(1, "SquareMovement");
				GameObject.FindGameObjectWithTag("Lifes").GetComponent<UILabel>().text = other.GetComponent<LifePlayer>().GetHP().ToString();
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(ResourcesEx.Load("damage_player"), other.transform.position + Vector3.up, Quaternion.identity), 3f);
			}
			if (this.applyChild)
			{
				if (!this.triggerEnemies)
				{
					Transform exists = base.transform.parent.gameObject.transform.FindChild("attachPlayer");
					if (!exists)
					{
						exists = base.transform.parent.gameObject.transform;
					}
					other.transform.parent = exists;
				}
				else if (this.enemies.Count == 0)
				{
					this.player = other.gameObject;
					this.player.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
					UnityEngine.Object.Destroy(this._particle);
					Transform exists2 = base.transform.parent.gameObject.transform.FindChild("attachPlayer");
					if (!exists2)
					{
						exists2 = base.transform.parent.gameObject.transform;
					}
					other.transform.parent = exists2;
				}
			}
		}
	}

	// Token: 0x06005FEE RID: 24558 RVA: 0x001BCA60 File Offset: 0x001BAC60
	private void OnTriggerEnemies()
	{
	}

	// Token: 0x06005FEF RID: 24559 RVA: 0x001BCA64 File Offset: 0x001BAC64
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			this.displacement = true;
			this.player = other.gameObject;
		}
		if (this.triggerEnemies && this.enemies.Count == 0)
		{
			Vector3 localPosition = this.getLocalPosition();
			Vector3 a = this._originalDistance + localPosition * this.offsetPosition[this._indexMovement];
			if (Vector3.Distance(a, base.transform.parent.transform.position) < 0.5f)
			{
				this.player.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = false;
			}
			else
			{
				base.transform.parent.transform.position += localPosition * this.offsetPosition[this._indexMovement] * Time.deltaTime * (1f / this.time);
			}
		}
	}

	// Token: 0x06005FF0 RID: 24560 RVA: 0x001BCB6C File Offset: 0x001BAD6C
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.transform.parent = null;
			this.displacement = false;
			other.transform.localScale = Vector3.one;
		}
	}

	// Token: 0x06005FF1 RID: 24561 RVA: 0x001BCBAC File Offset: 0x001BADAC
	public void removeMonster(GameObject monster)
	{
		if (this.enemies.Contains(monster))
		{
			int count = this.enemies.Count;
			this.enemies.Remove(monster);
			if (count > 0 && this.enemies.Count == 0)
			{
				GameObject gameObject = ResourcesEx.Load("platformPart") as GameObject;
				this._particle = (UnityEngine.Object.Instantiate(gameObject, base.transform.position, gameObject.transform.rotation) as GameObject);
			}
		}
	}

	// Token: 0x06005FF2 RID: 24562 RVA: 0x001BCC34 File Offset: 0x001BAE34
	private Vector3 getLocalPosition()
	{
		switch (this.movement[this._indexMovement])
		{
		case SquareMovement.localMovement.Forward:
			return base.transform.forward * this.signMovement;
		case SquareMovement.localMovement.Up:
			return base.transform.up * this.signMovement;
		case SquareMovement.localMovement.Right:
			return base.transform.right * this.signMovement;
		case SquareMovement.localMovement.Backward:
			return base.transform.forward * -1f * this.signMovement;
		case SquareMovement.localMovement.Down:
			return base.transform.up * -1f * this.signMovement;
		default:
			return Vector3.zero;
		}
	}

	// Token: 0x040050F4 RID: 20724
	public float delay = 1f;

	// Token: 0x040050F5 RID: 20725
	public float time = 2f;

	// Token: 0x040050F6 RID: 20726
	public List<float> offsetPosition;

	// Token: 0x040050F7 RID: 20727
	public float signMovement = 1f;

	// Token: 0x040050F8 RID: 20728
	public float forceApply = 2f;

	// Token: 0x040050F9 RID: 20729
	public bool applyForce = true;

	// Token: 0x040050FA RID: 20730
	public bool rotation = true;

	// Token: 0x040050FB RID: 20731
	public bool triggerEnemies;

	// Token: 0x040050FC RID: 20732
	public bool parent;

	// Token: 0x040050FD RID: 20733
	public bool applyChild = true;

	// Token: 0x040050FE RID: 20734
	public bool lostLife;

	// Token: 0x040050FF RID: 20735
	public bool applyParticleContact;

	// Token: 0x04005100 RID: 20736
	public List<GameObject> enemies = new List<GameObject>();

	// Token: 0x04005101 RID: 20737
	private Vector3 _originalDistance;

	// Token: 0x04005102 RID: 20738
	private float _deltaTime = -1f;

	// Token: 0x04005103 RID: 20739
	private float _deltaDelayTime;

	// Token: 0x04005104 RID: 20740
	private GameObject _particle;

	// Token: 0x04005105 RID: 20741
	public List<SquareMovement.localMovement> movement;

	// Token: 0x04005106 RID: 20742
	private bool displacement;

	// Token: 0x04005107 RID: 20743
	private int _indexMovement;

	// Token: 0x04005108 RID: 20744
	private GameObject player;

	// Token: 0x04005109 RID: 20745
	private Vector3 lastPosition;

	// Token: 0x02000CA0 RID: 3232
	public enum localMovement
	{
		// Token: 0x0400510B RID: 20747
		Forward,
		// Token: 0x0400510C RID: 20748
		Up,
		// Token: 0x0400510D RID: 20749
		Right,
		// Token: 0x0400510E RID: 20750
		Backward,
		// Token: 0x0400510F RID: 20751
		Down
	}
}
