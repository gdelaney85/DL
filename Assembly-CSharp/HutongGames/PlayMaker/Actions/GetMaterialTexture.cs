using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006FA RID: 1786
	[Tooltip("Get a texture from a material on a GameObject")]
	[ActionCategory(ActionCategory.Material)]
	public class GetMaterialTexture : ComponentAction<Renderer>
	{
		// Token: 0x060037AA RID: 14250 RVA: 0x000F0850 File Offset: 0x000EEA50
		public override void Reset()
		{
			this.gameObject = null;
			this.materialIndex = 0;
			this.namedTexture = "_MainTex";
			this.storedTexture = null;
			this.getFromSharedMaterial = false;
		}

		// Token: 0x060037AB RID: 14251 RVA: 0x000F0884 File Offset: 0x000EEA84
		public override void OnEnter()
		{
			this.DoGetMaterialTexture();
			base.Finish();
		}

		// Token: 0x060037AC RID: 14252 RVA: 0x000F0894 File Offset: 0x000EEA94
		private void DoGetMaterialTexture()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			string text = this.namedTexture.Value;
			if (text == string.Empty)
			{
				text = "_MainTex";
			}
			if (this.materialIndex.Value == 0 && !this.getFromSharedMaterial)
			{
				this.storedTexture.Value = base.renderer.material.GetTexture(text);
			}
			else if (this.materialIndex.Value == 0 && this.getFromSharedMaterial)
			{
				this.storedTexture.Value = base.renderer.sharedMaterial.GetTexture(text);
			}
			else if (base.renderer.materials.Length > this.materialIndex.Value && !this.getFromSharedMaterial)
			{
				Material[] materials = base.renderer.materials;
				this.storedTexture.Value = base.renderer.materials[this.materialIndex.Value].GetTexture(text);
				base.renderer.materials = materials;
			}
			else if (base.renderer.materials.Length > this.materialIndex.Value && this.getFromSharedMaterial)
			{
				Material[] sharedMaterials = base.renderer.sharedMaterials;
				this.storedTexture.Value = base.renderer.sharedMaterials[this.materialIndex.Value].GetTexture(text);
				base.renderer.materials = sharedMaterials;
			}
		}

		// Token: 0x040028FF RID: 10495
		[Tooltip("The GameObject the Material is applied to.")]
		[CheckForComponent(typeof(Renderer))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002900 RID: 10496
		[Tooltip("The index of the Material in the Materials array.")]
		public FsmInt materialIndex;

		// Token: 0x04002901 RID: 10497
		[Tooltip("The texture to get. See Unity Shader docs for names.")]
		[UIHint(UIHint.NamedTexture)]
		public FsmString namedTexture;

		// Token: 0x04002902 RID: 10498
		[RequiredField]
		[Tooltip("Store the texture in a variable.")]
		[UIHint(UIHint.Variable)]
		[Title("StoreTexture")]
		public FsmTexture storedTexture;

		// Token: 0x04002903 RID: 10499
		[Tooltip("Get the shared version of the texture.")]
		public bool getFromSharedMaterial;
	}
}
