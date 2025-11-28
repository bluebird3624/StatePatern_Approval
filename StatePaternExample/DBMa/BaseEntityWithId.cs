using System.ComponentModel.DataAnnotations;

namespace StatePaternExample.DBMa
{
	public class BaseEntityWithId
	{
		[Key]
		public Guid Id { get; set; }
	}
}
