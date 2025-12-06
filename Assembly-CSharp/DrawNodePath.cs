using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C29 RID: 3113
public class DrawNodePath : MonoBehaviour
{
	// Token: 0x06005D2C RID: 23852 RVA: 0x001AAB84 File Offset: 0x001A8D84
	private void SetupVertexs(Transform rootNode)
	{
		for (int i = 0; i < rootNode.childCount; i++)
		{
			this._targets.Add(rootNode.GetChild(i).position);
		}
	}

	// Token: 0x06005D2D RID: 23853 RVA: 0x001AABC0 File Offset: 0x001A8DC0
	private LineRenderer GetLineRenderer(Transform rootNode)
	{
		LineRenderer lineRenderer = rootNode.gameObject.GetComponent<LineRenderer>();
		if (lineRenderer == null)
		{
			lineRenderer = rootNode.gameObject.AddComponent<LineRenderer>();
		}
		return lineRenderer;
	}

	// Token: 0x06005D2E RID: 23854 RVA: 0x001AABF4 File Offset: 0x001A8DF4
	public void Init(Transform rootNode, bool completed)
	{
		if (rootNode.childCount == 1)
		{
			base.enabled = false;
			return;
		}
		this.SetupVertexs(rootNode);
		this._lineRenderer = this.GetLineRenderer(rootNode);
		this._lineRenderer.SetWidth(0.05f, 0.05f);
		this._lineRenderer.SetColors(Color.yellow, Color.yellow);
		this._lineRenderer.material = new Material(Shader.Find("Unlit/Text"));
		this._lineRenderer.useWorldSpace = true;
		if (completed)
		{
			this._lineRenderer.SetVertexCount(rootNode.childCount);
			for (int i = 0; i < rootNode.childCount; i++)
			{
				this._lineRenderer.SetPosition(i, this._targets[i]);
			}
			UnityEngine.Object.Destroy(this);
		}
		else
		{
			this._currentIndex = 1;
			this._lineRenderer.SetVertexCount(this._currentIndex + 1);
			this._lineRenderer.SetPosition(0, this._targets[0]);
			this._lineRenderer.SetPosition(1, this._targets[0]);
		}
	}

	// Token: 0x06005D2F RID: 23855 RVA: 0x001AAD14 File Offset: 0x001A8F14
	private void Update()
	{
		float num = Time.deltaTime * 0.5f;
		this._elapsed += num;
		this.Animate(this._currentIndex, this._elapsed);
		if (this._elapsed > 1f)
		{
			this._elapsed = 0f;
			this._currentIndex++;
			if (this._currentIndex < this._targets.Count)
			{
				this._lineRenderer.SetVertexCount(this._currentIndex + 1);
				this.Animate(this._currentIndex, num);
			}
			else
			{
				UnityEngine.Object.Destroy(this);
			}
		}
	}

	// Token: 0x06005D30 RID: 23856 RVA: 0x001AADB8 File Offset: 0x001A8FB8
	private void Animate(int index, float step)
	{
		Vector3 position = Vector3.Lerp(this._targets[index - 1], this._targets[index], step);
		this._lineRenderer.SetPosition(index, position);
	}

	// Token: 0x04004DF9 RID: 19961
	private int _currentIndex;

	// Token: 0x04004DFA RID: 19962
	private float _elapsed;

	// Token: 0x04004DFB RID: 19963
	private LineRenderer _lineRenderer;

	// Token: 0x04004DFC RID: 19964
	private List<Vector3> _targets = new List<Vector3>();
}
