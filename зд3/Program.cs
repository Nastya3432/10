using System;
using System.Collections.Generic;
namespace ObserverExample
{
    public interface IChatUser
    {
        void Update(string message);
        string Name { get; }
    }
    public class ChatRoom
    {
        private readonly List<IChatUser> _users = new List<IChatUser>();
        public void Attach(IChatUser user)
        {
            _users.Add(user);
            Console.WriteLine($"[Система] {user.Name} вошел в чат.");
        }
        public void Detach(IChatUser user)
        {
            _users.Remove(user);
            Console.WriteLine($"[Система] {user.Name} покинул чат.");
        }
        public void SendMessage(string message)
        {
            Console.WriteLine($"\n--- Новое сообщение в чате: \"{message}\" ---");
            foreach (var user in _users)
            {
                user.Update(message);
            }
        }
    }
    public class User : IChatUser
    {
        public string Name { get; private set; }
        public User(string name)
        {
            Name = name;
        }
        public void Update(string message)
        {
            Console.WriteLine($"Уведомление для {Name}: получено сообщение -> {message}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            ChatRoom chatRoom = new ChatRoom();
            User user1 = new User("Алексей");
            User user2 = new User("Мария");
            User user3 = new User("Иван");
            chatRoom.Attach(user1);
            chatRoom.Attach(user2);
            chatRoom.Attach(user3);
            chatRoom.SendMessage("Всем привет!");
            chatRoom.Detach(user2);
            chatRoom.SendMessage("Завтра собрание в 10:00.");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
