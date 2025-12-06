using System;
using UnityEngine;

// Token: 0x02000D7A RID: 3450
public class TutorialStepData
{
	// Token: 0x060067FB RID: 26619 RVA: 0x001E7C28 File Offset: 0x001E5E28
	public TutorialStepData(int tutorialId, string nameClass, int idStep, int nextStepId, string text, bool blocking, string positionMentor, string nameElementToPoint, Vector3 position, float rotation, Vector3 offsetPositionMentor, string parameters, string funnelId, int rootTutorial, string typeTutorial, bool enabled, float waitingTimeBeforeAppear, bool appearMentor)
	{
		this._tutorialId = tutorialId;
		this._nameClass = nameClass;
		this._idStep = idStep;
		this._nextStepId = nextStepId;
		this._text = text;
		this._blocking = blocking;
		this._waitingTimeBeforeAppear = waitingTimeBeforeAppear;
		this._appearMentor = appearMentor;
		if (positionMentor.Length == 0)
		{
			this._typePositionMentor = TutorialStepData.ETypePositionMentor.CENTER;
		}
		else
		{
			this._typePositionMentor = (TutorialStepData.ETypePositionMentor)((int)Enum.Parse(typeof(TutorialStepData.ETypePositionMentor), positionMentor.ToUpper()));
		}
		try
		{
			if (typeTutorial.Length == 0 || typeTutorial.Contains("-"))
			{
				this._typeTutorial = TutorialManager.Tutorials.NO_TUTORIAL;
			}
			else
			{
				object obj = Enum.Parse(typeof(TutorialManager.Tutorials), typeTutorial.ToUpper());
				if (obj != null)
				{
					this._typeTutorial = (TutorialManager.Tutorials)((int)obj);
				}
				else
				{
					this._typeTutorial = TutorialManager.Tutorials.DRAGON_UPGRADE;
				}
			}
		}
		catch
		{
		}
		this._nameElementToPoint = nameElementToPoint;
		this._position = position;
		this._rotation = rotation;
		this._funnelId = funnelId;
		this._offsetPositionMentor = offsetPositionMentor;
		this._parameters = parameters;
		this._rootTutorial = rootTutorial;
		this._enabled = enabled;
	}

	// Token: 0x17000BAC RID: 2988
	// (get) Token: 0x060067FC RID: 26620 RVA: 0x001E7D88 File Offset: 0x001E5F88
	public int TutorialId
	{
		get
		{
			return this._tutorialId;
		}
	}

	// Token: 0x17000BAD RID: 2989
	// (get) Token: 0x060067FD RID: 26621 RVA: 0x001E7D90 File Offset: 0x001E5F90
	public int IdStep
	{
		get
		{
			return this._idStep;
		}
	}

	// Token: 0x17000BAE RID: 2990
	// (get) Token: 0x060067FE RID: 26622 RVA: 0x001E7D98 File Offset: 0x001E5F98
	public int NextStepId
	{
		get
		{
			return this._nextStepId;
		}
	}

	// Token: 0x17000BAF RID: 2991
	// (get) Token: 0x060067FF RID: 26623 RVA: 0x001E7DA0 File Offset: 0x001E5FA0
	public int RootTutorial
	{
		get
		{
			return this._rootTutorial;
		}
	}

	// Token: 0x17000BB0 RID: 2992
	// (get) Token: 0x06006800 RID: 26624 RVA: 0x001E7DA8 File Offset: 0x001E5FA8
	public float RotationAngle
	{
		get
		{
			return this._rotation;
		}
	}

	// Token: 0x17000BB1 RID: 2993
	// (get) Token: 0x06006801 RID: 26625 RVA: 0x001E7DB0 File Offset: 0x001E5FB0
	public float WaitingTimeBeforeAppear
	{
		get
		{
			return this._waitingTimeBeforeAppear;
		}
	}

	// Token: 0x17000BB2 RID: 2994
	// (get) Token: 0x06006802 RID: 26626 RVA: 0x001E7DB8 File Offset: 0x001E5FB8
	public string Parameters
	{
		get
		{
			return this._parameters;
		}
	}

	// Token: 0x17000BB3 RID: 2995
	// (get) Token: 0x06006803 RID: 26627 RVA: 0x001E7DC0 File Offset: 0x001E5FC0
	public string FunnelId
	{
		get
		{
			return this._funnelId;
		}
	}

	// Token: 0x17000BB4 RID: 2996
	// (get) Token: 0x06006804 RID: 26628 RVA: 0x001E7DC8 File Offset: 0x001E5FC8
	public string TextInfo
	{
		get
		{
			return this._text;
		}
	}

	// Token: 0x17000BB5 RID: 2997
	// (get) Token: 0x06006805 RID: 26629 RVA: 0x001E7DD0 File Offset: 0x001E5FD0
	public string NameElementToPoint
	{
		get
		{
			return this._nameElementToPoint;
		}
	}

	// Token: 0x17000BB6 RID: 2998
	// (get) Token: 0x06006806 RID: 26630 RVA: 0x001E7DD8 File Offset: 0x001E5FD8
	public string NameClass
	{
		get
		{
			return this._nameClass;
		}
	}

	// Token: 0x17000BB7 RID: 2999
	// (get) Token: 0x06006807 RID: 26631 RVA: 0x001E7DE0 File Offset: 0x001E5FE0
	public bool Blocking
	{
		get
		{
			return this._blocking;
		}
	}

	// Token: 0x17000BB8 RID: 3000
	// (get) Token: 0x06006808 RID: 26632 RVA: 0x001E7DE8 File Offset: 0x001E5FE8
	public bool TutorialBlock
	{
		get
		{
			return this._blocking;
		}
	}

	// Token: 0x17000BB9 RID: 3001
	// (get) Token: 0x06006809 RID: 26633 RVA: 0x001E7DF0 File Offset: 0x001E5FF0
	public bool EnabledTutorial
	{
		get
		{
			return this._enabled;
		}
	}

	// Token: 0x17000BBA RID: 3002
	// (get) Token: 0x0600680A RID: 26634 RVA: 0x001E7DF8 File Offset: 0x001E5FF8
	public Vector3 PositionArrow
	{
		get
		{
			return this._position;
		}
	}

	// Token: 0x17000BBB RID: 3003
	// (get) Token: 0x0600680B RID: 26635 RVA: 0x001E7E00 File Offset: 0x001E6000
	public TutorialStepData.ETypePositionMentor TypePositionMentor
	{
		get
		{
			return this._typePositionMentor;
		}
	}

	// Token: 0x17000BBC RID: 3004
	// (get) Token: 0x0600680C RID: 26636 RVA: 0x001E7E08 File Offset: 0x001E6008
	public Vector3 OffsetPositionMentor
	{
		get
		{
			return this._offsetPositionMentor;
		}
	}

	// Token: 0x17000BBD RID: 3005
	// (get) Token: 0x0600680D RID: 26637 RVA: 0x001E7E10 File Offset: 0x001E6010
	public TutorialManager.Tutorials TypeTutorial
	{
		get
		{
			return this._typeTutorial;
		}
	}

	// Token: 0x17000BBE RID: 3006
	// (get) Token: 0x0600680E RID: 26638 RVA: 0x001E7E18 File Offset: 0x001E6018
	public bool AppearMentor
	{
		get
		{
			return this._appearMentor;
		}
	}

	// Token: 0x0400596A RID: 22890
	private bool _appearMentor = true;

	// Token: 0x0400596B RID: 22891
	private int _tutorialId;

	// Token: 0x0400596C RID: 22892
	private int _idStep;

	// Token: 0x0400596D RID: 22893
	private int _nextStepId;

	// Token: 0x0400596E RID: 22894
	private int _rootTutorial;

	// Token: 0x0400596F RID: 22895
	private float _waitingTimeBeforeAppear;

	// Token: 0x04005970 RID: 22896
	private float _rotation;

	// Token: 0x04005971 RID: 22897
	private string _funnelId;

	// Token: 0x04005972 RID: 22898
	private string _text;

	// Token: 0x04005973 RID: 22899
	private string _nameElementToPoint;

	// Token: 0x04005974 RID: 22900
	private string _nameClass;

	// Token: 0x04005975 RID: 22901
	private string _parameters;

	// Token: 0x04005976 RID: 22902
	private bool _blocking;

	// Token: 0x04005977 RID: 22903
	private bool _enabled;

	// Token: 0x04005978 RID: 22904
	private Vector3 _position = Vector3.zero;

	// Token: 0x04005979 RID: 22905
	private TutorialStepData.ETypePositionMentor _typePositionMentor;

	// Token: 0x0400597A RID: 22906
	private Vector3 _offsetPositionMentor;

	// Token: 0x0400597B RID: 22907
	private TutorialManager.Tutorials _typeTutorial;

	// Token: 0x02000D7B RID: 3451
	public enum ETypeStartTrigger
	{
		// Token: 0x0400597D RID: 22909
		PARENT,
		// Token: 0x0400597E RID: 22910
		START_LEVEL,
		// Token: 0x0400597F RID: 22911
		DRAGON_STEPPED
	}

	// Token: 0x02000D7C RID: 3452
	public enum ETypeEndTrigger
	{
		// Token: 0x04005981 RID: 22913
		TAP,
		// Token: 0x04005982 RID: 22914
		WAIT_TIME,
		// Token: 0x04005983 RID: 22915
		DRAGON_STEP
	}

	// Token: 0x02000D7D RID: 3453
	public enum ETypePositionMentor
	{
		// Token: 0x04005985 RID: 22917
		RIGHT,
		// Token: 0x04005986 RID: 22918
		CENTER,
		// Token: 0x04005987 RID: 22919
		LEFT
	}
}
