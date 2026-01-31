using DB.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Service.Helpers
{
    public static class TransactionHelper
    {
        public static IDbContextTransaction CreateTransactionScope(this ThaiBevContext _context)
        {
            return _context.Database.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted);
        }
    }
}
