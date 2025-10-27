using System;
using System.Collections.Generic;
using UAIStore.Entity;
using UAIStore.Entity.Exceptions;
using UAIStore.DAL;

namespace UAIStore.BLL
{
    public class CategoriaBLL
    {
        private CategoriaDAL _categoriaDAL;

        public CategoriaBLL()
        {
            _categoriaDAL = new CategoriaDAL();
        }

        public List<Categoria> ObtenerTodas()
        {
            try
            {
                return _categoriaDAL.ObtenerTodas();
            }
            catch (Exception ex)
            {
                throw new BusinessRuleException("Error al obtener las categorías", ex);
            }
        }

        public Categoria ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                    throw new BusinessRuleException("El ID de la categoría debe ser mayor que cero");

                Categoria categoria = _categoriaDAL.ObtenerPorId(id);
                if (categoria == null)
                    throw new BusinessRuleException($"No se encontró la categoría con ID {id}");

                return categoria;
            }
            catch (BusinessRuleException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new BusinessRuleException("Error al obtener la categoría", ex);
            }
        }

        public bool Existe(int id)
        {
            try
            {
                return _categoriaDAL.Existe(id);
            }
            catch (Exception ex)
            {
                throw new BusinessRuleException("Error al verificar la existencia de la categoría", ex);
            }
        }
    }
}