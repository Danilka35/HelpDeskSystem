using HelpDesk.Core;
using HelpDesk.Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Data
{
    // справочники сотрулниов и оборудования для выпадающих списков
    public class EfLookupRepository : ILookupRepository
    {
        private readonly HelpDeskDbContext _context;

        public EfLookupRepository(HelpDeskDbContext context)
        {
            _context = context;
        }

        public List<LookupItem> GetEmployees()
        {
            return _context.Employees
                .AsNoTracking()
                .Include(e => e.IdJobTitleNavigation)
                .Where(e => !e.IsDeleted)
                .OrderBy(e => e.Surname)
                .Select(e => new LookupItem
                {
                    Id = e.Id,
                    Name = $"{e.Surname} {e.Name} {e.Patronymic}".Trim() +
                           (e.IdJobTitleNavigation != null ? $" — {e.IdJobTitleNavigation.Name}" : "")
                })
                .ToList();
        }

        public List<LookupItem> GetEquipment()
        {
            return _context.Equipment
                .AsNoTracking()
                .Include(eq => eq.IdSubdivisionNavigation)
                .Where(eq => eq.IsDeleted != true)
                .OrderBy(eq => eq.Name)
                .Select(eq => new LookupItem
                {
                    Id = eq.Id,
                    Name = $"{eq.Name} [{eq.InventoryNumber}]" +
                           (eq.IdSubdivisionNavigation != null ? $" ({eq.IdSubdivisionNavigation.Name})" : "")
                })
                .ToList();
        }
    }
}
