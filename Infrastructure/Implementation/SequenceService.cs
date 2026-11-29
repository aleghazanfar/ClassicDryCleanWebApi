using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Implementation
{
    public class SequenceService : ISequenceService
    {
        private readonly AppDbContext _context;

        public SequenceService(AppDbContext context)
        {
            _context = context;
        }

        private static readonly HashSet<string> ValidSequences =
[
   "InvoiceSequence"

];
        public async Task<long> GetNextSequenceValueAsync(string sequenceName)
        {
            if (!ValidSequences.Contains(sequenceName))
                throw new ArgumentException("Invalid sequence.");
            await _context.Database.OpenConnectionAsync();

            try
            {
                await using var command = _context.Database.GetDbConnection().CreateCommand();

                command.CommandText =
                    $"SELECT NEXT VALUE FOR dbo.{sequenceName}";

                var result = await command.ExecuteScalarAsync();

                return Convert.ToInt64(result);
            }
            finally
            {
                await _context.Database.CloseConnectionAsync();
            }
        }
    }
}

