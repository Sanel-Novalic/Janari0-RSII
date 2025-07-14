using Janari0.Model.Enums;

namespace Janari0.Model.Requests
{
    public class PeerChallenge14072025InsertRequest
    {
            public int ChallengerId { get; set; }
            public int ChallengedId { get; set; }
            public int ChallengeId  { get; set; }
            public ChallengeInvitationStatus InvitationStatus { get; set; }
    }
}