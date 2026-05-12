using System;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace SocketServer
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var server = new HttpServer(8080, HandleRequest);
            await server.StartAsync();
        }

        static HttpResponse HandleRequest(HttpRequest request)
        {
            string username = request.Cookies.ContainsKey("token") ? request.Cookies["token"] : null;

            // GET /
            if (request.Method == "GET" && request.Path == "/")
            {
                var builder = new PageBuilder()
                    .SetTitle("Student Dashboard")
                    .SetUser(username)
                    .AddContent("<h1>Student Information</h1>")
                    .AddContent("<div style='margin-bottom: 2rem;'>")
                    .AddContent("<p><strong>ID:</strong> 21110287</p>")
                    .AddContent("<p><strong>Full Name:</strong> Le Thanh Nhan</p>")
                    .AddContent("<p><strong>PC Number:</strong> PC-042</p>")
                    .AddContent("</div>");

                if (username == null)
                {
                    builder.AddContent("<a href='/login'><button>Login to Chat</button></a>");
                }
                else
                {
                    builder.AddContent("<a href='/chat'><button>Go to Chat Rooms</button></a>");
                }

                return HttpResponse.Html(builder.Build());
            }

            // GET /login
            if (request.Method == "GET" && request.Path == "/login")
            {
                var builder = new PageBuilder()
                    .SetTitle("Login")
                    .AddContent("<h1>Login</h1>")
                    .AddContent("<form method='POST' action='/login'>")
                    .AddContent("<label>Username</label><input type='text' name='username' required>")
                    .AddContent("<label>Password</label><input type='password' name='password' required>")
                    .AddContent("<button type='submit'>Sign In</button>")
                    .AddContent("</form>");

                return HttpResponse.Html(builder.Build());
            }

            // POST /login
            if (request.Method == "POST" && request.Path == "/login")
            {
                string u = request.FormData.GetValueOrDefault("username");
                string p = request.FormData.GetValueOrDefault("password");

                if (UserRepository.Instance.Validate(u, p))
                {
                    var res = HttpResponse.Redirect("/chat");
                    res.CookiesToSet.Add($"token={u}");
                    return res;
                }
                else
                {
                    var builder = new PageBuilder()
                        .SetTitle("Login Failed")
                        .AddContent("<div class='alert'>Login failed. Invalid username or password.</div>")
                        .AddContent("<a href='/login'><button>Try Again</button></a>");
                    return HttpResponse.Html(builder.Build());
                }
            }

            // GET /chat
            if (request.Method == "GET" && request.Path == "/chat")
            {
                if (username == null) return HttpResponse.Redirect("/login");

                var rooms = ChatManager.Instance.GetRooms();
                var builder = new PageBuilder()
                    .SetTitle("Chat Rooms")
                    .SetUser(username)
                    .AddContent("<h1>Available Rooms</h1>");

                foreach (var room in rooms)
                {
                    string statusBadge = room.IsOnline 
                        ? "<span class='badge badge-online'>Online</span>" 
                        : "<span class='badge badge-offline'>Offline</span>";
                    
                    builder.AddContent($@"
                        <div style='display: flex; justify-content: space-between; align-items: center; padding: 1.25rem 1rem; border-bottom: 1px solid var(--border);'>
                            <div>
                                <span style='font-weight: 600; font-size: 1.1rem;'>{room.Name}</span>
                                {statusBadge}
                            </div>
                            <a href='/chat/{room.Id}'><button style='padding: 0.5rem 1rem;'>Join</button></a>
                        </div>");
                }

                return HttpResponse.Html(builder.Build());
            }

            // GET /chat/:id
            if (request.Method == "GET" && request.Path.StartsWith("/chat/"))
            {
                if (username == null) return HttpResponse.Redirect("/login");

                string roomId = request.Path.Substring(6);
                var room = ChatManager.Instance.GetRoom(roomId);

                if (room == null) return HttpResponse.Html("Room not found", 404);

                var builder = new PageBuilder()
                    .SetTitle(room.Name)
                    .SetUser(username)
                    .AddContent($"<h1>{room.Name}</h1>")
                    .AddContent("<a href='/chat' style='color: var(--accent); text-decoration: none; margin-bottom: 1rem; display: inline-block;'>&larr; Back to Rooms</a>")
                    .AddContent("<div class='message-list'>");

                if (room.Messages.Count == 0)
                {
                    builder.AddContent("<p style='color: var(--text-dim); text-align: center;'>No messages yet. Be the first to speak!</p>");
                }
                else
                {
                    foreach (var msg in room.Messages)
                    {
                        builder.AddContent($@"
                            <div class='message-item'>
                                <div class='message-meta'>
                                    <span style='color: var(--accent); font-weight: 600;'>{msg.Username}</span>
                                    <span>{msg.Time:HH:mm:ss}</span>
                                </div>
                                <div>{msg.Message}</div>
                            </div>");
                    }
                }

                builder.AddContent("</div>")
                       .AddContent($@"
                        <form method='POST' action='/chat/{roomId}' style='margin-top: 2rem;'>
                            <textarea name='message' placeholder='Type your message...' required style='height: 80px;'></textarea>
                            <button type='submit'>Send Message</button>
                        </form>");

                return HttpResponse.Html(builder.Build());
            }

            // POST /chat/:id
            if (request.Method == "POST" && request.Path.StartsWith("/chat/"))
            {
                if (username == null) return HttpResponse.Redirect("/login");

                string roomId = request.Path.Substring(6);
                var room = ChatManager.Instance.GetRoom(roomId);
                string message = request.FormData.GetValueOrDefault("message");

                if (room != null && !string.IsNullOrWhiteSpace(message))
                {
                    room.AddMessage(username, message);
                    return HttpResponse.Redirect($"/chat/{roomId}");
                }
            }

            return HttpResponse.Html("<h1>404 Not Found</h1>", 404);
        }
    }
}
