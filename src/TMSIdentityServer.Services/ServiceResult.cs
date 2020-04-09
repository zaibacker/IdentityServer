using System;
using System.Runtime.CompilerServices;
using TMSIdentityServer.DataAccess.ResultModel;
using TMSIdentityServer.Shared.Enum;

[assembly: InternalsVisibleTo("TMSIdentityServer.Web.Test")]
[assembly: InternalsVisibleTo("TMSIdentityServer.Services.Test")]
namespace TMSIdentityServer.Services
{
    public class ServiceResult<T> where T : class
    {
        public bool IsOk => Status == ServiceResult.Ok;

        public bool IsError => Status == ServiceResult.Error;

        public bool IsNotFound => Status == ServiceResult.NotFound;

        public bool IsConflict => Status == ServiceResult.Conflict;

        public T Data { get; }

        public string ErrorMessage { get; }

        private ServiceResult Status { get; }

        private ServiceResult(T data, ServiceResult status)
        {
            Data = data;
            Status = status;
        }

        private ServiceResult(string errorMessage, ServiceResult status)
        {
            ErrorMessage = errorMessage;
            Status = status;
        }

        private ServiceResult(ServiceResult status)
        {
            Status = status;
        }

        internal static ServiceResult<T> NotFound()
            => new ServiceResult<T>(ServiceResult.NotFound);

        public static ServiceResult<T> NotFound(string errorMessage)
            => new ServiceResult<T>(errorMessage, ServiceResult.NotFound);

        internal static ServiceResult<T> Ok(T data)
            => new ServiceResult<T>(data, ServiceResult.Ok);

        internal static ServiceResult<T> Error(string errorMessage)
            => new ServiceResult<T>(errorMessage, ServiceResult.Error);

        internal static ServiceResult<T> Conflict(string errorMessage)
            => new ServiceResult<T>(errorMessage, ServiceResult.Conflict);

        internal static ServiceResult<T> FromRepositoryActionResult(RepertoryResult<T> sourceRepositoryResult)
        {
            return sourceRepositoryResult.Status switch
            {
                RepertoryActionResult.Ok => Ok(sourceRepositoryResult.Entity),

                RepertoryActionResult.NotFound => NotFound(sourceRepositoryResult.ErrorMessage),

                RepertoryActionResult.Error => Error(sourceRepositoryResult.ErrorMessage),

                _ => throw new ArgumentOutOfRangeException()
            };
        }

        internal static ServiceResult<T> FromRepositoryActionResult<TU>(RepertoryResult<TU> sourceRepositoryResult, Func<T> data) where TU : class
        {
            return sourceRepositoryResult.Status switch
            {
                RepertoryActionResult.Ok => Ok(data()),

                RepertoryActionResult.NotFound => NotFound(sourceRepositoryResult.ErrorMessage),

                RepertoryActionResult.Error => Error(sourceRepositoryResult.ErrorMessage),

                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }

    public class ServiceResultNoData
    {
        public bool IsOk => Status == ServiceResult.Ok;

        public bool IsError => Status == ServiceResult.Error;

        public bool IsNotFound => Status == ServiceResult.NotFound;

        public bool IsConflict => Status == ServiceResult.Conflict;

        public string ErrorMessage { get; }

        private ServiceResult Status { get; }

        private ServiceResultNoData(ServiceResult status)
        {
            Status = status;
        }

        private ServiceResultNoData(string errorMessage, ServiceResult status)
        {
            ErrorMessage = errorMessage;
            Status = status;
        }

        internal static ServiceResultNoData NotFound()
            => new ServiceResultNoData(ServiceResult.NotFound);

        public static ServiceResultNoData NotFound(string errorMessage)
            => new ServiceResultNoData(errorMessage, ServiceResult.NotFound);

        internal static ServiceResultNoData Ok()
            => new ServiceResultNoData(ServiceResult.Ok);

        internal static ServiceResultNoData Error(string errorMessage)
            => new ServiceResultNoData(errorMessage, ServiceResult.Error);

        internal static ServiceResultNoData Conflict(string errorMessage)
            => new ServiceResultNoData(errorMessage, ServiceResult.Conflict);

        internal static ServiceResultNoData FromRepositoryActionResult(RepertoryResultNoData sourceRepositoryResult)
        {
            return sourceRepositoryResult.Status switch
            {
                RepertoryActionResult.Ok => Ok(),

                RepertoryActionResult.NotFound => NotFound(sourceRepositoryResult.ErrorMessage),

                RepertoryActionResult.Error => Error(sourceRepositoryResult.ErrorMessage),

                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
}
