// 📂 파일 경로: Models/Books.cs
using System;
using System.ComponentModel.DataAnnotations; // 💡 [Key] 어트리뷰트를 쓰기 위해 반드시 필요합니다!
using System.ComponentModel.DataAnnotations.Schema;

namespace BookRentalApi.Models
{
    [Table("books")] // MySQL의 실제 테이블 이름 매핑
    public class Books
    {
        [Key] // 💡 EF Core에게 이 프로퍼티가 테이블의 Primary Key(기본키)임을 명시합니다!
        [Column("book_idx")] // MySQL 실제 컬럼명 매핑
        public int BookIdx { get; set; }

        [Column("author")] //
        public string Author { get; set; } = string.Empty;

        [Column("div_code")] //
        public string DivCode { get; set; } = string.Empty;

        [Column("book_name")] //
        public string BookName { get; set; } = string.Empty;

        [Column("release_dt")] //
        public DateTime? ReleaseDt { get; set; }

        [Column("isbn")] //
        public string? Isbn { get; set; }

        [Column("price")] //
        public decimal? Price { get; set; }
    }
}