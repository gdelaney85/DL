using System;
using UnityEngine;

// Token: 0x02000B83 RID: 2947
public class FootBallTrigger : MonoBehaviour
{
	// Token: 0x060058FE RID: 22782 RVA: 0x0019474C File Offset: 0x0019294C
	private void Start()
	{
		this.FootballRG = base.transform.parent.GetComponent<Rigidbody>();
	}

	// Token: 0x060058FF RID: 22783 RVA: 0x00194764 File Offset: 0x00192964
	private void OnTriggerStay(Collider other)
	{
		DragonCharacterController component = other.GetComponent<DragonCharacterController>();
		if (component != null)
		{
			Vector3 vector = base.transform.position - other.transform.position;
			this.FootballRG.AddForce(vector.normalized * 5f);
		}
	}

	// Token: 0x04004A33 RID: 18995
	private const float kImpactForce = 5f;

	// Token: 0x04004A34 RID: 18996
	private Rigidbody FootballRG;
}
