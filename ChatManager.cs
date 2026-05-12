using System;
using System.Collections.Generic;
using System.Linq;

namespace SocketServer
{
    public class ChatMessage
    {
        public DateTime Time { get; set; }
        public string Username { get; set; }
        public string Message { get; set; }
    }

    public class ChatRoom
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
        public DateTime LastActivity { get; set; } = DateTime.MinValue;

        public bool IsOnline => (DateTime.Now - LastActivity).TotalMinutes < 3;

        public void AddMessage(string username, string text)
        {
            if (!IsOnline && Messages.Count > 0)
            {
                Messages.Clear();
            }
            
            Messages.Add(new ChatMessage 
            { 
                Time = DateTime.Now, 
                Username = username, 
                Message = text 
            });
            LastActivity = DateTime.Now;
        }

        public void CheckStatus()
        {
            if (!IsOnline && Messages.Count > 0)
            {
                Messages.Clear();
            }
        }
    }

    public class ChatManager
    {
        private static ChatManager _instance;
        private static readonly object _lock = new object();
        private Dictionary<string, ChatRoom> _rooms;

        private ChatManager()
        {
            _rooms = new Dictionary<string, ChatRoom>
            {
                { "1", new ChatRoom { Id = "1", Name = "General Chat" } },
                { "2", new ChatRoom { Id = "2", Name = "Dev Hub" } },
                { "3", new ChatRoom { Id = "3", Name = "Support" } }
            };
        }

        public static ChatManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new ChatManager();
                    }
                    return _instance;
                }
            }
        }

        public List<ChatRoom> GetRooms()
        {
            foreach (var room in _rooms.Values) room.CheckStatus();
            return _rooms.Values.ToList();
        }

        public ChatRoom GetRoom(string id)
        {
            if (_rooms.TryGetValue(id, out var room))
            {
                room.CheckStatus();
                return room;
            }
            return null;
        }
    }
}
