using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C9B RID: 3227
public class SpringParabolic : MonoBehaviour
{
	// Token: 0x06005FDE RID: 24542 RVA: 0x001BC258 File Offset: 0x001BA458
	private void OnTriggerEnter(Collider other)
	{
		DragonCharacterController component = other.GetComponent<DragonCharacterController>();
		if (component)
		{
			ParabolicMovement parabolicMovement = component.gameObject.AddComponent<ParabolicMovement>();
			parabolicMovement.StartMovement(this._params);
			base.transform.parent.GetComponent<Animator>().SetTrigger("trampoline");
			MasterAudio.PlaySound3DAtVector3AndForget("GPElementSpring", base.transform.position, 1f, null, 0f, null);
		}
	}

	// Token: 0x06005FDF RID: 24543 RVA: 0x001BC2D4 File Offset: 0x001BA4D4
	private void OnDrawGizmos()
	{
		if (this._params != null && this._params.Dest != null)
		{
			int num = 50;
			Gizmos.color = Color.black;
			Vector3 from = base.transform.position;
			for (int i = 1; i <= num; i++)
			{
				Vector3 vector = Vector3.Lerp(base.transform.position, this._params.Dest.transform.position, (float)i / (float)num);
				vector.y += Mathf.Sin(3.1415927f * ((float)i / (float)num)) * this._params.Height;
				Gizmos.DrawLine(from, vector);
				from = vector;
			}
		}
	}

	// Token: 0x040050E8 RID: 20712
	public SpringParabolicParams _params;
}
