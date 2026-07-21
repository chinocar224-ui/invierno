using System.Collections.Generic;
using System.Linq;
using CadInvierno.Models;

namespace CadInvierno
{
    public static class ProgramaCad
    {
        public static List<Programa> ListarPorCanal(int idCanal)
        {
            using (var db = new InviernoContext())
            {
                return db.Programa
                    .Where(p => p.estado == 1 && p.idCanal == idCanal)
                    .OrderBy(p => p.titulo)
                    .ToList();
            }
        }
    }
}
