using System;
using UnityEngine;

// Token: 0x02000207 RID: 519
public class MA_Laser : MonoBehaviour
{
	// Token: 0x060010BD RID: 4285 RVA: 0x00034778 File Offset: 0x00032978
	private void Awake()
	{
		base.useGUILayout = false;
		this.trans = base.transform;
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x00034790 File Offset: 0x00032990
	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.name.StartsWith("Enemy("))
		{
			UnityEngine.Object.Destroy(collision.gameObject);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x000347D0 File Offset: 0x000329D0
	private void Update()
	{
		float num = 10f * Time.deltaTime;
		Vector3 position = this.trans.position;
		position.y += num;
		this.trans.position = position;
		if (this.trans.position.y > 7f)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x040009C1 RID: 2497
	private Transform trans;
}
