using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using products_back.Config;
using products_back.DataSimulation;
using products_back.Models;


namespace products_back.Services
{
    public class AuthService
    {
        private readonly ProductDataSimulation _context;
        private readonly JwtHelper _jwtHelper;

        public AuthService(ProductDataSimulation context, JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }
        public string Signup(string username, string password)
        {
            if (_context.Users.Any(u => u.Username == username))
            
                throw new  Exception("Username already exists");
            
            var user = new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword((password)),
                Role = "Admin"
            };
            _context.Users.Add(user);
            _context.SaveChanges();

            return "User created successfully";

        }

        public string Signin(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                throw new Exception("Invalid username or password");



            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
               throw new Exception("Invalid username or password");


            return  _jwtHelper.GenerateToken(user.Username, user.Role);

            
        }

        public User Register(string username, string password)
        {
            if (_context.Users.Any(u => u.Username == username))
                throw new Exception("UserName already exists");

            var user = new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = "Admin"
            };
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;


        }
    }
}
