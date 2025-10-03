
using System.Security.Principal;

namespace prjAPI3.Models.catEmpleados
{
    public class clsCatEmpleados
    {
        public int intIdEmpleado { get; set; }

        public string? strNombreCompleto { get; set; }

        public string? strCorreo { get; set; }

        public double? dblSueldo { get; set; }

        public string? strFechaContrartacion { get; set; }

        public string? strEstatus { get; set; }
    }
}
