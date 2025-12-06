using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000A2A RID: 2602
public class EnemyPuffAuras : MonoBehaviour
{
	// Token: 0x06004D14 RID: 19732 RVA: 0x0015A404 File Offset: 0x00158604
	private void OnEnable()
	{
		if (!this._particle)
		{
			base.StartCoroutine(this.OnShowParticle());
		}
	}

	// Token: 0x06004D15 RID: 19733 RVA: 0x0015A424 File Offset: 0x00158624
	private IEnumerator OnShowParticle()
	{
		yield return new WaitForSeconds(0.1f);
		if (!this._particle)
		{
			this.EnableParticle();
		}
		yield break;
	}

	// Token: 0x06004D16 RID: 19734 RVA: 0x0015A440 File Offset: 0x00158640
	private void EnableParticle()
	{
		this._particle = (UnityEngine.Object.Instantiate(Resources.Load("PFX_SpecialItem_Hint")) as GameObject);
		this._particle.transform.parent = base.transform;
		this._particle.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("TransparentFX"));
		RaycastHit raycastHit;
		if (PhysicsHelper.DetectShadowPosition(base.transform, out raycastHit))
		{
			if (base.gameObject.GetComponent<EnemyFly>())
			{
				this._particle.transform.localPosition = -Vector3.up * 0.65f;
			}
			else if (base.gameObject.name.Contains("EN_"))
			{
				this._particle.transform.localPosition = Vector3.up * 0.05f;
			}
			else
			{
				this._particle.transform.localPosition = Vector3.zero;
			}
		}
		Shadow componentInChildren = base.GetComponentInChildren<Shadow>();
		if (componentInChildren)
		{
			UnityEngine.Object.Destroy(componentInChildren);
		}
	}

	// Token: 0x04003C6A RID: 15466
	private const float kOffsetHeightStandard = 0.05f;

	// Token: 0x04003C6B RID: 15467
	private const float kOffsetHeightFlyers = 0.65f;

	// Token: 0x04003C6C RID: 15468
	private GameObject _particle;
}
