using System;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000CF0 RID: 3312
public class GachaScene : MonoBehaviour
{
	// Token: 0x0600621C RID: 25116 RVA: 0x001CA8D0 File Offset: 0x001C8AD0
	private void Awake()
	{
		ServiceLocator.Instance.LoadingManager.LoadedLevelBc("gatcha_scene_02");
		NodemapScenesController.Instance.Gachascene = this;
		NodemapScenesController.Instance.LoadGachaUI();
	}

	// Token: 0x0600621D RID: 25117 RVA: 0x001CA908 File Offset: 0x001C8B08
	private void Start()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.GIFT_CONTROLLER_CONSTANT).CreatePool(1);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.GIFT_CONTROLLER).CreatePool(1);
		SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked = false;
		UIController.Instance.HideTopBlockScreen();
	}

	// Token: 0x0600621E RID: 25118 RVA: 0x001CA954 File Offset: 0x001C8B54
	public void StopWellEffects()
	{
		if (this.FreeWellParticleSystem != null)
		{
			this.FreeWellParticleSystem.Stop();
		}
	}

	// Token: 0x0600621F RID: 25119 RVA: 0x001CA974 File Offset: 0x001C8B74
	public void StartWellEffects()
	{
		if (this.FreeWellParticleSystem != null)
		{
			this.FreeWellParticleSystem.gameObject.SetActive(true);
			this.FreeWellParticleSystem.Play();
		}
	}

	// Token: 0x040053DE RID: 21470
	public GameObject rootGO;

	// Token: 0x040053DF RID: 21471
	public ParticleSystem FreeWellParticleSystem;
}
