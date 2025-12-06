using System;
using UnityEngine;

// Token: 0x02000BAA RID: 2986
public class InvisibleShader : MonoBehaviour
{
	// Token: 0x0600599D RID: 22941 RVA: 0x00197CDC File Offset: 0x00195EDC
	private void Start()
	{
		Renderer component = base.transform.GetComponent<Renderer>();
		if (component)
		{
			base.transform.GetComponent<Renderer>().enabled = false;
		}
		else
		{
			MeshRenderer componentInChildren = base.transform.GetComponentInChildren<MeshRenderer>();
			if (componentInChildren)
			{
				componentInChildren.enabled = false;
			}
		}
	}

	// Token: 0x0600599E RID: 22942 RVA: 0x00197D34 File Offset: 0x00195F34
	private void OnDrawGizmos()
	{
		if (base.transform.GetComponent<Renderer>())
		{
			if (!base.transform.GetComponent<Renderer>().sharedMaterial.name.Contains("invisible"))
			{
				base.transform.GetComponent<Renderer>().sharedMaterial = (Resources.Load("Default_invisible") as Material);
			}
		}
		else
		{
			MeshRenderer componentInChildren = base.transform.GetComponentInChildren<MeshRenderer>();
			if (componentInChildren && !componentInChildren.sharedMaterial.name.Contains("invisible"))
			{
				componentInChildren.sharedMaterial = (Resources.Load("Default_invisible") as Material);
			}
		}
	}
}
