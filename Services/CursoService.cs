using SistemaCursos.API.Entities;

namespace SistemaCursos.API.Services
{
    public class CursoService
    {
        // Lista en memoria con 3 cursos iniciales obligatorios
        private readonly List<Curso> _cursos = new()
        {
            new Curso { Id = 1, Nombre = "Programación Web Avanzada", Docente = "Ing. Alex Rodríguez", Activo = true },
            new Curso { Id = 2, Nombre = "Bases de Datos II", Docente = "Ing. María Saltos", Activo = true },
            new Curso { Id = 3, Nombre = "Diseño de Interfaces", Docente = "Lcda. Ana Cueva", Activo = false }
        };

        // GET /api/cursos
        public List<Curso> ObtenerTodos() => _cursos;

        // GET /api/cursos/{id}
        public Curso? ObtenerPorId(int id) => _cursos.FirstOrDefault(c => c.Id == id);

        // POST /api/cursos
        public void Agregar(Curso curso)
        {
            curso.Id = _cursos.Any() ? _cursos.Max(c => c.Id) + 1 : 1;
            _cursos.Add(curso);
        }

        // PUT /api/cursos/{id}
        public bool Actualizar(int id, Curso cursoActualizado)
        {
            var curso = ObtenerPorId(id);
            if (curso == null) return false;

            curso.Nombre = cursoActualizado.Nombre;
            curso.Docente = cursoActualizado.Docente;
            curso.Activo = cursoActualizado.Activo;
            return true;
        }

        // DELETE /api/cursos/{id}
        public bool Eliminar(int id)
        {
            var curso = ObtenerPorId(id);
            if (curso == null) return false;

            _cursos.Remove(curso);
            return true;
        }
    }
}