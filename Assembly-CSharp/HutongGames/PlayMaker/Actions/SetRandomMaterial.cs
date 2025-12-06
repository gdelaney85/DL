using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000825 RID: 2085
	[Tooltip("Sets a Game Object's material randomly from an array of Materials.")]
	[ActionCategory(ActionCategory.Material)]
	public class SetRandomMaterial : ComponentAction<Renderer>
	{
		// Token: 0x06003CD9 RID: 15577 RVA: 0x00102690 File Offset: 0x00100890
		public override void Reset()
		{
			this.gameObject = null;
			this.materialIndex = 0;
			this.materials = new FsmMaterial[3];
		}

		// Token: 0x06003CDA RID: 15578 RVA: 0x001026B4 File Offset: 0x001008B4
		public override void OnEnter()
		{
			this.DoSetRandomMaterial();
			base.Finish();
		}

		// Token: 0x06003CDB RID: 15579 RVA: 0x001026C4 File Offset: 0x001008C4
		private void DoSetRandomMaterial()
		{
			if (this.materials == null)
			{
				return;
			}
			if (this.materials.Length == 0)
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			if (base.renderer.material == null)
			{
				this.LogError("Missing Material!");
				return;
			}
			if (this.materialIndex.Value == 0)
			{
				base.renderer.material = this.materials[UnityEngine.Random.Range(0, this.materials.Length)].Value;
			}
			else if (base.renderer.materials.Length > this.materialIndex.Value)
			{
				Material[] array = base.renderer.materials;
				array[this.materialIndex.Value] = this.materials[UnityEngine.Random.Range(0, this.materials.Length)].Value;
				base.renderer.materials = array;
			}
		}

		// Token: 0x04002E6B RID: 11883
		[RequiredField]
		[CheckForComponent(typeof(Renderer))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E6C RID: 11884
		public FsmInt materialIndex;

		// Token: 0x04002E6D RID: 11885
		public FsmMaterial[] materials;
	}
}
