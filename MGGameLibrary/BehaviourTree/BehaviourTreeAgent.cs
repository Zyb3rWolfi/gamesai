using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MGGameLibrary
{
    class BehaviourTreeAgent
    {
        public bool CanSeePlayer;
        public bool PlayerInRange;
        bool _isAsleep;

        string _currentBehaviour;
        public delegate BehaviourStatus ActionCallback(GameTime gameTime);
        BehaviourTree _behaviourTree;

        public BehaviourTreeAgent() {
            // Can see player branch
            _behaviourTree = new BehaviourTreeBuilder()
                .Selector()
                .Sequence()
                .Action(Chasing)
                .End()
                .Sequence()
                    .Action(InstantCanSeePlayerCondition)
                    .Action(LookAtPlayer)
                .End()
                // Go to sleep branch
                .Sequence()
                    .Timed(2f, Idle)
                    .Timed(3f, Sleeping)
                    .Action(WakeUp)
                .End()
                // fallbac behaviour
                .Action(Idle)
            .End()
            .Build();
        }
        public void Update(GameTime gameTime)
        {
            _behaviourTree.Tick(gameTime);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Can see player : {CanSeePlayer}")
                .AppendLine($"Player in range : {PlayerInRange}")
                    .AppendLine($"Current behaviour : {_currentBehaviour}");
            return sb.ToString();
        }

        public BehaviourStatus Idle(GameTime gameTime)
        {
            _currentBehaviour = "idle";
            return BehaviourStatus.Running;
        }

        public BehaviourStatus InstantCanSeePlayerCondition(GameTime gameTime)
        {
            if (CanSeePlayer && !_isAsleep) return BehaviourStatus.Success;
            else return BehaviourStatus.Failure;
        }

        public BehaviourStatus MonitorCanSeePlayerCondition(GameTime gameTime)
        {
            if (CanSeePlayer) return BehaviourStatus.Running;
            else return BehaviourStatus.Failure;
        }

        public BehaviourStatus LookAtPlayer(GameTime gameTime)
        {
            _currentBehaviour = "looking at player";
            return BehaviourStatus.Success;
        }
        public BehaviourStatus Sleeping(GameTime gameTime)
        {
            _isAsleep = true;
            _currentBehaviour = "sleeping";
            return BehaviourStatus.Running;
        }

        public BehaviourStatus WakeUp(GameTime gameTime)
        {
            _isAsleep = false;
            _currentBehaviour = "waking up";
            return BehaviourStatus.Success;
        }

        public BehaviourStatus Chasing(GameTime gameTime)
        {
            _currentBehaviour = "chasing";
            if (PlayerInRange && !_isAsleep) return BehaviourStatus.Success;
            return BehaviourStatus.Failure;
        }

    }
}
