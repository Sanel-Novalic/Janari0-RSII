using AutoMapper;
using Janari0.Model.Requests;
using Janari0.Model.SearchObjects;
using Janari0.Services.Context;
using Janari0.Services.IServices;

namespace Janari0.Services.Services
{
    public class UserChallenge14072025Service : BaseCRUDService<Model.UserChallenge14072025, Database.UserChallenge14072025, BaseSearchObject, UserChallenge14072025InsertRequest, UserChallenge14072025UpdateRequest>, IUserChallenge14072025Service
    {
        public UserChallenge14072025Service(Janari0Context context, IMapper mapper)
            : base(context, mapper) { }
    }
}