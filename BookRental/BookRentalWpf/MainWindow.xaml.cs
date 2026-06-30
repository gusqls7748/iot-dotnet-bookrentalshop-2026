// 📂 파일 경로: BookRentalWpf/MainWindow.xaml.cs
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Windows;
using System.Windows.Input;
using MahApps.Metro.Controls;
using Newtonsoft.Json;
using BookRentalWpf.Models; // 💡 우리가 방금 만든 Models 폴더의 Book 클래스를 참조합니다!

namespace BookRentalWpf
{
    public partial class MainWindow : MetroWindow
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            SbiStatus.Text = "앱 준비 완료. 조회 버튼을 눌러주세요.";
        }

        // 🔍 [조회] 버튼 클릭 시 도커 API 서버 연동
        private async void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string apiUrl = "http://192.168.0.3:9090/api/books";

            try
            {
                SbiStatus.Text = "데이터 조회 중...";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResult = await response.Content.ReadAsStringAsync();

                        // 💡 Models/Book.cs에 정의한 규격대로 파싱합니다.
                        // MainWindow.xaml.cs 내부의 파싱 로직 참고 예시
                        List<Books> bookList = JsonConvert.DeserializeObject<List<Books>>(jsonResult);

                        DgrBook.ItemsSource = bookList;

                        SbiStatus.Text = $"조회 완료: 총 {bookList.Count}건의 도서 정보가 있습니다.";
                    }
                    else
                    {
                        MessageBox.Show($"서버 응답 오류: {response.StatusCode}", "알림", MessageBoxButton.OK, MessageBoxImage.Warning);
                        SbiStatus.Text = "서버 연결에 실패했습니다.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"도커 API 연결 중 오류 발생:\n{ex.Message}", "연결 에러", MessageBoxButton.OK, MessageBoxImage.Error);
                SbiStatus.Text = "API 서버 접속 에러";
            }
        }

        // ➕ [도서등록] 버튼 클릭 이벤트
        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            // 등록 창 객체 생성 및 부모 소유자 지정
            var createWindow = new BookCreateWindow
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            // 모달(Modal) 형태로 등록 창 표시
            bool? result = createWindow.ShowDialog();

            // 새 도서가 성공적으로 저장되어 닫혔다면 자동으로 목록 다시 조회
            if (result == true)
            {
                BtnSearch_Click(sender, e);
            }
        }

        // 🖱️ 데이터 그리드 행 더블클릭 이벤트
        private void DgrBook_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DgrBook.SelectedItem is Books selectedBook)
            {
                MessageBox.Show($"선택된 도서: {selectedBook.BookName} ({selectedBook.Author})", "도서 상세 정보", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}