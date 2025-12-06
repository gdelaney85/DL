using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000CD2 RID: 3282
public class animPlatform : MonoBehaviour
{
	// Token: 0x060060E3 RID: 24803 RVA: 0x001C23E0 File Offset: 0x001C05E0
	private void Start()
	{
		this._player = GameObject.FindGameObjectWithTag("Player");
	}

	// Token: 0x060060E4 RID: 24804 RVA: 0x001C23F4 File Offset: 0x001C05F4
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._firstEnter)
		{
			this._firstEnter = false;
			this._player.GetComponent<Animator>().SetFloat("Speed", 0f);
			this._player.transform.parent = base.transform;
			base.StartCoroutine(this.activatePlatform());
		}
	}

	// Token: 0x060060E5 RID: 24805 RVA: 0x001C2468 File Offset: 0x001C0668
	private IEnumerator activatePlatform()
	{
		yield return new WaitForSeconds(1f);
		base.transform.parent.GetComponent<Animator>().SetTrigger("movement");
		yield break;
	}

	// Token: 0x060060E6 RID: 24806 RVA: 0x001C2484 File Offset: 0x001C0684
	private void OnRestoreBlocked()
	{
	}

	// Token: 0x04005283 RID: 21123
	private bool _firstEnter = true;

	// Token: 0x04005284 RID: 21124
	private GameObject _player;
}
