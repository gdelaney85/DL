using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000721 RID: 1825
	[ActionCategory("Mesh")]
	[Tooltip("Gets the number of vertices in a GameObject's mesh. Useful in conjunction with GetVertexPosition.")]
	public class GetVertexCount : FsmStateAction
	{
		// Token: 0x06003853 RID: 14419 RVA: 0x000F23D0 File Offset: 0x000F05D0
		public override void Reset()
		{
			this.gameObject = null;
			this.storeCount = null;
			this.everyFrame = false;
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x000F23E8 File Offset: 0x000F05E8
		public override void OnEnter()
		{
			this.DoGetVertexCount();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003855 RID: 14421 RVA: 0x000F2404 File Offset: 0x000F0604
		public override void OnUpdate()
		{
			this.DoGetVertexCount();
		}

		// Token: 0x06003856 RID: 14422 RVA: 0x000F240C File Offset: 0x000F060C
		private void DoGetVertexCount()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				MeshFilter component = ownerDefaultTarget.GetComponent<MeshFilter>();
				if (component == null)
				{
					this.LogError("Missing MeshFilter!");
					return;
				}
				this.storeCount.Value = component.mesh.vertexCount;
			}
		}

		// Token: 0x04002994 RID: 10644
		[RequiredField]
		[Tooltip("The GameObject to check.")]
		[CheckForComponent(typeof(MeshFilter))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002995 RID: 10645
		[RequiredField]
		[Tooltip("Store the vertex count in a variable.")]
		[UIHint(UIHint.Variable)]
		public FsmInt storeCount;

		// Token: 0x04002996 RID: 10646
		public bool everyFrame;
	}
}
