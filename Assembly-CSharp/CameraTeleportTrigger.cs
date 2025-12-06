using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020008F9 RID: 2297
public class CameraTeleportTrigger : MonoBehaviour
{
	// Token: 0x060040BE RID: 16574 RVA: 0x001195E8 File Offset: 0x001177E8
	private void Start()
	{
		this._cameraTeleport = base.transform.parent.GetComponent<CameraTeleport>();
		if (this._cameraTeleport == null)
		{
			Debug.LogError("Teleport prefab broken");
		}
	}

	// Token: 0x060040BF RID: 16575 RVA: 0x00119628 File Offset: 0x00117828
	private void OnTriggerStay(Collider other)
	{
		if (this._cameraTeleport.CanTeleport && GameController.instance != null && GameController.instance.GuiMain != null && !this._cameraTeleport._entered && other.CompareTag("Player"))
		{
			DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			this._cameraTeleport._numUses++;
			if (this._cameraTeleport.NumUses == CameraTeleportUses.ONCE)
			{
				this._cameraTeleport.EnablePortal(false);
			}
			this._cameraTeleport._entered = true;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BOOSTERTAKEN, base.transform.position, base.transform.rotation, -1);
			if (!dragon.IsGrounded)
			{
				dragon.DragonComboController.CheckBonusCombo();
			}
			dragon.DragonInputsController.GetJoystickController().DeactivateCurrentJoystick(false);
			dragon.DragonInputsController.IgnoreInput = true;
			this._cameraTeleport.FadeSprite();
			MasterAudio.PlaySoundAndForget("MPBoosterTeleport", 1f, null, 0f, null);
		}
	}

	// Token: 0x0400338C RID: 13196
	private CameraTeleport _cameraTeleport;
}
