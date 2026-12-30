namespace Hugo.Core.Models
{
    using System;

    /// <summary>
    /// Outcome of one pass of the model endpoint health scheduler. Not thread-safe.
    /// </summary>
    public class ModelHealthSweepResult
    {
        #region Public-Members

        /// <summary>
        /// Endpoints checked in this pass, including failed checks. Default 0, minimum 0.
        /// </summary>
        public int Checked
        {
            get
            {
                return _Checked;
            }
            set
            {
                _Checked = Math.Max(0, value);
            }
        }

        /// <summary>
        /// When the next endpoint becomes due (UTC), or null when no active endpoint has scheduled checks.
        /// </summary>
        public DateTime? NextDueUtc { get; set; } = null;

        #endregion

        #region Private-Members

        private int _Checked = 0;

        #endregion
    }
}
