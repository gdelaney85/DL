using System;
using UnityEngine;

// Token: 0x02000DCB RID: 3531
public class ItemPath : MonoBehaviour
{
	// Token: 0x17000C33 RID: 3123
	// (get) Token: 0x06006BF2 RID: 27634 RVA: 0x001FB7D0 File Offset: 0x001F99D0
	// (set) Token: 0x06006BF3 RID: 27635 RVA: 0x001FB7D8 File Offset: 0x001F99D8
	public GameObject item
	{
		get
		{
			return this._item;
		}
		set
		{
			this._item = value;
			this.RemoveItemsFrom(0);
			this.Refresh();
		}
	}

	// Token: 0x17000C34 RID: 3124
	// (get) Token: 0x06006BF4 RID: 27636 RVA: 0x001FB7F0 File Offset: 0x001F99F0
	// (set) Token: 0x06006BF5 RID: 27637 RVA: 0x001FB7F8 File Offset: 0x001F99F8
	public ItemPath.PathMode pathMode
	{
		get
		{
			return this._pathMode;
		}
		set
		{
			this._pathMode = value;
			this.Refresh();
		}
	}

	// Token: 0x17000C35 RID: 3125
	// (get) Token: 0x06006BF6 RID: 27638 RVA: 0x001FB808 File Offset: 0x001F9A08
	// (set) Token: 0x06006BF7 RID: 27639 RVA: 0x001FB810 File Offset: 0x001F9A10
	public ItemPath.ItemDirectionMode itemDirectionMode
	{
		get
		{
			return this._itemDirectionMode;
		}
		set
		{
			this._itemDirectionMode = value;
			this.Refresh();
		}
	}

	// Token: 0x17000C36 RID: 3126
	// (get) Token: 0x06006BF8 RID: 27640 RVA: 0x001FB820 File Offset: 0x001F9A20
	// (set) Token: 0x06006BF9 RID: 27641 RVA: 0x001FB828 File Offset: 0x001F9A28
	public ItemPath.ItemPositionMode itemPositionMode
	{
		get
		{
			return this._itemPositionMode;
		}
		set
		{
			this._itemPositionMode = value;
			this.Refresh();
		}
	}

	// Token: 0x17000C37 RID: 3127
	// (get) Token: 0x06006BFA RID: 27642 RVA: 0x001FB838 File Offset: 0x001F9A38
	// (set) Token: 0x06006BFB RID: 27643 RVA: 0x001FB840 File Offset: 0x001F9A40
	public Vector3 pathBegin
	{
		get
		{
			return this._v3PathBegin;
		}
		set
		{
			this._v3PathBegin = value;
			this.Refresh();
		}
	}

	// Token: 0x17000C38 RID: 3128
	// (get) Token: 0x06006BFC RID: 27644 RVA: 0x001FB850 File Offset: 0x001F9A50
	// (set) Token: 0x06006BFD RID: 27645 RVA: 0x001FB858 File Offset: 0x001F9A58
	public Vector3 pathEnd
	{
		get
		{
			return this._v3PathEnd;
		}
		set
		{
			this._v3PathEnd = value;
			this.Refresh();
		}
	}

	// Token: 0x17000C39 RID: 3129
	// (get) Token: 0x06006BFE RID: 27646 RVA: 0x001FB868 File Offset: 0x001F9A68
	// (set) Token: 0x06006BFF RID: 27647 RVA: 0x001FB870 File Offset: 0x001F9A70
	public Vector3 pathBeginDirection
	{
		get
		{
			return this._v3PathBeginDirection;
		}
		set
		{
			this._v3PathBeginDirection = value;
			this.Refresh();
		}
	}

	// Token: 0x17000C3A RID: 3130
	// (get) Token: 0x06006C00 RID: 27648 RVA: 0x001FB880 File Offset: 0x001F9A80
	// (set) Token: 0x06006C01 RID: 27649 RVA: 0x001FB888 File Offset: 0x001F9A88
	public Vector3 pathEndDirection
	{
		get
		{
			return this._v3PathEndDirection;
		}
		set
		{
			this._v3PathEndDirection = value;
			this.Refresh();
		}
	}

	// Token: 0x17000C3B RID: 3131
	// (get) Token: 0x06006C02 RID: 27650 RVA: 0x001FB898 File Offset: 0x001F9A98
	// (set) Token: 0x06006C03 RID: 27651 RVA: 0x001FB8A0 File Offset: 0x001F9AA0
	public int numItems
	{
		get
		{
			return this._numItems;
		}
		set
		{
			if (value < 2)
			{
				value = 2;
			}
			this._numItems = value;
			this.Refresh();
		}
	}

	// Token: 0x17000C3C RID: 3132
	// (get) Token: 0x06006C04 RID: 27652 RVA: 0x001FB8BC File Offset: 0x001F9ABC
	// (set) Token: 0x06006C05 RID: 27653 RVA: 0x001FB8C4 File Offset: 0x001F9AC4
	public float itemDistance
	{
		get
		{
			return this._itemDistance;
		}
		set
		{
			if (value < 0.1f)
			{
				value = 0.1f;
			}
			this._itemDistance = value;
			this.Refresh();
		}
	}

	// Token: 0x17000C3D RID: 3133
	// (get) Token: 0x06006C06 RID: 27654 RVA: 0x001FB8E8 File Offset: 0x001F9AE8
	// (set) Token: 0x06006C07 RID: 27655 RVA: 0x001FB8F0 File Offset: 0x001F9AF0
	public float itemOffsetBegin
	{
		get
		{
			return this._itemOffsetBegin;
		}
		set
		{
			if (value < 0f)
			{
				value = 0f;
			}
			this._itemOffsetBegin = value;
			this.Refresh();
		}
	}

	// Token: 0x17000C3E RID: 3134
	// (get) Token: 0x06006C08 RID: 27656 RVA: 0x001FB914 File Offset: 0x001F9B14
	// (set) Token: 0x06006C09 RID: 27657 RVA: 0x001FB91C File Offset: 0x001F9B1C
	public float itemOffsetEnd
	{
		get
		{
			return this._itemOffsetEnd;
		}
		set
		{
			if (value < 0f)
			{
				value = 0f;
			}
			this._itemOffsetEnd = value;
			this.Refresh();
		}
	}

	// Token: 0x06006C0A RID: 27658 RVA: 0x001FB940 File Offset: 0x001F9B40
	private void Awake()
	{
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x06006C0B RID: 27659 RVA: 0x001FB948 File Offset: 0x001F9B48
	private void Refresh()
	{
		if (this._pathMode == ItemPath.PathMode.LINEAR)
		{
			if (this._itemPositionMode == ItemPath.ItemPositionMode.ITEM_SEPARATION)
			{
				this.PlaceElementsLinearSeparation();
			}
			else if (this._itemPositionMode == ItemPath.ItemPositionMode.FIXED_ITEMS)
			{
				this.PlaceElementsLinearFixed();
			}
		}
		else if (this._pathMode == ItemPath.PathMode.BEZIER)
		{
			this.RefreshBezier();
			if (this._itemPositionMode == ItemPath.ItemPositionMode.ITEM_SEPARATION)
			{
				this.PlaceElementsBezierDistance(this._itemDistance);
			}
			else if (this._itemPositionMode == ItemPath.ItemPositionMode.FIXED_ITEMS)
			{
				float distance = (this._bezier.distance - this._itemOffsetBegin - this._itemOffsetEnd) / (float)this._numItems;
				this.PlaceElementsBezierDistance(distance);
			}
		}
	}

	// Token: 0x06006C0C RID: 27660 RVA: 0x001FB9F0 File Offset: 0x001F9BF0
	private void RefreshBezier()
	{
		if (this._bezier == null)
		{
			this._bezier = new BezierCurve(this._v3PathBegin, this._v3PathBeginDirection, this._v3PathEndDirection, this._v3PathEnd);
		}
		else
		{
			this._bezier.Set(this._v3PathBegin, this._v3PathBeginDirection, this._v3PathEndDirection, this._v3PathEnd);
		}
	}

	// Token: 0x06006C0D RID: 27661 RVA: 0x001FBA54 File Offset: 0x001F9C54
	private void PlaceElementsLinearFixed()
	{
		int i = 0;
		Vector3 v3PathBegin = this._v3PathBegin;
		Vector3 forward = new Vector3(this._v3PathEnd.x - this._v3PathBegin.x, this._v3PathEnd.y - this._v3PathBegin.y, this._v3PathEnd.z - this._v3PathBegin.z);
		float num = forward.magnitude - this._itemOffsetBegin - this._itemOffsetEnd;
		if (num < 0f)
		{
			num = 0f;
		}
		if (forward.magnitude - this._itemOffsetBegin >= 0f)
		{
			float num2 = num / (float)(this._numItems - 1);
			forward.Normalize();
			Quaternion qtRotation;
			if (this._itemDirectionMode == ItemPath.ItemDirectionMode.PATH_DIRECTION)
			{
				qtRotation = Quaternion.LookRotation(forward);
			}
			else
			{
				qtRotation = Quaternion.identity;
			}
			for (i = 0; i < this._numItems; i++)
			{
				v3PathBegin.Set(this._v3PathBegin.x + this._itemOffsetBegin * forward.x + num2 * (float)i * forward.x, this._v3PathBegin.y + this._itemOffsetBegin * forward.y + num2 * (float)i * forward.y, this._v3PathBegin.z + this._itemOffsetBegin * forward.z + num2 * (float)i * forward.z);
				this.PlaceItem(i, v3PathBegin, qtRotation);
			}
		}
		this.RemoveItemsFrom(i);
	}

	// Token: 0x06006C0E RID: 27662 RVA: 0x001FBBCC File Offset: 0x001F9DCC
	private void PlaceElementsLinearSeparation()
	{
		Vector3 forward = new Vector3(this._v3PathEnd.x - this._v3PathBegin.x, this._v3PathEnd.y - this._v3PathBegin.y, this._v3PathEnd.z - this._v3PathBegin.z);
		forward.Normalize();
		Vector3 vector = new Vector3(this._v3PathBegin.x + this._itemOffsetBegin * forward.x, this._v3PathBegin.y + this._itemOffsetBegin * forward.y, this._v3PathBegin.z + this._itemOffsetBegin * forward.z);
		Vector3 v3Pos = vector;
		Vector3 vector2 = new Vector3(this._v3PathEnd.x - this._itemOffsetEnd * forward.x, this._v3PathEnd.y - this._itemOffsetEnd * forward.y, this._v3PathEnd.z - this._itemOffsetEnd * forward.z);
		Quaternion qtRotation;
		if (this._itemDirectionMode == ItemPath.ItemDirectionMode.PATH_DIRECTION)
		{
			qtRotation = Quaternion.LookRotation(forward);
		}
		else
		{
			qtRotation = Quaternion.identity;
		}
		int num = 200;
		int num2 = 0;
		if (this._itemDistance > 0f)
		{
			while ((forward.x <= 0f || v3Pos.x <= vector2.x) && (forward.x >= 0f || v3Pos.x >= vector2.x) && (forward.y <= 0f || v3Pos.y <= vector2.y) && (forward.y >= 0f || v3Pos.y >= vector2.y) && (forward.z <= 0f || v3Pos.z <= vector2.z) && (forward.z >= 0f || v3Pos.z >= vector2.z))
			{
				this.PlaceItem(num2, v3Pos, qtRotation);
				v3Pos.Set(v3Pos.x + this._itemDistance * forward.x, v3Pos.y + this._itemDistance * forward.y, v3Pos.z + this._itemDistance * forward.z);
				num2++;
				if (num2 > num)
				{
					Debug.Log("Broken, too many");
					IL_28A:
					this.RemoveItemsFrom(num2);
					return;
				}
			}
			goto IL_28A;
		}
	}

	// Token: 0x06006C0F RID: 27663 RVA: 0x001FBE6C File Offset: 0x001FA06C
	private void PlaceElementsBezierDistance(float distance)
	{
		float num = this._itemOffsetBegin;
		if (distance > 0f)
		{
			int num2 = 0;
			int num3 = 200;
			if (num + this._itemOffsetEnd <= this._bezier.distance)
			{
				Vector4 atDistance = this._bezier.GetAtDistance(num);
				while (atDistance.w <= 1f && num + this._itemOffsetEnd <= this._bezier.distance)
				{
					Quaternion qtRotation;
					if (this._itemDirectionMode == ItemPath.ItemDirectionMode.PATH_DIRECTION)
					{
						qtRotation = Quaternion.LookRotation(this._bezier.EvalDerivative(atDistance.w));
					}
					else
					{
						qtRotation = Quaternion.identity;
					}
					this.PlaceItem(num2, new Vector3(atDistance.x, atDistance.y, atDistance.z), qtRotation);
					num += distance;
					atDistance = this._bezier.GetAtDistance(num);
					num2++;
					if (num2 > num3)
					{
						Debug.Log("Broken, too many");
						break;
					}
				}
			}
			this.RemoveItemsFrom(num2);
		}
	}

	// Token: 0x06006C10 RID: 27664 RVA: 0x001FBF6C File Offset: 0x001FA16C
	private void PlaceItem(int index, Vector3 v3Pos, Quaternion qtRotation)
	{
		if (base.transform.childCount <= index)
		{
			GameObject gameObject;
			try
			{
				gameObject = UnityEngine.Object.Instantiate<GameObject>(this._item);
				gameObject.transform.position = v3Pos;
				gameObject.transform.rotation = qtRotation;
			}
			catch (Exception)
			{
				gameObject = (GameObject)UnityEngine.Object.Instantiate(this._item, v3Pos, qtRotation);
			}
			gameObject.name = this._item.name + "_" + (index + 1).ToString();
			gameObject.transform.parent = base.transform;
		}
		else
		{
			Transform child = base.transform.GetChild(index);
			child.position = v3Pos;
			child.rotation = qtRotation;
		}
	}

	// Token: 0x06006C11 RID: 27665 RVA: 0x001FC040 File Offset: 0x001FA240
	private void RemoveItemsFrom(int index)
	{
		int num = 0;
		while (base.transform.childCount > index)
		{
			Transform child = base.transform.GetChild(index);
			UnityEngine.Object.DestroyImmediate(child.gameObject);
			num++;
			if (num > 200)
			{
				Debug.Log("Break, too much");
				break;
			}
		}
	}

	// Token: 0x04005AEB RID: 23275
	[SerializeField]
	protected GameObject _item;

	// Token: 0x04005AEC RID: 23276
	[SerializeField]
	protected ItemPath.PathMode _pathMode;

	// Token: 0x04005AED RID: 23277
	[SerializeField]
	protected ItemPath.ItemDirectionMode _itemDirectionMode;

	// Token: 0x04005AEE RID: 23278
	[SerializeField]
	protected ItemPath.ItemPositionMode _itemPositionMode;

	// Token: 0x04005AEF RID: 23279
	[SerializeField]
	protected Vector3 _v3PathBegin;

	// Token: 0x04005AF0 RID: 23280
	[SerializeField]
	protected Vector3 _v3PathEnd;

	// Token: 0x04005AF1 RID: 23281
	[SerializeField]
	protected Vector3 _v3PathBeginDirection;

	// Token: 0x04005AF2 RID: 23282
	[SerializeField]
	protected Vector3 _v3PathEndDirection;

	// Token: 0x04005AF3 RID: 23283
	[SerializeField]
	protected int _numItems;

	// Token: 0x04005AF4 RID: 23284
	[SerializeField]
	protected float _itemDistance;

	// Token: 0x04005AF5 RID: 23285
	[SerializeField]
	protected float _itemOffsetBegin;

	// Token: 0x04005AF6 RID: 23286
	[SerializeField]
	protected float _itemOffsetEnd;

	// Token: 0x04005AF7 RID: 23287
	[SerializeField]
	protected BezierCurve _bezier;

	// Token: 0x02000DCC RID: 3532
	public enum ItemPositionMode
	{
		// Token: 0x04005AF9 RID: 23289
		FIXED_ITEMS,
		// Token: 0x04005AFA RID: 23290
		ITEM_SEPARATION
	}

	// Token: 0x02000DCD RID: 3533
	public enum ItemDirectionMode
	{
		// Token: 0x04005AFC RID: 23292
		ORIGINAL_DIRECTION,
		// Token: 0x04005AFD RID: 23293
		PATH_DIRECTION
	}

	// Token: 0x02000DCE RID: 3534
	public enum PathMode
	{
		// Token: 0x04005AFF RID: 23295
		LINEAR,
		// Token: 0x04005B00 RID: 23296
		BEZIER
	}
}
