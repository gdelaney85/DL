using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000BCF RID: 3023
public class Brick : MonoBehaviour
{
	// Token: 0x06005AF8 RID: 23288 RVA: 0x0019DFF4 File Offset: 0x0019C1F4
	private void Start()
	{
		this.parent = base.transform.parent.gameObject;
	}

	// Token: 0x06005AF9 RID: 23289 RVA: 0x0019E00C File Offset: 0x0019C20C
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._firstEnter)
		{
			this._firstEnter = false;
			this.CatchCollectableBrick(true);
		}
	}

	// Token: 0x06005AFA RID: 23290 RVA: 0x0019E048 File Offset: 0x0019C248
	public void CatchCollectableBrick(bool applyLabelBrick = true)
	{
		GameController.instance.GameMode.SetElementToGUI(this.parent);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ITEM, this.parent.transform.position, -1);
		MasterAudio.PlaySoundAndForget("GPExtraItem", 1f, null, 0f, null);
		this.GetFinalPositionWidget();
		CollectableItemEffect collectableItemEffect = this.parent.AddComponent<CollectableItemEffect>();
		collectableItemEffect.ForwardCam = this.ForwardCam;
		collectableItemEffect.TimeToPlaceUI = 1.5f;
		collectableItemEffect.RotationSpeed = this.speed;
		collectableItemEffect.SetFinishAction(new OnFinishAction(this.PlaceItem));
		collectableItemEffect.SetPositionAction(new CollectableItemEffect.OnCalculateDestPosition(this.PositionWidget));
		GameController.instance.GuiMain.ItemsGenericVisualContainer.KTimeShown = 1.25f;
		GameController.instance.GuiMain.ItemsGenericVisualContainer.ShowAndHide();
		if (applyLabelBrick)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("LabelCollectedBrick")) as GameObject;
			gameObject.transform.parent = GameController.instance.GuiManager.containerAppearCollectedGem.transform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.GetComponent<UILabel>().text = "+" + 0 + " Brick";
		}
		this.parent.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("InGameUIEffects"));
		Shadow component = base.GetComponent<Shadow>();
		if (component)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x06005AFB RID: 23291 RVA: 0x0019E1E8 File Offset: 0x0019C3E8
	private void PlaceItem()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("Brick_GUI")) as GameObject;
		gameObject.transform.localScale = this.parent.transform.localScale;
		GameController.instance.GuiMain.ItemsGenericVisualContainer.ShowCollectableItemInWidget(gameObject, this.widget);
		GameController.instance.GameMode.RemoveElementToGUI(this.parent);
		UnityEngine.Object.Destroy(this.parent);
	}

	// Token: 0x06005AFC RID: 23292 RVA: 0x0019E260 File Offset: 0x0019C460
	private void GetFinalPositionWidget()
	{
		this.widget = GameController.instance.GuiMain.ItemsGenericVisualContainer.GetGameObjectCurrentNewWidget();
	}

	// Token: 0x06005AFD RID: 23293 RVA: 0x0019E27C File Offset: 0x0019C47C
	private Vector3 PositionWidget()
	{
		return GameController.instance.GuiMain.ItemsGenericVisualContainer.GetViewportPositionForSpawnItem(this.widget);
	}

	// Token: 0x04004BA4 RID: 19364
	private const float TimeToPlaceUI = 1.5f;

	// Token: 0x04004BA5 RID: 19365
	[HideInInspector]
	public int idSpawn;

	// Token: 0x04004BA6 RID: 19366
	private GameObject parent;

	// Token: 0x04004BA7 RID: 19367
	private float speed = 60f;

	// Token: 0x04004BA8 RID: 19368
	private float ForwardCam = 17f;

	// Token: 0x04004BA9 RID: 19369
	private bool _firstEnter = true;

	// Token: 0x04004BAA RID: 19370
	private GameObject widget;
}
