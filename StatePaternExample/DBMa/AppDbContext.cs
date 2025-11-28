using Microsoft.EntityFrameworkCore;

namespace StatePaternExample.DBMa
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
		{
			
		}

	}
}
