using System;
using UnityEngine;

// Token: 0x02000A31 RID: 2609
public class ParticleSpeedDragon : MonoBehaviour
{
	// Token: 0x06004D39 RID: 19769 RVA: 0x0015B2B0 File Offset: 0x001594B0
	private void Update()
	{
		if (this.Dragon != null && !this.ForceMaxVelocity)
		{
			Vector3 movementVector = this.Dragon.GetDragon().DragonMovementController.GetMovementVector();
			Vector2 vector = new Vector2(movementVector.x, movementVector.z);
			this.CheckMaxVelocity(vector.magnitude);
		}
		else if (this.Dragon != null)
		{
			this.ForceMaxParticleVelocity();
		}
	}

	// Token: 0x06004D3A RID: 19770 RVA: 0x0015B324 File Offset: 0x00159524
	public void ForceMaxParticleVelocity()
	{
		Color startColor = base.GetComponent<ParticleSystem>().startColor;
		startColor.a = 1f;
		base.GetComponent<ParticleSystem>().startColor = startColor;
	}

	// Token: 0x06004D3B RID: 19771 RVA: 0x0015B358 File Offset: 0x00159558
	public void CheckMaxVelocity(float perctMovementMax)
	{
		Color startColor = base.GetComponent<ParticleSystem>().startColor;
		if ((double)perctMovementMax <= 0.94)
		{
			startColor.a = 0f;
		}
		else
		{
			startColor.a = Mathf.Lerp(startColor.a, Mathf.Min(perctMovementMax, 1f), 0.1f);
		}
		base.GetComponent<ParticleSystem>().startColor = startColor;
	}

	// Token: 0x04003C8A RID: 15498
	[HideInInspector]
	public ProxyPlayer Dragon;

	// Token: 0x04003C8B RID: 15499
	[HideInInspector]
	public bool ForceMaxVelocity;
}
