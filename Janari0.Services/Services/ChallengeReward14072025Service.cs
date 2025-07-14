using AutoMapper;
using Janari0.Model.Requests;
using Janari0.Model.SearchObjects;
using Janari0.Services.Context;
using Janari0.Services.IServices;

namespace Janari0.Services.Services
{
    public class ChallengeReward14072025Service : BaseCRUDService<Model.ChallengeReward14072025, Database.ChallengeReward14072025, BaseSearchObject, ChallengeReward14072025InsertRequest, ChallengeReward14072025UpdateRequest>, IChallengeReward14072025Service
    {
        public ChallengeReward14072025Service(Janari0Context context, IMapper mapper)
            : base(context, mapper) { }
    }
}