using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;/*тут тоже*/

namespace LibraryManagement.Data.Entities
{
    public class Author
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        public DateTime BirthDate { get; set; }

        [MaxLength(50)]
        public string Country { get; set; }
        public string FullName => $"{FirstName} {LastName}"; /*если что удали*/

        public virtual ICollection<Book> Books { get; set; }

    }
}