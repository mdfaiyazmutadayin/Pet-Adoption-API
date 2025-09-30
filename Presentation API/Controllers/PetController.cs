using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace PresentationAPI.Controllers
{
    [RoutePrefix("api/Pets")]
    public class PetController : ApiController
    {
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage Get()
        {
            var data = PetsService.Get();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(PetDTO p)
        {
            var data = PetsService.Create(p);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, PetDTO p)
        {
            p.Id = id; 
            var data = PetsService.Update(p);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = PetsService.Delete(id); 
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("search/species/{species}")]
        public HttpResponseMessage SearchBySpecies(string species)
        {
            var data = PetsService.SearchBySpecies(species);

            if (data == null || !data.Any())
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, "No pets found for this species");
            }

            return Request.CreateResponse(HttpStatusCode.OK, data);
        }


    }
}
