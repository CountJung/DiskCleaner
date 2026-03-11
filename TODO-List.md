# Windows Disk Cleanup Tool TODO List

## 1. 문서 목적

이 문서는 MasterPlan을 실제 개발 작업으로 분해한 실행용 체크리스트다.

진행 원칙:

- 각 단계는 선행 단계의 완료 기준을 만족한 뒤 진행한다.
- 삭제 기능은 항상 미리보기와 사용자 승인 이후에만 동작한다.
- 시스템 보호 경로는 전 단계에서 공통 차단 규칙으로 유지한다.
- 모든 주요 기능은 비동기 처리와 예외 처리를 기본값으로 설계한다.

---

## 2. 프로젝트 단계 요약

| 단계 | 목표 | 핵심 산출물 | 상태 |
| --- | --- | --- | --- |
| Phase 0 | 기본 환경 및 구조 준비 | 솔루션, 프로젝트, 폴더 구조, 패키지 | Completed |
| Phase 1 | 파일 스캔 엔진 구현 | 스캔 서비스, 분류 규칙, 진행률/취소 지원 | Completed |
| Phase 2 | 결과 데이터 모델 정리 | 스캔 결과 모델, 카테고리 모델, 요약 모델 | Completed |
| Phase 3 | WPF UI 결과 표시 | 기본 뷰, ViewModel, 목록/카드 표시 | Completed |
| Phase 4 | 삭제 엔진 구현 | 선택 삭제, 잠금 파일 건너뛰기, 삭제 로그 | Completed |
| Phase 5 | 차트 및 시각화 추가 | OxyPlot 대시보드, 결과 시각화 | Completed |
| Phase 6 | 성능 및 안정성 보강 | 최적화, 예외 보강, 검증 | Pending |

---

## 3. 공통 규칙

### 3.1 안전 규칙

- 다음 경로는 스캔/삭제 예외 규칙으로 보호한다.
  - C:\Windows\System32
  - C:\Program Files
  - C:\Program Files (x86)
- 자동 삭제 기능은 구현하지 않는다.
- 삭제 전 파일 목록, 경로, 용량, 수정일, 카테고리를 반드시 보여준다.
- 관리자 권한이 필요한 경로는 UAC 승격을 전제로 동작하도록 설계한다.

### 3.2 기술 스택

- .NET 8
- WPF
- WPF UI
- CommunityToolkit.Mvvm
- Serilog
- OxyPlot.Wpf

### 3.3 완료 기준 공통 템플릿

각 단계 완료 전 아래 항목을 확인한다.

- 기능 요구사항 충족
- 예외 처리 포함
- UI 블로킹 없음
- 로그 또는 검증 수단 확보
- 다음 단계가 의존 가능한 상태인지 확인

---

## 4. Phase 0. 기본 환경 및 구조 준비

목표:
MasterPlan에 정의된 기술 스택과 폴더 구조를 갖춘 초기 프로젝트를 준비한다.

작업 목록:

- [x] .NET 8 WPF 애플리케이션 생성
- [x] 솔루션 이름 및 프로젝트 이름을 DiskCleaner 기준으로 정리
- [x] 폴더 구조 생성
  - [x] Views
  - [x] ViewModels
  - [x] Models
  - [x] Services
  - [x] Core
  - [x] Utilities
- [x] NuGet 패키지 추가
  - [x] CommunityToolkit.Mvvm
  - [x] Serilog
  - [x] WPF UI 호환 패키지 검증 및 추가
  - [x] OxyPlot.Wpf 호환 버전 검증 및 추가
- [x] app manifest에 requireAdministrator 설정
- [x] 기본 테마 전환 구조 초안 준비
  - [x] Light 모드
  - [x] Dark 모드
  - [x] System 모드
- [x] 앱 시작 시 로깅 초기화 위치 결정

산출물:

- 초기 솔루션 및 프로젝트
- 기본 폴더 구조
- 필수 패키지 참조
- 관리자 권한 manifest

완료 기준:

- [x] 프로젝트가 빌드된다.
- [x] 필수 패키지가 복원된다.
- [x] 관리자 권한 요청 설정이 반영된다.
- [x] 기본 실행 화면이 열린다.

---

## 5. Phase 1. 파일 스캔 엔진 구현

목표:
지정된 주요 경로를 비동기 스캔하고, 삭제 가능 후보를 분류할 수 있어야 한다.

작업 목록:

- [x] 스캔 대상 정의 객체 설계
- [x] 파일 메타데이터 모델 정의
  - [x] 파일명
  - [x] 전체 경로
  - [x] 크기
  - [x] 수정일
  - [x] 카테고리
- [x] 카테고리 분류 규칙 정의
  - [x] Windows Temp Folder
  - [x] User Temp Folder
  - [x] Browser Cache
  - [x] Windows Update Cache
  - [x] Recycle Bin
  - [x] Log Files
  - [x] Large Files > 100MB
- [x] 재귀 디렉터리 스캔 서비스 구현
- [x] 비동기 스캔 Task 기반 설계
- [x] CancellationToken 지원
- [x] 진행률 보고 인터페이스 추가
- [x] 보호 경로 제외 로직 추가
- [x] 접근 거부/잠금 파일 예외 처리
- [x] 브라우저 캐시 경로 수집 방식 확정
- [x] 스캔 대상 on/off 및 Large File 임계값을 설정에서 조정 가능하도록 구조 확장
- [x] 설정값 영구 저장 구조 추가
- [x] Settings에서 사용자 지정 폴더를 추가/제거하고 다음 스캔 대상에 포함하는 기능 추가

권장 구현 단위:

- [x] IScanService 인터페이스 정의
- [x] FileScanService 구현
- [x] ScanTargetProvider 구현
- [x] 파일 분류 로직 구현

완료 기준:

- [x] 대표 대상 경로 스캔이 동작한다.
- [x] UI 스레드를 막지 않는다.
- [x] 취소 요청이 반영된다.
- [x] 보호 경로가 제외된다.
- [x] 스캔 결과가 모델 형태로 반환된다.

---

## 6. Phase 2. 결과 데이터 모델 정리

목표:
UI와 삭제 엔진이 공통으로 사용할 결과 구조를 안정적으로 정의한다.

작업 목록:

- [x] ScanResult 모델 정의
- [x] ScanItem 모델 정의
- [x] CategorySummary 모델 정의
- [x] CleanupSummary 모델 정의
- [x] LargestFolder 또는 LargestItem 모델 정의
- [x] 총 파일 수 및 총 용량 계산 규칙 확정
- [x] 카테고리별 집계 로직 구현
- [x] 선택 상태 필드 설계
- [x] 미리보기용 정렬/필터 속성 고려
- [x] 결과 요약 및 필터링 바인딩 구조 추가

완료 기준:

- [x] UI 바인딩 가능한 형태로 모델이 정리된다.
- [x] 삭제 단계에서 동일 모델을 재사용할 수 있다.
- [x] 집계 값과 원본 목록 간 관계가 명확하다.

---

## 7. Phase 3. WPF UI 결과 표시

목표:
스캔 시작, 진행률 표시, 결과 목록 표시, 선택 기반 미리보기가 가능한 UI를 구축한다.

작업 목록:

- [x] AppShell 또는 메인 네비게이션 구조 설계
- [x] 필수 View 생성
  - [x] DashboardView
  - [x] ScanView
  - [x] ResultsView
  - [x] CleanupView
  - [x] SettingsView
- [x] 각 ViewModel 생성
- [x] CommunityToolkit.Mvvm 기반 ObservableProperty 적용
- [x] RelayCommand 기반 명령 구현
- [x] 창 크기 변경 시 레이아웃이 무너지지 않도록 반응형 간격/스크롤 구조 적용
- [x] 테마 깨짐 없이 기본 WPF 컴포넌트 스타일 정리
- [x] Scan 시작/취소 버튼 구현
- [x] 진행률 바 UI 구현
- [x] 결과 리스트 표시
  - [x] 파일명
  - [x] 전체 경로
  - [x] 크기
  - [x] 수정일
  - [x] 카테고리
- [x] 카테고리별 카드/요약 영역 추가
- [x] 항목 선택 체크박스 구현
- [x] 라이트/다크/시스템 테마 전환 구현

완료 기준:

- [x] 스캔부터 결과 표시까지 UI 흐름이 연결된다.
- [x] 사용자가 삭제 대상을 직접 선택할 수 있다.
- [x] 진행률과 현재 상태가 화면에 반영된다.

---

## 8. Phase 4. 삭제 엔진 구현

목표:
사용자가 선택한 파일만 안전하게 삭제하고, 실패 항목은 건너뛰며 결과를 남긴다.

작업 목록:

- [x] 삭제 요청 모델 정의
- [x] 삭제 대상 검증 로직 구현
- [x] 파일 삭제 서비스 구현
- [x] 빈 디렉터리 정리 여부 정책 결정
- [x] 잠금 파일 감지 및 skip 처리
- [x] 보호 경로 재검증 로직 추가
- [x] 삭제 진행률 표시
- [x] 삭제 성공/실패/건너뜀 결과 집계
- [x] 사용자 확인 다이얼로그 구현
- [x] 삭제 후 결과 화면 반영

권장 구현 단위:

- [x] ICleanupService 인터페이스 정의
- [x] CleanupService 구현
- [x] DeletionResult 모델 정의

완료 기준:

- [x] 선택된 파일만 삭제된다.
- [x] 시스템 보호 경로는 삭제되지 않는다.
- [x] 실패 항목이 앱 크래시 없이 처리된다.
- [x] 삭제 결과가 사용자에게 표시된다.

---

## 9. Phase 5. 차트 및 시각화 추가

목표:
디스크 사용량과 정리 결과를 직관적으로 보여주는 시각화 레이어를 추가한다.

작업 목록:

- [x] OxyPlot.Wpf 패키지 연동 확인
- [x] 카테고리별 용량 차트 구현
- [x] 정리 전/후 비교 차트 구현
- [x] Largest folders 또는 largest items 시각화 구현
- [x] DashboardView에 요약 카드 배치
- [x] 데이터가 없을 때 빈 상태 UI 처리

완료 기준:

- [x] 차트가 실제 스캔 결과와 연결된다.
- [x] 결과 화면 가독성이 향상된다.
- [x] 빈 상태와 예외 상태가 깨지지 않는다.

---

## 10. Phase 6. 성능 및 안정성 보강

목표:
대용량 스캔과 예외 상황에서 안정적으로 동작하도록 마감 품질을 올린다.

작업 목록:

- [ ] 대량 파일 대상 스캔 성능 점검
- [ ] 불필요한 파일 시스템 접근 최소화
- [ ] 병렬 처리 적용 가능 구간 검토
- [x] UI 업데이트 빈도 조절
- [x] 대량 결과 UI 반영 시 배치 처리 및 DataGrid 가상화 적용
- [x] 로그 상세도 조정
- [x] 예외 메시지 사용자 친화적으로 정리
- [ ] 취소 시 정리 루틴 보강
- [ ] 관리자 권한 경로 접근 검증
- [ ] 스캔 1TB 메타데이터 목표 달성 가능성 측정

완료 기준:

- [ ] 주요 스캔 시나리오에서 응답성이 유지된다.
- [ ] 취소/실패/잠금 파일 시나리오가 안정적이다.
- [ ] 로그로 문제 추적이 가능하다.

---

## 11. 로깅 체크리스트

- [x] Serilog 초기화
- [x] 로그 저장 경로를 실행 경로 하위 /log 로 설정
- [x] 로그 보관 일수 설정 추가
- [x] 로그 최대 용량 설정 추가
- [x] scan start 로그 기록
- [x] scan results 로그 기록
- [x] deletion results 로그 기록
- [x] errors 로그 기록
- [x] 파일 롤링 정책 결정

---

## 12. 즉시 실행 순서

현재 기준으로 바로 시작해야 할 순서:

1. Phase 6의 성능/안정성 검증
2. 취소 정리 루틴 및 관리자 경로 검증 보강
3. 관리자 경로 및 대용량 스캔 실측 보강

참고 메모:

- LiveChartsCore.SkiaSharpView.WPF 2.0.0-rc6.1는 현재 net8 WPF 프로젝트에서 .NET Framework 자산으로 폴백되며 XAML 컴파일 오류가 발생해 제외했다.
- ScottPlot.WPF는 동작 가능했지만 code-behind 중심 렌더링과 전이 의존성 경고가 남아 채택하지 않았다.
- OxyPlot.Wpf 2.2.0는 PlotModel 바인딩 구조로 대시보드 차트를 구성할 수 있어 채택했다.
- 저장소 루트에 copilot-instructions.md를 추가해 View, ViewModel, Binding 선호와 code-behind 최소화 원칙을 명시했다.

---

## 13. 현재 작업 상태

- [x] MasterPlan 분석 완료
- [x] 개발 단계별 TODO 분해 완료
- [x] Phase 0 시작
- [x] Phase 0 완료
- [x] Phase 1 완료
- [x] Phase 1 시작
- [x] Phase 2 완료
- [x] Phase 2 시작
- [x] Phase 3 완료
- [x] Phase 3 시작
- [x] Phase 4 완료
- [x] Phase 4 시작
- [x] Phase 5 시작
- [x] Phase 6 시작
