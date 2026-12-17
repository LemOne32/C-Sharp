using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PasswordAuth
{
    public class StoredUser
    {
        public string Login { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public DateTime PasswordSetTime { get; set; }
    }

    public static class UserStore
    {
        public static readonly TimeSpan PasswordLifetime = TimeSpan.FromMinutes(1);

        private static readonly string StorePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "users.txt");

        public static bool UserExists(string login)
        {
            return FindUser(login) != null;
        }

        public static StoredUser? FindUser(string login)
        {
            foreach (var user in LoadAll())
            {
                if (string.Equals(user.Login, login, StringComparison.Ordinal))
                {
                    return user;
                }
            }
            return null;
        }

        public static void SaveUser(string login, string password)
        {
            var users = LoadAll();
            users.RemoveAll(u => string.Equals(u.Login, login, StringComparison.Ordinal));
            users.Add(new StoredUser
            {
                Login = login,
                PasswordHash = Hash(password),
                PasswordSetTime = DateTime.Now
            });
            SaveAll(users);
        }

        public static bool CheckPassword(StoredUser user, string password)
        {
            return user.PasswordHash == Hash(password);
        }

        public static bool IsPasswordExpired(StoredUser user)
        {
            return DateTime.Now - user.PasswordSetTime > PasswordLifetime;
        }

        public static string Hash(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        private static List<StoredUser> LoadAll()
        {
            var users = new List<StoredUser>();
            if (!File.Exists(StorePath))
            {
                return users;
            }

            foreach (var line in File.ReadAllLines(StorePath))
            {
                var parts = line.Split(';');
                if (parts.Length == 3
                    && DateTime.TryParse(parts[2], out var setTime))
                {
                    users.Add(new StoredUser
                    {
                        Login = parts[0],
                        PasswordHash = parts[1],
                        PasswordSetTime = setTime
                    });
                }
            }
            return users;
        }

        private static void SaveAll(List<StoredUser> users)
        {
            var lines = users
                .Select(u => $"{u.Login};{u.PasswordHash};{u.PasswordSetTime:O}")
                .ToList();
            File.WriteAllLines(StorePath, lines);
        }
    }
}
