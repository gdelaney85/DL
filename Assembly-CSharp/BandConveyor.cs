using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C42 RID: 3138
public class BandConveyor : MonoBehaviour
{
	// Token: 0x06005E29 RID: 24105 RVA: 0x001AFBE0 File Offset: 0x001ADDE0
	private void Start()
	{
		this.ModifyMaterialBand(base.transform.parent);
	}

	// Token: 0x06005E2A RID: 24106 RVA: 0x001AFBF4 File Offset: 0x001ADDF4
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(other.GetComponent<DragonCharacterController>());
			if (!this._playerList.Contains(proxyPlayer))
			{
				this._playerList.Add(proxyPlayer);
			}
		}
		else if (other.tag == "Enemy")
		{
			RoamBehavior component = other.GetComponent<RoamBehavior>();
			if (component != null)
			{
				IEnemy component2 = other.GetComponent<IEnemy>();
				if (component2 != null)
				{
					component2.EventBeforeDestroyEnemy += this.OnEnemyBeforeDestroy;
				}
				if (!this._enemyList.Contains(component))
				{
					this._enemyList.Add(component);
				}
			}
		}
	}

	// Token: 0x06005E2B RID: 24107 RVA: 0x001AFCB4 File Offset: 0x001ADEB4
	public void OnEnemyBeforeDestroy(object sender, BeforeDestroy info)
	{
		RoamBehavior component = info._enemy.GetComponent<RoamBehavior>();
		if (component != null && this._enemyList.Contains(component))
		{
			this._enemyList.Remove(component);
		}
	}

	// Token: 0x06005E2C RID: 24108 RVA: 0x001AFCF8 File Offset: 0x001ADEF8
	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(other.GetComponent<DragonCharacterController>());
			if (this._playerList.Contains(proxyPlayer))
			{
				this._playerList.Remove(proxyPlayer);
			}
		}
		else if (other.tag == "Enemy")
		{
			RoamBehavior component = other.GetComponent<RoamBehavior>();
			if (component != null && this._enemyList.Contains(component))
			{
				this._enemyList.Remove(component);
			}
		}
	}

	// Token: 0x06005E2D RID: 24109 RVA: 0x001AFD94 File Offset: 0x001ADF94
	private void FixedUpdate()
	{
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.LevelStarted && !IGameController.IGCInstance.LevelEnded)
		{
			for (int i = 0; i < this._playerList.Count; i++)
			{
				if (this._playerList[i] != null && this._playerList[i].GetDragon() != null && this._playerList[i].GetDragon().GetComponent<CharacterController>() != null)
				{
					this._playerList[i].GetDragon().GetComponent<CharacterController>().Move(base.transform.forward * this.UnitsPerSecond * Time.deltaTime);
				}
			}
			for (int j = 0; j < this._enemyList.Count; j++)
			{
				if (this._enemyList[j] != null)
				{
					this._enemyList[j].GetComponent<Rigidbody>().MovePosition(this._enemyList[j].GetComponent<Rigidbody>().position + base.transform.forward * this.UnitsPerSecond * Time.deltaTime);
				}
			}
		}
	}

	// Token: 0x06005E2E RID: 24110 RVA: 0x001AFEFC File Offset: 0x001AE0FC
	private void ModifyMaterialBand(Transform parent)
	{
		this._rendererList = base.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < this._rendererList.Length; i++)
		{
			if (this._rendererList[i].sharedMaterial)
			{
				Material sharedMaterial = new Material(this._rendererList[i].sharedMaterial);
				this._rendererList[i].sharedMaterial = sharedMaterial;
				ScrollingUVFixedUpdate component = this._rendererList[i].GetComponent<ScrollingUVFixedUpdate>();
				if (component != null)
				{
					component.multiplier = this.UnitsPerSecond;
				}
			}
		}
	}

	// Token: 0x04004E98 RID: 20120
	public float UnitsPerSecond = 3f;

	// Token: 0x04004E99 RID: 20121
	private List<ProxyPlayer> _playerList = new List<ProxyPlayer>();

	// Token: 0x04004E9A RID: 20122
	private List<RoamBehavior> _enemyList = new List<RoamBehavior>();

	// Token: 0x04004E9B RID: 20123
	private Renderer[] _rendererList;
}
