using MaisonetteAPI.Entities;
using MaisonetteAPI.Entities.Contexts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MaisonetteAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        public readonly MyDbContext _dbContext;
        public UserController(MyDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        // *********************************************************************
        //                                G E T
        // *********************************************************************


        // *********************************************************************
        //                                P O S T
        // *********************************************************************
        // ------------------------- Authenticate() ----------------------------
        [HttpPost]
        public IActionResult Authenticate([FromBody] User userSearch)
        {
            User? userFound = _dbContext.Users
                .Where(u => u.UserName == userSearch.UserName)?.SingleOrDefault();

            if (userFound is null)
            {
                return NotFound("Unauthorized UserName or empty !!!!");
            }

            if (!userSearch.PassWord.Equals(userFound.PassWord))
            {
                return Unauthorized("Unauthorized Password or empty !!!!");
            }
            return Ok();
        }
        // ------------------------- AddUser() ----------------------------
        [HttpPost("Add")]
        public IActionResult AddUser([FromBody] User userSearch)
        {
            _dbContext.Add(userSearch);     // va stocker les nvelles données dans la db
            _dbContext.SaveChanges();       // "commit"
            return Created(); // 201
        }
        // *********************************************************************
        //                                P U T
        // *********************************************************************


        // *********************************************************************
        //                             D E L E T E
        // *********************************************************************
    }
}
