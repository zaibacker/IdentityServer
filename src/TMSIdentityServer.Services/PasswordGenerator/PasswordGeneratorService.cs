using System;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using TMSIdentityServer.Shared.Models.Configurations;

namespace TMSIdentityServer.Services.PasswordGenerator
{
    public class PasswordGeneratorService : IPasswordGeneratorService
    {
        private readonly ILogger<PasswordGeneratorService> _logger;
        private readonly PasswordGeneratorConfig _passwordGeneratorConfig;
        private static readonly RNGCryptoServiceProvider RngCryptoService = new RNGCryptoServiceProvider();
        private static readonly char[] Punctuations = "!@#$%^&*()_-+=[{]};:|@.&?".ToCharArray();
        private static readonly char[] StartingChars = { '<', '&' };

        public PasswordGeneratorService(ILogger<PasswordGeneratorService> logger,
            PasswordGeneratorConfig passwordGeneratorConfig)
        {
            _logger = logger;
            _passwordGeneratorConfig = passwordGeneratorConfig;
        }
        
        public ServiceResult<string> GeneratePassword()
        {
            try
            {
                var newPass = Process();

                return ServiceResult<string>.Ok(newPass);
            }
            catch (Exception e)
            {
                _logger.LogError($"GeneratePassword, an error happened [{e.Message}]");
                return ServiceResult<string>.Error(e.Message);
            }
        }

        private string Process()
        {
            if (_passwordGeneratorConfig.PasswordLength < 1 || _passwordGeneratorConfig.PasswordLength > 128)
                throw new ArgumentException("Incorrect password Length");

            if (_passwordGeneratorConfig.NumberOfNonAlphanumericCharacters > _passwordGeneratorConfig.PasswordLength 
                || _passwordGeneratorConfig.NumberOfNonAlphanumericCharacters < 0)
                throw new ArgumentException("numberOfNonAlphanumericCharacters");

            string password;

            do
            {
                var buffer = new byte[_passwordGeneratorConfig.PasswordLength];
                var cBuffer = new char[_passwordGeneratorConfig.PasswordLength];
                var count = 0;

                RngCryptoService.GetBytes(buffer);

                for (var iteration = 0; iteration < _passwordGeneratorConfig.PasswordLength; iteration++)
                {
                    var moduloResult = buffer[iteration] % 87;

                    if (moduloResult < 10)
                        cBuffer[iteration] = (char)('0' + moduloResult);
                    else if (moduloResult < 36)
                        cBuffer[iteration] = (char)('A' + moduloResult - 10);
                    else if (moduloResult < 62)
                        cBuffer[iteration] = (char)('a' + moduloResult - 36);
                    else
                    {
                        cBuffer[iteration] = Punctuations[moduloResult - 62];
                        count++;
                    }
                }

                if (count < _passwordGeneratorConfig.NumberOfNonAlphanumericCharacters)
                {
                    var rand = new Random();

                    for (var i = 0; i < _passwordGeneratorConfig.NumberOfNonAlphanumericCharacters - count; i++)
                    {
                        int randomIndex;

                        do
                        {
                            randomIndex = rand.Next(0, _passwordGeneratorConfig.PasswordLength);
                        }
                        while (!char.IsLetterOrDigit(cBuffer[randomIndex]));

                        cBuffer[randomIndex] = Punctuations[rand.Next(0, Punctuations.Length)];
                    }
                }

                password = new string(cBuffer);
            }
            while (IsDangerousString(password));

            return password;
        }

        private static bool IsCharALetter(char charToCheck)
            => (charToCheck >= 'a' && charToCheck <= 'z') || (charToCheck >= 'A' && charToCheck <= 'Z');

        private static bool IsDangerousString(string passwordToCheck)
        {
            var index = 0;

            while (true)
            {
                var n = passwordToCheck.IndexOfAny(StartingChars, index);

                if (n < 0) 
                    return false;

                if (n == passwordToCheck.Length - 1) 
                    return false;

                if (passwordToCheck[n] == '<')
                {
                    if (IsCharALetter(passwordToCheck[n + 1]) || passwordToCheck[n + 1] == '!' || passwordToCheck[n + 1] == '/' || passwordToCheck[n + 1] == '?')
                        return true;
                }
                else if (passwordToCheck[n] == '&')
                {
                    if (passwordToCheck[n + 1] == '#') 
                        return true;
                }

                index = n + 1;
            }
        }
    }
}
