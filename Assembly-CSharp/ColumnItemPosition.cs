using System;
using UnityEngine;

// Token: 0x0200097C RID: 2428
public class ColumnItemPosition : ColumnElementPosition
{
	// Token: 0x06004713 RID: 18195 RVA: 0x0013856C File Offset: 0x0013676C
	public override void Init(StackableEnemy stackableEnemy, ElementValues follow, ElementValues current, ElementValues next, bool followBaseOrientation)
	{
		this._box = current._gameObject.GetComponentInChildren<Box>();
		base.Init(stackableEnemy, follow, current, next, followBaseOrientation);
	}

	// Token: 0x06004714 RID: 18196 RVA: 0x00138598 File Offset: 0x00136798
	public override void SetFirstValues()
	{
		if (this._box != null)
		{
			this._box.EnableCanMoveOver(this._isOnlyOne);
		}
		base.SetFirstValues();
	}

	// Token: 0x06004715 RID: 18197 RVA: 0x001385D0 File Offset: 0x001367D0
	public override void SetMiddleValues()
	{
		if (this._box != null)
		{
			this._box.EnableCanMoveOver(false);
		}
		base.SetMiddleValues();
	}

	// Token: 0x06004716 RID: 18198 RVA: 0x001385F8 File Offset: 0x001367F8
	public override void SetLastValues()
	{
		if (this._box != null)
		{
			this._box.EnableCanMoveOver(true);
		}
		base.SetMiddleValues();
	}

	// Token: 0x04003712 RID: 14098
	[HideInInspector]
	public Box _box;
}
