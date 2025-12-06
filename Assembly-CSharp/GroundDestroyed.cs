using System;
using UnityEngine;

// Token: 0x020009AE RID: 2478
public class GroundDestroyed
{
	// Token: 0x06004887 RID: 18567 RVA: 0x001402B4 File Offset: 0x0013E4B4
	public GroundDestroyed(GameObject ground)
	{
		this._ground = ground;
	}

	// Token: 0x1700089E RID: 2206
	// (get) Token: 0x06004889 RID: 18569 RVA: 0x001402D0 File Offset: 0x0013E4D0
	// (set) Token: 0x06004888 RID: 18568 RVA: 0x001402C4 File Offset: 0x0013E4C4
	public bool IsDestroyed
	{
		get
		{
			return this._isDestroyed;
		}
		set
		{
			this._isDestroyed = value;
		}
	}

	// Token: 0x0600488A RID: 18570 RVA: 0x001402D8 File Offset: 0x0013E4D8
	public bool IsSameGameObject(GameObject ground)
	{
		return this._ground == ground;
	}

	// Token: 0x040038BA RID: 14522
	private bool _isDestroyed;

	// Token: 0x040038BB RID: 14523
	private GameObject _ground;
}
