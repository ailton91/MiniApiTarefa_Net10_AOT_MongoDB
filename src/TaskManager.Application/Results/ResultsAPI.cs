using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Application.Results
{
    public sealed record ResultsAPI
    {
        public bool IsSuccess { get; init; }
        public bool IsFailure => !IsSuccess;
        public bool IsNotFound { get; init; }
        public string? ErrorMessage { get; init; }

        private ResultsAPI(bool isSuccess, bool isNotFound, string? errorMessage)
        {
            IsSuccess = isSuccess;
            IsNotFound = isNotFound;
            ErrorMessage = errorMessage;
        }

        public static ResultsAPI Success() => new ResultsAPI(true, false, null);
        public static ResultsAPI NotFound(string? errorMenssage = "Registro não encontrado.") => new ResultsAPI(false, true, errorMenssage);
        public static ResultsAPI Failure(string? errorMenssage) => new ResultsAPI(false, false, errorMenssage);
    }

    public sealed record ResultsAPI<T>
    {
        public bool IsSuccess { get; init; }
        public bool IsFailure => !IsSuccess;
        public bool IsNotFound { get; init; }
        public string? ErrorMessage { get; init; }
        public T? Value { get; init; }

        private ResultsAPI(bool isSuccess, bool isNotFound, T? value, string? errorMessage)
        {
            IsSuccess = isSuccess;
            IsNotFound = isNotFound;
            ErrorMessage = errorMessage;
            Value = value;
        }

        public static ResultsAPI<T> Success(T value) => new(true, false, value, null);
        public static ResultsAPI<T> NotFound(string? errorMenssage = "Registro não encontrado.") => new(false, true, default, errorMenssage);
        public static ResultsAPI<T> Failure(string? errorMenssage) => new(false, false, default, errorMenssage);
        public static implicit operator ResultsAPI<T>(T value) => Success(value);
    }



}
