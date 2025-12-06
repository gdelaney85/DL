using System;
using UnityEngine;

// Token: 0x02000C4E RID: 3150
public class ChestOpenStorage : MonoBehaviour
{
	// Token: 0x06005E82 RID: 24194 RVA: 0x001B366C File Offset: 0x001B186C
	private void Start()
	{
		this.chest = base.transform;
		TutorialConfigData tutorialConfigDataById = GameData.Instance.GetTutorialConfigDataById(2);
		if (base.GetComponent<BoxCollider>())
		{
			if (UserState.Instance.ExistTutorial(tutorialConfigDataById.IdRootTutorial))
			{
				this.chest = base.transform.parent;
			}
			else
			{
				this._destroy = true;
			}
		}
		if (!this._destroy)
		{
			ParticleManager.Instance.CreatePoolParticles(ParticleGroup.CHEST);
			this.tapa = this.chest.GetChild(0).FindChild("prp_chest_lid_01");
			this.ClosedRotation = this.tapa.transform.rotation.eulerAngles;
			this.ClosedRotation.x = -90f;
			this.OpenRotation = this.ClosedRotation;
			this.OpenRotation.x = 0f;
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06005E83 RID: 24195 RVA: 0x001B3760 File Offset: 0x001B1960
	public void ChangePhaseClose()
	{
		this._phaseOpening = ChestOpenStorage.PhaseOpening.CLOSING;
		this._timeCount = 0f;
		this._showDestroyAnimation = true;
	}

	// Token: 0x06005E84 RID: 24196 RVA: 0x001B377C File Offset: 0x001B197C
	private void Update()
	{
		if (this._phaseOpening != ChestOpenStorage.PhaseOpening.NONE)
		{
			this._timeCount += Time.deltaTime;
			Vector3 euler = Vector3.zero;
			float num = this.TimeToOpen;
			if (this._phaseOpening == ChestOpenStorage.PhaseOpening.OPENING)
			{
				euler = Vector3.Lerp(this.ClosedRotation, this.OpenRotation, this._timeCount / num);
			}
			else
			{
				num /= 2f;
				euler = Vector3.Lerp(this.OpenRotation, this.ClosedRotation, this._timeCount / num);
			}
			this.tapa.rotation = Quaternion.Euler(euler);
			if (this._timeCount >= num)
			{
				if (this._phaseOpening == ChestOpenStorage.PhaseOpening.OPENING)
				{
					this.CheckRecommended();
					if (TutorialManager.Instance.CheckIsLoadTutorials(false, TutorialManager.Tutorials.BOOSTER_CHEST, new TutorialManager.CallBackEndTutorial(this.EnableDragon)))
					{
						EventTrackerHelper.Funnel("GameEvent", 6005);
						IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
					}
				}
				else
				{
					IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
					SharedDataDragon.Instance.Chest = null;
					BoxCollider component = base.GetComponent<BoxCollider>();
					if (component)
					{
						component.enabled = false;
					}
					if (this._showDestroyAnimation)
					{
						this.chest.gameObject.AddComponent<ChestDestroy>();
					}
				}
				this._phaseOpening = ChestOpenStorage.PhaseOpening.NONE;
			}
		}
	}

	// Token: 0x06005E85 RID: 24197 RVA: 0x001B38DC File Offset: 0x001B1ADC
	private void CheckRecommended()
	{
		if (this.idRecommended != -1)
		{
			SharedDataDragon.Instance.IdRecommendedItem = this.idRecommended;
		}
	}

	// Token: 0x06005E86 RID: 24198 RVA: 0x001B38FC File Offset: 0x001B1AFC
	private void OnTriggerEnter(Collider other)
	{
		if (!this._collided && other.tag == "Player")
		{
			SharedDataDragon.Instance.Chest = this;
			other.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
			this._phaseOpening = ChestOpenStorage.PhaseOpening.OPENING;
			this._timeCount = 0f;
			this._timeCount = 0f;
			this._collided = true;
		}
	}

	// Token: 0x06005E87 RID: 24199 RVA: 0x001B396C File Offset: 0x001B1B6C
	private void EnableDragon()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
	}

	// Token: 0x04004F44 RID: 20292
	public int idRecommended;

	// Token: 0x04004F45 RID: 20293
	private ChestOpenStorage.PhaseOpening _phaseOpening;

	// Token: 0x04004F46 RID: 20294
	private float TimeToOpen = 0.5f;

	// Token: 0x04004F47 RID: 20295
	private float _timeCount;

	// Token: 0x04004F48 RID: 20296
	private Transform tapa;

	// Token: 0x04004F49 RID: 20297
	private Vector3 ClosedRotation;

	// Token: 0x04004F4A RID: 20298
	private Vector3 OpenRotation;

	// Token: 0x04004F4B RID: 20299
	private bool _collided;

	// Token: 0x04004F4C RID: 20300
	private bool _destroy;

	// Token: 0x04004F4D RID: 20301
	private bool _showDestroyAnimation;

	// Token: 0x04004F4E RID: 20302
	private Transform chest;

	// Token: 0x02000C4F RID: 3151
	private enum PhaseOpening
	{
		// Token: 0x04004F50 RID: 20304
		NONE,
		// Token: 0x04004F51 RID: 20305
		OPENING,
		// Token: 0x04004F52 RID: 20306
		CLOSING
	}
}
