using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C52 RID: 3154
public class CollectableElementToGUI : MonoBehaviour
{
	// Token: 0x06005E90 RID: 24208 RVA: 0x001B3A48 File Offset: 0x001B1C48
	private void Start()
	{
		if (GameController.instance.GuiMain != null)
		{
			this.MoveElementToGUI();
		}
	}

	// Token: 0x06005E91 RID: 24209 RVA: 0x001B3A68 File Offset: 0x001B1C68
	private void MoveElementToGUI()
	{
		if (this.SpawnParticlePicked)
		{
			if (this.particleType == ParticleManager.ParticleType.ITEM)
			{
				ParticleManager.Instance.SpawnParticle(this.particleType, base.transform.position, -1);
			}
			else if (!ScreenResolution.Instance.IsLowResolution)
			{
				ParticleManager.Instance.SpawnParticle(this.particleType, base.transform.position, -1);
			}
		}
		if (this.CoinSound && this.SoundActive)
		{
			MasterAudio.PlaySoundAndForget("GPCoinSpawn", 1f, null, 0f, null);
		}
		else if (this.SoundActive)
		{
			MasterAudio.PlaySoundAndForget("GPExtraItem", 1f, null, 0f, null);
		}
		CollectableItemEffect collectableItemEffect = base.gameObject.AddComponent<CollectableItemEffect>();
		collectableItemEffect.ForwardCam = this.forwardCam;
		collectableItemEffect.TimeToPlaceUI = this.timeToPlaceUI;
		collectableItemEffect.RotationSpeed = this.speed;
		collectableItemEffect.SetFinishAction(new OnFinishAction(this.PlaceItem));
		collectableItemEffect.SetPositionAction(new CollectableItemEffect.OnCalculateDestPosition(this.PositionWidget));
		base.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
	}

	// Token: 0x06005E92 RID: 24210 RVA: 0x001B3BA8 File Offset: 0x001B1DA8
	private void PlaceItem()
	{
		if (this.onFinishAction != null)
		{
			this.onFinishAction();
		}
	}

	// Token: 0x06005E93 RID: 24211 RVA: 0x001B3BC0 File Offset: 0x001B1DC0
	public Vector3 PositionWidget()
	{
		Vector3 result = Vector3.zero;
		if (GameController.instance.GuiMain.MyCamera != null)
		{
			result = GameController.instance.GuiMain.MyCamera.WorldToViewportPoint(this.targetWidget.transform.position);
		}
		return result;
	}

	// Token: 0x04004F53 RID: 20307
	public bool SpawnParticlePicked = true;

	// Token: 0x04004F54 RID: 20308
	public GameObject targetWidget;

	// Token: 0x04004F55 RID: 20309
	public OnFinishAction onFinishAction;

	// Token: 0x04004F56 RID: 20310
	public float timeToPlaceUI = 1.5f;

	// Token: 0x04004F57 RID: 20311
	public float speed = 60f;

	// Token: 0x04004F58 RID: 20312
	public float forwardCam = 19f;

	// Token: 0x04004F59 RID: 20313
	public ParticleManager.ParticleType particleType = ParticleManager.ParticleType.ITEM;

	// Token: 0x04004F5A RID: 20314
	public bool CoinSound;

	// Token: 0x04004F5B RID: 20315
	public bool SoundActive = true;
}
