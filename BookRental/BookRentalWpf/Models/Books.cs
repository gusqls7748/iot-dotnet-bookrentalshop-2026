using System;
using System.Collections.Generic;
using System.Text;

namespace BookRentalWpf.Models
{
    // 💡 접근 제한자를 public으로 변경하여 WPF 바인딩이나 외부 참조에서 안전하게 만듭니다.
    public class Books
    {
        public int BookIdx { get; set; }        // 번호
        public string BookName { get; set; }     // 도서명
        public string Author { get; set; }       // 저자
        public string DivCode { get; set; }      // 장르코드
        public DateTime? ReleaseDt { get; set; } // 출판일
        public decimal? Price { get; set; }      // 가격
        public string Isbn { get; set; }         // ISBN
    }
}