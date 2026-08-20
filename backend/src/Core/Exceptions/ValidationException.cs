using System;
using System.Collections.Generic;

namespace Backend.Core.Exceptions
{
    /// <summary>
    /// Exception thrown during input validation failures
    /// </summary>
    public class ValidationException : Exception
    {
        public Dictionary<string, string[]> Errors { get; set; }
        
        public ValidationException(string message) : base(message)
        {
            Errors = new Dictionary<string, string[]>();
        }
        
        public ValidationException(Dictionary<string, string[]> errors) 
            : base("One or more validation errors occurred.")
        {
            Errors = errors;
        }
        
        public ValidationException(string fieldName, string errorMessage) 
            : base($"Validation error on {fieldName}")
        {
            Errors = new Dictionary<string, string[]>
            {
                { fieldName, new[] { errorMessage } }
            };
        }
    }
}
