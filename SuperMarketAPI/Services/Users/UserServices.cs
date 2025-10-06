using SuperMarketAPI.Models;
using AutoMapper;
using SuperMarketAPI.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Net.WebSockets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;

namespace SuperMarketAPI.Services.Users

{
    public class UserServices : IUserServices
    {
        private readonly SupermarketContext _db;
        private readonly IMapper _mapper;

        public UserServices(SupermarketContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<int> DeleteUser(int userId)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null)
                return -1;

            _db.Users.Remove(user);

            return await _db.SaveChangesAsync();
        }

        public async Task<UserResponse> GetUser(int userId)
        {
            var user = await _db.Users.FindAsync(userId);
            var userResponse = _mapper.Map<User, UserResponse>(user);

            return userResponse;
        }

        public async Task<List<UserResponse>> GetUsers()
        {
            var users = await _db.Users.ToListAsync();
            var userList = _mapper.Map<List<User>, List<UserResponse>>(users);

            return userList;
        }


        public async Task<int> PostUser(UserRequest user)
        {
            var entity = _mapper.Map<UserRequest, User>(user); 

            await _db.AddAsync(entity);
            return await _db.SaveChangesAsync();
        }

        public async Task<int> PutUser(int userId, UserRequest user)
        {
            var entity = await _db.Users.FindAsync(userId);
            if (entity == null)
                return -1;

            entity.UserName = user.UserName;
            entity.UserPassword = user.UserPassword;
            entity.UserRole = user.UserRole;

            _db.Users.Update(entity);
            return await _db.SaveChangesAsync();
        }
    }
}
