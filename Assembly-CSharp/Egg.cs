using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C64 RID: 3172
public class Egg : ISpawnerElement
{
	// Token: 0x06005EDC RID: 24284 RVA: 0x001B4FF8 File Offset: 0x001B31F8
	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.EGGS);
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.COMBO);
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddEgg(this);
		}
	}

	// Token: 0x06005EDD RID: 24285 RVA: 0x001B5038 File Offset: 0x001B3238
	private void OnEnable()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddEgg(this);
		}
	}

	// Token: 0x06005EDE RID: 24286 RVA: 0x001B5054 File Offset: 0x001B3254
	private void OnDisable()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemoveEgg(this);
		}
	}

	// Token: 0x06005EDF RID: 24287 RVA: 0x001B5070 File Offset: 0x001B3270
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (component != null && component.DragonMovementController.GetYSpeed() < 0f)
			{
				component.GetCollisionController().HitEnemy(null);
				component.GetComboController().IncreaseCombo();
				this.OnHit(component.gameObject);
			}
		}
	}

	// Token: 0x06005EE0 RID: 24288 RVA: 0x001B50E4 File Offset: 0x001B32E4
	public virtual void OnHit(GameObject player)
	{
		this.OnCreateCoin(player);
		base.GetComponent<Collider>().enabled = false;
		base.transform.parent.GetComponent<Collider>().enabled = false;
		EnemyMagnetZone componentInChildren = base.transform.parent.GetComponentInChildren<EnemyMagnetZone>();
		if (componentInChildren)
		{
			componentInChildren.GetComponent<Collider>().enabled = false;
			UnityEngine.Object.Destroy(componentInChildren.gameObject);
		}
		UnityEngine.Object.Destroy(base.transform.parent.gameObject, 1.5f);
	}

	// Token: 0x06005EE1 RID: 24289 RVA: 0x001B5168 File Offset: 0x001B3368
	private IEnumerator createObject(GameObject player)
	{
		MasterAudio.PlaySoundAndForget("LVLEggBreak", 1f, null, 0f, null);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.EGG, base.transform.parent.position + Vector3.up * 0.5f, -1);
		yield return new WaitForSeconds(0f);
		this.SpawnWithCoin(player);
		yield break;
	}

	// Token: 0x06005EE2 RID: 24290 RVA: 0x001B5194 File Offset: 0x001B3394
	private void OnCreateCoin(GameObject player)
	{
		base.transform.parent.gameObject.GetComponent<MeshRenderer>().enabled = false;
		base.StartCoroutine(this.createObject(player));
	}
}
