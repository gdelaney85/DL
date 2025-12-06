using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200082F RID: 2095
	[Tooltip("Set the Tag on all children of a GameObject. Optionally filter by component.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class SetTagsOnChildren : FsmStateAction
	{
		// Token: 0x06003D07 RID: 15623 RVA: 0x00103010 File Offset: 0x00101210
		public override void Reset()
		{
			this.gameObject = null;
			this.tag = null;
			this.filterByComponent = null;
		}

		// Token: 0x06003D08 RID: 15624 RVA: 0x00103028 File Offset: 0x00101228
		public override void OnEnter()
		{
			this.SetTag(base.Fsm.GetOwnerDefaultTarget(this.gameObject));
			base.Finish();
		}

		// Token: 0x06003D09 RID: 15625 RVA: 0x00103048 File Offset: 0x00101248
		private void SetTag(GameObject parent)
		{
			if (parent == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(this.filterByComponent.Value))
			{
				foreach (object obj in parent.transform)
				{
					Transform transform = (Transform)obj;
					transform.gameObject.tag = this.tag.Value;
				}
			}
			else
			{
				this.UpdateComponentFilter();
				if (this.componentFilter != null)
				{
					Component[] componentsInChildren = parent.GetComponentsInChildren(this.componentFilter);
					foreach (Component component in componentsInChildren)
					{
						component.gameObject.tag = this.tag.Value;
					}
				}
			}
			base.Finish();
		}

		// Token: 0x06003D0A RID: 15626 RVA: 0x0010314C File Offset: 0x0010134C
		private void UpdateComponentFilter()
		{
			this.componentFilter = ReflectionUtils.GetGlobalType(this.filterByComponent.Value);
			if (this.componentFilter == null)
			{
				this.componentFilter = ReflectionUtils.GetGlobalType("UnityEngine." + this.filterByComponent.Value);
			}
			if (this.componentFilter == null)
			{
				Debug.LogWarning("Couldn't get type: " + this.filterByComponent.Value);
			}
		}

		// Token: 0x04002E95 RID: 11925
		[RequiredField]
		[Tooltip("GameObject Parent")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E96 RID: 11926
		[UIHint(UIHint.Tag)]
		[Tooltip("Set Tag To...")]
		[RequiredField]
		public FsmString tag;

		// Token: 0x04002E97 RID: 11927
		[Tooltip("Only set the Tag on children with this component.")]
		[UIHint(UIHint.ScriptComponent)]
		public FsmString filterByComponent;

		// Token: 0x04002E98 RID: 11928
		private Type componentFilter;
	}
}
