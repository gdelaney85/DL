using System;
using Photon;
using UnityEngine;

// Token: 0x020003A7 RID: 935
[RequireComponent(typeof(PhotonView))]
public class MoveByKeys : Photon.MonoBehaviour
{
	// Token: 0x06001F18 RID: 7960 RVA: 0x00093C18 File Offset: 0x00091E18
	public void Start()
	{
		this.isSprite = (base.GetComponent<SpriteRenderer>() != null);
		this.body2d = base.GetComponent<Rigidbody2D>();
		this.body = base.GetComponent<Rigidbody>();
	}

	// Token: 0x06001F19 RID: 7961 RVA: 0x00093C50 File Offset: 0x00091E50
	public void FixedUpdate()
	{
		if (!base.photonView.isMine)
		{
			return;
		}
		if (Input.GetKey(KeyCode.A))
		{
			base.transform.position += Vector3.left * (this.Speed * Time.deltaTime);
		}
		if (Input.GetKey(KeyCode.D))
		{
			base.transform.position += Vector3.right * (this.Speed * Time.deltaTime);
		}
		if (this.jumpingTime <= 0f)
		{
			if ((this.body != null || this.body2d != null) && Input.GetKey(KeyCode.Space))
			{
				this.jumpingTime = this.JumpTimeout;
				Vector2 vector = Vector2.up * this.JumpForce;
				if (this.body2d != null)
				{
					this.body2d.AddForce(vector);
				}
				else if (this.body != null)
				{
					this.body.AddForce(vector);
				}
			}
		}
		else
		{
			this.jumpingTime -= Time.deltaTime;
		}
		if (!this.isSprite)
		{
			if (Input.GetKey(KeyCode.W))
			{
				base.transform.position += Vector3.forward * (this.Speed * Time.deltaTime);
			}
			if (Input.GetKey(KeyCode.S))
			{
				base.transform.position -= Vector3.forward * (this.Speed * Time.deltaTime);
			}
		}
	}

	// Token: 0x040017B6 RID: 6070
	public float Speed = 10f;

	// Token: 0x040017B7 RID: 6071
	public float JumpForce = 200f;

	// Token: 0x040017B8 RID: 6072
	public float JumpTimeout = 0.5f;

	// Token: 0x040017B9 RID: 6073
	private bool isSprite;

	// Token: 0x040017BA RID: 6074
	private float jumpingTime;

	// Token: 0x040017BB RID: 6075
	private Rigidbody body;

	// Token: 0x040017BC RID: 6076
	private Rigidbody2D body2d;
}
