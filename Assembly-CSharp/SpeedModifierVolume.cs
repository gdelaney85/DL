using System;
using UnityEngine;

// Token: 0x02000B8B RID: 2955
public class SpeedModifierVolume : MonoBehaviour
{
	// Token: 0x0600592F RID: 22831 RVA: 0x00195B34 File Offset: 0x00193D34
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.GetComponent<DragonCharacterController>().DragonMovementController.AddSpeedModifier(this);
		}
		else if (other.CompareTag("Enemy"))
		{
			IEnemy component = other.GetComponent<IEnemy>();
			if (component)
			{
				component.AddSpeedModifier(this);
			}
		}
	}

	// Token: 0x06005930 RID: 22832 RVA: 0x00195B90 File Offset: 0x00193D90
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.GetComponent<DragonCharacterController>().DragonMovementController.RemoveSpeedModifier(this);
		}
		else if (other.CompareTag("Enemy"))
		{
			IEnemy component = other.GetComponent<IEnemy>();
			if (component)
			{
				component.RemoveSpeedModifier(this);
			}
		}
	}

	// Token: 0x04004A8B RID: 19083
	public float SpeedFactor = 1f;

	// Token: 0x04004A8C RID: 19084
	[Tooltip("If two Speed Modifier Volumes have the same ID they will just act as the same (They Won't overlap)")]
	public int ModifierId;
}
