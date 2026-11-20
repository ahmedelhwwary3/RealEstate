using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Global.Helpers
{

    public class AutoLockManager : IMessageFilter, IDisposable
    {
        public const short AdminDefaultValue = 15;
        public const short EmployeeDefaultValue = 10;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly TimeSpan _autoLockTime;
        private readonly Action _onLock;

        private DateTime _lastActivity;
        private bool _isLocked;

        public AutoLockManager(short autoLockTime, Action onLock)
        {
            _autoLockTime = TimeSpan.FromMinutes(autoLockTime);
            _onLock = onLock;

            _lastActivity = DateTime.Now;

            _timer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };

            _timer.Tick += Timer_Tick;
        }

        public void Start()
        {
            Application.AddMessageFilter(this);

            _lastActivity = DateTime.Now;
            _timer.Start();
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (IsUserInput(m.Msg) && !_isLocked)
            {
                _lastActivity = DateTime.Now;
            }

            return false;
        }

        private bool IsUserInput(int msg)
        {
            return
                (msg >= 0x0100 && msg <= 0x0109) || // Keyboard
                (msg >= 0x0200 && msg <= 0x020E);   // Mouse
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_isLocked)
                return;

            if (DateTime.Now - _lastActivity >= _autoLockTime)
            {
                _isLocked = true;
                _timer.Stop();

                try
                {
                    _onLock?.Invoke();
                }
                finally
                {
                    Resume();
                }
            }
        }

        public void Resume()
        {
            _isLocked = false;
            _lastActivity = DateTime.Now;
            _timer.Start();
        }

        public void Dispose()
        {
            _timer.Stop();
            _timer.Dispose();

            Application.RemoveMessageFilter(this);
        }
    }

}
