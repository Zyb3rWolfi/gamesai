using MGGameLibrary;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MGGameLibrary
{
    internal class BehaviourTreeBuilder
    {
        Stack<CompositeBehaviourNode> _compositeStack = new Stack<CompositeBehaviourNode>();
        BehaviourNode _currentNode;

        public BehaviourTreeBuilder Selector()
        {
            SelectorNode selector = new();
            if (_compositeStack.Count > 0)
                _compositeStack.Peek().addChild(selector);
            _compositeStack.Push(selector);
            return this;
        }

        public BehaviourTreeBuilder Action(ActionNode.ActionCallback action)
        {
            ActionNode actionNode = new(action);
            if (_compositeStack.Count > 0)
                _compositeStack.Peek().addChild(actionNode);
            else
                _currentNode = actionNode;
            return this;
        }

        public BehaviourTreeBuilder Not(ActionNode.ActionCallback action)
        {
            NotDecoratorNode notNode = new(new ActionNode(action));
            if (_compositeStack.Count > 0)
                _compositeStack.Peek().addChild(notNode);
            else
                _currentNode = notNode;
            return this;
        }

        public BehaviourTreeBuilder Not(BehaviourNode node)
        {
            NotDecoratorNode notNode = new(node);
            if (_compositeStack.Count > 0)
                _compositeStack.Peek().addChild(notNode);
            else
                _currentNode = notNode;
            return this;
        }

        public BehaviourTreeBuilder End()
        {
            CompositeBehaviourNode finished = _compositeStack.Pop();
            if (_compositeStack.Count == 0)
                _currentNode = finished;
            return this;
        }

        public BehaviourTree Build()
        {
            return new BehaviourTree(_currentNode);
        }
        public BehaviourTreeBuilder Sequence()
        {
            SequenceNode sequence = new();
            if (_compositeStack.Count > 0)
                _compositeStack.Peek().addChild(sequence);
            _compositeStack.Push(sequence);
            return this;
        }
        public BehaviourTreeBuilder Timed(float duration, ActionNode.ActionCallback action)
        {
            return Timed(duration, new ActionNode(action));
        }

        public BehaviourTreeBuilder Timed(float duration, BehaviourNode child)
        {
            TimedNode timedNode = new(child, duration);
            if (_compositeStack.Count > 0)
                _compositeStack.Peek().addChild(timedNode);
            else
                _currentNode = timedNode;
            return this;
        }
    }
}
