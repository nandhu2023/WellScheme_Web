using Microsoft.AspNetCore.Mvc;
using TAHDCO.CustomeAttribute;

namespace TAHDCO.Controllers
{
    [ConcurrentLogin]
    public class BaseController : Controller
    {
        public BaseController() { }
    }
}
