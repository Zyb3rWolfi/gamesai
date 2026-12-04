using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MGGameLibrary
{
    internal abstract class DecoratorNode : BehaviourNode
    {
        protected BehaviourNode _child;

        public DecoratorNode(BehaviourNode child)
        {
            _child = child;
        }

        public override BehaviourStatus update(GameTime gameTime)
        {
            throw new NotImplementedException();
        }
    }

    internal class NotDecoratorNode : DecoratorNode
    {
        public NotDecoratorNode(BehaviourNode child) : base(child)
        {
        }

        public override BehaviourStatus update(GameTime gameTime)
        {
            BehaviourStatus status = _child.Tick(gameTime);

            if (status == BehaviourStatus.Success)
                return BehaviourStatus.Failure;
            if (status == BehaviourStatus.Failure)
                return BehaviourStatus.Success;

            return BehaviourStatus.Running;
        }
    }
}
