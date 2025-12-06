using System;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x020005AE RID: 1454
	public class StateMachine<Transition, StateType, State> : IDisposable where State : IState
	{
		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060031FF RID: 12799 RVA: 0x000D914C File Offset: 0x000D734C
		public StateType CurrentStateType
		{
			get
			{
				return this._currentStateType;
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06003200 RID: 12800 RVA: 0x000D9154 File Offset: 0x000D7354
		public State CurrentState
		{
			get
			{
				return this._currentState;
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06003201 RID: 12801 RVA: 0x000D915C File Offset: 0x000D735C
		public bool IsInTransition
		{
			get
			{
				return this._nextState != null;
			}
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x000D9170 File Offset: 0x000D7370
		public void Update()
		{
			this._nextStateDeltaTime -= Time.deltaTime;
			if (this._nextState != null && this._nextStateDeltaTime <= 0f)
			{
				State currentState = this._currentState;
				this._currentState = this._nextState;
				this._currentStateType = this._nextStateType;
				this._nextState = default(State);
				if (currentState != null)
				{
					currentState.OnStateExit();
				}
				this._currentState.OnStateEnter();
			}
			if (this._currentState != null)
			{
				this._currentState.Update();
			}
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x000D9228 File Offset: 0x000D7428
		public void FixedUpdate()
		{
			if (this._currentState != null)
			{
				this._currentState.FixedUpdate();
			}
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x000D924C File Offset: 0x000D744C
		public void DefineState(StateType type, State state)
		{
			this._states[type] = state;
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x000D925C File Offset: 0x000D745C
		public void DefineTransition(StateType from, Transition trans, StateType to)
		{
			this._stateTransitions[new StateMachine<Transition, StateType, State>.StateTransition(trans, from)] = to;
		}

		// Token: 0x06003206 RID: 12806 RVA: 0x000D9274 File Offset: 0x000D7474
		public void DefineTransition(Transition trans, StateType to)
		{
			this._transitions[trans] = to;
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x000D9284 File Offset: 0x000D7484
		public bool ChangeToState(StateType type, float deltaTime = 0f)
		{
			State state;
			return this._states.TryGetValue(type, out state) && this.ChangeToState(type, (State)((object)state.Clone()), deltaTime);
		}

		// Token: 0x06003208 RID: 12808 RVA: 0x000D92C0 File Offset: 0x000D74C0
		public bool ChangeToState(StateType type, State state, float deltaTime = 0f)
		{
			if (this._currentState != null)
			{
				this._currentState.OnStateUnload();
			}
			this._nextStateDeltaTime = deltaTime;
			this._nextState = state;
			this._nextStateType = type;
			this._nextState.OnStateLoad();
			return true;
		}

		// Token: 0x06003209 RID: 12809 RVA: 0x000D9318 File Offset: 0x000D7518
		public bool ChangeToStateWithTransition(Transition trans, float deltaTime = 0f)
		{
			StateType type;
			return (this._stateTransitions.TryGetValue(new StateMachine<Transition, StateType, State>.StateTransition(trans, this._currentStateType), out type) || this._transitions.TryGetValue(trans, out type)) && this.ChangeToState(type, deltaTime);
		}

		// Token: 0x0600320A RID: 12810 RVA: 0x000D9360 File Offset: 0x000D7560
		public void Dispose()
		{
			this._nextState = default(State);
			if (this._currentState != null)
			{
				this._currentState.OnStateUnload();
				this._currentState.OnStateExit();
				this._currentState = default(State);
			}
		}

		// Token: 0x0400229F RID: 8863
		private float _nextStateDeltaTime;

		// Token: 0x040022A0 RID: 8864
		private StateType _nextStateType;

		// Token: 0x040022A1 RID: 8865
		private State _nextState;

		// Token: 0x040022A2 RID: 8866
		private Dictionary<StateMachine<Transition, StateType, State>.StateTransition, StateType> _stateTransitions = new Dictionary<StateMachine<Transition, StateType, State>.StateTransition, StateType>();

		// Token: 0x040022A3 RID: 8867
		private Dictionary<Transition, StateType> _transitions = new Dictionary<Transition, StateType>();

		// Token: 0x040022A4 RID: 8868
		private Dictionary<StateType, State> _states = new Dictionary<StateType, State>();

		// Token: 0x040022A5 RID: 8869
		private StateType _currentStateType;

		// Token: 0x040022A6 RID: 8870
		private State _currentState;

		// Token: 0x020005AF RID: 1455
		private class StateTransition
		{
			// Token: 0x0600320B RID: 12811 RVA: 0x000D93C0 File Offset: 0x000D75C0
			public StateTransition(Transition t, StateType s)
			{
				this.Transition = t;
				this.StateType = s;
			}

			// Token: 0x0600320C RID: 12812 RVA: 0x000D93D8 File Offset: 0x000D75D8
			public override string ToString()
			{
				return this.Transition.ToString() + "," + this.StateType.ToString();
			}

			// Token: 0x0600320D RID: 12813 RVA: 0x000D9414 File Offset: 0x000D7614
			public bool Equals(StateMachine<Transition, StateType, State>.StateTransition other)
			{
				return other.Transition.Equals(this.Transition) && other.StateType.Equals(this.StateType);
			}

			// Token: 0x0600320E RID: 12814 RVA: 0x000D9464 File Offset: 0x000D7664
			public override bool Equals(object other)
			{
				StateMachine<Transition, StateType, State>.StateTransition stateTransition = other as StateMachine<Transition, StateType, State>.StateTransition;
				return stateTransition != null && this.Equals(stateTransition);
			}

			// Token: 0x0600320F RID: 12815 RVA: 0x000D9488 File Offset: 0x000D7688
			public override int GetHashCode()
			{
				return this.Transition.GetHashCode() ^ this.StateType.GetHashCode();
			}

			// Token: 0x040022A7 RID: 8871
			public Transition Transition;

			// Token: 0x040022A8 RID: 8872
			public StateType StateType;
		}
	}
}
