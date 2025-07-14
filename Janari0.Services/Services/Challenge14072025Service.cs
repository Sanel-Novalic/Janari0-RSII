using AutoMapper;
using Janari0.Model.Requests;
using Janari0.Model.SearchObjects;
using Janari0.Services.Context;
using Janari0.Services.IServices;

namespace Janari0.Services.Services
{
    public class Challenge14072025Service : BaseCRUDService<Model.Challenge14072025, Database.Challenge14072025, BaseSearchObject, Challenge14072025InsertRequest, Challenge14072025UpdateRequest>, IChallenge14072025Service
    {
        public Challenge14072025Service(Janari0Context context, IMapper mapper)
            : base(context, mapper) { }
    }
}