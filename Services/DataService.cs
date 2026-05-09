using CreatingCenterApp.Data;
using CreatingCenterApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CreatingCenterApp.Services
{
	public class DataService : IDataService
	{
		private readonly CenterDbContext _context; 

		public DataService(CenterDbContext context)
		{
			_context = context;
		}

		public async Task<List<Club>> GetAllClubsAsync()
		{
			return await _context.Clubs.ToListAsync();
		}

        public async Task<List<Member>> GetAllMembersAsync()
        {
            return await _context.Members.ToListAsync();
        }

		public string FormatClubInfo(Club club) 
		{
			if (club == null) return " ружок не найден";
			return $"{club.Name} Ч {club.Description} ({club.Schedule})";
		}
	}
}