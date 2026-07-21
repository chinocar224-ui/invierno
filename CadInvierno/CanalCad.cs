using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using CadInvierno.Models;

namespace CadInvierno
{
    public static class CanalCad
    {
        public static List<Canal> Listar(string buscar = "")
        {
            using (var db = new InviernoContext())
            {
                var consulta = db.Canal.Where(c => c.estado == 1);

                if (!string.IsNullOrWhiteSpace(buscar))
                {
                    buscar = buscar.Trim();
                    consulta = consulta.Where(c => c.nombre.Contains(buscar) || c.frecuencia.Contains(buscar));
                }

                return consulta
                    .OrderBy(c => c.nombre)
                    .ToList();
            }
        }

        public static Canal ObtenerPorId(int id)
        {
            using (var db = new InviernoContext())
            {
                return db.Canal.FirstOrDefault(c => c.id == id && c.estado == 1);
            }
        }

        public static bool ExisteNombre(string nombre, int idExcluir = 0)
        {
            using (var db = new InviernoContext())
            {
                nombre = nombre.Trim().ToLower();
                return db.Canal.Any(c => c.estado == 1 &&
                                         c.nombre.ToLower() == nombre &&
                                         c.id != idExcluir);
            }
        }

        public static int Insertar(Canal canal)
        {
            using (var db = new InviernoContext())
            {
                canal.estado = 1;
                db.Canal.Add(canal);
                db.SaveChanges();
                return canal.id;
            }
        }

        public static void Actualizar(Canal canal)
        {
            using (var db = new InviernoContext())
            {
                var actual = db.Canal.FirstOrDefault(c => c.id == canal.id && c.estado == 1);
                if (actual == null)
                {
                    throw new Exception("No se encontró el canal seleccionado.");
                }

                actual.nombre = canal.nombre;
                actual.frecuencia = canal.frecuencia;

                db.Entry(actual).State = EntityState.Modified;
                db.SaveChanges();
            }
        }

        public static void EliminarLogico(int id)
        {
            using (var db = new InviernoContext())
            {
                var canal = db.Canal.FirstOrDefault(c => c.id == id && c.estado == 1);
                if (canal == null)
                {
                    throw new Exception("No se encontró el canal seleccionado.");
                }

                canal.estado = 0;

                // Eliminación lógica en cascada: si se elimina el canal,
                // sus programas también quedan inactivos.
                var programas = db.Programa.Where(p => p.idCanal == id && p.estado == 1).ToList();
                foreach (var programa in programas)
                {
                    programa.estado = 0;
                }

                db.SaveChanges();
            }
        }
    }
}
