using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace TEST.Controllers
{
    public class TestDbController : Controller
    {
        private readonly IConfiguration _configuration;

        public TestDbController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            string connectionString = _configuration.GetConnectionString("ConnStringMVC");

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                }

                return Content("Database Connected Successfully ✅");
            }
            catch (Exception ex)
            {
                return Content("Connection Failed ❌ \n" + ex.Message);
            }
        }
    }
}
