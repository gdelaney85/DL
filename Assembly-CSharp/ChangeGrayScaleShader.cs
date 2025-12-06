using System;
using UnityEngine;

// Token: 0x02000D3F RID: 3391
public class ChangeGrayScaleShader : MonoBehaviour
{
	// Token: 0x17000B5C RID: 2908
	// (get) Token: 0x060064AA RID: 25770 RVA: 0x001D9398 File Offset: 0x001D7598
	// (set) Token: 0x060064A9 RID: 25769 RVA: 0x001D938C File Offset: 0x001D758C
	public Material mat
	{
		get
		{
			return this._mat;
		}
		set
		{
			this._mat = value;
		}
	}

	// Token: 0x060064AB RID: 25771 RVA: 0x001D93A0 File Offset: 0x001D75A0
	private void Start()
	{
		Material material = base.transform.GetMaterial();
		Material material2 = UnityEngine.Object.Instantiate(Resources.Load("greyScale")) as Material;
		material2.mainTexture = material.mainTexture;
		base.transform.changeMaterial(material2);
		Animator componentAnimator = PrototypeHelper.getComponentAnimator(base.transform);
		UnityEngine.Object.Destroy(componentAnimator.GetComponent<CreatureBlink>());
		componentAnimator.SetTrigger("StaticState");
	}

	// Token: 0x060064AC RID: 25772 RVA: 0x001D9408 File Offset: 0x001D7608
	public void ReloadShaderColor()
	{
		base.transform.changeMaterial(this._mat);
		Animator componentAnimator = PrototypeHelper.getComponentAnimator(base.transform);
		componentAnimator.gameObject.AddComponent<CreatureBlink>();
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x04005672 RID: 22130
	private Material _mat;

	// Token: 0x04005673 RID: 22131
	private int _idDragon;
}
