using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200005C RID: 92
[RequireComponent(typeof(ParticleSystem))]
public class CFX_AutoDestructShuriken : MonoBehaviour
{
	// Token: 0x0600043F RID: 1087 RVA: 0x0001A6CC File Offset: 0x000188CC
	private void OnEnable()
	{
		base.StartCoroutine("CheckIfAlive");
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x0001A6DC File Offset: 0x000188DC
	private IEnumerator CheckIfAlive()
	{
		do
		{
			yield return new WaitForSeconds(0.5f);
		}
		while (base.GetComponent<ParticleSystem>().IsAlive(true));
		if (this.OnlyDeactivate)
		{
			base.gameObject.SetActive(false);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		yield break;
	}

	// Token: 0x04000544 RID: 1348
	public bool OnlyDeactivate;
}
