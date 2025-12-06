using System;
using UnityEngine;

// Token: 0x02000903 RID: 2307
public class SharedInterPolationCamera : MonoBehaviour
{
	// Token: 0x1700085B RID: 2139
	// (get) Token: 0x060040FC RID: 16636 RVA: 0x0011BB54 File Offset: 0x00119D54
	// (set) Token: 0x060040FD RID: 16637 RVA: 0x0011BB5C File Offset: 0x00119D5C
	public bool MaxAcceleration
	{
		get
		{
			return this._accelerationCamera;
		}
		set
		{
			this._accelerationCamera = value;
			if (!this._accelerationCamera)
			{
				this.LerpAcceleration = 0f;
			}
		}
	}

	// Token: 0x1700085C RID: 2140
	// (get) Token: 0x060040FE RID: 16638 RVA: 0x0011BB7C File Offset: 0x00119D7C
	// (set) Token: 0x060040FF RID: 16639 RVA: 0x0011BB84 File Offset: 0x00119D84
	public float LerpAcceleration
	{
		get
		{
			return this._lerpAcceleration;
		}
		set
		{
			this._lerpAcceleration = value;
		}
	}

	// Token: 0x040033E7 RID: 13287
	private float _lerpAcceleration;

	// Token: 0x040033E8 RID: 13288
	private bool _accelerationCamera;
}
