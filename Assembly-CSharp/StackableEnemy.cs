using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009A6 RID: 2470
public class StackableEnemy : MonoBehaviour
{
	// Token: 0x1700089D RID: 2205
	// (get) Token: 0x06004844 RID: 18500 RVA: 0x0013E6C4 File Offset: 0x0013C8C4
	// (set) Token: 0x06004845 RID: 18501 RVA: 0x0013E6CC File Offset: 0x0013C8CC
	public int CurrentRoamDest
	{
		get
		{
			return this._currentRoamDest;
		}
		set
		{
			this._currentRoamDest = value;
		}
	}

	// Token: 0x06004846 RID: 18502 RVA: 0x0013E6D8 File Offset: 0x0013C8D8
	private void Start()
	{
		if (this.orientation == ColumnOrientation.HORIZONTAL)
		{
			this.SetInitialPositions();
		}
		EnemyBehavior[] componentsInChildren = base.GetComponentsInChildren<EnemyBehavior>();
		foreach (EnemyBehavior enemyBehavior in componentsInChildren)
		{
			enemyBehavior.CanFall = false;
		}
	}

	// Token: 0x06004847 RID: 18503 RVA: 0x0013E720 File Offset: 0x0013C920
	private void Update()
	{
		if (this._firstUpdate)
		{
			this._firstUpdate = false;
			this.Elements.Clear();
			for (int i = 0; i < base.transform.childCount; i++)
			{
				if (base.transform.GetChild(i).gameObject.activeSelf)
				{
					StackableElement componentInChildren = base.transform.GetChild(i).gameObject.GetComponentInChildren<StackableElement>();
					if (componentInChildren != null)
					{
						componentInChildren.StackableEnemy = this;
						VirtualPosition componentInChildren2 = base.transform.GetChild(i).gameObject.GetComponentInChildren<VirtualPosition>();
						StackableElementType stackElement = componentInChildren.GetStackElement();
						IElementPosition elementPosition;
						if (stackElement != StackableElementType.ENEMY)
						{
							if (this.orientation == ColumnOrientation.VERTICAL)
							{
								elementPosition = base.transform.GetChild(i).gameObject.AddComponent<ColumnItemPosition>();
							}
							else
							{
								elementPosition = base.transform.GetChild(i).gameObject.AddComponent<RowItemPosition>();
							}
						}
						else if (this.orientation == ColumnOrientation.VERTICAL)
						{
							elementPosition = base.transform.GetChild(i).gameObject.AddComponent<ColumnEnemyPosition>();
						}
						else
						{
							elementPosition = base.transform.GetChild(i).gameObject.AddComponent<RowEnemyPosition>();
						}
						if (elementPosition != null)
						{
							elementPosition.InitialPos = i;
							ElementValues item = new ElementValues(elementPosition, elementPosition.gameObject, componentInChildren2);
							this.Elements.Add(item);
						}
					}
					IEnemy component = base.transform.GetChild(i).gameObject.GetComponent<IEnemy>();
					if (component && component.GetComponent<EnemyWalker>())
					{
						component._behaviorController.StunnedBehavior = null;
					}
				}
			}
			this.InitializeValues();
			for (int j = 0; j < this.Elements.Count; j++)
			{
				this.Elements[j]._element.SetValues();
				this.Elements[j]._element.InitializeFirstPosition();
			}
		}
	}

	// Token: 0x06004848 RID: 18504 RVA: 0x0013E928 File Offset: 0x0013CB28
	public Vector3 GetPositionForSnakePosition(int pos)
	{
		return this._initialPositions[pos];
	}

	// Token: 0x06004849 RID: 18505 RVA: 0x0013E938 File Offset: 0x0013CB38
	private void SetInitialPositions()
	{
		float num = 1.5f;
		this._initialPositions = new Dictionary<int, Vector3>();
		int childCount = base.transform.childCount;
		int num2 = 0;
		for (int i = 0; i < childCount; i++)
		{
			if (i == 0)
			{
				this._initialPositions[i] = this.GetPathPoint(0);
				num2--;
			}
			else
			{
				Vector3 vector = this._initialPositions[i - 1];
				float num3 = Vector3.Distance(vector, this.GetPathPoint(num2));
				if (num3 > num)
				{
					this._initialPositions[i] = Vector3.MoveTowards(vector, this.GetPathPoint(num2), num);
				}
				else
				{
					this._initialPositions[i] = Vector3.MoveTowards(this.GetPathPoint(num2), this.GetPathPoint(num2 - 1), num - num3);
					num2--;
				}
			}
		}
	}

	// Token: 0x0600484A RID: 18506 RVA: 0x0013EA0C File Offset: 0x0013CC0C
	private Vector3 GetPathPoint(int child)
	{
		while (child < 0)
		{
			child += this.RoamRoamPositions.childCount;
		}
		return this.RoamRoamPositions.GetChild(child).position;
	}

	// Token: 0x0600484B RID: 18507 RVA: 0x0013EA48 File Offset: 0x0013CC48
	private void InitializeValues()
	{
		this.Elements.RemoveAll((ElementValues o) => o == null);
		ElementValues previous = new ElementValues();
		ElementValues next = new ElementValues();
		for (int i = 0; i < this.Elements.Count; i++)
		{
			if (this.Elements[i] != null)
			{
				if (i < this.Elements.Count - 1)
				{
					next = this.Elements[i + 1];
				}
				this.Elements[i]._element.Init(this, previous, this.Elements[i], next, this.FollowBaseOrientation);
				previous = this.Elements[i];
				next = new ElementValues();
			}
		}
		if (this.Elements.Count > 0)
		{
			this._first = this.Elements[0];
		}
	}

	// Token: 0x0600484C RID: 18508 RVA: 0x0013EB3C File Offset: 0x0013CD3C
	public void DestroyElement(GameObject gameObject)
	{
		if (gameObject != null)
		{
			IElementPosition component = gameObject.GetComponent<IElementPosition>();
			if (component != null)
			{
				switch (component._elementPosition)
				{
				case ElementPosition.FIRST:
					if (component._next._element != null)
					{
						this._first = component._next;
						component._next._element.UpdateFirst(component._previous, true);
					}
					break;
				case ElementPosition.MIDDLE:
					if (component._previous._element != null)
					{
						component._previous._element.UpdatePrevious(component._next);
					}
					if (component._next._element != null)
					{
						component._next._element.UpdateNext(component._previous, true);
					}
					break;
				case ElementPosition.LAST:
					if (component._previous._element != null)
					{
						component._previous._element.UpdatePrevious(component._next);
					}
					break;
				}
				component.transform.parent = null;
				UnityEngine.Object.Destroy(component);
				if (base.transform.childCount == 0)
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}
			}
		}
	}

	// Token: 0x04003866 RID: 14438
	[HideInInspector]
	public List<ElementValues> Elements = new List<ElementValues>();

	// Token: 0x04003867 RID: 14439
	[SerializeField]
	public ElementValues _first;

	// Token: 0x04003868 RID: 14440
	private int _currentRoamDest;

	// Token: 0x04003869 RID: 14441
	public ColumnOrientation orientation;

	// Token: 0x0400386A RID: 14442
	public bool FollowBaseOrientation;

	// Token: 0x0400386B RID: 14443
	public bool useRoamBehaviour;

	// Token: 0x0400386C RID: 14444
	public BehaviourRoamType RoamBehaviourRoamType = BehaviourRoamType.LOOP;

	// Token: 0x0400386D RID: 14445
	public Transform RoamRoamPositions;

	// Token: 0x0400386E RID: 14446
	public bool RoamRandomPath;

	// Token: 0x0400386F RID: 14447
	public float RoamRoamSpeed = 1.5f;

	// Token: 0x04003870 RID: 14448
	public float RoamWaitTime = 1f;

	// Token: 0x04003871 RID: 14449
	public GameObject RoamRoamArround;

	// Token: 0x04003872 RID: 14450
	public float RoamRoamRadius = 3f;

	// Token: 0x04003873 RID: 14451
	public GameObject Roam_goToFollow;

	// Token: 0x04003874 RID: 14452
	private bool _firstUpdate = true;

	// Token: 0x04003875 RID: 14453
	private Dictionary<int, Vector3> _initialPositions;
}
