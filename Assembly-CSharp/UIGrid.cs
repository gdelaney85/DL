using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002BF RID: 703
[AddComponentMenu("NGUI/Interaction/Grid")]
public class UIGrid : UIWidgetContainer
{
	// Token: 0x17000298 RID: 664
	// (set) Token: 0x06001622 RID: 5666 RVA: 0x000536F8 File Offset: 0x000518F8
	public bool repositionNow
	{
		set
		{
			if (value)
			{
				this.mReposition = true;
				base.enabled = true;
			}
		}
	}

	// Token: 0x06001623 RID: 5667 RVA: 0x00053710 File Offset: 0x00051910
	public List<Transform> GetChildList()
	{
		Transform transform = base.transform;
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (!this.hideInactive || (child && NGUITools.GetActive(child.gameObject)))
			{
				list.Add(child);
			}
		}
		if (this.sorting != UIGrid.Sorting.None && this.arrangement != UIGrid.Arrangement.CellSnap)
		{
			if (this.sorting == UIGrid.Sorting.Alphabetic)
			{
				list.Sort(new Comparison<Transform>(UIGrid.SortByName));
			}
			else if (this.sorting == UIGrid.Sorting.Horizontal)
			{
				list.Sort(new Comparison<Transform>(UIGrid.SortHorizontal));
			}
			else if (this.sorting == UIGrid.Sorting.Vertical)
			{
				list.Sort(new Comparison<Transform>(UIGrid.SortVertical));
			}
			else if (this.onCustomSort != null)
			{
				list.Sort(this.onCustomSort);
			}
			else
			{
				this.Sort(list);
			}
		}
		return list;
	}

	// Token: 0x06001624 RID: 5668 RVA: 0x0005381C File Offset: 0x00051A1C
	public Transform GetChild(int index)
	{
		List<Transform> childList = this.GetChildList();
		return (index >= childList.Count) ? null : childList[index];
	}

	// Token: 0x06001625 RID: 5669 RVA: 0x0005384C File Offset: 0x00051A4C
	public int GetIndex(Transform trans)
	{
		return this.GetChildList().IndexOf(trans);
	}

	// Token: 0x06001626 RID: 5670 RVA: 0x0005385C File Offset: 0x00051A5C
	public void AddChild(Transform trans)
	{
		this.AddChild(trans, true);
	}

	// Token: 0x06001627 RID: 5671 RVA: 0x00053868 File Offset: 0x00051A68
	public void AddChild(Transform trans, bool sort)
	{
		if (trans != null)
		{
			trans.parent = base.transform;
			this.ResetPosition(this.GetChildList());
		}
	}

	// Token: 0x06001628 RID: 5672 RVA: 0x0005389C File Offset: 0x00051A9C
	public bool RemoveChild(Transform t)
	{
		List<Transform> childList = this.GetChildList();
		if (childList.Remove(t))
		{
			this.ResetPosition(childList);
			return true;
		}
		return false;
	}

	// Token: 0x06001629 RID: 5673 RVA: 0x000538C8 File Offset: 0x00051AC8
	protected virtual void Init()
	{
		this.mInitDone = true;
		this.mPanel = NGUITools.FindInParents<UIPanel>(base.gameObject);
	}

	// Token: 0x0600162A RID: 5674 RVA: 0x000538E4 File Offset: 0x00051AE4
	protected virtual void Start()
	{
		if (!this.mInitDone)
		{
			this.Init();
		}
		bool flag = this.animateSmoothly;
		this.animateSmoothly = false;
		this.Reposition();
		this.animateSmoothly = flag;
		base.enabled = false;
	}

	// Token: 0x0600162B RID: 5675 RVA: 0x00053924 File Offset: 0x00051B24
	protected virtual void Update()
	{
		this.Reposition();
		base.enabled = false;
	}

	// Token: 0x0600162C RID: 5676 RVA: 0x00053934 File Offset: 0x00051B34
	private void OnValidate()
	{
		if (!Application.isPlaying && NGUITools.GetActive(this))
		{
			this.Reposition();
		}
	}

	// Token: 0x0600162D RID: 5677 RVA: 0x00053954 File Offset: 0x00051B54
	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	// Token: 0x0600162E RID: 5678 RVA: 0x00053968 File Offset: 0x00051B68
	public static int SortHorizontal(Transform a, Transform b)
	{
		return a.localPosition.x.CompareTo(b.localPosition.x);
	}

	// Token: 0x0600162F RID: 5679 RVA: 0x00053998 File Offset: 0x00051B98
	public static int SortVertical(Transform a, Transform b)
	{
		return b.localPosition.y.CompareTo(a.localPosition.y);
	}

	// Token: 0x06001630 RID: 5680 RVA: 0x000539C8 File Offset: 0x00051BC8
	protected virtual void Sort(List<Transform> list)
	{
	}

	// Token: 0x06001631 RID: 5681 RVA: 0x000539CC File Offset: 0x00051BCC
	[ContextMenu("Execute")]
	public virtual void Reposition()
	{
		if (Application.isPlaying && !this.mInitDone && NGUITools.GetActive(base.gameObject))
		{
			this.Init();
		}
		if (this.sorted)
		{
			this.sorted = false;
			if (this.sorting == UIGrid.Sorting.None)
			{
				this.sorting = UIGrid.Sorting.Alphabetic;
			}
			NGUITools.SetDirty(this);
		}
		List<Transform> childList = this.GetChildList();
		this.ResetPosition(childList);
		if (this.keepWithinPanel)
		{
			this.ConstrainWithinPanel();
		}
		if (this.onReposition != null)
		{
			this.onReposition();
		}
	}

	// Token: 0x06001632 RID: 5682 RVA: 0x00053A64 File Offset: 0x00051C64
	public void ConstrainWithinPanel()
	{
		if (this.mPanel != null)
		{
			this.mPanel.ConstrainTargetToBounds(base.transform, true);
			UIScrollView component = this.mPanel.GetComponent<UIScrollView>();
			if (component != null)
			{
				component.UpdateScrollbars(true);
			}
		}
	}

	// Token: 0x06001633 RID: 5683 RVA: 0x00053AB4 File Offset: 0x00051CB4
	protected virtual void ResetPosition(List<Transform> list)
	{
		this.mReposition = false;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		Transform transform = base.transform;
		int i = 0;
		int count = list.Count;
		while (i < count)
		{
			Transform transform2 = list[i];
			Vector3 vector = transform2.localPosition;
			float z = vector.z;
			if (this.arrangement == UIGrid.Arrangement.CellSnap)
			{
				if (this.cellWidth > 0f)
				{
					vector.x = Mathf.Round(vector.x / this.cellWidth) * this.cellWidth;
				}
				if (this.cellHeight > 0f)
				{
					vector.y = Mathf.Round(vector.y / this.cellHeight) * this.cellHeight;
				}
			}
			else
			{
				vector = ((this.arrangement != UIGrid.Arrangement.Horizontal) ? new Vector3(this.cellWidth * (float)num2, -this.cellHeight * (float)num, z) : new Vector3(this.cellWidth * (float)num, -this.cellHeight * (float)num2, z));
			}
			if (this.animateSmoothly && Application.isPlaying && Vector3.SqrMagnitude(transform2.localPosition - vector) >= 0.0001f)
			{
				SpringPosition springPosition = SpringPosition.Begin(transform2.gameObject, vector, 15f);
				springPosition.updateScrollView = true;
				springPosition.ignoreTimeScale = true;
			}
			else
			{
				transform2.localPosition = vector;
			}
			num3 = Mathf.Max(num3, num);
			num4 = Mathf.Max(num4, num2);
			if (++num >= this.maxPerLine && this.maxPerLine > 0)
			{
				num = 0;
				num2++;
			}
			i++;
		}
		if (this.pivot != UIWidget.Pivot.TopLeft)
		{
			Vector2 pivotOffset = NGUIMath.GetPivotOffset(this.pivot);
			float num5;
			float num6;
			if (this.arrangement == UIGrid.Arrangement.Horizontal)
			{
				num5 = Mathf.Lerp(0f, (float)num3 * this.cellWidth, pivotOffset.x);
				num6 = Mathf.Lerp((float)(-(float)num4) * this.cellHeight, 0f, pivotOffset.y);
			}
			else
			{
				num5 = Mathf.Lerp(0f, (float)num4 * this.cellWidth, pivotOffset.x);
				num6 = Mathf.Lerp((float)(-(float)num3) * this.cellHeight, 0f, pivotOffset.y);
			}
			for (int j = 0; j < transform.childCount; j++)
			{
				Transform child = transform.GetChild(j);
				SpringPosition component = child.GetComponent<SpringPosition>();
				if (component != null)
				{
					SpringPosition springPosition2 = component;
					springPosition2.target.x = springPosition2.target.x - num5;
					SpringPosition springPosition3 = component;
					springPosition3.target.y = springPosition3.target.y - num6;
				}
				else
				{
					Vector3 localPosition = child.localPosition;
					localPosition.x -= num5;
					localPosition.y -= num6;
					child.localPosition = localPosition;
				}
			}
		}
	}

	// Token: 0x04000FFD RID: 4093
	public UIGrid.Arrangement arrangement;

	// Token: 0x04000FFE RID: 4094
	public UIGrid.Sorting sorting;

	// Token: 0x04000FFF RID: 4095
	public UIWidget.Pivot pivot;

	// Token: 0x04001000 RID: 4096
	public int maxPerLine;

	// Token: 0x04001001 RID: 4097
	public float cellWidth = 200f;

	// Token: 0x04001002 RID: 4098
	public float cellHeight = 200f;

	// Token: 0x04001003 RID: 4099
	public bool animateSmoothly;

	// Token: 0x04001004 RID: 4100
	public bool hideInactive;

	// Token: 0x04001005 RID: 4101
	public bool keepWithinPanel;

	// Token: 0x04001006 RID: 4102
	public UIGrid.OnReposition onReposition;

	// Token: 0x04001007 RID: 4103
	public Comparison<Transform> onCustomSort;

	// Token: 0x04001008 RID: 4104
	[HideInInspector]
	[SerializeField]
	private bool sorted;

	// Token: 0x04001009 RID: 4105
	protected bool mReposition;

	// Token: 0x0400100A RID: 4106
	protected UIPanel mPanel;

	// Token: 0x0400100B RID: 4107
	protected bool mInitDone;

	// Token: 0x020002C0 RID: 704
	public enum Arrangement
	{
		// Token: 0x0400100D RID: 4109
		Horizontal,
		// Token: 0x0400100E RID: 4110
		Vertical,
		// Token: 0x0400100F RID: 4111
		CellSnap
	}

	// Token: 0x020002C1 RID: 705
	public enum Sorting
	{
		// Token: 0x04001011 RID: 4113
		None,
		// Token: 0x04001012 RID: 4114
		Alphabetic,
		// Token: 0x04001013 RID: 4115
		Horizontal,
		// Token: 0x04001014 RID: 4116
		Vertical,
		// Token: 0x04001015 RID: 4117
		Custom
	}

	// Token: 0x02000E27 RID: 3623
	// (Invoke) Token: 0x06006E5A RID: 28250
	public delegate void OnReposition();
}
