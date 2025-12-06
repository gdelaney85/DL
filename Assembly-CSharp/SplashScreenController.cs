using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000ACD RID: 2765
public class SplashScreenController : MonoBehaviour
{
	// Token: 0x060051C5 RID: 20933 RVA: 0x00178968 File Offset: 0x00176B68
	private void EnableStartScene()
	{
		this.splashDL.SetActive(true);
		base.StartCoroutine(this.OnDisableSplash());
	}

	// Token: 0x060051C6 RID: 20934 RVA: 0x00178984 File Offset: 0x00176B84
	private void Start()
	{
		this.EnableStartScene();
	}

	// Token: 0x060051C7 RID: 20935 RVA: 0x0017898C File Offset: 0x00176B8C
	private IEnumerator OnDisableSplash()
	{
		yield return null;
		this.whiteSplash.SetActive(false);
		UnityEngine.Object.Instantiate(Resources.Load("logo"), Vector3.zero, Quaternion.identity);
		yield break;
	}

	// Token: 0x04004232 RID: 16946
	public GameObject whiteSplash;

	// Token: 0x04004233 RID: 16947
	public GameObject splashDL;
}
