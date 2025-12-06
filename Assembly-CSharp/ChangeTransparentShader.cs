using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D40 RID: 3392
public class ChangeTransparentShader : MonoBehaviour
{
	// Token: 0x060064AE RID: 25774 RVA: 0x001D9458 File Offset: 0x001D7658
	public void findRecursiveChilds(Transform parent, bool isDragon, Shader shader)
	{
		Renderer component = parent.gameObject.GetComponent<Renderer>();
		if (component)
		{
			Material[] materials = component.materials;
			foreach (Material material in materials)
			{
				bool flag = material.shader.name.Contains("Unlit");
				if (flag || material.shader.name.Contains("Diffuse"))
				{
					if (!isDragon)
					{
						ChangeTransparentShader.typeMaterial item;
						item.mesh = parent.gameObject;
						item.nameMaterial = material.shader.name;
						item.color = Color.black;
						if (!flag)
						{
							item.color = material.color;
						}
						this.transparentShader.Add(item);
					}
					material.shader = shader;
					float num = (!isDragon) ? 0.3f : Mathf.Abs(Mathf.Sin(Time.time * 20f));
					Color color = new Color(1f, 1f, 1f, num);
					if (isDragon)
					{
						color = new Color(1f, 1f, num, 1f);
					}
					material.SetColor("_Color", color);
				}
			}
		}
		foreach (object obj in parent)
		{
			Transform parent2 = (Transform)obj;
			this.findRecursiveChilds(parent2, isDragon, shader);
		}
	}

	// Token: 0x04005674 RID: 22132
	private List<ChangeTransparentShader.typeMaterial> transparentShader = new List<ChangeTransparentShader.typeMaterial>();

	// Token: 0x02000D41 RID: 3393
	private struct typeMaterial
	{
		// Token: 0x04005675 RID: 22133
		public GameObject mesh;

		// Token: 0x04005676 RID: 22134
		public string nameMaterial;

		// Token: 0x04005677 RID: 22135
		public Color color;
	}
}
