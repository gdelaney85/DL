using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000209 RID: 521
public class MA_PlayerControl : MonoBehaviour
{
	// Token: 0x060010C3 RID: 4291 RVA: 0x00034878 File Offset: 0x00032A78
	private void Awake()
	{
		base.useGUILayout = false;
		this.trans = base.transform;
	}

	// Token: 0x060010C4 RID: 4292 RVA: 0x00034890 File Offset: 0x00032A90
	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.name.StartsWith("Enemy("))
		{
			base.gameObject.SetActive(false);
		}
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x000348C4 File Offset: 0x00032AC4
	private void OnDisable()
	{
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x000348C8 File Offset: 0x00032AC8
	private void OnBecameInvisible()
	{
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x000348CC File Offset: 0x00032ACC
	private void OnBecameVisible()
	{
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x000348D0 File Offset: 0x00032AD0
	private void Update()
	{
		float num = Input.GetAxis("Horizontal") * 10f * Time.deltaTime;
		if (num != 0f)
		{
			if (this.lastMoveAmt == 0f)
			{
				MasterAudio.FireCustomEvent("PlayerMoved", this.trans.position, true);
			}
		}
		else if (this.lastMoveAmt != 0f)
		{
			MasterAudio.FireCustomEvent("PlayerStoppedMoving", this.trans.position, true);
		}
		this.lastMoveAmt = num;
		Vector3 position = this.trans.position;
		position.x += num;
		this.trans.position = position;
		if (this.canShoot && Input.GetMouseButtonDown(0))
		{
			Vector3 position2 = this.trans.position;
			position2.y += 1f;
			UnityEngine.Object.Instantiate(this.ProjectilePrefab, position2, this.ProjectilePrefab.transform.rotation);
		}
	}

	// Token: 0x040009C2 RID: 2498
	private const float MOVE_SPEED = 10f;

	// Token: 0x040009C3 RID: 2499
	public GameObject ProjectilePrefab;

	// Token: 0x040009C4 RID: 2500
	public bool canShoot = true;

	// Token: 0x040009C5 RID: 2501
	private Transform trans;

	// Token: 0x040009C6 RID: 2502
	private float lastMoveAmt;
}
