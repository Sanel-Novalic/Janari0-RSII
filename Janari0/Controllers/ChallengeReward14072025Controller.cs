using Janari0.Model.Requests;
using Janari0.Model.SearchObjects;
using Janari0.Services.IServices;

namespace Janari0.Controllers
{
    public class ChallengeReward14072025Controller : BaseCRUDController<Model.ChallengeReward14072025, BaseSearchObject, ChallengeReward14072025InsertRequest, ChallengeReward14072025UpdateRequest>
    {
        public ChallengeReward14072025Controller(IChallengeReward14072025Service challengeReward14072025Service)
            : base(challengeReward14072025Service) { }
    }
}