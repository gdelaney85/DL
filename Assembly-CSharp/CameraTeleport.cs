using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020008F7 RID: 2295
public class CameraTeleport : MonoBehaviour
{
	// Token: 0x060040B5 RID: 16565 RVA: 0x00119370 File Offset: 0x00117570
	private void Awake()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			if (base.transform.GetChild(i).name.Contains("portal"))
			{
				this._dumyPortal = base.transform.GetChild(i);
			}
			else if (base.transform.GetChild(i).name.Contains("destination"))
			{
				this._dumyPlayer = base.transform.GetChild(i);
			}
			else if (base.transform.GetChild(i).name.Contains("Orientation"))
			{
				this._dummyCamera = base.transform.GetChild(i);
			}
		}
	}

	// Token: 0x060040B6 RID: 16566 RVA: 0x0011943C File Offset: 0x0011763C
	public void EnablePortal(bool enable)
	{
		this._dumyPortal.gameObject.SetActive(enable);
	}

	// Token: 0x060040B7 RID: 16567 RVA: 0x00119450 File Offset: 0x00117650
	public void FadeSprite()
	{
		CameraController.Instance.FadeOut(this.FadeSpeed, new EventDelegate.Callback(this.FadeActionAndOut));
	}

	// Token: 0x060040B8 RID: 16568 RVA: 0x00119470 File Offset: 0x00117670
	private void FadeActionAndOut()
	{
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(true);
		}
		base.StartCoroutine(this.FadeAction());
	}

	// Token: 0x060040B9 RID: 16569 RVA: 0x001194A8 File Offset: 0x001176A8
	private IEnumerator FadeAction()
	{
		DragonCharacterController dcc = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (this.NeedSavePosition)
		{
			CameraController.Instance.SaveState();
			IGameController.IGCInstance.RestartController.ForceZoneUnsafeBySecretRoom = true;
		}
		CameraController.Instance.RestoreFov();
		CameraController.Instance.MoveCamera(this._dummyCamera);
		dcc.transform.position = this._dumyPlayer.position + Vector3.up * 0.5f;
		dcc.transform.rotation = this._dumyPlayer.rotation;
		yield return new WaitForSeconds(0.1f);
		if (!this.NeedSavePosition && !this.GoToSecretRoom)
		{
			CameraController.Instance.RestoreCamera();
			IGameController.IGCInstance.RestartController.ForceZoneUnsafeBySecretRoom = false;
		}
		yield return new WaitForSeconds(this.TimeInFade - 0.1f);
		CameraController.Instance.FadeIn(this.FadeSpeed, new EventDelegate.Callback(this.Finished));
		yield break;
	}

	// Token: 0x060040BA RID: 16570 RVA: 0x001194C4 File Offset: 0x001176C4
	private void Finished()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		dragon.DragonInputsController.GetJoystickController().ActivateCurrentJoystick(false);
		CameraTeleportEffect cameraTeleportEffect = this.CameraTeleportEffect;
		if (cameraTeleportEffect == CameraTeleportEffect.SHOW_DIRECTLY_WITH_EFFECT)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, dragon.transform.position, dragon.transform.rotation, -1);
		}
		dragon.DragonInputsController.IgnoreInput = false;
		MasterAudio.PlaySoundAndForget("MPBoosterTeleport", 1f, null, 0f, null);
		this._entered = false;
	}

	// Token: 0x0400337E RID: 13182
	public CameraTeleportEffect CameraTeleportEffect;

	// Token: 0x0400337F RID: 13183
	public bool CanTeleport = true;

	// Token: 0x04003380 RID: 13184
	public float FadeSpeed = 0.2f;

	// Token: 0x04003381 RID: 13185
	public float TimeInFade = 0.5f;

	// Token: 0x04003382 RID: 13186
	public CameraTeleportUses NumUses = CameraTeleportUses.INFINITE;

	// Token: 0x04003383 RID: 13187
	public bool FadeUsingMentor;

	// Token: 0x04003384 RID: 13188
	public bool UseTimeSecretRoom;

	// Token: 0x04003385 RID: 13189
	public bool NeedSavePosition;

	// Token: 0x04003386 RID: 13190
	public bool GoToSecretRoom;

	// Token: 0x04003387 RID: 13191
	private Transform _dumyPortal;

	// Token: 0x04003388 RID: 13192
	private Transform _dumyPlayer;

	// Token: 0x04003389 RID: 13193
	private Transform _dummyCamera;

	// Token: 0x0400338A RID: 13194
	[HideInInspector]
	public bool _entered;

	// Token: 0x0400338B RID: 13195
	[HideInInspector]
	public int _numUses;
}
