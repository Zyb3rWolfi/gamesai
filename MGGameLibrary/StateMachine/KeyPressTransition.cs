using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MGGameLibrary
{
    public class KeyPressTransition : IStateTransition
    {
        private bool _oldKeyState;
        public Keys Key { get; private set; }

        public KeyPressTransition(Keys key)
        {
            Key = key;
            _oldKeyState = Keyboard.GetState().IsKeyDown(Key);

        }
        
        public class ConditionTransition : IStateTransition
        {
            private readonly Func<bool> _condition;
            public ConditionTransition(Func<bool> condition) => _condition = condition;
            public bool ToTransition() => _condition();
        }

        public bool ToTransition()
        {
            bool currentKeyState = Keyboard.GetState().IsKeyDown(Key);
            bool pressed = !_oldKeyState && currentKeyState;
            _oldKeyState = currentKeyState;
            return pressed;
        }
    }

    public class KeyReleaseTransition : IStateTransition
    {
        private bool _oldKeyState;
        public Keys Key { get; private set; }

        public KeyReleaseTransition(Keys key)
        {
            Key = key;
            _oldKeyState = Keyboard.GetState().IsKeyDown(Key);

        }

        public bool ToTransition()
        {
            bool currentKeyState = Keyboard.GetState().IsKeyDown(Key);
            bool released = _oldKeyState && !currentKeyState;
            _oldKeyState = currentKeyState;
            return released;
        }
    }

    public class TimedTransition : IStateTransition
    {
        Timer _timer;

        public TimedTransition(Timer timer)
        {
            _timer = timer;
        }

        public bool ToTransition()
        {
            return _timer.TimeRemaining <= 0;
        }
    }

    public class Timer
    {
        float _totalTime;
        public float TimeRemaining { get; private set; }

        public Timer(float totalTime)
        {
            _totalTime = totalTime;
            TimeRemaining = totalTime;
        }

        public void Update(float seconds)
        {
            TimeRemaining -= seconds;
        }

        public void Start()
        {
            TimeRemaining = _totalTime;
        }
    }
}
