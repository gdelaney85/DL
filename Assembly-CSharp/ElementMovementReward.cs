using System;
using UnityEngine;

// Token: 0x02000C69 RID: 3177
public class ElementMovementReward : MonoBehaviour
{
	// Token: 0x06005EF6 RID: 24310 RVA: 0x001B5A6C File Offset: 0x001B3C6C
	private void Start()
	{
		UnityEngine.Object.Destroy(base.gameObject, this.timeDestroy);
	}

	// Token: 0x06005EF7 RID: 24311 RVA: 0x001B5A80 File Offset: 0x001B3C80
	private void Update()
	{
		this._acceleration += Time.deltaTime * this._velocity * this._velocity;
		float y = base.transform.position.y;
		Vector3 position = Vector3.Lerp(base.transform.position, this.endPoint, 0.1f);
		position.y = y;
		position.y -= this._acceleration * Time.deltaTime;
		base.transform.position = position;
	}

	// Token: 0x04004FA8 RID: 20392
	public float timeDestroy = 0.75f;

	// Token: 0x04004FA9 RID: 20393
	public Vector3 endPoint = Vector3.zero;

	// Token: 0x04004FAA RID: 20394
	private float _velocity = 7f;

	// Token: 0x04004FAB RID: 20395
	private float _acceleration;
}
