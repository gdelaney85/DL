using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000C60 RID: 3168
public class DestroyAndEnable : MonoBehaviour
{
	// Token: 0x06005ED1 RID: 24273 RVA: 0x001B49C0 File Offset: 0x001B2BC0
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && this._firstEnter)
		{
			this._firstEnter = false;
			UnityEngine.Object.Destroy(this.ObjectToDestroy);
			base.StartCoroutine(this.OnEnableTutorial());
		}
	}

	// Token: 0x06005ED2 RID: 24274 RVA: 0x001B4A08 File Offset: 0x001B2C08
	private IEnumerator OnEnableTutorial()
	{
		yield return null;
		this.ObjectToEnable.gameObject.SetActive(true);
		yield break;
	}

	// Token: 0x04004F87 RID: 20359
	private bool _firstEnter = true;

	// Token: 0x04004F88 RID: 20360
	public GameObject ObjectToDestroy;

	// Token: 0x04004F89 RID: 20361
	public GameObject ObjectToEnable;
}
