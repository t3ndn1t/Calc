using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace MvcMovie.Controllers
{
    public class CalculadoraController : Controller
    {
        // GET: /Calculadora/
        public string Index()
        {
            return "Essa é minha ação padrão...";
        }

        // GET: /Calculadora/Soma
        public int Soma(int n1, int n2)
        {
            return n1 + n2;
        }
    }
}