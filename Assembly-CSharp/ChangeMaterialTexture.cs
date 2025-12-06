using System;
using UnityEngine;

// Token: 0x02000B96 RID: 2966
public class ChangeMaterialTexture : MonoBehaviour
{
	// Token: 0x06005954 RID: 22868 RVA: 0x00196508 File Offset: 0x00194708
	private void Start()
	{
		Material material = UnityEngine.Object.Instantiate<Material>(this.MyMaterial);
		material.mainTexture = this.NewTexture;
		MeshRenderer component = base.GetComponent<MeshRenderer>();
		Material[] materials = component.materials;
		Material[] array = new Material[materials.Length];
		for (int i = 0; i < materials.Length; i++)
		{
			if (materials[i].name.Contains(this.MyMaterial.name))
			{
				array[i] = material;
			}
			else
			{
				array[i] = component.materials[i];
			}
		}
		component.materials = array;
	}

	// Token: 0x04004AC3 RID: 19139
	public Material MyMaterial;

	// Token: 0x04004AC4 RID: 19140
	public Texture2D NewTexture;
}
