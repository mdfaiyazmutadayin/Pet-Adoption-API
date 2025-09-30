using System;
using BLL.DTOs;
using BLL.Services;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Presentation_API.Controllers
{
    [RoutePrefix("api/Shelter")]
    public class ShelterController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage Get()
        {
            var data = ShelterService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = ShelterService.Get(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPost]
        [Route("createshelter")]
        public HttpResponseMessage Create(ShelterDTO s)
        {
            var data = ShelterService.Create(s);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

    }
}
