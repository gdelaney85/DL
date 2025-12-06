using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200081B RID: 2075
	[ActionCategory(ActionCategory.Material)]
	[Tooltip("Sets the material on a game object.")]
	public class SetMaterial : ComponentAction<Renderer>
	{
		// Token: 0x06003CAF RID: 15535 RVA: 0x00101C98 File Offset: 0x000FFE98
		public override void Reset()
		{
			this.gameObject = null;
			this.material = null;
			this.materialIndex = 0;
		}

		// Token: 0x06003CB0 RID: 15536 RVA: 0x00101CB4 File Offset: 0x000FFEB4
		public override void OnEnter()
		{
			this.DoSetMaterial();
			base.Finish();
		}

		// Token: 0x06003CB1 RID: 15537 RVA: 0x00101CC4 File Offset: 0x000FFEC4
		private void DoSetMaterial()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			if (this.materialIndex.Value == 0)
			{
				base.renderer.material = this.material.Value;
			}
			else if (base.renderer.materials.Length > this.materialIndex.Value)
			{
				Material[] materials = base.renderer.materials;
				materials[this.materialIndex.Value] = this.material.Value;
				base.renderer.materials = materials;
			}
		}

		// Token: 0x04002E41 RID: 11841
		[RequiredField]
		[CheckForComponent(typeof(Renderer))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E42 RID: 11842
		public FsmInt materialIndex;

		// Token: 0x04002E43 RID: 11843
		[RequiredField]
		public FsmMaterial material;
	}
}
