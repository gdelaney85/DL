using System;
using UnityEngine;

// Token: 0x02000B6F RID: 2927
public class BouncingEffect : MonoBehaviour
{
	// Token: 0x06005884 RID: 22660 RVA: 0x00191EE4 File Offset: 0x001900E4
	private void Start()
	{
		this.DestroyPreviousBouncings();
		if (base.GetComponent<Rigidbody>())
		{
			this._wasKinematic = base.GetComponent<Rigidbody>().isKinematic;
			base.GetComponent<Rigidbody>().isKinematic = false;
		}
		IEnemy component = base.GetComponent<IEnemy>();
		if (component.IsStackEnemy())
		{
			component.RemoveFromStackableFormation();
		}
	}

	// Token: 0x06005885 RID: 22661 RVA: 0x00191F3C File Offset: 0x0019013C
	private void OnDestroy()
	{
		if (base.GetComponent<Rigidbody>())
		{
			base.GetComponent<Rigidbody>().isKinematic = this._wasKinematic;
		}
	}

	// Token: 0x06005886 RID: 22662 RVA: 0x00191F60 File Offset: 0x00190160
	public void Init(Vector3 direction, float gravity, float bounceEfficiency, float airDrag)
	{
		this._currentVerticalSpeed = direction.y;
		direction.y = 0f;
		this._currentHorizontalSpeed = direction.magnitude;
		this._direction = direction.normalized;
		this._gravity = gravity;
		this._bounceEficiency = bounceEfficiency;
		this._airDrag = airDrag;
	}

	// Token: 0x06005887 RID: 22663 RVA: 0x00191FB8 File Offset: 0x001901B8
	public void SetInfluence(Transform influence, float influenceFactor)
	{
		this._influence = influence;
		this._influenceFactor = influenceFactor;
	}

	// Token: 0x06005888 RID: 22664 RVA: 0x00191FC8 File Offset: 0x001901C8
	private void FixedUpdate()
	{
		base.GetComponent<Rigidbody>().velocity = Vector3.zero;
		if (this._influence)
		{
			Vector3 rhs = this._influence.position - base.transform.position;
			rhs.y = 0f;
			rhs.Normalize();
			int num = (Vector3.Cross(this._direction, rhs).y <= 0f) ? -1 : 1;
			this._direction = Quaternion.AngleAxis((float)num * this._influenceFactor * Time.deltaTime, Vector3.up) * this._direction;
		}
		Vector3 vector = base.transform.position;
		vector += this._direction * this._currentHorizontalSpeed * Time.deltaTime;
		vector += Vector3.up * this._currentVerticalSpeed * Time.deltaTime;
		PrototypeHelper.MovementProjectile(base.transform, vector);
		this._currentVerticalSpeed += this._gravity * Time.deltaTime;
		this._currentHorizontalSpeed *= 1f - this._airDrag * Time.deltaTime;
		this._currentVerticalSpeed *= 1f - this._airDrag * Time.deltaTime;
		if (this._currentHorizontalSpeed < 1.5f && Mathf.Abs(this._currentVerticalSpeed) < 1f)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06005889 RID: 22665 RVA: 0x00192154 File Offset: 0x00190354
	private void OnCollisionStay(Collision collision)
	{
		foreach (ContactPoint contactPoint in collision.contacts)
		{
			if (!collision.collider.isTrigger)
			{
				float num = Vector3.Angle(contactPoint.normal, Vector3.up);
				if (num < 5f && this._currentVerticalSpeed < 0f)
				{
					this._currentVerticalSpeed = Mathf.Abs(this._currentVerticalSpeed * this._bounceEficiency);
				}
				else
				{
					float num2 = Vector3.Angle(this._direction, -contactPoint.normal);
					if (num2 < 90f)
					{
						Vector3 vector = Vector3.Reflect(this._direction, contactPoint.normal);
						if (Vector3.Angle(contactPoint.normal, vector) < 90f)
						{
							this._direction = vector;
							this._direction.y = 0f;
							this._direction.Normalize();
							this._currentHorizontalSpeed *= this._bounceEficiency;
						}
					}
				}
			}
		}
	}

	// Token: 0x0600588A RID: 22666 RVA: 0x0019226C File Offset: 0x0019046C
	private void DestroyPreviousBouncings()
	{
		BouncingEffect[] components = base.GetComponents<BouncingEffect>();
		if (components.Length > 1)
		{
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i] != this)
				{
					UnityEngine.Object.Destroy(components[i]);
				}
			}
		}
	}

	// Token: 0x040049C2 RID: 18882
	private Vector3 _direction;

	// Token: 0x040049C3 RID: 18883
	private float _currentVerticalSpeed;

	// Token: 0x040049C4 RID: 18884
	private float _currentHorizontalSpeed;

	// Token: 0x040049C5 RID: 18885
	private float _gravity;

	// Token: 0x040049C6 RID: 18886
	private float _bounceEficiency;

	// Token: 0x040049C7 RID: 18887
	private float _airDrag;

	// Token: 0x040049C8 RID: 18888
	private Transform _influence;

	// Token: 0x040049C9 RID: 18889
	private float _influenceFactor;

	// Token: 0x040049CA RID: 18890
	private bool _wasKinematic;
}
