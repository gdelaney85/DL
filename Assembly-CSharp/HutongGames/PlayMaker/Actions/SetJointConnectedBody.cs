using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000810 RID: 2064
	[Tooltip("Connect a joint to a game object.")]
	[ActionCategory(ActionCategory.Physics)]
	public class SetJointConnectedBody : FsmStateAction
	{
		// Token: 0x06003C81 RID: 15489 RVA: 0x0010172C File Offset: 0x000FF92C
		public override void Reset()
		{
			this.joint = null;
			this.rigidBody = null;
		}

		// Token: 0x06003C82 RID: 15490 RVA: 0x0010173C File Offset: 0x000FF93C
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.joint);
			if (ownerDefaultTarget != null)
			{
				Joint component = ownerDefaultTarget.GetComponent<Joint>();
				if (component != null)
				{
					component.connectedBody = ((!(this.rigidBody.Value == null)) ? this.rigidBody.Value.GetComponent<Rigidbody>() : null);
				}
			}
			base.Finish();
		}

		// Token: 0x04002E28 RID: 11816
		[Tooltip("The joint to connect. Requires a Joint component.")]
		[RequiredField]
		[CheckForComponent(typeof(Joint))]
		public FsmOwnerDefault joint;

		// Token: 0x04002E29 RID: 11817
		[Tooltip("The game object to connect to the Joint. Set to none to connect the Joint to the world.")]
		[CheckForComponent(typeof(Rigidbody))]
		public FsmGameObject rigidBody;
	}
}
