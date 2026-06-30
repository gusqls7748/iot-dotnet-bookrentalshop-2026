# iot-dotnet-bookrentalshop-2026
2026년 Iot개발 닷넷 개발자 bookrentalshop


1. ![alt text](image.png)

![alt text](image-1.png)

![alt text](image-2.png)


![alt text](image-3.png)

![alt text](image-4.png)

C:\SourceBank\iot-dotnet-bookrentalshop-2026\BookRental\BookRentalApi>docker build -t bookrental-api:1.0 .


C:\SourceBank\iot-dotnet-bookrentalshop-2026\BookRental\BookRentalApi>docker run -d -p 9090:8080 --name bookrental-container bookrental-api:1.0
834cef063294f9f1d4484f6729df810e4b9fa48549962b1d6c6c7579a22bf4e1


C:\SourceBank\iot-dotnet-bookrentalshop-2026\BookRental\BookRentalApi>docker run -d -p 9090:8080 --name bookrental-container bookrental-api:1.0
834cef063294f9f1d4484f6729df810e4b9fa48549962b1d6c6c7579a22bf4e1


![alt text](image-5.png)


![alt text](image-7.png)

- 신규 도서 등록

![alt text](image-8.png)

- 입력 누락

![alt text](image-9.png)

- 저장 완료

![alt text](image-10.png)


C:\Users\User>docker run -d -p 192.168.0.3:9090:8080 --name bookrental-container bookrental-api:1.0
49f072c9571c057700f6e8713621f573ff06881f3ae33a5d0e849bc455a3076a


![alt text](image-11.png)

- dooker

![alt text](image-12.png)

![alt text](image-13.png)

# 📚 도서 대여 관리 시스템 (BookRentalShop)
> **2026년 IoT/임베디드 시스템 및 .NET 개발자 양성 과정 - 통합 프로젝트**
> 
> 본 프로젝트는 REST API 기반의 백엔드 웹 서버와 WPF(Windows Presentation Foundation) 클라이언트 애플리케이션을 연동하고, Docker 컨테이너 가상화 기술을 통해 안정적인 분산 네트워크 환경을 구축한 도서 등록 및 대여 관리 시스템입니다.

---

## 🛠️ 기술 스택 및 아키텍처 (Technology Stack)

### 1. Client UI (클라이언트)
* **Framework**: .NET 8.0 / WPF (Windows Presentation Foundation)
* **UI Library**: MahApps.Metro (모던 스타일 윈도우 UI 구현)
* **Data Interchange**: Newtonsoft.Json (객체-JSON 간 직렬화/역직렬화)
* **Network**: System.Net.Http.HttpClient (비동기 REST API 통신)

### 2. Backend API Server (백엔드)
* **Framework**: .NET 8.0 / ASP.NET Core Web API
* **Database Connect**: Entity Framework Core 또는 MySqlConnector (MySQL 연동)
* **Environment**: Docker Containerization

### 3. Database (데이터베이스)
* **DBMS**: MySQL 8.0.45 (Docker Container 가동)
* **Database Name**: `bookrentalshop`

---

## 🌐 시스템 연동 흐름 및 기술 적용 레벨

[ Client (WPF) ]  ---(HTTP POST / GET : 포트 9090)---> [ Docker Host (Windows) ]
                                                                   │ (포트 포워딩 9090 -> 8080)
                                                                   ▼
                                                       [ Backend Container (ASP.NET Core) ]
                                                                   │
                                                                   │ (MySQL 프로토콜 : 포트 3306)
                                                                   ▼
                                                       [ Database Container (MySQL 8.0) ]

### 1. WPF 클라이언트 비하인드 코드 고도화
* **데이터 모델 통합**: 외부 통신 데이터와 그리드 뷰 바인딩의 정합성을 위해 복수형 규격 모델인 `Books` 클래스를 선언하고 접근 제한자를 `public`으로 설정하여 데이터 바인딩 안정성을 확보했습니다.
* **비즈니스 로직 유효성 검사(Validation) 강화**: 
  * 사용자가 필수 항목(도서명, 저자, 출판일, ISBN, 가격)을 누락하고 저장 버튼을 누를 시, 조건문(`string.IsNullOrWhiteSpace`)을 통해 탐지하여 포커스(`Focus()`)를 강제 이동시키고 안내 팝업을 출력합니다.
  * ISBN 입력 값에 대해 **'13자리 문자열 제한'** 및 **'숫자 형식 유효성(`long.TryParse`)'** 검증 로직을 구현하여 데이터 무결성을 실시간으로 확보했습니다.
* **사용자 경험(UX) 개선**: 백엔드 REST API 서버로부터 성공 응답(`IsSuccessStatusCode`)을 수신하면 즉시 `"저장이 완료되었습니다."` 알림창을 띄우고 창을 닫음과 동시에 부모 창(`MainWindow`)의 데이터그리드를 자동으로 리프레시하도록 설계했습니다.

### 2. 백엔드 API 서버 Docker 가상화 및 배포
* **Multi-Stage 빌드 자동화**: 개발 PC(`C:\SourceBank\...`) 내 소스 코드를 컴파일하고 배포 규격화하기 위해 `Dockerfile`을 작성하고, `dotnet publish` 명령어를 도커 빌드 파이프라인에 이식했습니다.
* **컨테이너 빌드 및 구동**:
  ```bash
  # 백엔드 API 도커 이미지 빌드
  docker build -t bookrental-api:1.0 .

  # 컨테이너 구동 (초기 내부 호스트 바인딩)
  docker run -d -p 9090:8080 --name bookrental-container bookrental-api:1.0