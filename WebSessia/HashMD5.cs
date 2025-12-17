using System.Security.Cryptography;
using System.Text;

namespace VendingAPI.Servieces; 
public static class HashMD5
{ 
    public static string GetHashPassword(string password) 
    {
        var md5 = MD5.Create();
        var hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(password));
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < hashBytes.Length; i++)
            sb.Append(hashBytes[i].ToString("X2"));
        return sb.ToString();
    }
}
