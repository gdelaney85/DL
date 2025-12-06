using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C6B RID: 3179
public class EnemyChallengeDoor : MonoBehaviour
{
	// Token: 0x06005F04 RID: 24324 RVA: 0x001B601C File Offset: 0x001B421C
	private void Update()
	{
		if (!this._opened && this.AreAllEnemiesDead())
		{
			this._opened = true;
			this.OpenDoor();
		}
	}

	// Token: 0x06005F05 RID: 24325 RVA: 0x001B6044 File Offset: 0x001B4244
	private bool AreAllEnemiesDead()
	{
		for (int i = 0; i < this.EnemyList.Count; i++)
		{
			if (this.EnemyList[i] != null)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005F06 RID: 24326 RVA: 0x001B6088 File Offset: 0x001B4288
	private void OpenDoor()
	{
		MasterAudio.PlaySound3DAtVector3("LVLElementalDoor", base.transform.position, 1f, null, 0f, null);
		base.transform.parent.FindChild("PRP_Elemental_Gate").GetComponent<Animator>().SetTrigger("open");
		base.StartCoroutine(this.OnThrowParticle());
		UnityEngine.Object.Destroy(base.gameObject, 3.5f);
	}

	// Token: 0x06005F07 RID: 24327 RVA: 0x001B6100 File Offset: 0x001B4300
	private IEnumerator OnThrowParticle()
	{
		yield return new WaitForSeconds(2.5f);
		UnityEngine.Object.Instantiate(Resources.Load(this.effectParticleOpen) as GameObject, base.transform.parent.FindChild("PRP_Elemental_Gate").position + Vector3.up * 1.5f, Quaternion.identity);
		this.Blocker.gameObject.SetActive(false);
		yield break;
	}

	// Token: 0x04004FB5 RID: 20405
	public string effectParticleOpen;

	// Token: 0x04004FB6 RID: 20406
	public List<IEnemy> EnemyList;

	// Token: 0x04004FB7 RID: 20407
	public Collider Blocker;

	// Token: 0x04004FB8 RID: 20408
	private bool _opened;
}
