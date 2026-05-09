using CreatingCenterApp.Models; 
using Microsoft.EntityFrameworkCore; 

namespace CreatingCenterApp.Data 
{
	public class CenterDbContext : DbContext
	{
		public CenterDbContext(DbContextOptions<CenterDbContext> options)
			: base(options) 
		{ 
		}

		public DbSet<Club> Clubs { get; set; }
		public DbSet<Member> Members { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{

			modelBuilder.Entity<Club>()
				.HasIndex(c => c.Name)
				.IsUnique();

			modelBuilder.Entity<Member>()
				.HasOne(m => m.Club)
				.WithMany(c => c.Members)
				.HasForeignKey(m => m.ClubId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<Club>().HasData(
				new Club { Id = 1, Name = "Батик", Description = "Рисование на шёлке, создание авторских шёлковых элементов одежды", Schedule = "Понедельник 18:00" }, 
				new Club { Id = 2, Name = "Свечеварение", Description = "Создание свечей из соевого воска", Schedule = "Среда 19:00" },
				new Club { Id = 3, Name = "Витраж", Description = "Рисование на стекле, превращение однотонной посуды в индивидуальную и неповторимую", Schedule = "Пятница 17:00" } 
			); 

			modelBuilder.Entity<Member>().HasData( 
				new Member { Id = 1, Name = "Евдокия", Email = "evdesha@email.ru", Phone = "+79153969971", ClubId = 1 },
				new Member { Id = 2, Name = "Ксения", Email = "ksyuta@email.ru", Phone = "+79778855246", ClubId = 2 },
				new Member { Id = 3, Name = "Иван", Email = "vanya@email.ru", Phone = "+79036193506", ClubId = 3 }
			);
		}
	}
}