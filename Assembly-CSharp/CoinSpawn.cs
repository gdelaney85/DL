using System;
using UnityEngine;

// Token: 0x02000D46 RID: 3398
public class CoinSpawn : MonoBehaviour
{
	// Token: 0x060064B9 RID: 25785 RVA: 0x001D9980 File Offset: 0x001D7B80
	private void Update()
	{
		base.transform.Rotate(Vector3.up * Time.deltaTime * 360f);
		this._deltaTime += Time.deltaTime;
		if (!this._end)
		{
			if (this._deltaTime < this.time)
			{
				base.transform.position += this.directionSpawn * this._spawnOffset * Time.deltaTime * this.time;
			}
			else
			{
				CollectableElementToGUI collectableElementToGUI = base.gameObject.AddComponent<CollectableElementToGUI>();
				collectableElementToGUI.targetWidget = GameController.instance.GuiMain.CoinsSpriteGO;
				collectableElementToGUI.onFinishAction = new OnFinishAction(this.SpawnParticle);
				collectableElementToGUI.SpawnParticlePicked = false;
				collectableElementToGUI.timeToPlaceUI = this.timeToPlaceUI;
				collectableElementToGUI.speed = this.speedSinceWidget;
				collectableElementToGUI.SoundActive = this.sound;
				collectableElementToGUI.CoinSound = true;
				this._end = true;
				if (collectableElementToGUI.targetWidget != null)
				{
					this._finalTarget = collectableElementToGUI.targetWidget.transform;
				}
			}
		}
	}

	// Token: 0x060064BA RID: 25786 RVA: 0x001D9AB0 File Offset: 0x001D7CB0
	private void SpawnParticle()
	{
		GameController.instance.CoinPicked();
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FRUIT_GUI, base.transform.position, -1);
		if (gameObject != null)
		{
			gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
			gameObject.transform.parent = this._finalTarget;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale *= 0.25f;
		}
		base.GetComponent<MeshRenderer>().enabled = false;
	}

	// Token: 0x0400568E RID: 22158
	public float _spawnOffset = 2f;

	// Token: 0x0400568F RID: 22159
	public Vector3 directionSpawn = Vector3.up;

	// Token: 0x04005690 RID: 22160
	public float time = 2f;

	// Token: 0x04005691 RID: 22161
	public float speedSinceWidget = 60f;

	// Token: 0x04005692 RID: 22162
	public float timeToPlaceUI = 1.5f;

	// Token: 0x04005693 RID: 22163
	private Transform _finalTarget;

	// Token: 0x04005694 RID: 22164
	[HideInInspector]
	public bool sound = true;

	// Token: 0x04005695 RID: 22165
	private float _deltaTime;

	// Token: 0x04005696 RID: 22166
	private bool _end;
}
