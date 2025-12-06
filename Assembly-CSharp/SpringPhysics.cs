using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C9E RID: 3230
public class SpringPhysics : MonoBehaviour
{
	// Token: 0x06005FE4 RID: 24548 RVA: 0x001BC43C File Offset: 0x001BA63C
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag.Contains("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			component.DragonMovementController.ClearPhysicsForce();
			component.DragonMovementController.AddPhysicForce(new PhysicForce(this.Force));
			base.transform.parent.GetComponent<Animator>().SetTrigger("trampoline");
			MasterAudio.PlaySound3DAtVector3AndForget("GPElementSpring", base.transform.position, 1f, null, 0f, null);
		}
	}

	// Token: 0x06005FE5 RID: 24549 RVA: 0x001BC4CC File Offset: 0x001BA6CC
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.black;
		Gizmos.DrawLine(base.transform.position, base.transform.position + this.Force.Force);
	}

	// Token: 0x040050F3 RID: 20723
	public PhysicForce Force;
}
