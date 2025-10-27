using System;

namespace UAIStore.Entity.Exceptions
{
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message)
        {
        }

        public BusinessRuleException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }

    public class InvalidPriceException : BusinessRuleException
    {
        public InvalidPriceException() : base("El precio no puede ser menor que cero")
        {
        }
    }

    public class InvalidTitleException : BusinessRuleException
    {
        public InvalidTitleException() : base("El título debe tener al menos 5 caracteres")
        {
        }
    }

    public class InvalidDescriptionException : BusinessRuleException
    {
        public InvalidDescriptionException() : base("La descripción debe tener al menos 15 caracteres")
        {
        }
    }

    public class InvalidCategoryException : BusinessRuleException
    {
        public InvalidCategoryException() : base("Toda aplicación debe tener una categoría asignada")
        {
        }
    }

    public class ApplicationNotFoundException : BusinessRuleException
    {
        public ApplicationNotFoundException(int id) : base($"No se encontró la aplicación con ID {id}")
        {
        }
    }
}