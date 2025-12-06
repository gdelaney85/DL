using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000830 RID: 2096
	[Tooltip("Sets the Offset of a named texture in a Game Object's Material. Useful for scrolling texture effects.")]
	[ActionCategory(ActionCategory.Material)]
	public class SetTextureOffset : ComponentAction<Renderer>
	{
		// Token: 0x06003D0C RID: 15628 RVA: 0x001031C8 File Offset: 0x001013C8
		public override void Reset()
		{
			this.gameObject = null;
			this.materialIndex = 0;
			this.namedTexture = "_MainTex";
			this.offsetX = 0f;
			this.offsetY = 0f;
			this.everyFrame = false;
		}

		// Token: 0x06003D0D RID: 15629 RVA: 0x00103220 File Offset: 0x00101420
		public override void OnEnter()
		{
			this.DoSetTextureOffset();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D0E RID: 15630 RVA: 0x0010323C File Offset: 0x0010143C
		public override void OnUpdate()
		{
			this.DoSetTextureOffset();
		}

		// Token: 0x06003D0F RID: 15631 RVA: 0x00103244 File Offset: 0x00101444
		private void DoSetTextureOffset()
		{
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
				base.renderer.material.SetTextureOffset(this.namedTexture.Value, new Vector2(this.offsetX.Value, this.offsetY.Value));
			}
			else if (base.renderer.materials.Length > this.materialIndex.Value)
			{
				Material[] materials = base.renderer.materials;
				materials[this.materialIndex.Value].SetTextureOffset(this.namedTexture.Value, new Vector2(this.offsetX.Value, this.offsetY.Value));
				base.renderer.materials = materials;
			}
		}

		// Token: 0x04002E99 RID: 11929
		[CheckForComponent(typeof(Renderer))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E9A RID: 11930
		public FsmInt materialIndex;

		// Token: 0x04002E9B RID: 11931
		[RequiredField]
		[UIHint(UIHint.NamedColor)]
		public FsmString namedTexture;

		// Token: 0x04002E9C RID: 11932
		[RequiredField]
		public FsmFloat offsetX;

		// Token: 0x04002E9D RID: 11933
		[RequiredField]
		public FsmFloat offsetY;

		// Token: 0x04002E9E RID: 11934
		public bool everyFrame;
	}
}
