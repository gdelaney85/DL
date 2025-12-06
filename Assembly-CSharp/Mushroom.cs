using System;
using UnityEngine;

// Token: 0x02000C82 RID: 3202
public class Mushroom : MonoBehaviour
{
	// Token: 0x06005F81 RID: 24449 RVA: 0x001B997C File Offset: 0x001B7B7C
	private void Update()
	{
		if (this._appearing)
		{
			this._deltaTime += Time.deltaTime;
			if (this._deltaTime >= this._maxTimeAppear)
			{
				this._deltaTime = 0f;
				this._appearing = false;
				base.GetComponent<SphereCollider>().enabled = true;
				base.GetComponent<MeshRenderer>().enabled = true;
			}
		}
	}

	// Token: 0x06005F82 RID: 24450 RVA: 0x001B99E4 File Offset: 0x001B7BE4
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			UnityEngine.Object.Instantiate(ResourcesEx.Load("sparkCoin"), base.transform.position, Quaternion.identity);
			this._appearing = true;
			base.GetComponent<SphereCollider>().enabled = false;
			base.GetComponent<MeshRenderer>().enabled = false;
		}
	}

	// Token: 0x0400506F RID: 20591
	private float _maxTimeAppear = 15f;

	// Token: 0x04005070 RID: 20592
	private float _deltaTime;

	// Token: 0x04005071 RID: 20593
	private bool _appearing;
}
