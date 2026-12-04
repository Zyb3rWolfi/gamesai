using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MGGameLibrary
{
    internal class SelectorNode : CompositeBehaviourNode
    {
        private int _current;

        public SelectorNode(params BehaviourNode[] children)
        {
            foreach (BehaviourNode child in children)
            {
                addChild(child);
            }
        }

        public override void onInitialise()
        {
            _current = 0;
        }

        public override BehaviourStatus Tick(GameTime gameTime)
        {
            _current = 0;   // re-check from the first child every tick

            while (_current < _children.Count)
            {
                BehaviourStatus status = _children[_current].Tick(gameTime);
                if (status == BehaviourStatus.Running)
                    return BehaviourStatus.Running;
                if (status == BehaviourStatus.Success)
                {
                    _current = 0;
                    return BehaviourStatus.Success;
                }
                _current++;
            }
            _current = 0;
            return BehaviourStatus.Failure;
        }

        public override BehaviourStatus update(GameTime gameTime)
        {
            _current = 0;
            if (_children.Count == 0)
            {
                return BehaviourStatus.Success;
            }

            while (true)
            {
                BehaviourStatus status = _children[_current].Tick(gameTime);

                if (status != BehaviourStatus.Success)
                {
                    return status;
                }

                _current++;

                if (_current == _children.Count)
                {
                    return BehaviourStatus.Success;
                }
            }
        }
    }
}
