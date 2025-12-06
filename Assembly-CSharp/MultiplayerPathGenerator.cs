using System;
using UnityEngine;

// Token: 0x02000BAC RID: 2988
public class MultiplayerPathGenerator : MonoBehaviour
{
	// Token: 0x060059A1 RID: 22945 RVA: 0x00197DF0 File Offset: 0x00195FF0
	private void Start()
	{
		this._botPath = new GameObject
		{
			transform = 
			{
				position = Vector3.zero
			},
			name = "New Bot Path",
			transform = 
			{
				parent = base.transform
			}
		}.AddComponent<BothPath>();
	}

	// Token: 0x060059A2 RID: 22946 RVA: 0x00197E3C File Offset: 0x0019603C
	public void AddNode(Vector3 position)
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = position;
		gameObject.name = "BotPathPoint";
		gameObject.transform.parent = this._botPath.transform;
		BotPathPoint botPathPoint = gameObject.AddComponent<BotPathPoint>();
		if (this._lastNode != null)
		{
			this._lastNode.NextPoint = botPathPoint;
		}
		else
		{
			botPathPoint.TheFirst = true;
		}
		RaycastHit raycastHit;
		if (Physics.Raycast(position, Vector3.down, out raycastHit, 2f, PhysicsHelper.GetDefaultCollisionLayer()) && !raycastHit.collider.isTrigger)
		{
			gameObject.transform.position = raycastHit.point;
		}
		this._lastNode = botPathPoint;
	}

	// Token: 0x04004AF7 RID: 19191
	private BothPath _botPath;

	// Token: 0x04004AF8 RID: 19192
	private BotPathPoint _lastNode;
}
