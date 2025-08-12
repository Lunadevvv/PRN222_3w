using PantherPeManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PantherPeManagement.BLL.Interface
{
    public interface IPantherService
    {
        PantherAccount Authenticate(string email, string password);
    }
}
