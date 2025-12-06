using System;
using UnityEngine;

// Token: 0x020009D4 RID: 2516
public class DragonIceExpansiveTrigger : MonoBehaviour
{
	// Token: 0x06004A65 RID: 19045 RVA: 0x0014B39C File Offset: 0x0014959C
	private void OnEnable()
	{
		this._maxTime = base.transform.parent.parent.GetComponent<DragonIceExpansive>().TimeDisappearParticle;
		this._MaxSize = base.transform.parent.parent.GetComponent<DragonIceExpansive>().DistanceToDeath;
		this._deltaTime = 0f;
		this._sphere = (base.GetComponent<Collider>() as SphereCollider);
	}

	// Token: 0x06004A66 RID: 19046 RVA: 0x0014B408 File Offset: 0x00149608
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Enemy" && PrototypeHelper.IsEnemy(other.gameObject) && !other.GetComponent<IEnemy>().IsDead())
		{
			base.transform.parent.parent.GetComponent<DragonIceExpansiveDeath>().OnFlameEnemy(other);
		}
		else if (other.tag == "Boxes")
		{
			base.transform.parent.parent.GetComponent<DragonIceExpansiveDeath>().OnFlameBoxes(other);
		}
		else
		{
			DestroyableObject component = other.GetComponent<DestroyableObject>();
			if (component)
			{
				base.transform.parent.parent.GetComponent<DragonIceExpansiveDeath>().OnIceDestroyableElement(component);
			}
		}
	}

	// Token: 0x06004A67 RID: 19047 RVA: 0x0014B4D4 File Offset: 0x001496D4
	private void Update()
	{
		this._deltaTime += Time.deltaTime;
		if (this._sphere)
		{
			this._sphere.radius = Mathf.Lerp(this._startRadius, this._MaxSize, this._deltaTime / this._maxTime);
		}
	}

	// Token: 0x04003A0B RID: 14859
	private float _MaxSize = 5f;

	// Token: 0x04003A0C RID: 14860
	private float _startRadius = 0.5f;

	// Token: 0x04003A0D RID: 14861
	private float _deltaTime;

	// Token: 0x04003A0E RID: 14862
	private float _maxTime = 0.1f;

	// Token: 0x04003A0F RID: 14863
	private SphereCollider _sphere;
}
