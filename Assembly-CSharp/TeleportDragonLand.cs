using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000D55 RID: 3413
public class TeleportDragonLand : MonoBehaviour
{
	// Token: 0x06006553 RID: 25939 RVA: 0x001DBA58 File Offset: 0x001D9C58
	private void Awake()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			if (base.transform.GetChild(i).name.Contains("Teleport Origin"))
			{
				this._dumyPortal = base.transform.GetChild(i);
			}
			else if (base.transform.GetChild(i).name.Contains("Teleport Goal"))
			{
				this._dumyPlayer = base.transform.GetChild(i);
			}
		}
	}

	// Token: 0x06006554 RID: 25940 RVA: 0x001DBAEC File Offset: 0x001D9CEC
	public void EnablePortal(bool enable)
	{
		this._dumyPortal.gameObject.SetActive(enable);
	}

	// Token: 0x06006555 RID: 25941 RVA: 0x001DBB00 File Offset: 0x001D9D00
	public void FadeSprite()
	{
		CameraController.Instance.FadeOut(this.FadeOutTime, new EventDelegate.Callback(this.FadeActionAndOut));
	}

	// Token: 0x06006556 RID: 25942 RVA: 0x001DBB20 File Offset: 0x001D9D20
	public void CheckUsesTeleport()
	{
		this._currentUses++;
		if (this.NumUses == this._currentUses)
		{
			this.EnablePortal(false);
		}
	}

	// Token: 0x06006557 RID: 25943 RVA: 0x001DBB54 File Offset: 0x001D9D54
	private void FadeActionAndOut()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonInputsController.GetJoystickController().DeactivateCurrentJoystick(false);
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(true);
		}
		base.StartCoroutine(this.FadeAction());
	}

	// Token: 0x06006558 RID: 25944 RVA: 0x001DBBAC File Offset: 0x001D9DAC
	private IEnumerator FadeAction()
	{
		DragonCharacterController dcc = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		dcc.transform.position = this._dumyPlayer.position + Vector3.up * 0.5f;
		dcc.transform.rotation = this._dumyPlayer.rotation;
		yield return new WaitForSeconds(this.BlackTime);
		CameraController.Instance.FadeIn(this.FadeInTime, new EventDelegate.Callback(this.Finished));
		yield break;
	}

	// Token: 0x06006559 RID: 25945 RVA: 0x001DBBC8 File Offset: 0x001D9DC8
	private void Finished()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, dragon.transform.position, dragon.transform.rotation, -1);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonInputsController.GetJoystickController().ActivateCurrentJoystick(false);
		dragon.DragonInputsController.IgnoreInput = false;
		MasterAudio.PlaySoundAndForget("MPBoosterTeleport", 1f, null, 0f, null);
	}

	// Token: 0x040056DD RID: 22237
	[Tooltip("If Num Uses is 0 , the use is infinite")]
	public int NumUses;

	// Token: 0x040056DE RID: 22238
	public float FadeOutTime = 0.2f;

	// Token: 0x040056DF RID: 22239
	public float BlackTime = 0.5f;

	// Token: 0x040056E0 RID: 22240
	public float FadeInTime = 0.2f;

	// Token: 0x040056E1 RID: 22241
	private Transform _dumyPortal;

	// Token: 0x040056E2 RID: 22242
	private Transform _dumyPlayer;

	// Token: 0x040056E3 RID: 22243
	private int _currentUses;
}
