using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000B78 RID: 2936
public class ButtonAction : MonoBehaviour
{
	// Token: 0x060058B0 RID: 22704 RVA: 0x001929E4 File Offset: 0x00190BE4
	private void Start()
	{
		if (this.ground != null && this.ground.material != null)
		{
			this._renderMaterial = this.ground.material;
			this.ReleaseButton();
		}
	}

	// Token: 0x060058B1 RID: 22705 RVA: 0x00192A30 File Offset: 0x00190C30
	private void OnTriggerEnter(Collider other)
	{
		if ((other.CompareTag("Player") || other.CompareTag("Enemy")) && this.CallbackAction != null)
		{
			this.CallbackAction();
		}
	}

	// Token: 0x060058B2 RID: 22706 RVA: 0x00192A74 File Offset: 0x00190C74
	public void PressButton()
	{
		MasterAudio.PlaySoundAndForget("GPEButtonSpikes", 1f, null, 0f, null);
		if (this._renderMaterial != null)
		{
			this._renderMaterial.mainTextureOffset = Vector2.right * 0.25f;
		}
	}

	// Token: 0x060058B3 RID: 22707 RVA: 0x00192ACC File Offset: 0x00190CCC
	public void ReleaseButton()
	{
		if (this._renderMaterial != null)
		{
			this._renderMaterial.mainTextureOffset = Vector2.zero;
		}
	}

	// Token: 0x040049EE RID: 18926
	public Renderer ground;

	// Token: 0x040049EF RID: 18927
	public Action CallbackAction;

	// Token: 0x040049F0 RID: 18928
	private Material _renderMaterial;
}
