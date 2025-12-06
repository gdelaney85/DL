using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200081D RID: 2077
	[Tooltip("Sets a named float in a game object's material.")]
	[ActionCategory(ActionCategory.Material)]
	public class SetMaterialFloat : ComponentAction<Renderer>
	{
		// Token: 0x06003CB8 RID: 15544 RVA: 0x00101F24 File Offset: 0x00100124
		public override void Reset()
		{
			this.gameObject = null;
			this.materialIndex = 0;
			this.material = null;
			this.namedFloat = string.Empty;
			this.floatValue = 0f;
			this.everyFrame = false;
		}

		// Token: 0x06003CB9 RID: 15545 RVA: 0x00101F74 File Offset: 0x00100174
		public override void OnEnter()
		{
			this.DoSetMaterialFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CBA RID: 15546 RVA: 0x00101F90 File Offset: 0x00100190
		public override void OnUpdate()
		{
			this.DoSetMaterialFloat();
		}

		// Token: 0x06003CBB RID: 15547 RVA: 0x00101F98 File Offset: 0x00100198
		private void DoSetMaterialFloat()
		{
			if (this.material.Value != null)
			{
				this.material.Value.SetFloat(this.namedFloat.Value, this.floatValue.Value);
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
				base.renderer.material.SetFloat(this.namedFloat.Value, this.floatValue.Value);
			}
			else if (base.renderer.materials.Length > this.materialIndex.Value)
			{
				Material[] materials = base.renderer.materials;
				materials[this.materialIndex.Value].SetFloat(this.namedFloat.Value, this.floatValue.Value);
				base.renderer.materials = materials;
			}
		}

		// Token: 0x04002E4A RID: 11850
		[Tooltip("The GameObject that the material is applied to.")]
		[CheckForComponent(typeof(Renderer))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E4B RID: 11851
		[Tooltip("GameObjects can have multiple materials. Specify an index to target a specific material.")]
		public FsmInt materialIndex;

		// Token: 0x04002E4C RID: 11852
		[Tooltip("Alternatively specify a Material instead of a GameObject and Index.")]
		public FsmMaterial material;

		// Token: 0x04002E4D RID: 11853
		[Tooltip("A named float parameter in the shader.")]
		[RequiredField]
		public FsmString namedFloat;

		// Token: 0x04002E4E RID: 11854
		[Tooltip("Set the parameter value.")]
		[RequiredField]
		public FsmFloat floatValue;

		// Token: 0x04002E4F RID: 11855
		[Tooltip("Repeat every frame. Useful if the value is animated.")]
		public bool everyFrame;
	}
}
