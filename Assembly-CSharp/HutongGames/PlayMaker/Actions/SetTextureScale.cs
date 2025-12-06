using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000831 RID: 2097
	[ActionCategory(ActionCategory.Material)]
	[Tooltip("Sets the Scale of a named texture in a Game Object's Material. Useful for special effects.")]
	public class SetTextureScale : ComponentAction<Renderer>
	{
		// Token: 0x06003D11 RID: 15633 RVA: 0x00103354 File Offset: 0x00101554
		public override void Reset()
		{
			this.gameObject = null;
			this.materialIndex = 0;
			this.namedTexture = "_MainTex";
			this.scaleX = 1f;
			this.scaleY = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003D12 RID: 15634 RVA: 0x001033AC File Offset: 0x001015AC
		public override void OnEnter()
		{
			this.DoSetTextureScale();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003D13 RID: 15635 RVA: 0x001033C8 File Offset: 0x001015C8
		public override void OnUpdate()
		{
			this.DoSetTextureScale();
		}

		// Token: 0x06003D14 RID: 15636 RVA: 0x001033D0 File Offset: 0x001015D0
		private void DoSetTextureScale()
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
				base.renderer.material.SetTextureScale(this.namedTexture.Value, new Vector2(this.scaleX.Value, this.scaleY.Value));
			}
			else if (base.renderer.materials.Length > this.materialIndex.Value)
			{
				Material[] materials = base.renderer.materials;
				materials[this.materialIndex.Value].SetTextureScale(this.namedTexture.Value, new Vector2(this.scaleX.Value, this.scaleY.Value));
				base.renderer.materials = materials;
			}
		}

		// Token: 0x04002E9F RID: 11935
		[RequiredField]
		[CheckForComponent(typeof(Renderer))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002EA0 RID: 11936
		public FsmInt materialIndex;

		// Token: 0x04002EA1 RID: 11937
		[UIHint(UIHint.NamedColor)]
		public FsmString namedTexture;

		// Token: 0x04002EA2 RID: 11938
		[RequiredField]
		public FsmFloat scaleX;

		// Token: 0x04002EA3 RID: 11939
		[RequiredField]
		public FsmFloat scaleY;

		// Token: 0x04002EA4 RID: 11940
		public bool everyFrame;
	}
}
