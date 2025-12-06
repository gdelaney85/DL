using System;
using UnityEngine;

// Token: 0x020008EE RID: 2286
public class CameraRail : CameraDragonLand
{
	// Token: 0x0600407A RID: 16506 RVA: 0x00117074 File Offset: 0x00115274
	private void Start()
	{
	}

	// Token: 0x0600407B RID: 16507 RVA: 0x00117078 File Offset: 0x00115278
	private Transform GetMinDistance(Transform route)
	{
		float num = 1000f;
		Transform result = null;
		for (int i = 0; i < route.childCount; i++)
		{
			float num2 = Vector3.Magnitude(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position - route.GetChild(i).position);
			if (num2 < num)
			{
				result = route.GetChild(i);
				num = num2;
				this._index = i;
			}
		}
		return result;
	}

	// Token: 0x0600407C RID: 16508 RVA: 0x001170F0 File Offset: 0x001152F0
	public void ConfigureParameters(Transform route, float time, float ElasticityCamera, bool ApplyHeight, Transform dummy, float offsetForward)
	{
		this._maxTime = time;
		this._deltaTime = 0f;
		this._acumHeight = 0f;
		this._route = route;
		this._startPositionCamera = Camera.main.transform.position;
		this._startRotationCamera = Camera.main.transform.rotation;
		this._currentPointInRail = this.GetMinDistance(route);
		if (this._index > 0)
		{
			this._previousPointInRail = this._route.GetChild(this._index - 1);
		}
		else
		{
			this._previousPointInRail = this._currentPointInRail;
		}
		if (this._index < this._route.childCount - 1)
		{
			this._nextPointInRail = this._route.GetChild(this._index + 1);
		}
		else
		{
			this._nextPointInRail = this._currentPointInRail;
		}
		this._applyHeight = ApplyHeight;
		Vector3 vector = -this._currentPointInRail.right;
		Vector3 a = Vector3.Cross(Vector3.up, vector);
		this._dummyEndPosition = dummy;
		vector = Quaternion.Euler(dummy.rotation.eulerAngles.x * a) * vector;
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		this.GetProjectedPosition(ref zero2, ref zero);
		Vector3 vector2 = this._currentPointInRail.position + zero;
		Vector3 vector3 = this._currentPointInRail.position + zero2;
		this.UpdateDistancesBetweenPoints(vector3, vector2);
		this.GetProjectedPosition(ref zero2, ref zero);
		vector2 = this._currentPointInRail.position + zero;
		vector3 = this._currentPointInRail.position + zero2;
		if (this.TowardToNextPoint())
		{
			this._endPoint = vector2;
		}
		else
		{
			this._endPoint = vector3;
		}
		dummy.position = this._endPoint - vector * offsetForward;
		float x = dummy.rotation.eulerAngles.x;
		dummy.LookAt(this._endPoint);
		Vector3 eulerAngles = dummy.eulerAngles;
		eulerAngles.x = x;
		dummy.rotation = Quaternion.Euler(eulerAngles);
		this._firstPoint = this._endPoint;
		this._firstPoint.y = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y;
		this._elasticityCamera = ElasticityCamera;
		this._kinematicActive = true;
		this._distanceForward = offsetForward;
	}

	// Token: 0x0600407D RID: 16509 RVA: 0x00117370 File Offset: 0x00115570
	private void DisableKinematic()
	{
		this._kinematicActive = false;
		this._endPoint = Camera.main.transform.position;
	}

	// Token: 0x0600407E RID: 16510 RVA: 0x00117390 File Offset: 0x00115590
	private void FixedUpdate()
	{
		bool flag = this.CheckPositionsPlayer();
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (flag && this._applyHeight)
		{
			if (Mathf.Abs(this._previousPosition.y - dragon.transform.position.y) > 0.25f)
			{
				this._acumHeight += dragon.transform.position.y - this._previousPosition.y;
			}
			this._previousPosition = dragon.transform.position;
		}
		else if (!this._applyHeight)
		{
			this._acumHeight += dragon.transform.position.y - this._previousPosition.y;
			this._previousPosition = dragon.transform.position;
		}
		if (this._kinematicActive)
		{
			this.CheckTransitionCamera();
		}
		else
		{
			this.CheckCameraRail(flag);
		}
	}

	// Token: 0x0600407F RID: 16511 RVA: 0x0011749C File Offset: 0x0011569C
	private bool CheckPositionsPlayer()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		bool flag = PhysicsHelper.IsCollisionGround(dragon.transform, 0f);
		if (flag && this._kinematicActive)
		{
			this._previousPosition = dragon.transform.position;
		}
		return flag;
	}

	// Token: 0x06004080 RID: 16512 RVA: 0x001174F0 File Offset: 0x001156F0
	private void CheckTransitionCamera()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._maxTime)
		{
			Camera.main.transform.rotation = this._dummyEndPosition.rotation;
			this.DisableKinematic();
		}
		else
		{
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector3 b = Vector3.zero;
			this.GetProjectedPosition(ref zero, ref zero2);
			b = ((!this.TowardToNextPoint()) ? zero : zero2);
			float num = this._deltaTime / this._maxTime;
			float t = num * num * (3f - 2f * num);
			Camera.main.transform.position = Vector3.Lerp(this._startPositionCamera, this._dummyEndPosition.position + b, t);
			Camera.main.transform.rotation = Quaternion.Slerp(this._startRotationCamera, this._dummyEndPosition.rotation, t);
			Vector3 eulerAngles = Camera.main.transform.rotation.eulerAngles;
			Vector3 position = Camera.main.transform.position;
			if (eulerAngles.x > 0f)
			{
				position.y = Mathf.Max(position.y, IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y + 2f);
				Camera.main.transform.position = position;
			}
		}
	}

	// Token: 0x06004081 RID: 16513 RVA: 0x00117674 File Offset: 0x00115874
	private void GetProjectedPosition(ref Vector3 projectedPrevious, ref Vector3 projectedNext)
	{
		Vector3 position = this._currentPointInRail.position;
		Vector3 vector = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position - position;
		projectedNext = Vector3.Project(vector, (this._nextPointInRail.position - this._currentPointInRail.position).normalized);
		projectedPrevious = Vector3.Project(vector, (this._currentPointInRail.position - this._previousPointInRail.position).normalized);
	}

	// Token: 0x06004082 RID: 16514 RVA: 0x0011770C File Offset: 0x0011590C
	private void UpdateDistancesBetweenPoints(Vector3 previousPosition, Vector3 nextPosition)
	{
		float num = Vector3.Magnitude(this._nextPointInRail.position - nextPosition);
		float num2 = Vector3.Magnitude(this._currentPointInRail.position - nextPosition);
		float num3 = Vector3.Magnitude(this._previousPointInRail.position - previousPosition);
		float num4 = Vector3.Magnitude(this._currentPointInRail.position - previousPosition);
		if (num < num2)
		{
			this._previousPointInRail = this._currentPointInRail;
			this._currentPointInRail = this._nextPointInRail;
			if (this._index < this._route.childCount - 2)
			{
				this._index++;
				this._nextPointInRail = this._route.GetChild(this._index + 1);
			}
		}
		if (num3 < num4)
		{
			this._nextPointInRail = this._currentPointInRail;
			this._currentPointInRail = this._previousPointInRail;
			if (this._index >= 1)
			{
				this._index--;
				this._previousPointInRail = this._route.GetChild(Mathf.Max(this._index - 1, 0));
			}
		}
	}

	// Token: 0x06004083 RID: 16515 RVA: 0x0011782C File Offset: 0x00115A2C
	private bool TowardToNextPoint()
	{
		return this._currentPointInRail.InverseTransformPoint(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position).z >= 0f;
	}

	// Token: 0x06004084 RID: 16516 RVA: 0x00117870 File Offset: 0x00115A70
	private void CheckCameraRail(bool collisionWithGround)
	{
		this._positionCamera = Camera.main.transform.position;
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		this.GetProjectedPosition(ref zero2, ref zero);
		Vector3 vector = this._currentPointInRail.position + zero;
		Vector3 vector2 = this._currentPointInRail.position + zero2;
		this.UpdateDistancesBetweenPoints(vector2, vector);
		this.GetProjectedPosition(ref zero2, ref zero);
		vector = this._currentPointInRail.position + zero;
		vector2 = this._currentPointInRail.position + zero2;
		if (this.TowardToNextPoint())
		{
			this._endPoint = vector;
		}
		else
		{
			this._endPoint = vector2;
		}
		Quaternion quaternion = Camera.main.transform.rotation;
		float x = quaternion.eulerAngles.x;
		Vector3 eulerAngles = Quaternion.LookRotation(-this._currentPointInRail.right).eulerAngles;
		eulerAngles.x = x;
		Quaternion b = Quaternion.Euler(eulerAngles);
		eulerAngles = Quaternion.Slerp(quaternion, b, this._elasticityCamera * 0.1f * PrototypeHelper.GetDeltaTimeToLerp()).eulerAngles;
		eulerAngles.x = x;
		quaternion = Quaternion.Euler(eulerAngles);
		Camera.main.transform.rotation = quaternion;
		float y = Camera.main.transform.position.y;
		float num = -(this._endPoint.y - this._firstPoint.y);
		if (this._applyHeight)
		{
			Camera.main.transform.position = Vector3.Lerp(this._positionCamera, this._endPoint - Camera.main.transform.forward * this._distanceForward + Vector3.up * (this._acumHeight + num), this._elasticityCamera * PrototypeHelper.GetDeltaTimeToLerp());
			if (!collisionWithGround)
			{
				Vector3 position = Camera.main.transform.position;
				position.y = y;
				Camera.main.transform.position = position;
			}
		}
		else
		{
			this._endPoint.y = this._firstPoint.y;
			Camera.main.transform.position = Vector3.Lerp(this._positionCamera, this._endPoint - Camera.main.transform.forward * this._distanceForward + Vector3.up * this._acumHeight, this._elasticityCamera * PrototypeHelper.GetDeltaTimeToLerp());
			eulerAngles = Camera.main.transform.rotation.eulerAngles;
			Vector3 position2 = Camera.main.transform.position;
			if (eulerAngles.x > 0f)
			{
				position2.y = Mathf.Max(position2.y, IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y + 2f);
				Camera.main.transform.position = position2;
			}
		}
	}

	// Token: 0x06004085 RID: 16517 RVA: 0x00117B94 File Offset: 0x00115D94
	private void OnDrawGizmos()
	{
		if (this._nextPointInRail != null && IGameController.IGCInstance.PlayerControllerProxyRef != null)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawSphere(this._nextPointInRail.position, 0.5f);
			Gizmos.color = Color.blue;
			Gizmos.DrawSphere(this._currentPointInRail.position, 0.5f);
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(this._previousPointInRail.position, 0.5f);
			Gizmos.DrawLine(this._currentPointInRail.position, IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position);
			Gizmos.DrawLine(this._currentPointInRail.position, this._endPoint);
			Gizmos.DrawLine(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position, this._endPoint);
		}
	}

	// Token: 0x0400331A RID: 13082
	private Transform _route;

	// Token: 0x0400331B RID: 13083
	private Vector3 _firstPoint = Vector3.zero;

	// Token: 0x0400331C RID: 13084
	private Transform _previousPointInRail;

	// Token: 0x0400331D RID: 13085
	private Transform _currentPointInRail;

	// Token: 0x0400331E RID: 13086
	private Transform _nextPointInRail;

	// Token: 0x0400331F RID: 13087
	private Transform _dummyEndPosition;

	// Token: 0x04003320 RID: 13088
	private Vector3 _endPoint = Vector3.zero;

	// Token: 0x04003321 RID: 13089
	private Vector3 _startPositionCamera = Vector3.zero;

	// Token: 0x04003322 RID: 13090
	private Quaternion _startRotationCamera = Quaternion.identity;

	// Token: 0x04003323 RID: 13091
	private float _elasticityCamera = 0.01f;

	// Token: 0x04003324 RID: 13092
	private bool _kinematicActive;

	// Token: 0x04003325 RID: 13093
	private float _distanceForward;

	// Token: 0x04003326 RID: 13094
	private Vector3 _positionCamera = Vector3.zero;

	// Token: 0x04003327 RID: 13095
	private Vector3 _previousPosition = Vector3.zero;

	// Token: 0x04003328 RID: 13096
	private float _acumHeight;

	// Token: 0x04003329 RID: 13097
	private int _index;

	// Token: 0x0400332A RID: 13098
	private bool _applyHeight = true;

	// Token: 0x0400332B RID: 13099
	private float _deltaTime;

	// Token: 0x0400332C RID: 13100
	private float _maxTime;
}
