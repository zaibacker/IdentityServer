using System;
using System.Runtime.CompilerServices;
using TMSIdentityServer.Shared.Enum;

[assembly: InternalsVisibleTo("TMSIdentityServer.Services.Test")]
namespace TMSIdentityServer.DataAccess.ResultModel
{
    public class RepertoryResult<T> where T : class
    {
        public bool IsOk => Status == RepertoryActionResult.Ok;

        public bool IsError => Status == RepertoryActionResult.Error;

        public bool IsNotFound => Status == RepertoryActionResult.NotFound;

        public T Entity { get; }

        private Exception Exception { get; }

        private string _errorMessage;

        public string ErrorMessage
        {
            get => string.IsNullOrEmpty(_errorMessage) && Exception?.InnerException != null ? Exception.InnerException.Message : _errorMessage;
            private set => _errorMessage = value;
        }

        public RepertoryActionResult Status { get; }

        private RepertoryResult(Exception exception, string errorMessage, RepertoryActionResult status)
        {
            Entity = default;
            Exception = exception;
            Status = status;
            ErrorMessage = errorMessage;
        }

        private RepertoryResult(T entity, RepertoryActionResult status)
        {
            Entity = entity;
            Status = status;
        }
        
        private RepertoryResult(string errorMessage, RepertoryActionResult status)
        {
            ErrorMessage = errorMessage;
            Status = status;
        }
        
        internal static RepertoryResult<T> NotFound(string errorMessage)
            => new RepertoryResult<T>(errorMessage, RepertoryActionResult.NotFound);

        internal static RepertoryResult<T> Ok(T responseData)
            => new RepertoryResult<T>(responseData, RepertoryActionResult.Ok);
        
        internal static RepertoryResult<T> Error(Exception exception, string errorMessage)
            => new RepertoryResult<T>(exception, errorMessage, RepertoryActionResult.Error);

        internal static RepertoryResult<T> Error(string errorMessage)
            => new RepertoryResult<T>(errorMessage, RepertoryActionResult.Error);
    }

    public class RepertoryResultNoData
    {
        public bool IsOk => Status == RepertoryActionResult.Ok;

        public bool IsError => Status == RepertoryActionResult.Error;

        public bool IsNotFound => Status == RepertoryActionResult.NotFound;

        public bool IsConflict => Status == RepertoryActionResult.Conflict;

        private Exception Exception { get; }

        private string _errorMessage;

        public string ErrorMessage
        {
            get => string.IsNullOrEmpty(_errorMessage) && Exception?.InnerException != null ? Exception.InnerException.Message : _errorMessage;
            private set => _errorMessage = value;
        }

        public RepertoryActionResult Status { get; }

        private RepertoryResultNoData(Exception exception, string errorMessage, RepertoryActionResult status)
        {
            Exception = exception;
            Status = status;
            ErrorMessage = errorMessage;
        }

        private RepertoryResultNoData(RepertoryActionResult status)
        {
            Status = status;
        }
        
        private RepertoryResultNoData(string errorMessage, RepertoryActionResult status)
        {
            Exception = null;
            ErrorMessage = errorMessage;
            Status = status;
        }
        internal static RepertoryResultNoData Conflict(string errorMessage)
            => new RepertoryResultNoData(errorMessage, RepertoryActionResult.Conflict);

        internal static RepertoryResultNoData NotFound(string errorMessage)
            => new RepertoryResultNoData(errorMessage, RepertoryActionResult.NotFound);
        
        internal static RepertoryResultNoData Ok()
            => new RepertoryResultNoData(RepertoryActionResult.Ok);

        internal static RepertoryResultNoData Error(Exception exception, string errorMessage)
            => new RepertoryResultNoData(exception, errorMessage, RepertoryActionResult.Error);

        internal static RepertoryResultNoData Error(string errorMessage)
            => new RepertoryResultNoData(errorMessage, RepertoryActionResult.Error);
    }
}
