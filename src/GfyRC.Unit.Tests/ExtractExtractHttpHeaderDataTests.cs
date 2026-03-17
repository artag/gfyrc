using System.Text;
using FluentAssertions;
using GfyRC.Application;

namespace GfyRC.Unit.Tests;

/// <summary>
/// Expected HTTP(S) header data.
/// </summary>
/// <param name="Method">HTTP(S) method.</param>
/// <param name="Host">HTTP(S) host.</param>
/// <param name="Port">HTTP(S) port.</param>
public record ExpectedHttpHeaderData(string Method, string Host, int Port);

/// <summary>
/// Tests for <see cref="HttpRequest.Extract(byte[])"/>.
/// </summary>
public class ExtractExtractHttpHeaderDataTests
{
#pragma warning disable CA1812 // Avoid uninstantiated internal classes

    private sealed class ExtractHttpHeaderDataTestCases
        : TheoryData<byte[], ExpectedHttpHeaderData>
    {
        public ExtractHttpHeaderDataTestCases()
        {
            Add(
                Encoding.UTF8.GetBytes(
"""
CONNECT www.google.com:443 HTTP/1.1
Host: www.google.com:443
Proxy-Connection: keep-alive
User-Agent: Mozilla/5.0 (Windows NT 10.0; Win64; x64)
"""),
                new ExpectedHttpHeaderData("CONNECT", "www.google.com", 443));

            Add(
                Encoding.UTF8.GetBytes(
"""
 CONNECT ya.ru:12345  HTTP/1.1
Host: www.google.com:443
Proxy-Connection: keep-alive
User-Agent: Mozilla/5.0 (Windows NT 10.0; Win64; x64)
"""),
                new ExpectedHttpHeaderData("CONNECT", "ya.ru", 12345));

            Add(
                Encoding.UTF8.GetBytes(
"""
 GET http://site.info/bg-header.png HTTP/1.1
Proxy-Connection: keep-alive
Host: site.info
Accept: image/avif,image/webp,image/apng,image/svg+xml q=0.8
Accept-Encoding: gzip, deflate
Accept-Language: ru,en-US;q=0.9,en;q=0.8
"""),
                new ExpectedHttpHeaderData("GET", "site.info", 80));

            Add(
                Encoding.UTF8.GetBytes(
"""
GET https://site.info
Proxy-Connection: keep-alive
 Host:  site.info:443
Accept: image/avif,image/webp,image/apng,image/svg+xml q=0.8
Accept-Encoding: gzip, deflate
Accept-Language: ru,en-US;q=0.9,en;q=0.8
"""),
                new ExpectedHttpHeaderData("GET", "site.info", 443));

            Add(
                Encoding.UTF8.GetBytes(
"""
GET http://fasttracker.org/ HTTP/1.1
Host: fasttracker.org
Proxy-Connection: keep-alive
Upgrade-Insecure-Requests: 1
"""),
                new ExpectedHttpHeaderData("GET", "fasttracker.org", 80));

            Add(
                Encoding.UTF8.GetBytes(
"""
POST http://149.154.167.41:8000/api HTTP/1.1
Connection: Keep-Alive
Accept-Language: ru-RU,en,*
Host: 149.154.167.41:8000
Content-Type: application/x-www-form-urlencoded
Content-Length: 184
"""),
                new ExpectedHttpHeaderData("POST", "149.154.167.41", 8000));

            Add(
                Encoding.UTF8.GetBytes(
"""
 PUT https://site.com HTTP/1.1
Host: site.com
Content-Type: application/x-www-form-urlencoded
Content-Length: 184
Connection: Keep-Alive
"""),
                new ExpectedHttpHeaderData("PUT", "site.com", 80));

            Add(
                Encoding.UTF8.GetBytes(
"""
PUT https://site.com HTTP/1.1
 Host: site.com:8000
Content-Type: application/x-www-form-urlencoded
Content-Length: 184
Connection: Keep-Alive
"""),
                new ExpectedHttpHeaderData("PUT", "site.com", 8000));

            Add(
                Encoding.UTF8.GetBytes(
"""
PUT https://site.com HTTP/1.1
  Content-Type: application/x-www-form-urlencoded
 Host:site.com : 5000
Content-Length: 184
Connection: Keep-Alive
"""),
                new ExpectedHttpHeaderData("PUT", "site.com", 5000));
        }
    }

#pragma warning restore CA1812 // Avoid uninstantiated internal classes

    /// <summary>
    /// Extract HTTP(S) header data from request.
    /// </summary>
    [Theory]
    [ClassData(typeof(ExtractHttpHeaderDataTestCases))]
    public void Extract_http_header_data(byte[] input, ExpectedHttpHeaderData expected)
    {
        input.Should().NotBeNullOrEmpty();
        expected.Should().NotBeNull();

        var actual = HttpRequest.Extract(input);

        actual.Method.Should().Be(expected.Method);
        actual.Host.Should().Be(expected.Host);
        actual.Port.Should().Be(expected.Port);
    }
}
