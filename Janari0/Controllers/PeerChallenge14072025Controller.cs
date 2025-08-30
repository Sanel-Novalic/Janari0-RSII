using Janari0.Model.Requests;
using Janari0.Model.SearchObjects;
using Janari0.Services.IServices;

namespace Janari0.Controllers
{
    public class PeerChallenge14072025Controller : BaseCRUDController<Model.PeerChallenge14072025, BaseSearchObject, PeerChallenge14072025InsertRequest, PeerChallenge14072025UpdateRequest>
    {
        public PeerChallenge14072025Controller(IPeerChallenge14072025Service peerChallenge14072025Service)
            : base(peerChallenge14072025Service) { }
    }
}