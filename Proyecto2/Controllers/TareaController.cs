using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto2.Data;
using Proyecto2.Model.Entities;

namespace Proyecto2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TareaController : Controller
    {
        private TareaData _tarea;

        public TareaController(TareaData tarea)
        {
            _tarea = tarea;
        }


        public IActionResult Index()
        {
            return View();
        }
        [Authorize]
        [HttpPost("InsertarTarea")]
        public IActionResult InsertarTarea([FromBody] Tarea tarea)
        {
            try
            {
                if (tarea.id_proyecto <= 0)
                {
                    return BadRequest(new
                    {
                        mensaje = "El identificador del proyecto no es válido."
                    });
                }

                bool insertado = _tarea.InsertarTarea(tarea);

                if (!insertado)
                {
                    return BadRequest(new
                    {
                        mensaje = "No se pudo registrar la tarea."
                    });
                }

                return Ok(new
                {
                    mensaje = "Tarea registrada correctamente."
                });
            }
            catch (Exception e)
            {
                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error al registrar la tarea."
                });
            }
        }
        [Authorize]
        [HttpGet("ObtenerTareas")]
        public IActionResult ObtenerTareas()
        {
            List<Tarea> tareas = _tarea.obtenerTareas();

            return Ok(new
            {
                tareas = tareas
            });
        }
        [Authorize]
        [HttpPut("ActualizarTarea")]
        public IActionResult ActualizarTarea([FromBody] Tarea tarea)
        {
            try
            {
                if (tarea.id_tarea <= 0)
                {
                    return BadRequest(new
                    {
                        mensaje = "El identificador de la tarea no es válido."
                    });
                }

                bool actualizado = _tarea.ActualizarTarea(tarea);

                if (!actualizado)
                {
                    return BadRequest(new
                    {
                        mensaje = "No se pudo actualizar la tarea."
                    });
                }

                return Ok(new
                {
                    mensaje = "Tarea actualizada correctamente."
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error al actualizar la tarea."
                });
            }
        }
        [Authorize]
        [HttpDelete("EliminarTarea/{id_tarea}")]
        public IActionResult EliminarTarea(int id_tarea)
        {
            try
            {
                if (id_tarea <= 0)
                {
                    return BadRequest(new
                    {
                        mensaje = "El identificador de la tarea no es válido."
                    });
                }

                bool eliminado = _tarea.EliminarTarea(id_tarea);

                if (!eliminado)
                {
                    return BadRequest(new
                    {
                        mensaje = "No se pudo eliminar la tarea."
                    });
                }

                return Ok(new
                {
                    mensaje = "Tarea eliminada correctamente."
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error al eliminar la tarea."
                });
            }
        }
    }

}
