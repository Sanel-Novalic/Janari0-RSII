using Janari0.Model.Enums;

namespace Janari0.Model.Requests
{
    public class UserChallenge14072025InsertRequest
    {
            public int UserId { get; set; }
            public int ChallengeId { get; set; }
            
            public ChallengeStatus Status { get; set; }
    }
}