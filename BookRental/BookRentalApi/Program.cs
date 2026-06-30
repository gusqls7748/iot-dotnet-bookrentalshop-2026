// 📂 파일 경로: Program.cs
using Microsoft.EntityFrameworkCore;
using BookRentalApi.Models; // 💡 DbContext를 인식하기 위해 네임스페이스 추가

namespace BookRentalApi // 프로젝트 이름에 맞게 네임스페이스 설정
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 💡 연결 문자열 이름을 appsettings.json에 적힌 이름과 똑같이 맞춥니다!
            var connString = builder.Configuration.GetConnectionString("TestDbConnection");

            // 콘솔 창에 주소가 잘 찍히는지 눈으로 확인하기 위한 코드
            Console.WriteLine($"[DB 연결 주소 확인]: {connString}");

            // Entity Framework Core MySQL DbContext 서비스 등록
            builder.Services.AddDbContext<BookRentalDbContext>(options =>
                options.UseMySql(connString, ServerVersion.AutoDetect(connString)));

            builder.Services.AddControllers();

            // .NET 10.0의 새로운 OpenAPI 기본 설정 등록
            builder.Services.AddOpenApi();

            // 3. CORS 설정 - 외부 서버(WPF, 웹 앱 등) 접근 허용
            builder.Services.AddCors(option =>
            {
                option.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            var app = builder.Build();

            // HTTP 요청 파이프라인(미들웨어) 설정
            if (app.Environment.IsDevelopment())
            {
                // .NET 10.0 표준 OpenAPI 맵핑
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            // 4. [주의] CORS 미들웨어는 라우팅과 인가 사이에 적절히 위치하거나, Map 이전에 타야 안전합니다.
            app.UseCors("AllowAll");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}