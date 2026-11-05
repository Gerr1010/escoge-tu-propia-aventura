using Microsoft.AspNetCore.Mvc;
using MVCCliente.Models.DTOs.DTOLectura;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;

namespace MVCCliente.Controllers
{
    public class LecturaClienteController : Controller
    {
        public string URLBase;

        public LecturaClienteController(IConfiguration configuration)
        {
            URLBase = configuration.GetValue<string>("URLBase");
            URLBase += "Lectura";
        }

        private HttpClient CrearClienteConToken()
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("token"));
            return client;
        }

        //mensaje que se le muestra a la persona según lo que respondió la API
        private string MensajeDeError(HttpResponseMessage respuesta)
        {
            if (respuesta.StatusCode == HttpStatusCode.Forbidden)
            {
                return "Solo los lectores pueden leer historias";
            }

            if ((int)respuesta.StatusCode == StatusCodes.Status400BadRequest
             || (int)respuesta.StatusCode == StatusCodes.Status404NotFound
             || (int)respuesta.StatusCode == StatusCodes.Status409Conflict)
            {
                return respuesta.Content.ReadAsStringAsync().Result;
            }

            return "Error";
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Iniciar(int idHistoria)
        {
            if (HttpContext.Session.GetString("token") == null)
            {
                return RedirectToAction("Login", "LoginCliente");
            }

            DTOCapituloLectura dtoCapitulo = new DTOCapituloLectura();
            try
            {
                HttpClient client = CrearClienteConToken();
                DTOIniciarLectura dtoIniciar = new DTOIniciarLectura() { HistoriaId = idHistoria };

                HttpResponseMessage respuesta = client.PostAsJsonAsync(URLBase, dtoIniciar).Result;
                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = respuesta.Content.ReadAsStringAsync().Result;
                    dtoCapitulo = JsonConvert.DeserializeObject<DTOCapituloLectura>(datos);
                    return RedirectToAction(nameof(Leer), new { idLectura = dtoCapitulo.LecturaId });
                }
                else if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
                {
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "LoginCliente");
                }
                else
                {
                    ViewBag.Mensaje = MensajeDeError(respuesta);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View("Leer", dtoCapitulo);
        }

        public ActionResult Leer(int idLectura)
        {
            if (HttpContext.Session.GetString("token") == null)
            {
                return RedirectToAction("Login", "LoginCliente");
            }

            DTOCapituloLectura dtoCapitulo = new DTOCapituloLectura();
            try
            {
                HttpClient client = CrearClienteConToken();

                HttpResponseMessage respuesta = client.GetAsync(URLBase + "/" + idLectura).Result;
                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = respuesta.Content.ReadAsStringAsync().Result;
                    dtoCapitulo = JsonConvert.DeserializeObject<DTOCapituloLectura>(datos);
                }
                else if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
                {
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "LoginCliente");
                }
                else
                {
                    ViewBag.Mensaje = MensajeDeError(respuesta);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(dtoCapitulo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Avanzar(int idLectura, int opcionId)
        {
            if (HttpContext.Session.GetString("token") == null)
            {
                return RedirectToAction("Login", "LoginCliente");
            }

            try
            {
                HttpClient client = CrearClienteConToken();
                DTOAvanzarLectura dtoAvanzar = new DTOAvanzarLectura() { OpcionId = opcionId };

                HttpResponseMessage respuesta = client.PostAsJsonAsync(URLBase + "/" + idLectura + "/Avanzar", dtoAvanzar).Result;
                if (respuesta.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Leer), new { idLectura = idLectura });
                }
                else if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
                {
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "LoginCliente");
                }
                else
                {
                    ViewBag.Mensaje = MensajeDeError(respuesta);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View("Leer", new DTOCapituloLectura());
        }
        
        public ActionResult Historial(int mes, int anio)
        {
            if (HttpContext.Session.GetString("token") == null)
            {
                return RedirectToAction("Login", "LoginCliente");
            }

            //si no se eligió nada, se muestra el mes y el año actuales
            if (mes == 0)
            {
                mes = DateTime.Now.Month;
            }
            if (anio == 0)
            {
                anio = DateTime.Now.Year;
            }
            ViewBag.Mes = mes;
            ViewBag.Anio = anio;

            IEnumerable<DTOHistorialLectura> lecturas = new List<DTOHistorialLectura>();
            try
            {
                HttpClient client = CrearClienteConToken();

                HttpResponseMessage respuesta = client.GetAsync(URLBase + "/Historial?mes=" + mes + "&anio=" + anio).Result;
                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = respuesta.Content.ReadAsStringAsync().Result;
                    lecturas = JsonConvert.DeserializeObject<IEnumerable<DTOHistorialLectura>>(datos);
                }
                else if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
                {
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "LoginCliente");
                }
                else
                {
                    ViewBag.Mensaje = MensajeDeError(respuesta);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(lecturas);
        }
    }
}