using System;
using System.Collections.Generic;
using System.Linq;
using UAIStore.Entity;
using UAIStore.Entity.Exceptions;
using UAIStore.DAL;

namespace UAIStore.BLL
{
    public class AplicacionBLL
    {
        private AplicacionDAL _aplicacionDAL;
        private CategoriaBLL _categoriaBLL;

        // Constantes para las reglas de negocio
        private const int TITULO_MIN_LENGTH = 5;
        private const int DESCRIPCION_MIN_LENGTH = 15;
        private const decimal PRECIO_MIN = 0m;

        public AplicacionBLL()
        {
            _aplicacionDAL = new AplicacionDAL();
            _categoriaBLL = new CategoriaBLL();
        }

        /// <summary>
        /// Valida una aplicación según las reglas de negocio
        /// </summary>
        private void ValidarAplicacion(Aplicacion aplicacion)
        {
            if (aplicacion == null)
                throw new BusinessRuleException("La aplicación no puede ser nula");

            // Validar título
            if (string.IsNullOrWhiteSpace(aplicacion.Titulo) || aplicacion.Titulo.Length < TITULO_MIN_LENGTH)
                throw new InvalidTitleException();

            // Validar descripción
            if (string.IsNullOrWhiteSpace(aplicacion.Descripcion) || aplicacion.Descripcion.Length < DESCRIPCION_MIN_LENGTH)
                throw new InvalidDescriptionException();

            // Validar precio
            if (aplicacion.Precio < PRECIO_MIN)
                throw new InvalidPriceException();

            // Validar categoría
            if (aplicacion.IdCategoria <= 0)
                throw new InvalidCategoryException();

            if (!_categoriaBLL.Existe(aplicacion.IdCategoria))
                throw new InvalidCategoryException();
        }

        /// <summary>
        /// Inserta una única aplicación en la base de datos
        /// </summary>
        public int Insertar(Aplicacion aplicacion)
        {
            try
            {
                ValidarAplicacion(aplicacion);
                return _aplicacionDAL.Insertar(aplicacion);
            }
            catch (BusinessRuleException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new BusinessRuleException("Error al insertar la aplicación", ex);
            }
        }

        /// <summary>
        /// Inserta múltiples aplicaciones en la base de datos de forma transaccional.
        /// Si una aplicación falla, toda la transacción se revierte.
        /// </summary>
        public void InsertarMultiple(List<Aplicacion> aplicaciones)
        {
            if (aplicaciones == null || aplicaciones.Count == 0)
                throw new BusinessRuleException("Debe proporcionar al menos una aplicación");

            try
            {
                // Validar todas las aplicaciones antes de insertar
                foreach (Aplicacion aplicacion in aplicaciones)
                {
                    ValidarAplicacion(aplicacion);
                }

                // Si todas son válidas, proceder a insertar
                _aplicacionDAL.InsertarMultiple(aplicaciones);
            }
            catch (BusinessRuleException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new BusinessRuleException("Error al insertar múltiples aplicaciones. Todos los cambios han sido revertidos", ex);
            }
        }

        /// <summary>
        /// Actualiza una aplicación existente
        /// </summary>
        public void Actualizar(Aplicacion aplicacion)
        {
            try
            {
                if (aplicacion == null || aplicacion.Id <= 0)
                    throw new BusinessRuleException("La aplicación debe tener un ID válido");

                // Validar que la aplicación exista
                if (!_aplicacionDAL.Existe(aplicacion.Id))
                    throw new ApplicationNotFoundException(aplicacion.Id);

                ValidarAplicacion(aplicacion);
                _aplicacionDAL.Actualizar(aplicacion);
            }
            catch (BusinessRuleException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new BusinessRuleException("Error al actualizar la aplicación", ex);
            }
        }

        /// <summary>
        /// Elimina una aplicación por ID
        /// </summary>
        public void Eliminar(int id)
        {
            try
            {
                if (id <= 0)
                    throw new BusinessRuleException("El ID de la aplicación debe ser mayor que cero");

                // Validar que la aplicación exista
                if (!_aplicacionDAL.Existe(id))
                    throw new ApplicationNotFoundException(id);

                _aplicacionDAL.Eliminar(id);
            }
            catch (BusinessRuleException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new BusinessRuleException("Error al eliminar la aplicación", ex);
            }
        }

        /// <summary>
        /// Obtiene una aplicación por ID
        /// </summary>
        public Aplicacion ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                    throw new BusinessRuleException("El ID de la aplicación debe ser mayor que cero");

                Aplicacion aplicacion = _aplicacionDAL.ObtenerPorId(id);
                if (aplicacion == null)
                    throw new ApplicationNotFoundException(id);

                return aplicacion;
            }
            catch (BusinessRuleException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new BusinessRuleException("Error al obtener la aplicación", ex);
            }
        }

        /// <summary>
        /// Obtiene todas las aplicaciones
        /// </summary>
        public List<Aplicacion> ObtenerTodas()
        {
            try
            {
                return _aplicacionDAL.ObtenerTodas();
            }
            catch (Exception ex)
            {
                throw new BusinessRuleException("Error al obtener las aplicaciones", ex);
            }
        }

        /// <summary>
        /// Verifica si una aplicación existe por ID
        /// </summary>
        public bool Existe(int id)
        {
            try
            {
                return _aplicacionDAL.Existe(id);
            }
            catch (Exception ex)
            {
                throw new BusinessRuleException("Error al verificar la existencia de la aplicación", ex);
            }
        }
    }
}