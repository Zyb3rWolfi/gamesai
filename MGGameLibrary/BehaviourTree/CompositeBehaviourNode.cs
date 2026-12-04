using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MGGameLibrary
{
    internal abstract class CompositeBehaviourNode : BehaviourNode
    {
        protected List<BehaviourNode> _children = new List<BehaviourNode>();

        public void addChild(BehaviourNode node)
        {
            _children.Add(node);
        }

        private void removeChild(BehaviourNode node)
        {
            _children.Remove(node);
        }

        private void clearChildren()
        {
            _children.Clear();
        }
    }
}