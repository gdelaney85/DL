using System;
using UnityEngine;

// Token: 0x02000A26 RID: 2598
public class CrystalEffectGoDown : MonoBehaviour
{
	// Token: 0x06004CFF RID: 19711 RVA: 0x00159C80 File Offset: 0x00157E80
	private void Start()
	{
		this._initialYPos = base.transform.localPosition.y;
	}

	// Token: 0x06004D00 RID: 19712 RVA: 0x00159CA8 File Offset: 0x00157EA8
	private void Update()
	{
		this._time += Time.deltaTime;
		float y = Mathf.Lerp(this._initialYPos, 0f, Mathf.Pow(this._time / this.Duration, 3f));
		Vector3 localPosition = base.transform.localPosition;
		localPosition.y = y;
		base.transform.localPosition = localPosition;
		if (this._time >= this.Duration)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x04003C51 RID: 15441
	public float Duration = 1f;

	// Token: 0x04003C52 RID: 15442
	private float _initialYPos;

	// Token: 0x04003C53 RID: 15443
	private float _time;
}
