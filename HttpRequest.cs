using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

namespace SocketServer
{
    public class HttpRequest
    {
        public string Method { get; set; }
        public string Path { get; set; }
        public string HttpVersion { get; set; }
        public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
        public string Body { get; set; }
        public Dictionary<string, string> Cookies { get; set; } = new Dictionary<string, string>();
        public Dictionary<string, string> FormData { get; set; } = new Dictionary<string, string>();

        public static HttpRequest Parse(string rawData)
        {
            var request = new HttpRequest();
            var lines = rawData.Split(new[] { "\r\n" }, StringSplitOptions.None);

            if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0])) return null;

            // Parse Request Line
            var requestLine = lines[0].Split(' ');
            if (requestLine.Length < 3) return null;

            request.Method = requestLine[0];
            request.Path = requestLine[1];
            request.HttpVersion = requestLine[2];

            int i = 1;
            while (i < lines.Length && !string.IsNullOrWhiteSpace(lines[i]))
            {
                var headerParts = lines[i].Split(new[] { ": " }, 2, StringSplitOptions.None);
                if (headerParts.Length == 2)
                {
                    request.Headers[headerParts[0]] = headerParts[1];
                    if (headerParts[0].Equals("Cookie", StringComparison.OrdinalIgnoreCase))
                    {
                        ParseCookies(request, headerParts[1]);
                    }
                }
                i++;
            }

            // Body starts after an empty line
            if (i < lines.Length - 1)
            {
                var bodyBuilder = new StringBuilder();
                for (int j = i + 1; j < lines.Length; j++)
                {
                    bodyBuilder.Append(lines[j]);
                    if (j < lines.Length - 1) bodyBuilder.Append("\r\n");
                }
                request.Body = bodyBuilder.ToString().TrimEnd();

                if (request.Method == "POST" && request.Headers.ContainsKey("Content-Type") && 
                    request.Headers["Content-Type"].Contains("application/x-www-form-urlencoded"))
                {
                    ParseFormData(request, request.Body);
                }
            }

            return request;
        }

        private static void ParseCookies(HttpRequest request, string cookieHeader)
        {
            var pairs = cookieHeader.Split(';');
            foreach (var pair in pairs)
            {
                var kv = pair.Trim().Split('=');
                if (kv.Length == 2)
                {
                    request.Cookies[kv[0]] = kv[1];
                }
            }
        }

        private static void ParseFormData(HttpRequest request, string body)
        {
            var pairs = body.Split('&');
            foreach (var pair in pairs)
            {
                var kv = pair.Split('=');
                if (kv.Length == 2)
                {
                    request.FormData[Uri.UnescapeDataString(kv[0])] = Uri.UnescapeDataString(kv[1]);
                }
            }
        }
    }
}
