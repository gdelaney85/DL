using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D56 RID: 3414
public class TeleportTrigger : MonoBehaviour
{
	// Token: 0x0600655B RID: 25947 RVA: 0x001DBC5C File Offset: 0x001D9E5C
	private void Start()
	{
		this._teleport = base.transform.parent.GetComponent<TeleportDragonLand>();
		if (this._teleport == null)
		{
			Debug.LogError("Teleport prefab broken");
		}
	}

	// Token: 0x0600655C RID: 25948 RVA: 0x001DBC9C File Offset: 0x001D9E9C
	private void OnTriggerEnter(Collider other)
	{
		if (GameController.instance != null && GameController.instance.GuiMain != null && other.tag == "Player")
		{
			DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			this._teleport.CheckUsesTeleport();
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BOOSTERTAKEN, base.transform.position, base.transform.rotation, -1);
			if (!dragon.IsGrounded)
			{
				dragon.DragonComboController.CheckBonusCombo();
			}
			dragon.DragonInputsController.IgnoreInput = true;
			this._teleport.FadeSprite();
			MasterAudio.PlaySoundAndForget("MPBoosterTeleport", 1f, null, 0f, null);
		}
	}

	// Token: 0x040056E4 RID: 22244
	private TeleportDragonLand _teleport;
}
