using MeuBackend.Data;
using MeuBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace MeuBackend.Services;

public class UserService
{
    private readonly AppDbContext _context;
    private readonly AuthService _authService;

    public UserService(AppDbContext context, AuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User> CreateAsync(User user, string plainPassword)
    {
        var emailExists = await _context.Users.AnyAsync(u => u.Email == user.Email);
        if (emailExists)
            throw new InvalidOperationException("EMAIL_ALREADY_EXISTS");

        user.PasswordHash = _authService.HashPassword(plainPassword);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User?> UpdateAsync(int id, string nome, string email)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;

        var emailExists = await _context.Users.AnyAsync(u => u.Email == email && u.Id != id);
        if (emailExists)
            throw new InvalidOperationException("EMAIL_ALREADY_EXISTS");

        user.Nome = nome;
        user.Email = email;
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
}