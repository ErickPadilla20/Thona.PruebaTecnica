using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Mvc;

public class HomeController : Controller
{
    private readonly CatalogoCpService _cpService = new CatalogoCpService();

    public ActionResult Index()
    {
        var vm = new HomeViewModel
        {
            Finalizado = Session["Finalizado"] != null && (bool)Session["Finalizado"]
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<JsonResult> ConsultarCP(string cp)
    {
        try
        {
            if (Session["Finalizado"] != null && (bool)Session["Finalizado"])
                return Json(new { success = false, message = "El registro ya fue finalizado." }, JsonRequestBehavior.AllowGet);

            if (string.IsNullOrWhiteSpace(cp) || !Regex.IsMatch(cp, @"^\d{5}$"))
                return Json(new { success = false, message = "El Código Postal debe tener exactamente 5 dígitos numéricos." }, JsonRequestBehavior.AllowGet);

            var result = await _cpService.ObtenerPorCpAsync(cp);

            if (result == null)
                return Json(new { success = false, message = "No se encontró información para ese Código Postal." }, JsonRequestBehavior.AllowGet);

            return Json(new
            {
                success = true,
                data = new
                {
                    Estado = result.Estado,
                    CodigoEstado = result.CodigoEstado,

                    Municipio = result.Municipio,
                    CodigoMunicipio = result.CodigoMunicipio,

                    Colonias = result.Colonias.Select(c => new
                    {
                        c.Id,
                        c.Nombre,
                        c.Codigo
                    }).ToList()
                }
            }, JsonRequestBehavior.AllowGet);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("ERROR: " + ex.Message);

            return Json(new { success = false, message = "Ocurrió un error al consultar el servicio." }, JsonRequestBehavior.AllowGet);
        }
    }

    [HttpPost]
    public JsonResult ProcesarPersona(HomeViewModel model)
    {
        try
        {
            if (Session["Finalizado"] != null && (bool)Session["Finalizado"])
                return Json(new { success = false, message = "El registro ya fue finalizado." });

            if (model == null)
                return Json(new { success = false, message = "Datos vacíos." });

            if (string.IsNullOrWhiteSpace(model.NombreCompleto) ||
                string.IsNullOrWhiteSpace(model.Hobby) ||
                string.IsNullOrWhiteSpace(model.Email) ||
                !model.FechaNacimiento.HasValue)
            {
                return Json(new { success = false, message = "Completa todos los campos." });
            }

            if (!Regex.IsMatch(model.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return Json(new { success = false, message = "El formato del email no es válido." });

            if (model.FechaNacimiento.Value.Date > DateTime.Today)
                return Json(new { success = false, message = "La fecha de nacimiento no puede ser futura." });

            if (PersonaHelper.CalcularEdad(model.FechaNacimiento.Value.Date) < 5)
                return Json(new { success = false, message = "La persona debe ser mayor de 5 años." });

            var nombreNormalizado = PersonaHelper.NormalizarNombre(model.NombreCompleto);
            var preposiciones = PersonaHelper.ObtenerPreposiciones(nombreNormalizado);

            string idUsuario;
            try
            {
                idUsuario = PersonaHelper.GenerarId(model.NombreCompleto, model.FechaNacimiento.Value.Date);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }

            return Json(new
            {
                success = true,
                data = new
                {
                    NombreNormalizado = nombreNormalizado,
                    IdUsuario = idUsuario,
                    Hobby = model.Hobby.Trim(),
                    Preposiciones = preposiciones.OrderBy(x => x).ToList()
                }
            });
        }
        catch
        {
            return Json(new { success = false, message = "Ocurrió un error al procesar la información." });
        }
    }

    [HttpPost]
    public JsonResult Finalizar()
    {
        Session["Finalizado"] = true;

        return Json(new
        {
            success = true,
            message = "Registro finalizado correctamente. Ya no se puede editar la información."
        });
    }

    [HttpPost]
    public JsonResult Reiniciar()
    {
        if (Session["Finalizado"] == null || !(bool)Session["Finalizado"])
            return Json(new { success = false, message = "Primero debes finalizar el registro." });

        Session["Finalizado"] = false;

        return Json(new
        {
            success = true,
            message = "Formulario reiniciado correctamente."
        });
    }
}