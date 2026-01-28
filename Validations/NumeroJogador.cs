using System.ComponentModel.DataAnnotations;

namespace TecnicoFutebol.Validations
{
    public class NumeroJogadorAttribute : ValidationAttribute
    {
        private readonly int _min;
        private readonly int _max;
        private readonly int _exception;
        private readonly string _errorMensage;

        public NumeroJogadorAttribute (int min, int max, int exception, string errorMensage)
        {
            _min = min;
            _max = max;
            _exception = exception;
            _errorMensage = errorMensage;
        }

        protected override ValidationResult? IsValid(
            object? value, ValidationContext validationContext
            )
        {

            if (value == null || value is not int numero)
            {
                return new ValidationResult("O valor informado não é um número inteiro.");
            }


            if (_min > numero && numero > _max && numero != _exception)
            {
                return new ValidationResult(_errorMensage ?? $"O numero deve estar entre {_min} e {_max} ou ser {_exception}!");
            }

            return ValidationResult.Success;

        }
    }
}
