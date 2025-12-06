using System;
using UnityEngine;

// Token: 0x02000A32 RID: 2610
public class ParticleStart : MonoBehaviour
{
	// Token: 0x06004D3D RID: 19773 RVA: 0x0015B3CC File Offset: 0x001595CC
	private void Start()
	{
		base.gameObject.GetComponent<ParticleSystem>().Play();
		UnityEngine.Object.Destroy(base.gameObject, 4f);
	}
}
