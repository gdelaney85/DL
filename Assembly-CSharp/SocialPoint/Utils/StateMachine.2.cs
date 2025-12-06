using System;

namespace SocialPoint.Utils
{
	// Token: 0x020005B0 RID: 1456
	public class StateMachine<Transition, State> : StateMachine<Transition, Type, State> where State : IState
	{
		// Token: 0x06003211 RID: 12817 RVA: 0x000D94B8 File Offset: 0x000D76B8
		public void DefineState<S>(State state) where S : State
		{
			base.DefineState(typeof(S), state);
		}

		// Token: 0x06003212 RID: 12818 RVA: 0x000D94CC File Offset: 0x000D76CC
		public void DefineState(State state)
		{
			base.DefineState(state.GetType(), state);
		}

		// Token: 0x06003213 RID: 12819 RVA: 0x000D94E4 File Offset: 0x000D76E4
		public void DefineTransition<F, T>(Transition trans) where F : State where T : State
		{
			base.DefineTransition(typeof(F), trans, typeof(T));
		}

		// Token: 0x06003214 RID: 12820 RVA: 0x000D9504 File Offset: 0x000D7704
		public void DefineTransition<T>(Transition trans) where T : State
		{
			base.DefineTransition(trans, typeof(T));
		}

		// Token: 0x06003215 RID: 12821 RVA: 0x000D9518 File Offset: 0x000D7718
		public bool ChangeToState<S>(float deltaTime = 0f) where S : State
		{
			return base.ChangeToState(typeof(S), deltaTime);
		}

		// Token: 0x06003216 RID: 12822 RVA: 0x000D952C File Offset: 0x000D772C
		public bool ChangeToState<S>(State state, float deltaTime = 0f) where S : State
		{
			return base.ChangeToState(typeof(S), state, deltaTime);
		}
	}
}
