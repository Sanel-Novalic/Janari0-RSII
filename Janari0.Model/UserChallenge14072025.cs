using System;
using System.Collections.Generic;
using System.Text;
using Janari0.Model.Enums;

namespace Janari0.Model
{
    public partial class UserChallenge14072025
    {
        public int UserChallenge14072025Id { get; set; }

        public int UserId { get; set; }
    
        public virtual User User { get; set; }
    
        public int ChallengeId { get; set; }
    
        public virtual Challenge14072025 Challenge { get; set; }
    
        public DateTime AcceptanceDate { get; set; }
    
        public ChallengeStatus Status { get; set; }

        public int NumberOfCompletedTasks { get; set; }

        public DateTime FinishedDate { get; set; }
    }
}