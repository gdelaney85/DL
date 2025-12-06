using System;
using UnityEngine;

// Token: 0x020009F2 RID: 2546
public class GroupBehavior : MonoBehaviour
{
	// Token: 0x06004B68 RID: 19304 RVA: 0x00151A8C File Offset: 0x0014FC8C
	public virtual void Start()
	{
		this._group = base.GetComponentsInChildren<IEnemy>();
		if (this.BlindEnemies)
		{
			for (int i = 0; i < this._group.Length; i++)
			{
				this._group[i].Blind = true;
			}
		}
	}

	// Token: 0x06004B69 RID: 19305 RVA: 0x00151AD8 File Offset: 0x0014FCD8
	public virtual void Update()
	{
	}

	// Token: 0x06004B6A RID: 19306 RVA: 0x00151ADC File Offset: 0x0014FCDC
	public void PropagateStateAngry()
	{
		if (!this._triggered)
		{
			this._triggered = true;
			for (int i = 0; i < this._group.Length; i++)
			{
				this._group[i].Blind = false;
				this._group[i].SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
			}
		}
	}

	// Token: 0x04003AF0 RID: 15088
	public bool BlindEnemies;

	// Token: 0x04003AF1 RID: 15089
	protected IEnemy[] _group;

	// Token: 0x04003AF2 RID: 15090
	protected bool _triggered;
}
