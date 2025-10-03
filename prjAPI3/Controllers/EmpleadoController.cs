using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using prjAPI3.Data;
using prjAPI3.Models.catEmpleados;

namespace prjAPI3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly clsCatEmpleadosData _clsCatEmpleadosData;

        public EmpleadoController(clsCatEmpleadosData clsCatEmpleadosData)
        {
            _clsCatEmpleadosData = clsCatEmpleadosData;
        }


        [HttpGet]

        public async Task<IActionResult> listar()
        {
            List<clsCatEmpleados> Lista = await _clsCatEmpleadosData.ListaEmpleados();

            return StatusCode(StatusCodes.Status200OK, Lista);
        }

        [HttpGet("{IdEmpleado}")]

        public async Task<IActionResult> Obtener(int IdEmpleado)
        {
            clsCatEmpleados objEmpleado = await _clsCatEmpleadosData.ObetenerEmpleado(IdEmpleado);
                return StatusCode(StatusCodes.Status200OK, objEmpleado);
        }


        [HttpPost]
        public async Task<IActionResult> crear([FromBody] clsCatEmpleados pobjEmpleado)
        {
            bool respuesta = await _clsCatEmpleadosData.CrearEmpleado(pobjEmpleado);
            return StatusCode(StatusCodes.Status200OK, new { isSuccess = respuesta });
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] clsCatEmpleados poObjEmpleados)
        {
            bool respuesta = await _clsCatEmpleadosData.EditarEmpleado(poObjEmpleados);
            return StatusCode(StatusCodes.Status200OK, new {isSuccess = respuesta});

        }

        [HttpDelete("{IdEmpleado}")]
        public async Task<IActionResult> Eliminar(int IdEmpleado)
        {
            bool respuesta = await _clsCatEmpleadosData.EliminarEmpleado(IdEmpleado);
            return StatusCode(StatusCodes.Status200OK, new { isSuccess = respuesta });
        }
    }
}
