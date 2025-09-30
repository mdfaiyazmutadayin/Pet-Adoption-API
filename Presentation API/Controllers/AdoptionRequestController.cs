using System;
using System.Collections.Generic;
using BLL.DTOs;
using BLL.Services;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Presentation_API.Controllers
{
    [RoutePrefix("api/AdoptionRequest")]
    public class AdoptionRequestController : ApiController
    {
        [HttpGet]
        [Route("allrequest")]
        public HttpResponseMessage Get()
        {
            var data = AdoptionRequestService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }


        [HttpPost]
        [Route("createrequest")]
        public HttpResponseMessage Create(AdoptionRequestDTO a)
        {
            var data = AdoptionRequestService.Create(a);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
        [HttpPut]
        [Route("updaterequest/{id}")]
        public HttpResponseMessage Update(int id, AdoptionRequestDTO a)
        {
            a.Id = id;
            var data = AdoptionRequestService.Update(a);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
        [HttpDelete]
        [Route("deleterequest/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = AdoptionRequestService.Delete(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
       



    }
}
