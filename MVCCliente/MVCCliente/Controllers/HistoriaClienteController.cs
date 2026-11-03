    using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MVCCliente.Models.DTOs.DTOCategoria;
using MVCCliente.Models.DTOs.DTOHistoria;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;

namespace MVCCliente.Controllers
{
    public class HistoriaClienteController : Controller
    {
        public string URLBase;
        public string URLBaseCategoria;

        public HistoriaClienteController(IConfiguration configuration)
        {
            URLBase = configuration.GetValue<string>("URLBase");
            URLBaseCategoria = URLBase + "Categoria";
            URLBase += "Historia";
        }

        // GET: HistoriaClienteController?idCategoria=3
        public ActionResult Index(int idCategoria)
        {
            if (HttpContext.Session.GetString("token") == null)
            {
                return RedirectToAction("Login", "LoginCliente");
            }

            IEnumerable<DTOListadoHistoria> historias = new List<DTOListadoHistoria>();
            ViewBag.IdCategoria = idCategoria;
            ViewBag.Categorias = new List<DTOListadoCategoria>();
            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("token"));

                //las categorías para el filtro
                HttpResponseMessage respCategorias = client.GetAsync(URLBaseCategoria).Result;
                if (respCategorias.IsSuccessStatusCode)
                {
                    string datosCategorias = respCategorias.Content.ReadAsStringAsync().Result;
                    ViewBag.Categorias = JsonConvert.DeserializeObject<IEnumerable<DTOListadoCategoria>>(datosCategorias);
                }
                else if (respCategorias.StatusCode == HttpStatusCode.Unauthorized)
                {
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "LoginCliente");
                }

                //las historias publicadas
                HttpResponseMessage respuesta = client.GetAsync(URLBase + "/Publicadas?idCategoria=" + idCategoria).Result;
                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = respuesta.Content.ReadAsStringAsync().Result;
                    historias = JsonConvert.DeserializeObject<IEnumerable<DTOListadoHistoria>>(datos);
                }
                else if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
                {
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "LoginCliente");
                }
                else
                {
                    ViewBag.Mensaje = "Error";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(historias);
        }

        // GET: HistoriaClienteController/Details/5
        public ActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("token") == null)
            {
                return RedirectToAction("Login", "LoginCliente");
            }

            DTOHistoriaDetalle dtoHistoria = new DTOHistoriaDetalle();
            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("token"));

                HttpResponseMessage respuesta = client.GetAsync(URLBase + "/" + id).Result;
                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = respuesta.Content.ReadAsStringAsync().Result;
                    dtoHistoria = JsonConvert.DeserializeObject<DTOHistoriaDetalle>(datos);
                }
                else if (respuesta.StatusCode == HttpStatusCode.Unauthorized) //error 401
                {
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "LoginCliente");
                }
                else if ((int)respuesta.StatusCode == StatusCodes.Status400BadRequest
                      || (int)respuesta.StatusCode == StatusCodes.Status404NotFound)
                {
                    ViewBag.Mensaje = respuesta.Content.ReadAsStringAsync().Result;
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(dtoHistoria);
        }
    }
}