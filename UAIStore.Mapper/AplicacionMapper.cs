using System;
using System.Collections.Generic;
using UAIStore.Entity;

namespace UAIStore.Mapper
{
    /// <summary>
    /// DTO (Data Transfer Object) para Aplicación - representa la aplicación desde la perspectiva de la BD
    /// </summary>
    public class AplicacionDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Desarrolladora { get; set; }
        public decimal Precio { get; set; }
        public int IdCategoria { get; set; }
    }

    /// <summary>
    /// Mapper para convertir entre entidades y DTOs de Aplicación
    /// </summary>
    public class AplicacionMapper
    {
        public static Aplicacion DTOToEntity(AplicacionDTO dto)
        {
            if (dto == null)
                return null;

            return new Aplicacion(dto.Id, dto.Titulo, dto.Descripcion, dto.Desarrolladora, dto.Precio, dto.IdCategoria);
        }

        public static AplicacionDTO EntityToDTO(Aplicacion entity)
        {
            if (entity == null)
                return null;

            return new AplicacionDTO
            {
                Id = entity.Id,
                Titulo = entity.Titulo,
                Descripcion = entity.Descripcion,
                Desarrolladora = entity.Desarrolladora,
                Precio = entity.Precio,
                IdCategoria = entity.IdCategoria
            };
        }

        public static List<Aplicacion> DTOListToEntityList(List<AplicacionDTO> dtoList)
        {
            List<Aplicacion> entityList = new List<Aplicacion>();
            if (dtoList != null)
            {
                foreach (AplicacionDTO dto in dtoList)
                {
                    entityList.Add(DTOToEntity(dto));
                }
            }
            return entityList;
        }

        public static List<AplicacionDTO> EntityListToDTOList(List<Aplicacion> entityList)
        {
            List<AplicacionDTO> dtoList = new List<AplicacionDTO>();
            if (entityList != null)
            {
                foreach (Aplicacion entity in entityList)
                {
                    dtoList.Add(EntityToDTO(entity));
                }
            }
            return dtoList;
        }
    }
}