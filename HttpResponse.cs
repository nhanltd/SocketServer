using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

namespace SocketServer
{
    public class HttpResponse
    {
        public int StatusCode { get; set; } = 200;
        public string ContentType { get; set; } = "text/html";
        public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
        public string Content { get; set; } = "";
        public List<string> CookiesToSet { get; set; } = new List<string>();

        public byte[] GetBytes()
        {
            var sb = new StringBuilder();
            sb.Append($"HTTP/1.1 {StatusCode} {GetStatusText(StatusCode)}\r\n");
            sb.Append($"Content-Type: {ContentType}\r\n");
            sb.Append($"Content-Length: {Encoding.UTF8.GetByteCount(Content)}\r\n");

            foreach (var header in Headers)
            {
                sb.Append($"{header.Key}: {header.Value}\r\n");
            }

            foreach (var cookie in CookiesToSet)
            {
                sb.Append($"Set-Cookie: {cookie}; Path=/; HttpOnly\r\n");
            }

            sb.Append("\r\n");
            sb.Append(Content);

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        private string GetStatusText(int code)
        {
            return code switch
            {
                200 => "OK",
                302 => "Found",
                400 => "Bad Request",
                401 => "Unauthorized",
                404 => "Not Found",
                500 => "Internal Server Error",
                _ => "Unknown"
            };
        }

        public static HttpResponse Redirect(string location)
        {
            var res = new HttpResponse { StatusCode = 302 };
            res.Headers["Location"] = location;
            return res;
        }

        public static HttpResponse Html(string html, int status = 200)
        {
            return new HttpResponse { Content = html, StatusCode = status, ContentType = "text/html" };
        }
    }
}
