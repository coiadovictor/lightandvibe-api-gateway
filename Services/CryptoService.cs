using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace LightAndVibe.ApiGateway.Services
{
    /// <summary>
    /// Criptografia simétrica autenticada (AES-256-GCM) com chave única compartilhada
    /// entre o app legado (cifra) e o gateway (decifra).
    ///
    /// Formato do envelope (idêntico nos dois lados):
    ///     Base64( nonce[12] || tag[16] || ciphertext )
    ///
    /// A chave vem em Base64 (32 bytes / 256 bits) na config "Integracao:EncryptionKey".
    /// </summary>
    public class CryptoService
    {
        private const int NonceSize = 12; // 96 bits (recomendado para GCM)
        private const int TagSize = 16;   // 128 bits
        private const int KeySize = 32;   // 256 bits

        private readonly byte[] _key;

        public CryptoService(IConfiguration configuration)
        {
            var keyBase64 = configuration["Integracao:EncryptionKey"];
            if (string.IsNullOrWhiteSpace(keyBase64))
                throw new InvalidOperationException("Integracao:EncryptionKey não configurada.");

            try
            {
                _key = Convert.FromBase64String(keyBase64);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException("Integracao:EncryptionKey deve estar em Base64.");
            }

            if (_key.Length != KeySize)
                throw new InvalidOperationException(
                    $"Integracao:EncryptionKey deve ter {KeySize} bytes (256 bits) após decodificar o Base64. Atual: {_key.Length}.");
        }

        public string Encrypt(string plaintext)
        {
            var plainBytes = Encoding.UTF8.GetBytes(plaintext);

            var nonce = new byte[NonceSize];
            RandomNumberGenerator.Fill(nonce);

            var cipher = new byte[plainBytes.Length];
            var tag = new byte[TagSize];

            using var aes = new AesGcm(_key, TagSize);
            aes.Encrypt(nonce, plainBytes, cipher, tag);

            var envelope = new byte[NonceSize + TagSize + cipher.Length];
            Buffer.BlockCopy(nonce, 0, envelope, 0, NonceSize);
            Buffer.BlockCopy(tag, 0, envelope, NonceSize, TagSize);
            Buffer.BlockCopy(cipher, 0, envelope, NonceSize + TagSize, cipher.Length);

            return Convert.ToBase64String(envelope);
        }

        public string Decrypt(string envelopeBase64)
        {
            if (string.IsNullOrWhiteSpace(envelopeBase64))
                throw new ArgumentException("Payload vazio.", nameof(envelopeBase64));

            byte[] envelope;
            try
            {
                envelope = Convert.FromBase64String(envelopeBase64);
            }
            catch (FormatException)
            {
                throw new CryptographicException("Payload não está em Base64 válido.");
            }

            if (envelope.Length < NonceSize + TagSize)
                throw new CryptographicException("Payload menor que o tamanho mínimo (nonce + tag).");

            var nonce = new byte[NonceSize];
            var tag = new byte[TagSize];
            var cipher = new byte[envelope.Length - NonceSize - TagSize];

            Buffer.BlockCopy(envelope, 0, nonce, 0, NonceSize);
            Buffer.BlockCopy(envelope, NonceSize, tag, 0, TagSize);
            Buffer.BlockCopy(envelope, NonceSize + TagSize, cipher, 0, cipher.Length);

            var plainBytes = new byte[cipher.Length];

            using var aes = new AesGcm(_key, TagSize);
            // Lança CryptographicException se a tag não bater (payload adulterado ou chave errada).
            aes.Decrypt(nonce, cipher, tag, plainBytes);

            return Encoding.UTF8.GetString(plainBytes);
        }
    }
}
