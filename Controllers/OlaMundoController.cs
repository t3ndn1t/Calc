using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace MvcMovie.Controllers
{
    public class OlaMundoController : Controller
    {


        // GET: /OlaMundo/
        public string Index()
        {
            return "Essa é minha ação padrão...";
        }

        
       
        
    }
}