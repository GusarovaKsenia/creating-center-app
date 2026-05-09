using CreatingCenterApp.Models;

namespace CreatingCenterApp.Services
{
	public interface IDataService
	{
		Task<List<Club>> GetAllClubsAsync();
        Task<List<Member>> GetAllMembersAsync();
	}
}