using System;
using System.Collections.Generic;
using System.Linq;
using CadInvierno;
using CadInvierno.Models;

namespace ClnInvierno
{
    public static class CanalCln
    {
        public static List<CanalDto> Listar(string buscar = "")
        {
            return CanalCad.Listar(buscar)
                .Select(ConvertirADto)
                .ToList();
        }

        public static CanalDto ObtenerPorId(int id)
        {
            var canal = CanalCad.ObtenerPorId(id);
            return canal == null ? null : ConvertirADto(canal);
        }

        public static int Insertar(CanalDto dto)
        {
            Validar(dto, esNuevo: true);

            var canal = new Canal
            {
                nombre = dto.nombre.Trim(),
                frecuencia = dto.frecuencia.Trim(),
                estado = 1
            };

            return CanalCad.Insertar(canal);
        }

        public static void Actualizar(CanalDto dto)
        {
            Validar(dto, esNuevo: false);

            var canal = new Canal
            {
                id = dto.id,
                nombre = dto.nombre.Trim(),
                frecuencia = dto.frecuencia.Trim(),
                estado = 1
            };

            CanalCad.Actualizar(canal);
        }

        public static void EliminarLogico(int id)
        {
            if (id <= 0)
            {
                throw new Exception("Debe seleccionar un canal para eliminar.");
            }

            CanalCad.EliminarLogico(id);
        }

        private static void Validar(CanalDto dto, bool esNuevo)
        {
            if (dto == null)
            {
                throw new Exception("No se recibieron datos del canal.");
            }

            if (!esNuevo && dto.id <= 0)
            {
                throw new Exception("Debe seleccionar un canal válido.");
            }

            if (string.IsNullOrWhiteSpace(dto.nombre))
            {
                throw new Exception("El nombre del canal es obligatorio.");
            }

            if (dto.nombre.Trim().Length > 50)
            {
                throw new Exception("El nombre no debe superar los 50 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(dto.frecuencia))
            {
                throw new Exception("La frecuencia del canal es obligatoria.");
            }

            if (dto.frecuencia.Trim().Length > 20)
            {
                throw new Exception("La frecuencia no debe superar los 20 caracteres.");
            }

            int idExcluir = esNuevo ? 0 : dto.id;
            if (CanalCad.ExisteNombre(dto.nombre, idExcluir))
            {
                throw new Exception("Ya existe un canal activo con ese nombre.");
            }
        }

        private static CanalDto ConvertirADto(Canal canal)
        {
            return new CanalDto
            {
                id = canal.id,
                nombre = canal.nombre,
                frecuencia = canal.frecuencia,
                estado = canal.estado
            };
        }
    }
}
