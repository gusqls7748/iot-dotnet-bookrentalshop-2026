using Microsoft.EntityFrameworkCore;

namespace BookRentalApi.Models
{
    public class BookRentalDbContext : DbContext
    {
        // Program.cs에서 설정한 MySQL 접속 정보를 생성자를 통해 받아옵니다.
        public BookRentalDbContext(DbContextOptions<BookRentalDbContext> options) : base(options)
        {
        }

        // Entity Framework Core가 인식할 테이블 목록입니다.
        // C# 코드에서 '_context.Books'를 호출하면 MySQL의 'books' 테이블과 동기화됩니다.
        public DbSet<Books> Books { get; set; }
    }
}