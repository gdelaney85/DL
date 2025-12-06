using System;
using UnityEngine;

// Token: 0x02000A29 RID: 2601
public class EffectStarsDragon : MonoBehaviour
{
	// Token: 0x06004D11 RID: 19729 RVA: 0x0015A2F8 File Offset: 0x001584F8
	public void AppearParticle()
	{
		this._particle = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN_COIN, base.transform.position, -1);
		this._particle.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel5"));
		this._particle.transform.parent = base.transform;
		this._particle.transform.localPosition = Vector3.zero;
		this._particle.transform.localScale = Vector3.one;
	}

	// Token: 0x06004D12 RID: 19730 RVA: 0x0015A380 File Offset: 0x00158580
	private void OnDisable()
	{
		UITweener[] components = base.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			if (uitweener != null)
			{
				UnityEngine.Object.Destroy(uitweener);
			}
		}
		base.transform.localScale = Vector3.one;
		base.transform.rotation = Quaternion.identity;
		if (this._particle != null)
		{
			UnityEngine.Object.Destroy(this._particle);
		}
	}

	// Token: 0x04003C69 RID: 15465
	private GameObject _particle;
}
