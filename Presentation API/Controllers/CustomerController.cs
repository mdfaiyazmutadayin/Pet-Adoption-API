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
    [RoutePrefix("api/Customers")]
    public class CustomerController : ApiController
    {
        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create(CustomerDTO c)
        {
            var data = CustomerService.Create(c);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }
        [HttpPut]
        [Route("update/{id}")]
        public HttpResponseMessage Update(int id, CustomerDTO c)
        {
            c.Id = id;
            var data = CustomerService.Update(c);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

    }
}
