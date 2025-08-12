using Microsoft.EntityFrameworkCore;
using PantherPeManagement.DAL.Interface;
using PantherPeManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PantherPeManagement.DAL.Repositories
{
    public class PantherRepository : IPantherRepository
    {
        private readonly PantherDbContext _context;
        public PantherRepository(PantherDbContext context)
        {
            _context = context;
        }
        public PantherAccount GetAccountByEmail(string email)
        {
            return _context.PantherAccounts.FirstOrDefault(a => a.Email == email);
        }
        public IQueryable<PantherProfile> GetAllProfiles()
        {
            return _context.PantherProfiles.Include(p => p.PantherType);
        }
    }
}
