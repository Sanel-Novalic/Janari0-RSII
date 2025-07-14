using System;
using System.Collections.Generic;
using Janari0.Model.Enums;

namespace Janari0.Model
{
    public partial class ChallengeReward14072025
    {
        public int ChallengeReward14072025Id { get; set; }

        public int ChallengeId { get; set; }

        public virtual Challenge14072025 Challenge { get; set; }

        public string Name { get; set; }
    
        public RewardType RewardType { get; set; }
    
        public int HoursToComplete { get; set; }
    }
}

