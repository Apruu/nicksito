using Microsoft.AspNetCore.Mvc;
using SistemaCursos.API.Entities;
using SistemaCursos.API.Services;

namespace SistemaCursos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Ruta base: api/cursos
    public class CursosController : ControllerBase
    {
        private readonly CursoService _cursoService;

        // Inyección de dependencias del servicio en memoria
        public CursosController(CursoService cursoService)
        {
            _cursoService = cursoService;
        }

        // GET /api/cursos
        [HttpGet]
        public ActionResult<IEnumerable<Curso>> GetCursos()
        {
            return Ok(_cursoService.ObtenerTodos());
        }

        // GET /api/cursos/{id}
        [HttpGet("{id}")]
        public ActionResult<Curso> GetCurso(int id)
        {
            var curso = _cursoService.ObtenerPorId(id);
            if (curso == null) return NotFound(new { mensaje = "Curso no encontrado" });
            return Ok(curso);
        }

        // POST /api/cursos
        [HttpPost]
        public ActionResult PostCurso([FromBody] Curso nuevoCurso)
        {
            if (nuevoCurso == null) return BadRequest();
            
            _cursoService.Agregar(nuevoCurso);
            return CreatedAtAction(nameof(GetCurso), new { id = nuevoCurso.Id }, nuevoCurso);
        }

        // PUT /api/cursos/{id}
        [HttpPut("{id}")]
        public ActionResult PutCurso(int id, [FromBody] Curso cursoActualizado)
        {
            var exito = _cursoService.Actualizar(id, cursoActualizado);
            if (!exito) return NotFound(new { mensaje = "No se pudo actualizar" });
            return NoContent();
        }

        // DELETE /api/cursos/{id}
        [HttpDelete("{id}")]
        public ActionResult DeleteCurso(int id)
        {
            var exito = _cursoService.Eliminar(id);
            if (!exito) return NotFound(new { mensaje = "No se pudo eliminar" });
            return NoContent();
        }
    }
}