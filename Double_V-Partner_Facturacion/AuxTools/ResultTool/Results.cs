using System.Linq.Expressions;
using System.Net;

namespace Double_V_Partner_Facturacion.AuxTools.ResultTool
{
    public class Results
    {
    }

    public class ForbiddenException : Exception
    {
        public ForbiddenException(string? message, Exception? e = null) : base(message,e)
        {
        }
    }

    public class UnAuthorizedException : Exception
    {
        public UnAuthorizedException(string? message) : base(message)
        {
        }
    }

    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message)
        {
        }
    }

    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message)
        {
        }
    }

    public class NotFoundException : Exception
    {
        public NotFoundException(string? message) : base(message)
        {
        }
    }

    public class InternalServerException : Exception
    {
        public InternalServerException(string? message,  Exception? e = null) : base(message,e)
        {
        }
    }
}
