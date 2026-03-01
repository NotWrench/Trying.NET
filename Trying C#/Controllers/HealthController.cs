using Microsoft.AspNetCore.Mvc;

namespace Trying_C_.Controllers
{
    public class HealthController : Controller
    {
        public string Index()
        {
            return "Healthy";
        }

        public string Check()
        {
            return "Very Healthy";
        }
    }
}
