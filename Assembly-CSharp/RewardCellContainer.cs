using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000AC3 RID: 2755
public class RewardCellContainer : MonoBehaviour
{
	// Token: 0x0600516B RID: 20843 RVA: 0x00176EA8 File Offset: 0x001750A8
	public void Init(ResourceData reward, float timeToMove, Color32 textColor, Vector3 scale3D, string useSound, bool onlyRotate = false, Action callback = null)
	{
		this._reward = reward;
		this._callback = callback;
		this.Label.color = textColor;
		this.Label.SetKey("tid_gacha_reward_name", false, new string[]
		{
			GameResourcesManager.GetResourceNotLocalized(this._reward),
			PrototypeHelper.FormatValueWithPoints(this._reward.Value)
		});
		this.DummyPoint.transform.localPosition = 150f * Vector3.back;
		string gachaPrefab = GameResourcesManager.GetGachaPrefab(this._reward.TypeResource, this._reward.Type);
		this._rewardGO = NGUITools.AddChild(this.DummyPoint, Resources.Load(gachaPrefab) as GameObject);
		if (this._rewardGO != null)
		{
			this._rewardGO.transform.ChangeLayerAndChildrens(this.DummyPoint.layer);
			if (reward.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
			{
				this._rewardGO.transform.localScale = scale3D * 0.9f;
			}
			else
			{
				this._rewardGO.transform.localScale = scale3D;
			}
			if (timeToMove > 0f)
			{
				GiftAppearEffect giftAppearEffect = this._rewardGO.AddComponent<GiftAppearEffect>();
				giftAppearEffect.EffectTime = timeToMove;
				giftAppearEffect.OnFinishAction = delegate()
				{
					this.TriggerCallback();
				};
			}
			if (onlyRotate)
			{
				this.OnlyRorateReward();
			}
			if (!string.IsNullOrEmpty(useSound))
			{
				MasterAudio.PlaySoundAndForget(useSound, 1f, null, 0f, null);
			}
		}
		else
		{
			this.TriggerCallback();
		}
	}

	// Token: 0x0600516C RID: 20844 RVA: 0x00177040 File Offset: 0x00175240
	public void DoubleReward()
	{
		this.Animate3DReward();
		this.InstantiateParticlesExplosion();
		this.InstantiateDoubledText();
		this.IncrementRewardLabel();
	}

	// Token: 0x0600516D RID: 20845 RVA: 0x0017705C File Offset: 0x0017525C
	private void Animate3DReward()
	{
		TweenScale component = this.DummyPoint.GetComponent<TweenScale>();
		if (component != null)
		{
			component.enabled = true;
			component.PlayForward();
		}
	}

	// Token: 0x0600516E RID: 20846 RVA: 0x00177090 File Offset: 0x00175290
	private void OnlyRorateReward()
	{
		TweenPosition component = this.DummyPoint.GetComponent<TweenPosition>();
		if (component != null)
		{
			component.enabled = true;
			component.PlayForward();
		}
		TweenRotation component2 = this.DummyPoint.GetComponent<TweenRotation>();
		if (component2 != null)
		{
			component2.enabled = true;
			component2.PlayForward();
		}
	}

	// Token: 0x0600516F RID: 20847 RVA: 0x001770E8 File Offset: 0x001752E8
	private void InstantiateParticlesExplosion()
	{
		GameObject gameObject = NGUITools.AddChild(this.DummyPoint, Resources.Load("PFX_giftbox_appears") as GameObject);
		gameObject.transform.ChangeLayerAndChildrens(this.DummyPoint.layer);
		gameObject.transform.localRotation = Quaternion.LookRotation(Vector3.up);
		gameObject.transform.localPosition = 150f * Vector3.back;
		gameObject.transform.localScale = new Vector3(100f, 100f, 100f);
		UnityEngine.Object.Destroy(gameObject, 2f);
		MasterAudio.PlaySoundAndForget("EFGatchaPrize", 1f, null, 0f, null);
	}

	// Token: 0x06005170 RID: 20848 RVA: 0x001771A0 File Offset: 0x001753A0
	private void InstantiateDoubledText()
	{
		GameObject gameObject = NGUITools.AddChild(this.Label.gameObject, Resources.Load("PanelFeedDoubleReward") as GameObject);
		gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer5);
		gameObject.transform.localScale = new Vector3(3f, 3f, 3f);
		gameObject.transform.GetComponentInChildren<UILabel>().SetKey("tid_gacha_double_reward_multiplier", false);
	}

	// Token: 0x06005171 RID: 20849 RVA: 0x00177214 File Offset: 0x00175414
	private void IncrementRewardLabel()
	{
		CountController component = this.Label.gameObject.GetComponent<CountController>();
		if (component != null)
		{
			component.timeToCount = 0.6f;
			component.Init(this._reward.Value, this._reward.Value * 2, "tid_gacha_reward_name", this._reward, null);
		}
	}

	// Token: 0x06005172 RID: 20850 RVA: 0x00177274 File Offset: 0x00175474
	private void TriggerCallback()
	{
		if (this._callback != null)
		{
			this._callback();
		}
	}

	// Token: 0x06005173 RID: 20851 RVA: 0x0017728C File Offset: 0x0017548C
	private void OnDestroy()
	{
		this._callback = null;
		if (this._rewardGO != null)
		{
			UnityEngine.Object.Destroy(this._rewardGO);
		}
	}

	// Token: 0x040041E4 RID: 16868
	public GameObject DummyPoint;

	// Token: 0x040041E5 RID: 16869
	public UILabel Label;

	// Token: 0x040041E6 RID: 16870
	private GameObject _rewardGO;

	// Token: 0x040041E7 RID: 16871
	private ResourceData _reward;

	// Token: 0x040041E8 RID: 16872
	private Action _callback;
}
