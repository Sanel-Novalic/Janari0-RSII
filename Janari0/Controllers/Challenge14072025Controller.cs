using Janari0.Model.Requests;
using Janari0.Model.SearchObjects;
using Janari0.Services.IServices;

namespace Janari0.Controllers
{
    public class Challenge14072025Controller : BaseCRUDController<Model.Challenge14072025, BaseSearchObject, Challenge14072025InsertRequest, Challenge14072025UpdateRequest>
    {
        public Challenge14072025Controller(IChallenge14072025Service challenge14072025Service)
            : base(challenge14072025Service) { }
    }
}