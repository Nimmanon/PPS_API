using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WH.Models;

namespace WH.API.Services
{
    public class AuthService
    {
        private readonly string secure = "cGl1cjNndjdnOnVwMzc=";

        public string GetSecure()
        {
            return secure;
        }

        public void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }

        public bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512(passwordSalt))
            {
                var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return computedHash.SequenceEqual(passwordHash);
            }
        }

        public byte[] CreateTokenHash(string token, out byte[] tokenHash)
        {
            using (var hmac = new HMACSHA512())
            {
                tokenHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(token));
            }

            return tokenHash;
        }

        public string CreateToken(User user, DateTime exp)
        {
            try
            {
                //List<Claim> claims = new List<Claim>
                //{
                //    new Claim("id", user.Id.ToString())
                //};
                //byte[] keyForHmacSha256 = new byte[64];
                //var randomGen = RandomNumberGenerator.Create();
                //randomGen.GetBytes(keyForHmacSha256);
                //var key = new SymmetricSecurityKey(keyForHmacSha256);

                //var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

                //var token = new JwtSecurityToken(
                //        claims: claims,
                //        expires: exp,
                //        signingCredentials: creds
                //    );

                //var jwt = new JwtSecurityTokenHandler().WriteToken(token);

                //return jwt;

                // สร้างกุญแจขนาด 256 บิต (32 ไบต์)
                var key = new SymmetricSecurityKey(new byte[64]);

                // ใช้ HMAC-SHA256 ในการเซ็น
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim("id", user.Id.ToString())
                        //new Claim(ClaimTypes.Name, "id")
                    }),
                    Expires = exp,
                    SigningCredentials = credentials
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);

                return tokenHandler.WriteToken(token);
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }

        }

        public string GenerateJwtToken(int user, DateTime exp)
        {
            try
            {
                //// generate token that is valid for 1 day
                //var tokenHandler = new JwtSecurityTokenHandler();
                //var key = Encoding.ASCII.GetBytes(secure);
                //var tokenDescriptor = new SecurityTokenDescriptor
                //{
                //    Subject = new ClaimsIdentity(new[] { new Claim("id", user.ToString()) }),
                //    Expires = exp,
                //    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                //};
                //var token = tokenHandler.CreateToken(tokenDescriptor);
                //return tokenHandler.WriteToken(token);

                // สร้างกุญแจขนาด 256 บิต (32 ไบต์)
                var key = new SymmetricSecurityKey(new byte[64]);

                // ใช้ HMAC-SHA256 ในการเซ็น
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[] { new Claim("id", user.ToString()) }),
                    Expires = exp,
                    SigningCredentials = credentials
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);

                return tokenHandler.WriteToken(token);
            }
            catch
            {
                return null!;
            }
        }

        public string Decode(string password)
        {
            var passwordEncodedBytes = Convert.FromBase64String(password);
            return Encoding.UTF8.GetString(passwordEncodedBytes);
        }

        public string Encode(string password)
        {
            var passwordEncode = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(passwordEncode);
        }

        public string GenerateRefCode()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            var random = new Random();
            var randomString = new string(Enumerable.Repeat(chars, 6)
                                                    .Select(s => s[random.Next(s.Length)]).ToArray());
            return randomString;
        }
    }
}
