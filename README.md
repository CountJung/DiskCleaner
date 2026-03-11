# DiskCleaner

## English

### 1. Overview

DiskCleaner is a Windows desktop application built with .NET 8 and WPF.
It is designed to scan common removable file locations, present the results in a review-first UI, and allow users to delete only the files they explicitly select.

The project follows a safety-first approach:

- No automatic deletion
- Explicit preview before cleanup
- Protected system paths excluded from scan and cleanup
- Asynchronous operations to keep the UI responsive
- Logging through Serilog for traceability
- OxyPlot-based dashboard charts for scan and cleanup visualization

### 2. Current Goals

The current implementation focuses on four practical goals:

1. Scan common cleanup targets such as temp folders, browser cache, Windows Update cache, and Recycle Bin.
2. Allow adding custom folders from Settings so the scan scope can be extended deliberately.
2. Classify removable files into categories that are easy to review.
3. Let the user manually choose which files to delete.
4. Keep the application stable and readable even when the window is resized.

### 3. Main Features

#### 3.1 Scan Engine

- Scans default cleanup targets asynchronously
- Supports user-selected custom folders from Settings
- Supports cancellation during scan
- Reports current path, processed file count, and total size
- Skips inaccessible files and directories without crashing
- Excludes protected paths from scan

#### 3.2 Result Review

- Displays scanned items in a selectable result list
- Shows file name, category, size, modified time, and full path
- Groups results into category summaries
- Keeps selection explicit and manual

#### 3.3 Cleanup Flow

- Deletes only checked items
- Revalidates protected paths before deletion
- Skips locked or inaccessible files safely
- Shows cleanup summary after execution

#### 3.4 Theme and Settings

- Supports System, Light, and Dark theme modes
- Allows enabling or disabling scan targets from Settings
- Allows adding and removing custom scan folders from Settings
- Allows changing the Large Files threshold from Settings
- Exposes the log directory through the UI
- Allows changing log retention days and max log file size from Settings

#### 3.5 Responsive Layout

- Title bar actions are separated from window controls to avoid hidden system buttons
- Main pages are arranged to stay readable when the window is resized
- Long pages use page-level scrolling instead of hiding important content inside small nested panels when possible
- Scan progress updates are throttled to reduce UI stalls during long-running scans

#### 3.6 Dashboard Visualization

- Uses OxyPlot.Wpf for dashboard chart rendering
- Exposes chart models from the ViewModel and binds them in XAML
- Renders category size summaries as a chart after each scan
- Renders a before/after cleanup comparison chart using baseline, remaining, and reclaimed size
- Keeps the largest-item panel as a text-first inspection surface

### 4. Technology Stack

- .NET 8
- WPF
- WPF-UI 4.2.0
- CommunityToolkit.Mvvm
- OxyPlot.Wpf
- Serilog

### 5. Project Structure

- DiskCleaner/App.xaml: application resources and WPF-UI dictionaries
- DiskCleaner/MainWindow.xaml: main shell window
- DiskCleaner/Views: page-level UI views
- DiskCleaner/ViewModels: shell and page viewmodels
- DiskCleaner/Models: scan, cleanup, theme, and settings models
- DiskCleaner/Services: scan, cleanup, theme, confirmation, and settings services
- DiskCleaner/Utilities: formatting and safety helpers
- TODO-List.md: execution-oriented project checklist
- MasterPlan.md: high-level product and implementation plan

### 6. Application Flow

1. The app starts with logging and theme initialization.
2. The user reviews the dashboard or settings.
3. The user starts a scan.
4. The scan service collects removable file candidates.
5. The results page shows the discovered items.
6. The user checks specific files.
7. The cleanup flow asks for confirmation and deletes only selected items.
8. The app updates the summary and keeps logs for diagnostics.

### 7. Safety Model

DiskCleaner intentionally avoids aggressive cleanup behavior.

- Protected directories are excluded
- Cleanup is never fully automatic
- The user must review and confirm cleanup
- Exceptions are logged and skipped instead of terminating the app

### 8. Current Implementation Status

Implemented:

- Core WPF shell and tab-based page structure
- Dedicated viewmodels for Dashboard, Scan, Results, Cleanup, and Settings
- Scan engine with progress and cancellation
- Custom scan folders managed from Settings and persisted across restarts
- Cleanup engine with confirmation and result summary
- Theme switching
- Scan target enable or disable settings
- Large file threshold setting
- Responsive spacing and top-aligned page layout improvements
- OxyPlot-based category and cleanup comparison charts on the dashboard

Planned next:

- Performance and stability validation for large scans
- Cleanup cancellation hardening
- Admin-only path validation coverage

### 9. Build and Run

Requirements:

- Windows
- .NET 8 SDK

Build:

```powershell
dotnet build .\DiskCleaner.slnx
```

Run:

```powershell
dotnet run --project .\DiskCleaner\DiskCleaner.csproj
```

### 10. Logging

Logs are written under the running application directory:

log

### 11. Notes

- The application requests administrator privileges through the manifest.
- OxyPlot.Wpf is used for dashboard charts because it supports a PlotModel binding structure that fits this MVVM-oriented project.
- The repository now includes copilot-instructions.md to make the View, ViewModel, and Binding preference explicit for future changes.
- The current shell is tab-based and may later move to a richer navigation model.

---

## 한글

### 1. 개요

DiskCleaner는 .NET 8과 WPF로 제작한 Windows 데스크톱 애플리케이션이다.
주요 목적은 정리 가능한 대표 경로를 스캔하고, 결과를 먼저 검토할 수 있는 UI로 보여준 뒤, 사용자가 직접 선택한 파일만 삭제할 수 있게 하는 것이다.

이 프로젝트는 안전 우선 원칙을 따른다.

- 자동 삭제 없음
- 정리 전 명시적 미리보기 제공
- 시스템 보호 경로는 스캔과 삭제에서 제외
- UI 응답성을 유지하기 위한 비동기 처리
- 추적 가능한 로그를 위한 Serilog 사용
- 스캔 및 정리 시각화를 위한 OxyPlot 기반 대시보드 차트 사용

### 2. 현재 목표

현재 구현은 다음 네 가지 실질적인 목표에 집중하고 있다.

1. 임시 폴더, 브라우저 캐시, Windows Update 캐시, 휴지통 같은 대표 정리 대상 경로를 스캔한다.
2. Settings에서 사용자 지정 폴더를 추가해 스캔 대상을 명시적으로 확장한다.
2. 검토하기 쉬운 카테고리로 정리 가능 파일을 분류한다.
3. 사용자가 삭제할 파일을 직접 선택할 수 있게 한다.
4. 창 크기를 조절해도 애플리케이션이 안정적이고 읽기 쉽게 유지되도록 한다.

### 3. 주요 기능

#### 3.1 스캔 엔진

- 기본 정리 대상 경로를 비동기로 스캔
- Settings에서 추가한 사용자 지정 폴더를 함께 스캔
- 스캔 중 취소 지원
- 현재 경로, 처리 파일 수, 전체 크기 보고
- 접근 불가 파일이나 폴더는 앱 크래시 없이 건너뜀
- 보호 경로를 스캔 대상에서 제외

#### 3.2 결과 검토

- 스캔된 항목을 선택 가능한 결과 목록으로 표시
- 파일명, 카테고리, 크기, 수정 시간, 전체 경로 제공
- 카테고리별 요약 표시
- 선택은 항상 명시적이고 수동으로 유지

#### 3.3 정리 흐름

- 체크된 항목만 삭제
- 삭제 전에 보호 경로를 다시 검증
- 잠겨 있거나 접근 불가한 파일은 안전하게 건너뜀
- 실행 후 정리 결과 요약 표시

#### 3.4 테마 및 설정

- System, Light, Dark 테마 지원
- Settings에서 스캔 대상 사용 여부를 켜고 끌 수 있음
- Settings에서 사용자 지정 스캔 폴더 추가 및 제거 가능
- Settings에서 Large Files 기준값 변경 가능
- UI에서 로그 폴더를 열 수 있음

#### 3.5 반응형 레이아웃

- 시스템 버튼이 가려지지 않도록 타이틀바 액션과 창 제어를 분리
- 창 크기 변경 시에도 주요 페이지가 읽기 쉬운 구조 유지
- Settings에서 관리하고 재시작 후에도 유지되는 사용자 지정 스캔 폴더
- 가능하면 작은 내부 패널 안에 중요한 내용을 숨기지 않고, 필요할 때는 페이지 단위 스크롤 사용

#### 3.6 대시보드 시각화

- 대시보드 차트 렌더링에 OxyPlot.Wpf 사용
- ViewModel에서 차트 모델을 노출하고 XAML 바인딩으로 연결
- 스캔 후 카테고리별 용량 요약을 차트로 표시
- 기준 스캔 용량, 현재 남은 용량, 회수 용량을 비교하는 정리 전후 차트 표시
- Largest Items 패널은 정확한 파일 검토를 위해 텍스트 중심으로 유지
- 대용량 스캔 대상 성능 및 안정성 검증
- 정리 취소 루틴 보강
- 관리자 권한 경로 검증 보강
- WPF
- WPF-UI 4.2.0
- CommunityToolkit.Mvvm
- OxyPlot.Wpf
- Serilog

### 5. 프로젝트 구조

- DiskCleaner/App.xaml: 애플리케이션 리소스와 WPF-UI 사전
- DiskCleaner/MainWindow.xaml: 메인 셸 창
- DiskCleaner/Views: 페이지 단위 UI 뷰
- DiskCleaner/ViewModels: 셸 및 페이지 ViewModel
- DiskCleaner/Models: 스캔, 정리, 테마, 설정 모델
- DiskCleaner/Services: 스캔, 정리, 테마, 확인, 설정 서비스
- DiskCleaner/Utilities: 포맷팅과 안전성 보조 유틸리티
- TODO-List.md: 실행 중심 체크리스트
- MasterPlan.md: 상위 수준 제품 및 구현 계획

### 6. 애플리케이션 흐름

1. 앱이 시작되면 로깅과 테마를 초기화한다.
2. 사용자는 대시보드나 설정을 확인한다.
3. 사용자가 스캔을 시작한다.
4. 스캔 서비스가 정리 가능 후보 파일을 수집한다.
5. 결과 페이지가 발견된 항목을 표시한다.
6. 사용자가 특정 파일을 체크한다.
7. 정리 흐름이 확인을 요청한 뒤 선택된 파일만 삭제한다.
8. 앱은 요약 정보를 갱신하고 진단용 로그를 유지한다.

### 7. 안전 모델

DiskCleaner는 공격적인 정리 동작을 의도적으로 피한다.

- 보호 디렉터리는 제외한다.
- 정리는 완전 자동으로 동작하지 않는다.
- 사용자가 직접 검토하고 확인해야 한다.
- 예외는 앱 종료 대신 로그로 남기고 건너뛴다.

### 8. 현재 구현 상태

구현 완료:

- 기본 WPF 셸과 탭 기반 페이지 구조
- Dashboard, Scan, Results, Cleanup, Settings 전용 ViewModel
- 진행률 및 취소를 포함한 스캔 엔진
- 확인 절차와 결과 요약을 포함한 정리 엔진
- 테마 전환
- 스캔 대상 활성화/비활성화 설정
- Large File 기준값 설정
- 반응형 간격 및 상단 정렬 기반 레이아웃 개선
- OxyPlot 기반 카테고리/정리 비교 차트

다음 예정:

- 설정 영구 저장
- 더 풍부한 네비게이션 셸
- 대용량 항목 분석 보강
- 성능 및 안정성 추가 보강

### 9. 빌드 및 실행

요구 사항:

- Windows
- .NET 8 SDK

빌드:

```powershell
dotnet build .\DiskCleaner.slnx
```

실행:

```powershell
dotnet run --project .\DiskCleaner\DiskCleaner.csproj
```

### 10. 로깅

로그는 현재 프로그램 실행 경로 아래의 다음 폴더에 저장된다.

log

### 11. 참고 사항

- 애플리케이션은 manifest를 통해 관리자 권한을 요청한다.
- 이 프로젝트에서는 MVVM 바인딩 구조에 맞는 OxyPlot.Wpf를 대시보드 차트에 사용한다.
- 저장소에는 View, ViewModel, Binding 선호를 명시한 copilot-instructions.md가 포함되어 있다.
- 현재 셸은 탭 기반이며, 추후 더 풍부한 네비게이션 모델로 전환될 수 있다.
