using PantherPeManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PantherPeManagement.DAL.Interface
{
    public interface IPantherRepository
    {
        PantherAccount GetAccountByEmail(string email);
        IQueryable<PantherProfile> GetAllProfiles();
    }
}
