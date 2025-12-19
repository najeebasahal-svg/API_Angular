using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
 using System.Data.Entity;


namespace API_MVC.API
{
    public class APIController : ApiController
    {
        Stud_tabEntities ob = new Stud_tabEntities();
        // GET: api/API
        [HttpGet]
        [Route("api/API/getWebapitab")]
        public IHttpActionResult Get()
        {
            return Ok(ob.stud_tab.ToList());
        }

        // GET: api/API/5
       [HttpGet]
       [Route("api/API/getapitab/{id}")]
        public IHttpActionResult  Get(int id)
        {
            stud_tab stud_tab = ob.stud_tab.Find(id);
            if (stud_tab == null)
            {
                return NotFound();
            }
            return Ok(stud_tab);
        }

        // POST: api/API
        [HttpPost]
        [Route("api/API/postwebapitab")]
        public IHttpActionResult Post([FromBody]stud_tab Stud_tab)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            ob.stud_tab.Add(Stud_tab);
            ob.SaveChanges();
            return Ok(200);//200 is the succes code 

        }

        // PUT: api/API/5
        [HttpPut]
        [Route("api/API/putapitab/{id}")]
        public IHttpActionResult Put(int id,stud_tab student)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
           if(id!=student.id)
            {
                return BadRequest();
            }
            ob.Entry(student).State = EntityState.Modified;
            try
            {
                ob.SaveChanges();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }

            // return updated student
            return Ok(student);
        }
    

        // DELETE: api/API/5
        [HttpDelete]
        [Route("api/API/getdelapitab/{id}")]
        public IHttpActionResult Delete(int id)
        {
            stud_tab stud_tab = ob.stud_tab.Find(id);
            if(stud_tab==null)
            {
                return NotFound();
            }
            ob.stud_tab.Remove(stud_tab);
            ob.SaveChanges();
            return Ok(stud_tab);
        }
    }
}
