using System;
using System.Collections.Generic;
using Janari0.Model.Enums;

namespace Janari0.Model
{
    public partial class PeerChallenge14072025
    {
        public int PeerChallenge14072025Id { get; set; }

        public int ChallengerId { get; set; }

        public virtual User Challenger { get; set; }
    
        public int ChallengedId { get; set; }
    
        public virtual User Challenged { get; set; }
    
        public int ChallengeId { get; set; }
    
        public virtual Challenge14072025 Challenge { get; set; }
    
        public ChallengeInvitationStatus? InvitationStatus { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

