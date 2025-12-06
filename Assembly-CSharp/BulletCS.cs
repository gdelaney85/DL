using System;
using UnityEngine;

// Token: 0x0200000C RID: 12
[AddComponentMenu("ControlFreak-Demos-CS/BulletCS")]
public class BulletCS : MonoBehaviour
{
	// Token: 0x06000062 RID: 98 RVA: 0x0000522C File Offset: 0x0000342C
	public void Init(GunCS gun)
	{
		this.gun = gun;
		this.lifetime = 0f;
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00005240 File Offset: 0x00003440
	private void FixedUpdate()
	{
		if ((this.lifetime += Time.deltaTime) > this.maxLifetime)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00005278 File Offset: 0x00003478
	private void OnTriggerEnter(Collider objectHit)
	{
		if (this.gun != null)
		{
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x040000E9 RID: 233
	private GunCS gun;

	// Token: 0x040000EA RID: 234
	public float maxLifetime = 5f;

	// Token: 0x040000EB RID: 235
	private float lifetime;
}
