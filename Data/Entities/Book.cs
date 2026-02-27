using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Data.Entities
{
	public class Book
	{
		public int Id { get; set; }

		[Required]
		[MaxLength(200)]
		public string Title { get; set; }

		[Required]
		[MaxLength(20)]
		public string ISBN { get; set; }

		public int PublishYear { get; set; }

		public int QuantityInStock { get; set; }

		public int AuthorId { get; set; }
		public int GenreId { get; set; }

		public virtual Author Author { get; set; }
		public virtual Genre Genre { get; set; }
	}
}