using Janari0.Model.Requests;
using Janari0.Model.SearchObjects;
using Janari0.Services.IServices;

namespace Janari0.Controllers
{
    public class UserChallenge14072025Controller : BaseCRUDController<Model.UserChallenge14072025, BaseSearchObject, UserChallenge14072025InsertRequest, UserChallenge14072025UpdateRequest>
    {
        public UserChallenge14072025Controller(IUserChallenge14072025Service userChallenge14072025Service)
            : base(userChallenge14072025Service) { }
    }
}