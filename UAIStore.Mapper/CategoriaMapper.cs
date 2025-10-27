using System;
using System.Collections.Generic;
using UAIStore.Entity;
using UAIStore.DAL;

namespace UAIStore.Mapper
{
    /// <summary>
    /// DTO (Data Transfer Object) para Categoría - representa la categoría desde la perspectiva de la BD
    /// </summary>
    public class CategoriaDTO
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
    }

    /// <summary>
    /// Mapper para convertir entre entidades y DTOs de Categoría
    /// </summary>
    public class CategoriaMapper
    {
        public static Categoria DTOToEntity(CategoriaDTO dto)
        {
            if (dto == null)
                return null;

            return new Categoria(dto.Id, dto.Descripcion);
        }

        public static CategoriaDTO EntityToDTO(Categoria entity)
        {
            if (entity == null)
                return null;

            return new CategoriaDTO
            {
                Id = entity.Id,
                Descripcion = entity.Descripcion
            };
        }

        public static List<Categoria> DTOListToEntityList(List<CategoriaDTO> dtoList)
        {
            List<Categoria> entityList = new List<Categoria>();
            if (dtoList != null)
            {
                foreach (CategoriaDTO dto in dtoList)
                {
                    entityList.Add(DTOToEntity(dto));
                }
            }
            return entityList;
        }

        public static List<CategoriaDTO> EntityListToDTOList(List<Categoria> entityList)
        {
            List<CategoriaDTO> dtoList = new List<CategoriaDTO>();
            if (entityList != null)
            {
                foreach (Categoria entity in entityList)
                {
                    dtoList.Add(EntityToDTO(entity));
                }
            }
            return dtoList;
        }
    }
}