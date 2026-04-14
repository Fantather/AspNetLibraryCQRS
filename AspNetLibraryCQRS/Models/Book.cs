using System;

namespace AspNetLibraryCQRS.Models
{
    public class Book
    {
        public int Id { get; private set; }
        public Guid ExternalId { get; init; } = Guid.CreateVersion7();
        public string Title { get; private set; } = string.Empty;
        public string Author { get; private set; } = string.Empty;
        public int PublishYear { get; private set; }
        public bool IsLocked { get; private set; }

        public static Book Create(string title, string author, int publishYear)
        {
            return new Book
            {
                Title = title,
                Author = author,
                PublishYear = publishYear
            };
        }

        public void UpdateDetails(string title, string author, int publishYear)
        {
            Title = title;
            Author = author;
            PublishYear = publishYear;
        }

        public void Lock()
        {
            IsLocked = true;
        }

        public void Unlock()
        {
            IsLocked = false;
        }
    }
}