using BookRentalApi.Models; // 우리가 만든 Books, BookRentalDbContext를 쓰기 위해 필요합니다
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BookRentalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // 실제 호출 주소는 'api/books'가 됩니다
    public class BooksController : ControllerBase
    {
        private readonly BookRentalDbContext _context;

        // 의존성 주입(DI): Program.cs에서 등록한 DB 컨텍스트를 받아옵니다
        public BooksController(BookRentalDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/books (전체 도서 목록 조회)
        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            try
            {
                // DB에서 비동기 방식으로 books 테이블의 데이터를 리스트로 긁어옵니다
                var booksList = await _context.Books.ToListAsync();
                return Ok(booksList); // 200 OK 상태코드와 함께 JSON 반환
            }
            catch (Exception ex)
            {
                // DB 연결 실패 등의 에러 대응
                return StatusCode(500, new { message = "데이터베이스 조회 중 오류가 발생했습니다.", error = ex.Message });
            }
        }

        // 2. GET: api/books/{id} (특정 도서 단건 조회)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBook(int id)
        {
            // 찾고자 하는 book_idx(PK)를 기준으로 검색
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound(new { message = $"ID가 {id}인 도서를 찾을 수 없습니다." }); // 404 에러 반환
            }

            return Ok(book);
        }

        // 3. POST: api/books (새로운 도서 등록)
        [HttpPost]
        public async Task<IActionResult> CreateBook([FromBody] Books newBook)
        {
            // 간단한 유효성 검사 (도서명, 저자, 구분코드는 필수)
            if (string.IsNullOrEmpty(newBook.BookName) || string.IsNullOrEmpty(newBook.Author) || string.IsNullOrEmpty(newBook.DivCode))
            {
                return BadRequest(new { message = "도서명, 저자, 구분코드는 필수 입력 항목입니다." });
            }

            try
            {
                _context.Books.Add(newBook);     // EF Core 메모리에 추가
                await _context.SaveChangesAsync(); // 실제 MySQL DB에 Commit(비동기 저장)

                // 201 Created 성공 알림과 함께, 방금 만들어진 도서를 확인할 수 있는 단건 조회 상세 주소를 헤더에 실어 보냅니다
                return CreatedAtAction(nameof(GetBook), new { id = newBook.BookIdx }, newBook);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "도서 등록 중 오류가 발생했습니다.", error = ex.Message });
            }
        }
    }
}