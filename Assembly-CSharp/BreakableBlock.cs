using System;
using UnityEngine;

// Token: 0x02000B75 RID: 2933
public class BreakableBlock : MonoBehaviour
{
	// Token: 0x060058A6 RID: 22694 RVA: 0x001927D0 File Offset: 0x001909D0
	private void Start()
	{
		this._collider = base.GetComponent<Collider>();
		if (base.transform.parent)
		{
			this._breakableWall = base.transform.parent.GetComponent<BreakableWall>();
		}
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddBreakableBlock(this);
		}
	}

	// Token: 0x060058A7 RID: 22695 RVA: 0x00192830 File Offset: 0x00190A30
	private void OnEnable()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddBreakableBlock(this);
		}
	}

	// Token: 0x060058A8 RID: 22696 RVA: 0x0019284C File Offset: 0x00190A4C
	private void OnDisable()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemoveBreakableBlock(this);
		}
	}

	// Token: 0x060058A9 RID: 22697 RVA: 0x00192868 File Offset: 0x00190A68
	public virtual void Break()
	{
		if (!this._broken)
		{
			this._broken = true;
			if (this._breakableWall != null)
			{
				this._breakableWall.BlockBreaks(this);
			}
			UnityEngine.Object.Destroy(base.GetComponent<Renderer>());
			UnityEngine.Object.Destroy(this._collider);
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX breakable box"), base.transform.position, Quaternion.LookRotation(Vector3.up)), 5f);
			UnityEngine.Object.Destroy(base.gameObject, 2f);
		}
	}

	// Token: 0x040049EA RID: 18922
	protected bool _broken;

	// Token: 0x040049EB RID: 18923
	protected Collider _collider;

	// Token: 0x040049EC RID: 18924
	private BreakableWall _breakableWall;
}
