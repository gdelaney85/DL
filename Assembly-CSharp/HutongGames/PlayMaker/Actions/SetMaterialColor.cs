using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200081C RID: 2076
	[ActionCategory(ActionCategory.Material)]
	[Tooltip("Sets a named color value in a game object's material.")]
	public class SetMaterialColor : ComponentAction<Renderer>
	{
		// Token: 0x06003CB3 RID: 15539 RVA: 0x00101D70 File Offset: 0x000FFF70
		public override void Reset()
		{
			this.gameObject = null;
			this.materialIndex = 0;
			this.material = null;
			this.namedColor = "_Color";
			this.color = Color.black;
			this.everyFrame = false;
		}

		// Token: 0x06003CB4 RID: 15540 RVA: 0x00101DC0 File Offset: 0x000FFFC0
		public override void OnEnter()
		{
			this.DoSetMaterialColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CB5 RID: 15541 RVA: 0x00101DDC File Offset: 0x000FFFDC
		public override void OnUpdate()
		{
			this.DoSetMaterialColor();
		}

		// Token: 0x06003CB6 RID: 15542 RVA: 0x00101DE4 File Offset: 0x000FFFE4
		private void DoSetMaterialColor()
		{
			if (this.color.IsNone)
			{
				return;
			}
			string text = this.namedColor.Value;
			if (text == string.Empty)
			{
				text = "_Color";
			}
			if (this.material.Value != null)
			{
				this.material.Value.SetColor(text, this.color.Value);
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
				base.renderer.material.SetColor(text, this.color.Value);
			}
			else if (base.renderer.materials.Length > this.materialIndex.Value)
			{
				Material[] materials = base.renderer.materials;
				materials[this.materialIndex.Value].SetColor(text, this.color.Value);
				base.renderer.materials = materials;
			}
		}

		// Token: 0x04002E44 RID: 11844
		[Tooltip("The GameObject that the material is applied to.")]
		[CheckForComponent(typeof(Renderer))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E45 RID: 11845
		[Tooltip("GameObjects can have multiple materials. Specify an index to target a specific material.")]
		public FsmInt materialIndex;

		// Token: 0x04002E46 RID: 11846
		[Tooltip("Alternatively specify a Material instead of a GameObject and Index.")]
		public FsmMaterial material;

		// Token: 0x04002E47 RID: 11847
		[Tooltip("A named color parameter in the shader.")]
		[UIHint(UIHint.NamedColor)]
		public FsmString namedColor;

		// Token: 0x04002E48 RID: 11848
		[Tooltip("Set the parameter value.")]
		[RequiredField]
		public FsmColor color;

		// Token: 0x04002E49 RID: 11849
		[Tooltip("Repeat every frame. Useful if the value is animated.")]
		public bool everyFrame;
	}
}
