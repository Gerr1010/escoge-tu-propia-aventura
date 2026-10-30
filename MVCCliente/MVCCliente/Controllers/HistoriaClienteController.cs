    using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MVCCliente.Models.DTOs.DTOHistoria;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;

namespace MVCCliente.Controllers
{
    public class HistoriaClienteController : Controller
    {
        public string URLBase;

        public HistoriaClienteController(IConfiguration configuration)
        {
            URLBase = configuration.GetValue<string>("URLBase");
            URLBase += "Historia";
        }

        // GET: HistoriaClienteController
        public ActionResult Index()
        {
            if (HttpContext.Session.GetString("token") == null)
            {
                return RedirectToAction("Login", "LoginCliente");
            }

            IEnumerable<DTOListadoHistoria> historias = new List<DTOListadoHistoria>();
            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("token"));

                Task<HttpResponseMessage> tarea = client.GetAsync(URLBase);
                tarea.Wait();
                HttpResponseMessage respuesta = tarea.Result;
                if (respuesta.IsSuccessStatusCode)
                {
                    HttpContent contenido = respuesta.Content;
                    Task<string> datosRespuesta = contenido.ReadAsStringAsync();
                    datosRespuesta.Wait();
                    string datos = datosRespuesta.Result;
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