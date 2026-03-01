using Microsoft.AspNetCore.Mvc;

namespace Trying_C_.Controllers
{
    public class WelcomeController : Controller
    {
        public string Index(string name)
        {
            return $"Welcome!!! {name}";
        }
    }
}
