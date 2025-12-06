using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F9 RID: 1785
	[Tooltip("Get a material at index on a gameObject and store it in a variable")]
	[ActionCategory(ActionCategory.Material)]
	public class GetMaterial : ComponentAction<Renderer>
	{
		// Token: 0x060037A6 RID: 14246 RVA: 0x000F06C4 File Offset: 0x000EE8C4
		public override void Reset()
		{
			this.gameObject = null;
			this.material = null;
			this.materialIndex = 0;
			this.getSharedMaterial = false;
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x000F06E8 File Offset: 0x000EE8E8
		public override void OnEnter()
		{
			this.DoGetMaterial();
			base.Finish();
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x000F06F8 File Offset: 0x000EE8F8
		private void DoGetMaterial()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			if (this.materialIndex.Value == 0 && !this.getSharedMaterial)
			{
				this.material.Value = base.renderer.material;
			}
			else if (this.materialIndex.Value == 0 && this.getSharedMaterial)
			{
				this.material.Value = base.renderer.sharedMaterial;
			}
			else if (base.renderer.materials.Length > this.materialIndex.Value && !this.getSharedMaterial)
			{
				Material[] materials = base.renderer.materials;
				this.material.Value = materials[this.materialIndex.Value];
				base.renderer.materials = materials;
			}
			else if (base.renderer.materials.Length > this.materialIndex.Value && this.getSharedMaterial)
			{
				Material[] sharedMaterials = base.renderer.sharedMaterials;
				this.material.Value = sharedMaterials[this.materialIndex.Value];
				base.renderer.sharedMaterials = sharedMaterials;
			}
		}

		// Token: 0x040028FB RID: 10491
		[CheckForComponent(typeof(Renderer))]
		[RequiredField]
		[Tooltip("The GameObject the Material is applied to.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028FC RID: 10492
		[Tooltip("The index of the Material in the Materials array.")]
		public FsmInt materialIndex;

		// Token: 0x040028FD RID: 10493
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("Store the material in a variable.")]
		public FsmMaterial material;

		// Token: 0x040028FE RID: 10494
		[Tooltip("Get the shared material of this object. NOTE: Modifying the shared material will change the appearance of all objects using this material, and change material settings that are stored in the project too.")]
		public bool getSharedMaterial;
	}
}
