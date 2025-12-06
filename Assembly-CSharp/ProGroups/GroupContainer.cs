using System;
using System.Linq;
using UnityEngine;

namespace ProGroups
{
	// Token: 0x020003CF RID: 975
	public class GroupContainer : MonoBehaviour
	{
		// Token: 0x06001FB0 RID: 8112 RVA: 0x00097118 File Offset: 0x00095318
		public void NewGroup(string InName, GameObject[] InObjects)
		{
			Group group = new Group(InName, InObjects, false, false);
			if (this.sceneGroups != null)
			{
				ArrayExt.Add<Group>(ref this.sceneGroups, group);
			}
			else
			{
				this.sceneGroups = new Group[]
				{
					group
				};
			}
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x0009715C File Offset: 0x0009535C
		public void ToggleFreeze(Group InGroup)
		{
			InGroup.RemoveNullOrEmpty();
			InGroup.frozen = !InGroup.frozen;
			foreach (GameObject gameObject in InGroup.objects)
			{
				if (InGroup.frozen)
				{
					gameObject.hideFlags = HideFlags.NotEditable;
				}
				else if (!InGroup.hidden)
				{
					gameObject.hideFlags = HideFlags.None;
				}
			}
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x000971C8 File Offset: 0x000953C8
		public void ToggleVis(Group InGroup)
		{
			if (InGroup.hidden)
			{
				this.ShowGroup(InGroup);
			}
			else
			{
				this.HideGroup(InGroup);
			}
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x000971E8 File Offset: 0x000953E8
		public void HideGroup(Group InGroup)
		{
			InGroup.RemoveNullOrEmpty();
			foreach (GameObject gameObject in InGroup.objects)
			{
				gameObject.hideFlags = HideFlags.NotEditable;
				gameObject.SetActive(false);
			}
			InGroup.hidden = true;
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x00097230 File Offset: 0x00095430
		public void ShowGroup(Group InGroup)
		{
			InGroup.RemoveNullOrEmpty();
			foreach (GameObject gameObject in InGroup.objects)
			{
				if (!InGroup.frozen)
				{
					gameObject.hideFlags = HideFlags.None;
				}
				gameObject.SetActive(true);
			}
			InGroup.hidden = false;
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x00097284 File Offset: 0x00095484
		public void Isolate(int i)
		{
			for (int j = 0; j < this.sceneGroups.Length; j++)
			{
				if (j != i)
				{
					this.HideGroup(this.sceneGroups[j]);
				}
			}
			this.ShowGroup(this.sceneGroups[i]);
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x000972D0 File Offset: 0x000954D0
		public void RemoveGroup(int i)
		{
			this.sceneGroups[i].RemoveNullOrEmpty();
			foreach (GameObject gameObject in this.sceneGroups[i].objects)
			{
				gameObject.SetActive(true);
				gameObject.hideFlags = HideFlags.None;
			}
			ArrayExt.RemoveAt<Group>(ref this.sceneGroups, i);
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x0009732C File Offset: 0x0009552C
		public void UpdateGroup(Group InGroup, GameObject[] InObjects)
		{
			InGroup.RemoveNullOrEmpty();
			foreach (GameObject gameObject in InGroup.objects)
			{
				gameObject.SetActive(true);
				gameObject.hideFlags = HideFlags.None;
			}
			InGroup.objects = InObjects;
			InGroup.hidden = false;
			InGroup.frozen = false;
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x00097384 File Offset: 0x00095584
		public void MoveGroupUp(int InShiftIndex)
		{
			if (InShiftIndex < 1 || InShiftIndex > this.sceneGroups.Length - 1)
			{
				return;
			}
			Group group = this.sceneGroups[InShiftIndex - 1];
			this.sceneGroups[InShiftIndex - 1] = this.sceneGroups[InShiftIndex];
			this.sceneGroups[InShiftIndex] = group;
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x000973D0 File Offset: 0x000955D0
		public void MoveGroupDown(int InShiftIndex)
		{
			if (InShiftIndex < 0 || InShiftIndex > this.sceneGroups.Length - 2)
			{
				return;
			}
			Group group = this.sceneGroups[InShiftIndex + 1];
			this.sceneGroups[InShiftIndex + 1] = this.sceneGroups[InShiftIndex];
			this.sceneGroups[InShiftIndex] = group;
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x0009741C File Offset: 0x0009561C
		public void RemoveNullOrEmpty()
		{
			this.sceneGroups = (from x in this.sceneGroups
			where x != null && x.objects.Length > 0
			select x).ToArray<Group>();
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x00097454 File Offset: 0x00095654
		public void Clean()
		{
			for (int i = 0; i < this.sceneGroups.Length; i++)
			{
				this.sceneGroups[i].RemoveNullOrEmpty();
			}
		}

		// Token: 0x04001852 RID: 6226
		public Group[] sceneGroups = new Group[0];
	}
}
