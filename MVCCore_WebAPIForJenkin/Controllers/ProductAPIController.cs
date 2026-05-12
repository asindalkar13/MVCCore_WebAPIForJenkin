using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MVCCore_WebAPIForJenkin.Models;

namespace MVCCore_WebAPIForJenkin.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class ProductAPIController : ControllerBase
    {
        CoreapidbContext db;
        public ProductAPIController(CoreapidbContext db)
        {
            this.db=db;
        }

        [HttpGet]
        [Route("api/product")]
        public List<TblProduct> GetProducts() 
        {
            return db.TblProducts.ToList(); 
        }
        [HttpGet]
        [Route("api/product/{id}")]
        public TblProduct GetProduct(int id)
        {
            return db.TblProducts.Find(id);
        }
    }
}
