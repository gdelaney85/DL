using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000CBE RID: 3262
public class MovementPlatform : MonoBehaviour
{
	// Token: 0x0600606F RID: 24687 RVA: 0x001BFB38 File Offset: 0x001BDD38
	private void Start()
	{
		this.lastPosition = base.transform.parent.position;
		this._originalDistance = base.transform.parent.position;
		Rigidbody rigidbody = base.transform.parent.gameObject.AddComponent<Rigidbody>();
		rigidbody.isKinematic = true;
	}

	// Token: 0x06006070 RID: 24688 RVA: 0x001BFB90 File Offset: 0x001BDD90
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
			this._originalDistance = base.transform.parent.position;
			if (this.applyParticleContact && this.signMovement < 0f)
			{
				GameObject gameObject = ResourcesEx.Load("dustBig") as GameObject;
				Transform transform = base.transform.parent.FindChild("positionDust");
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(gameObject, transform.position, gameObject.transform.rotation), 3f);
			}
			this.OnRotatePlatform();
		}
	}

	// Token: 0x06006071 RID: 24689 RVA: 0x001BFCC8 File Offset: 0x001BDEC8
	public void setParticle(GameObject particle)
	{
		this._particle = particle;
	}

	// Token: 0x06006072 RID: 24690 RVA: 0x001BFCD4 File Offset: 0x001BDED4
	private void Update()
	{
		this.lastPosition = base.transform.parent.position;
	}

	// Token: 0x06006073 RID: 24691 RVA: 0x001BFCEC File Offset: 0x001BDEEC
	private void LateUpdate()
	{
		if (this.player && Physics.Raycast(base.transform.position + Vector3.up * 2f, -base.transform.up, 0.5f, 4194304) && this.player.transform.parent != null)
		{
			this.player.transform.parent = null;
		}
	}

	// Token: 0x06006074 RID: 24692 RVA: 0x001BFD78 File Offset: 0x001BDF78
	private void FixedUpdate()
	{
		if (!this.triggerEnemies)
		{
			this.updateTime();
			if ((double)this._deltaTime != -1.0)
			{
				Vector3 localPosition = this.getLocalPosition();
				base.transform.parent.position += localPosition * this.offsetPosition * Time.deltaTime * (1f / this.time);
			}
		}
		if (this.displacement && this.applyForce && base.transform.parent)
		{
			this.player.GetComponent<CharacterController>().Move((base.transform.parent.position - this.lastPosition) * Time.deltaTime * this.forceApply);
		}
		this.lastPosition = base.transform.parent.position;
	}

	// Token: 0x06006075 RID: 24693 RVA: 0x001BFE78 File Offset: 0x001BE078
	private void OnRotatePlatform()
	{
		if (this.rotation)
		{
			base.transform.parent.Rotate(Vector3.right * 180f);
		}
		else
		{
			this.signMovement *= -1f;
		}
	}

	// Token: 0x06006076 RID: 24694 RVA: 0x001BFEC8 File Offset: 0x001BE0C8
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			this._intruderLocalScale = other.transform.localScale;
			if (this.applyChild)
			{
				if (!this.triggerEnemies)
				{
					this.SetParentToDragon(other.gameObject);
				}
				else if (this.enemies.Count == 0)
				{
					this.player = other.gameObject;
					this.player.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
					UnityEngine.Object.Destroy(this._particle);
					Transform exists = base.transform.parent.FindChild("attachPlayer");
					if (!exists)
					{
						exists = base.transform.parent;
					}
					other.transform.parent = exists;
				}
			}
		}
		else if (other.CompareTag("Enemy"))
		{
			this.SetParentToDragon(other.gameObject);
		}
	}

	// Token: 0x06006077 RID: 24695 RVA: 0x001BFFB4 File Offset: 0x001BE1B4
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") || other.CompareTag("Enemy"))
		{
			int layerMask = 0;
			RaycastHit raycastHit;
			if (Physics.Raycast(other.transform.position + Vector3.up * 0.5f, -Vector3.up, out raycastHit, 2f, layerMask) && other.transform.position.y < raycastHit.point.y)
			{
				Vector3 position = other.transform.position;
				position.y = raycastHit.point.y + 0.01f;
				other.transform.position = position;
			}
			this.displacement = true;
			if (other.CompareTag("Player"))
			{
				this.player = other.gameObject;
			}
			if (this.player)
			{
				float num = this.player.transform.position.y - base.transform.parent.position.y;
				if (num <= 1.1f && !this.player.transform.parent)
				{
					this.SetParentToDragon(this.player);
				}
				else if (num > 1.1f && this.player.transform.parent)
				{
					this.DeleteParentToDragon(this.player);
				}
			}
		}
		if (this.triggerEnemies && this.enemies.Count == 0)
		{
			Vector3 localPosition = this.getLocalPosition();
			Vector3 a = this._originalDistance + localPosition * this.offsetPosition;
			if (Vector3.Distance(a, base.transform.parent.position) < 0.5f)
			{
				this.player.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = false;
				CameraHelper.CameraFixedOrientationTriggerWithoutRefresh();
			}
			else
			{
				base.transform.parent.position += localPosition * this.offsetPosition * Time.deltaTime * (1f / this.time);
			}
		}
	}

	// Token: 0x06006078 RID: 24696 RVA: 0x001C020C File Offset: 0x001BE40C
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") || other.CompareTag("Enemy"))
		{
			this.DeleteParentToDragon(other.gameObject);
		}
	}

	// Token: 0x06006079 RID: 24697 RVA: 0x001C0248 File Offset: 0x001BE448
	private void SetParentToDragon(GameObject other)
	{
		Transform exists = base.transform.parent.FindChild("attachPlayer");
		if (!exists)
		{
			exists = base.transform.parent;
		}
		other.transform.parent = exists;
	}

	// Token: 0x0600607A RID: 24698 RVA: 0x001C0290 File Offset: 0x001BE490
	private void DeleteParentToDragon(GameObject other)
	{
		Transform transform = base.transform.parent.FindChild("attachPlayer");
		if (!transform)
		{
			transform = base.transform.parent;
		}
		if (other.transform.parent == transform)
		{
			other.transform.parent = null;
			this.displacement = false;
			other.transform.localScale = this._intruderLocalScale;
		}
	}

	// Token: 0x0600607B RID: 24699 RVA: 0x001C0304 File Offset: 0x001BE504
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

	// Token: 0x0600607C RID: 24700 RVA: 0x001C038C File Offset: 0x001BE58C
	private Vector3 getLocalPosition()
	{
		switch (this.movement)
		{
		case MovementPlatform.localMovement.Forward:
			return base.transform.forward * this.signMovement;
		case MovementPlatform.localMovement.Up:
			return base.transform.up * this.signMovement;
		case MovementPlatform.localMovement.Right:
			return base.transform.right * this.signMovement;
		case MovementPlatform.localMovement.Backward:
			return base.transform.forward * -1f * this.signMovement;
		default:
			return Vector3.zero;
		}
	}

	// Token: 0x040051F3 RID: 20979
	public float delay = 1f;

	// Token: 0x040051F4 RID: 20980
	public float time = 2f;

	// Token: 0x040051F5 RID: 20981
	public float offsetPosition = 4f;

	// Token: 0x040051F6 RID: 20982
	public float signMovement = 1f;

	// Token: 0x040051F7 RID: 20983
	public float forceApply = 2f;

	// Token: 0x040051F8 RID: 20984
	public bool applyForce = true;

	// Token: 0x040051F9 RID: 20985
	public bool rotation = true;

	// Token: 0x040051FA RID: 20986
	public bool triggerEnemies;

	// Token: 0x040051FB RID: 20987
	public bool parent;

	// Token: 0x040051FC RID: 20988
	public bool applyChild = true;

	// Token: 0x040051FD RID: 20989
	public bool applyParticleContact;

	// Token: 0x040051FE RID: 20990
	public List<GameObject> enemies = new List<GameObject>();

	// Token: 0x040051FF RID: 20991
	private Vector3 _intruderLocalScale;

	// Token: 0x04005200 RID: 20992
	private Vector3 _originalDistance;

	// Token: 0x04005201 RID: 20993
	private float _deltaTime = -1f;

	// Token: 0x04005202 RID: 20994
	private float _deltaDelayTime;

	// Token: 0x04005203 RID: 20995
	private GameObject _particle;

	// Token: 0x04005204 RID: 20996
	public MovementPlatform.localMovement movement;

	// Token: 0x04005205 RID: 20997
	private bool displacement;

	// Token: 0x04005206 RID: 20998
	private GameObject player;

	// Token: 0x04005207 RID: 20999
	private Vector3 lastPosition;

	// Token: 0x02000CBF RID: 3263
	public enum localMovement
	{
		// Token: 0x04005209 RID: 21001
		Forward,
		// Token: 0x0400520A RID: 21002
		Up,
		// Token: 0x0400520B RID: 21003
		Right,
		// Token: 0x0400520C RID: 21004
		Backward
	}
}
