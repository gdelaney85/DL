using System;
using UnityEngine;

// Token: 0x02000A33 RID: 2611
public class ParticleTurbo : MonoBehaviour
{
	// Token: 0x06004D3F RID: 19775 RVA: 0x0015B404 File Offset: 0x00159604
	private void Update()
	{
		if (this.Dragon != null)
		{
			Vector3 movementVector = this.Dragon.GetDragon().DragonMovementController.GetMovementVector();
			Vector2 vector = new Vector2(movementVector.x, movementVector.z);
			this._cloneMaterial = new Material(base.GetComponentInChildren<MeshRenderer>().sharedMaterial);
			base.GetComponentInChildren<MeshRenderer>().sharedMaterial = this._cloneMaterial;
			this.CheckMaxVelocity(vector.magnitude);
		}
	}

	// Token: 0x06004D40 RID: 19776 RVA: 0x0015B47C File Offset: 0x0015967C
	public void CheckMaxVelocity(float perctMovementMax)
	{
		Color color = base.GetComponent<ParticleSystem>().startColor;
		color.a = Mathf.Min(perctMovementMax, 1f);
		base.GetComponent<ParticleSystem>().startColor = color;
		color = this._cloneMaterial.color;
		color.a = Mathf.Lerp(color.a, 0.23529412f * perctMovementMax, 0.1f);
		this._cloneMaterial.color = color;
	}

	// Token: 0x04003C8C RID: 15500
	[HideInInspector]
	public ProxyPlayer Dragon;

	// Token: 0x04003C8D RID: 15501
	private Material _cloneMaterial;
}
