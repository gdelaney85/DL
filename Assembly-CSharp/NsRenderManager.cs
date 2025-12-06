using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000059 RID: 89
public class NsRenderManager : MonoBehaviour
{
	// Token: 0x0600042A RID: 1066 RVA: 0x00019BEC File Offset: 0x00017DEC
	private void Awake()
	{
	}

	// Token: 0x0600042B RID: 1067 RVA: 0x00019BF0 File Offset: 0x00017DF0
	private void OnEnable()
	{
	}

	// Token: 0x0600042C RID: 1068 RVA: 0x00019BF4 File Offset: 0x00017DF4
	private void OnDisable()
	{
	}

	// Token: 0x0600042D RID: 1069 RVA: 0x00019BF8 File Offset: 0x00017DF8
	private void Start()
	{
	}

	// Token: 0x0600042E RID: 1070 RVA: 0x00019BFC File Offset: 0x00017DFC
	private void OnPreRender()
	{
		if (this.m_RenderEventCalls != null)
		{
			int num = this.m_RenderEventCalls.Count - 1;
			while (0 <= num)
			{
				if (this.m_RenderEventCalls[num] == null)
				{
					this.m_RenderEventCalls.RemoveAt(num);
				}
				else
				{
					this.m_RenderEventCalls[num].SendMessage("OnPreRender", SendMessageOptions.DontRequireReceiver);
				}
				num--;
			}
		}
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x00019C74 File Offset: 0x00017E74
	private void OnRenderObject()
	{
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x00019C78 File Offset: 0x00017E78
	private void OnPostRender()
	{
		if (this.m_RenderEventCalls != null)
		{
			foreach (Component component in this.m_RenderEventCalls)
			{
				if (component != null)
				{
					component.SendMessage("OnPostRender", SendMessageOptions.DontRequireReceiver);
				}
			}
		}
	}

	// Token: 0x06000431 RID: 1073 RVA: 0x00019CFC File Offset: 0x00017EFC
	public void AddRenderEventCall(Component tarCom)
	{
		if (this.m_RenderEventCalls == null)
		{
			this.m_RenderEventCalls = new List<Component>();
		}
		if (!this.m_RenderEventCalls.Contains(tarCom))
		{
			this.m_RenderEventCalls.Add(tarCom);
		}
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x00019D34 File Offset: 0x00017F34
	public void RemoveRenderEventCall(Component tarCom)
	{
		if (this.m_RenderEventCalls == null)
		{
			this.m_RenderEventCalls = new List<Component>();
		}
		if (this.m_RenderEventCalls.Contains(tarCom))
		{
			this.m_RenderEventCalls.Remove(tarCom);
		}
	}

	// Token: 0x04000539 RID: 1337
	public List<Component> m_RenderEventCalls;
}
