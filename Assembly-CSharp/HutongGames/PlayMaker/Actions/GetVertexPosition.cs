using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000722 RID: 1826
	[ActionCategory("Mesh")]
	[Tooltip("Gets the position of a vertex in a GameObject's mesh. Hint: Use GetVertexCount to get the number of vertices in a mesh.")]
	public class GetVertexPosition : FsmStateAction
	{
		// Token: 0x06003858 RID: 14424 RVA: 0x000F2474 File Offset: 0x000F0674
		public override void Reset()
		{
			this.gameObject = null;
			this.space = Space.World;
			this.storePosition = null;
			this.everyFrame = false;
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x000F2494 File Offset: 0x000F0694
		public override void OnEnter()
		{
			this.DoGetVertexPosition();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x000F24B0 File Offset: 0x000F06B0
		public override void OnUpdate()
		{
			this.DoGetVertexPosition();
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x000F24B8 File Offset: 0x000F06B8
		private void DoGetVertexPosition()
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
				Space space = this.space;
				if (space != Space.World)
				{
					if (space == Space.Self)
					{
						this.storePosition.Value = component.mesh.vertices[this.vertexIndex.Value];
					}
				}
				else
				{
					Vector3 position = component.mesh.vertices[this.vertexIndex.Value];
					this.storePosition.Value = ownerDefaultTarget.transform.TransformPoint(position);
				}
			}
		}

		// Token: 0x04002997 RID: 10647
		[CheckForComponent(typeof(MeshFilter))]
		[Tooltip("The GameObject to check.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002998 RID: 10648
		[RequiredField]
		[Tooltip("The index of the vertex.")]
		public FsmInt vertexIndex;

		// Token: 0x04002999 RID: 10649
		[Tooltip("Coordinate system to use.")]
		public Space space;

		// Token: 0x0400299A RID: 10650
		[Tooltip("Store the vertex position in a variable.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storePosition;

		// Token: 0x0400299B RID: 10651
		[Tooltip("Repeat every frame. Useful if the mesh is animated.")]
		public bool everyFrame;
	}
}
