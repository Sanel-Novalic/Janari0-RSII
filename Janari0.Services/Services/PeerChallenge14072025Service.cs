using AutoMapper;
using Janari0.Model.Enums;
using Janari0.Model.Requests;
using Janari0.Model.SearchObjects;
using Janari0.Services.Context;
using Janari0.Services.Database;
using Janari0.Services.IServices;

namespace Janari0.Services.Services
{
    public class PeerChallenge14072025Service : BaseCRUDService<Model.PeerChallenge14072025, Database.PeerChallenge14072025, BaseSearchObject, PeerChallenge14072025InsertRequest, PeerChallenge14072025UpdateRequest>, IPeerChallenge14072025Service
    {
        public PeerChallenge14072025Service(Janari0Context context, IMapper mapper)
            : base(context, mapper) { }
        
        public override async Task<Model.PeerChallenge14072025?> Insert(PeerChallenge14072025InsertRequest insert)
        {
            var peerChallenge = await base.Insert(insert);
            
            UserChallenge14072025Service service = new UserChallenge14072025Service(Context, Mapper);

            var challenge = new UserChallenge14072025InsertRequest();
            challenge.UserId = insert.ChallengedId;
            challenge.ChallengeId = insert.ChallengerId;
            challenge.Status = ChallengeStatus.ACCEPTED;
            await service.Insert(challenge);
            return peerChallenge;
        }
    }
}