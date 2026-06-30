// 📂 파일 경로: BookRentalWpf/BookCreateWindow.xaml.cs
using BookRentalWpf.Models;
using MahApps.Metro.Controls;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace BookRentalWpf
{
    public partial class BookCreateWindow : MetroWindow
    {
        public BookCreateWindow()
        {
            InitializeComponent();
            DtpReleaseDt.SelectedDate = DateTime.Now; // 출판일 기본값을 오늘 날짜로 세팅
        }

        // 💾 [저장] 버튼 클릭 이벤트
        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            //---------------------------------------------------------
            // 1. 필수 입력값 검증 (덜 입력하면 경고 띄우기)
            //---------------------------------------------------------

            // 1) 도서명 검사
            if (string.IsNullOrWhiteSpace(TxtBookName.Text))
            {
                MessageBox.Show("도서명을 입력해 주세요.", "입력 누락", MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtBookName.Focus();
                return;
            }

            // 2) 저자 검사
            if (string.IsNullOrWhiteSpace(TxtAuthor.Text))
            {
                MessageBox.Show("저자를 입력해 주세요.", "입력 누락", MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtAuthor.Focus();
                return;
            }

            // 3) 출판일 검사 (날짜가 선택되지 않은 경우)
            if (DtpReleaseDt.SelectedDate == null)
            {
                MessageBox.Show("출판일을 입력해 주세요.", "입력 누락", MessageBoxButton.OK, MessageBoxImage.Warning);
                DtpReleaseDt.Focus();
                return;
            }

            // 4) ISBN 검사 (비어있거나, 13자리가 아니거나, 숫자가 아닌 경우)
            if (string.IsNullOrWhiteSpace(TxtIsbn.Text))
            {
                MessageBox.Show("ISBN을 입력해 주세요.", "입력 누락", MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtIsbn.Focus();
                return;
            }
            if (TxtIsbn.Text.Length != 13 || !long.TryParse(TxtIsbn.Text, out _))
            {
                MessageBox.Show("ISBN은 반드시 13자리의 숫자로 입력해야 합니다.", "입력 오류", MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtIsbn.Focus();
                return;
            }

            // 5) 가격 검사 (NumericUpDown에 값이 입력되지 않은 경우)
            if (NudPrice.Value == null)
            {
                MessageBox.Show("가격을 입력해 주세요.", "입력 누락", MessageBoxButton.OK, MessageBoxImage.Warning);
                NudPrice.Focus();
                return;
            }

            //---------------------------------------------------------
            // 2. 장르코드 처리
            //---------------------------------------------------------
            string divCode = "B001";
            string selectedDiv = (CboDivCode.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (!string.IsNullOrEmpty(selectedDiv) && selectedDiv.Length >= 4)
            {
                divCode = selectedDiv.Substring(0, 4);
            }

            //---------------------------------------------------------
            // 3. 전송할 도서 객체 모델 생성
            //---------------------------------------------------------
            var newBook = new Books
            {
                BookName = TxtBookName.Text.Trim(),
                Author = TxtAuthor.Text.Trim(),
                DivCode = divCode,
                ReleaseDt = DtpReleaseDt.SelectedDate,
                Isbn = TxtIsbn.Text.Trim(),
                Price = (decimal?)NudPrice.Value
            };

            //---------------------------------------------------------
            // 4. 백엔드 REST API 서버로 전송 및 완료 알림
            //---------------------------------------------------------
            string apiUrl = "http://192.168.0.3:9090/api/books";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string jsonContent = JsonConvert.SerializeObject(newBook);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(apiUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        // 💡 요청하신 성공 알림 팝업창 출력
                        MessageBox.Show("저장이 완료되었습니다.", "성공", MessageBoxButton.OK, MessageBoxImage.Information);

                        this.DialogResult = true; // 메인화면(MainWindow)에 성공 리턴 넘겨서 목록 새로고침 유도
                        this.Close(); // 등록 창 닫기
                    }
                    else
                    {
                        MessageBox.Show($"도서 저장 실패 (오류 코드: {response.StatusCode})", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"API 서버와 통신 중 예외가 발생했습니다:\n{ex.Message}", "에러", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ❌ [취소] 버튼 클릭 이벤트
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}