using Microsoft.AspNetCore.Mvc;
using MVCCliente.Models.DTOs.DTOCapitulo;
using MVCCliente.Models.DTOs.DTOHistoria;
using MVCCliente.Models.DTOs.DTOUsuario;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;

namespace MVCCliente.Controllers
{
    public class ReporteClienteController : Controller
    {
        public string URLBase;
        public string URLBaseHistoria;

        public ReporteClienteController(IConfiguration configuration)
        {
            URLBase = configuration.GetValue<string>("URLBase");
            URLBaseHistoria = URLBase + "Historia";
            URLBase += "Reporte";
        }

        //para no repetir codigo
        private HttpClient CrearClienteConToken()
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("token"));
            return client;
        }

        // GET: ReporteCliente/FinalMasAlcanzado?idHistoria=3
        public ActionResult FinalMasAlcanzado(int idHistoria)
        {
            if (HttpContext.Session.GetString("token") == null)
            {
                return RedirectToAction("Login", "LoginCliente");
            }

            IEnumerable<DTOListadoFinal> finales = new List<DTOListadoFinal>();
            ViewBag.IdHistoria = idHistoria;
            ViewBag.Historias = new List<DTOListadoHistoria>();
            try
            {
                HttpClient client = CrearClienteConToken();

                //las historias para el select
                HttpResponseMessage respHistorias = client.GetAsync(URLBaseHistoria).Result;
                if (respHistorias.IsSuccessStatusCode)
                {
                    string datosHistorias = respHistorias.Content.ReadAsStringAsync().Result;
                    ViewBag.Historias = JsonConvert.DeserializeObject<IEnumerable<DTOListadoHistoria>>(datosHistorias);
                }
                else if (respHistorias.StatusCode == HttpStatusCode.Unauthorized)
                {
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "LoginCliente");
                }

                //los finales de la historia elegida
                if (idHistoria > 0)
                {
                    HttpResponseMessage respuesta = client.GetAsync(URLBase + "/FinalesHistoria/" + idHistoria).Result;
                    if (respuesta.IsSuccessStatusCode)
                    {
                        string datos = respuesta.Content.ReadAsStringAsync().Result;
                        finales = JsonConvert.DeserializeObject<IEnumerable<DTOListadoFinal>>(datos);
                    }
                    else if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        HttpContext.Session.Clear();
                        return RedirectToAction("Login", "LoginCliente");
                    }
                    else if (respuesta.StatusCode == HttpStatusCode.Forbidden)
                    {
                        ViewBag.Mensaje = "Solo los administradores pueden ver los reportes";
                    }
                    else if ((int)respuesta.StatusCode == StatusCodes.Status400BadRequest
                          || (int)respuesta.StatusCode == StatusCodes.Status404NotFound)
                    {
                        ViewBag.Mensaje = respuesta.Content.ReadAsStringAsync().Result;
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(finales);
        }

        // GET: ReporteCliente/UsuariosMasLeidos
        public ActionResult UsuariosMasLeidos()
        {
            if (HttpContext.Session.GetString("token") == null)
            {
                return RedirectToAction("Login", "LoginCliente");
            }

            IEnumerable<DTORankingUsuario> ranking = new List<DTORankingUsuario>();
            try
            {
                HttpClient client = CrearClienteConToken();
                HttpResponseMessage respuesta = client.GetAsync(URLBase + "/UsuariosMasLeidos").Result;
                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = respuesta.Content.ReadAsStringAsync().Result;
                    ranking = JsonConvert.DeserializeObject<IEnumerable<DTORankingUsuario>>(datos);
                }
                else if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
                {
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "LoginCliente");
                }
                else if (respuesta.StatusCode == HttpStatusCode.Forbidden)
                {
                    ViewBag.Mensaje = "Solo los administradores pueden ver los reportes";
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
            return View(ranking);
        }

        // GET: ReporteCliente/HistoriasMasLeidas
        public ActionResult HistoriasMasLeidas()
        {
            if (HttpContext.Session.GetString("token") == null)
            {
                return RedirectToAction("Login", "LoginCliente");
            }

            IEnumerable<DTORankingHistoria> ranking = new List<DTORankingHistoria>();
            try
            {
                HttpClient client = CrearClienteConToken();
                HttpResponseMessage respuesta = client.GetAsync(URLBase + "/HistoriasMasLeidas").Result;
                if (respuesta.IsSuccessStatusCode)
                {
                    string datos = respuesta.Content.ReadAsStringAsync().Result;
                    ranking = JsonConvert.DeserializeObject<IEnumerable<DTORankingHistoria>>(datos);
                }
                else if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
                {
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "LoginCliente");
                }
                else if (respuesta.StatusCode == HttpStatusCode.Forbidden)
                {
                    ViewBag.Mensaje = "Solo los administradores pueden ver los reportes";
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
            return View(ranking);
        }
    }
}