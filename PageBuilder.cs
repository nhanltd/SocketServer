using System;
using System.Collections.Generic;
using System.Text;

namespace SocketServer
{
    public class PageBuilder
    {
        private string _title = "Web Server";
        private string _header = "";
        private string _content = "";
        private string _scripts = "";
        private string _username = null;

        public PageBuilder SetTitle(string title)
        {
            _title = title;
            return this;
        }

        public PageBuilder SetUser(string username)
        {
            _username = username;
            return this;
        }

        public PageBuilder AddContent(string content)
        {
            _content += content;
            return this;
        }

        public PageBuilder AddHeader(string header)
        {
            _header = header;
            return this;
        }

        public string Build()
        {
            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html lang='en'>");
            sb.Append("<head>");
            sb.Append("<meta charset='UTF-8'>");
            sb.Append("<meta name='viewport' content='width=device-width, initial-scale=1.0'>");
            sb.Append($"<title>{_title}</title>");
            sb.Append("<link href='https://fonts.googleapis.com/css2?family=Inter:wght@300;400;600&family=Outfit:wght@400;700&display=swap' rel='stylesheet'>");
            sb.Append("<style>");
            sb.Append(@"
                :root {
                    --bg: #f8fafc;
                    --card-bg: #ffffff;
                    --accent: #334155;
                    --accent-hover: #1e293b;
                    --text: #0f172a;
                    --text-dim: #64748b;
                    --border: #e2e8f0;
                    --success: #10b981;
                    --error: #ef4444;
                }
                body {
                    font-family: 'Inter', sans-serif;
                    background: var(--bg);
                    color: var(--text);
                    margin: 0;
                    min-height: 100vh;
                    display: flex;
                    flex-direction: column;
                    align-items: center;
                }
                nav {
                    width: 100%;
                    padding: 1.25rem 2rem;
                    display: flex;
                    justify-content: space-between;
                    align-items: center;
                    background: white;
                    border-bottom: 1px solid var(--border);
                    box-sizing: border-box;
                    box-shadow: 0 1px 3px rgba(0,0,0,0.05);
                }
                .logo { font-family: 'Outfit', sans-serif; font-size: 1.5rem; font-weight: 700; color: var(--accent); }
                .nav-links a { color: var(--text-dim); text-decoration: none; margin-left: 1.5rem; font-weight: 500; transition: color 0.2s; }
                .nav-links a:hover { color: var(--accent); }
                .container {
                    width: 100%;
                    max-width: 800px;
                    padding: 2rem;
                    box-sizing: border-box;
                    margin-top: 2rem;
                }
                .card {
                    background: var(--card-bg);
                    border: 1px solid var(--border);
                    border-radius: 1rem;
                    padding: 2.5rem;
                    box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.05), 0 4px 6px -2px rgba(0, 0, 0, 0.05);
                }
                h1, h2 { font-family: 'Outfit', sans-serif; margin-top: 0; color: var(--accent); }
                input[type='text'], input[type='password'], textarea {
                    width: 100%;
                    padding: 0.75rem 1rem;
                    background: white;
                    border: 1px solid var(--border);
                    border-radius: 0.5rem;
                    color: var(--text);
                    margin-bottom: 1rem;
                    box-sizing: border-box;
                    font-family: inherit;
                }
                input:focus, textarea:focus { outline: none; border-color: var(--accent); ring: 2px solid var(--accent); }
                button {
                    background: var(--accent);
                    color: white;
                    border: none;
                    padding: 0.75rem 1.5rem;
                    border-radius: 0.5rem;
                    font-weight: 600;
                    cursor: pointer;
                    transition: all 0.2s;
                }
                button:hover { background: var(--accent-hover); transform: translateY(-1px); }
                .badge { padding: 0.25rem 0.6rem; border-radius: 9999px; font-size: 0.75rem; font-weight: 600; }
                .badge-online { background: #ecfdf5; color: var(--success); border: 1px solid #d1fae5; }
                .badge-offline { background: #f1f5f9; color: var(--text-dim); border: 1px solid #e2e8f0; }
                .message-list { list-style: none; padding: 0; margin-top: 1.5rem; }
                .message-item { margin-bottom: 1rem; padding: 1.25rem; background: #f8fafc; border: 1px solid var(--border); border-radius: 0.75rem; }
                .message-meta { font-size: 0.875rem; color: var(--text-dim); margin-bottom: 0.5rem; display: flex; justify-content: space-between; }
                .alert { padding: 1rem; border-radius: 0.5rem; margin-bottom: 1rem; background: #fef2f2; color: var(--error); border: 1px solid #fee2e2; }
            ");
            sb.Append("</style></head><body>");

            sb.Append("<nav>");
            sb.Append("<div class='logo'>ADTEK Server</div>");
            sb.Append("<div class='nav-links'>");
            sb.Append("<a href='/'>Home</a>");
            if (_username != null)
            {
                sb.Append("<a href='/chat'>Chat Rooms</a>");
                sb.Append($"<span style='margin-left: 1.5rem; color: var(--text-dim)'>Hi, {_username}</span>");
            }
            else
            {
                sb.Append("<a href='/login'>Login</a>");
            }
            sb.Append("</div></nav>");

            sb.Append("<div class='container'>");
            sb.Append("<div class='card'>");
            sb.Append(_content);
            sb.Append("</div></div>");

            sb.Append(_scripts);
            sb.Append("</body></html>");

            return sb.ToString();
        }
    }
}
