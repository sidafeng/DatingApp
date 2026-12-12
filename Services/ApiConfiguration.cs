using System.Net.Security;
using System.Security.Cryptography;

namespace Dating.Services
{
    public static class ApiConfiguration
    {
        public static HttpClient CreateHttpClient()
        {
            var handler = new HttpClientHandler { AllowAutoRedirect = false };
            string host = "localhost";
#if ANDROID && DEBUG
            host = "10.0.2.2";
#endif
#if DEBUG
            // Trust only this machine's specific localhost development certificate.
            // Release builds use the normal platform certificate validation.
            const string certificateHash = "9B84612836E50F0C6CFD2A10268A438841BDCCD0D1C7FF620F225EABEB36E7C3";
            handler.ServerCertificateCustomValidationCallback = (request, certificate, chain, errors) =>
                errors == SslPolicyErrors.None
                || (request.RequestUri?.Host == host
                    && request.RequestUri.Port == 7289
                    && (errors == SslPolicyErrors.RemoteCertificateChainErrors
                        || (host == "10.0.2.2" && errors == (SslPolicyErrors.RemoteCertificateChainErrors | SslPolicyErrors.RemoteCertificateNameMismatch)))
                    && certificate is not null
                    && DateTime.UtcNow >= certificate.NotBefore.ToUniversalTime()
                    && DateTime.UtcNow <= certificate.NotAfter.ToUniversalTime()
                    && certificate.GetCertHashString(HashAlgorithmName.SHA256) == certificateHash);
#endif
            return new HttpClient(handler)
            {
                BaseAddress = new Uri($"https://{host}:7289/"),
                Timeout = TimeSpan.FromSeconds(30)
            };
        }
    }
}
