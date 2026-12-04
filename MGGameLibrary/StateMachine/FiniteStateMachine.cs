using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MGGameLibrary
{
    internal class FiniteStateMachine<TNode, TEdge>
        where TNode : IState
        where TEdge : IStateTransition
    {
        private SparseGraph<TNode, TEdge> _fsm = new();
        public TNode CurrentState { get; private set; }
        public FiniteStateMachine(SparseGraph<TNode, TEdge> fsm, TNode currentState)
        {
            {
                _fsm = fsm;
                CurrentState = currentState;
                CurrentState.OnEnter();
            }
        }

        public void Update(float seconds)
        {
            var edges = _fsm.GetEdges(CurrentState);

            foreach (var edge in edges)
            {
                if (edge.edge.ToTransition())
                {
                    CurrentState.OnExit();
                    CurrentState = edge.target;
                    CurrentState.OnEnter();
                    break;
                }
            }

            if (CurrentState != null)
            {
                CurrentState.OnUpdate(seconds);
            }
        }
    }
}
