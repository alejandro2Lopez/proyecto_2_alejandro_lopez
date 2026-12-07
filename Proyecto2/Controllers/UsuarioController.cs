using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto2.Data;
using Proyecto2.Model.Entities;

namespace Proyecto2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : Controller
    {

        private UsuarioData _usuario;
        public IActionResult Index()
        {
            return View();
        }

        public UsuarioController(UsuarioData usuarioData)

        {
            _usuario = usuarioData;

        }

        [Authorize(Roles = "Administrador")]
        [HttpPost("InsertarUsuario")]
        public IActionResult InsertarUsuario([FromBody] Usuario usuario)
        {
            try
            {
                if (usuario.rol == null || usuario.rol.Id_rol <= 0)
                {
                    return BadRequest(new
                    {
                        mensaje = "Debe seleccionar un rol válido."
                    });
                }

                bool insertado = _usuario.InsertarUsuario(usuario);

                if (!insertado)
                {
                    return BadRequest(new
                    {
                        mensaje = "No se pudo registrar el usuario."
                    });
                }

                return Ok(new
                {
                    mensaje = "Usuario registrado correctamente."
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error al registrar el usuario."
                });
            }
        }
        [Authorize(Roles = "Administrador")]
        [HttpGet("ObtenerUsuarios")]
        public IActionResult ObtenerUsuarios()
        {
            List<Usuario> usuarios = _usuario.obtenerUsuarios();

            return Ok(new
            {
                usuarios = usuarios
            });
        }
        [Authorize(Roles = "Administrador")]
        [HttpPut("ActualizarUsuario")]
        public IActionResult ActualizarUsuario([FromBody] Usuario usuario)
        {
            try
            {
                if (usuario.id_usuario <= 0)
                {
                    return BadRequest(new
                    {
                        mensaje = "El identificador del usuario no es válido."
                    });
                }

                if (usuario.rol == null || usuario.rol.Id_rol <= 0)
                {
                    return BadRequest(new
                    {
                        mensaje = "Debe seleccionar un rol válido."
                    });
                }

                bool actualizado = _usuario.ActualizarUsuario(usuario);

                if (!actualizado)
                {
                    return BadRequest(new
                    {
                        mensaje = "No se pudo actualizar el usuario."
                    });
                }

                return Ok(new
                {
                    mensaje = "Usuario actualizado correctamente."
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error al actualizar el usuario."
                });
            }
        }
        [Authorize(Roles = "Administrador")]
        [HttpDelete("EliminarUsuario/{id_usuario}")]
        public IActionResult EliminarUsuario(int id_usuario)
        {
            try
            {
                if (id_usuario <= 0)
                {
                    return BadRequest(new
                    {
                        mensaje = "El identificador del usuario no es válido."
                    });
                }

                bool eliminado = _usuario.EliminarUsuario(id_usuario);

                if (!eliminado)
                {
                    return BadRequest(new
                    {
                        mensaje = "No se pudo eliminar el usuario."
                    });
                }

                return Ok(new
                {
                    mensaje = "Usuario eliminado correctamente."
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    mensaje = "Ocurrió un error al eliminar el usuario."
                });
            }
        }
    }
}
