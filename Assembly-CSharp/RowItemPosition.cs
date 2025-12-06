using System;
using UnityEngine;

// Token: 0x02000996 RID: 2454
public class RowItemPosition : RowElementPosition
{
	// Token: 0x060047D6 RID: 18390 RVA: 0x0013C048 File Offset: 0x0013A248
	public override void Init(StackableEnemy stackableEnemy, ElementValues follow, ElementValues current, ElementValues next, bool followBaseOrientation)
	{
		this._box = current._gameObject.GetComponentInChildren<Box>();
		base.Init(stackableEnemy, follow, current, next, followBaseOrientation);
	}

	// Token: 0x060047D7 RID: 18391 RVA: 0x0013C074 File Offset: 0x0013A274
	public override void SetFirstValues()
	{
		if (this._box != null)
		{
			this._box.EnableCanMoveOver(true);
		}
		base.SetFirstValues();
	}

	// Token: 0x060047D8 RID: 18392 RVA: 0x0013C09C File Offset: 0x0013A29C
	public override void SetMiddleValues()
	{
		if (this._box != null)
		{
			this._box.EnableCanMoveOver(true);
		}
		base.SetMiddleValues();
	}

	// Token: 0x060047D9 RID: 18393 RVA: 0x0013C0C4 File Offset: 0x0013A2C4
	public override void SetLastValues()
	{
		if (this._box != null)
		{
			this._box.EnableCanMoveOver(true);
		}
		base.SetMiddleValues();
	}

	// Token: 0x040037CB RID: 14283
	[HideInInspector]
	public Box _box;
}
