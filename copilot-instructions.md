# DiskCleaner Copilot Instructions

## 목적

이 프로젝트는 WPF + MVVM 구조를 기본으로 유지한다. 기능 추가나 리팩터링 시 View, ViewModel, Binding 중심 설계를 우선한다.

## 아키텍처 원칙

- View는 XAML 기반 UI 구성과 시각적 상태 표현에 집중한다.
- ViewModel은 화면 상태, 명령, 표시용 가공 데이터를 담당한다.
- View와 ViewModel 연결은 Binding을 기본값으로 사용한다.
- 코드 비하인드는 가능한 한 사용하지 않는다.
- 코드 비하인드가 필요하더라도 View 고유의 단순 수명주기 처리나 UI 브리지 수준으로 제한한다.
- 비즈니스 로직, 파일 시스템 로직, 데이터 집계 로직은 View나 코드 비하인드에 두지 않는다.

## 차트 및 시각화 원칙

- 차트는 가능한 한 ViewModel에서 바인딩 가능한 모델을 제공하는 방식으로 구현한다.
- 차트 데이터 계산은 ViewModel 또는 Service에서 수행한다.
- 차트 라이브러리 선택 시 net8 WPF 호환성과 Binding 친화성을 우선 검토한다.
- 차트 렌더링을 위해 imperative한 View code-behind를 추가해야 한다면, 먼저 Binding 가능한 대안을 검토한다.

## WPF 구현 선호

- 새로운 화면은 View + ViewModel 쌍으로 추가한다.
- UI 상태 전환은 Trigger, Binding, Converter, DataTemplate을 우선 사용한다.
- 선택 상태, 필터링 상태, 요약 값은 ViewModel에서 노출한다.
- 테마 관련 색상은 App.xaml 리소스와 ThemeService를 통해 일관되게 관리한다.

## 레이아웃 원칙

- 카드 폭과 간격은 페이지 전체에서 일관되게 유지한다.
- 불필요한 빈 가장자리나 내부 중첩 스크롤을 만들지 않는다.
- 창 크기 변경 시 주요 작업 버튼과 핵심 정보가 먼저 보이도록 배치한다.

## 성능 원칙

- 대량 데이터는 UI 반영을 배치 처리한다.
- ObservableCollection 변경에 따른 집계 재계산은 대량 변경 동안 최소화한다.
- 필터/정렬/선택 전체 변경은 항목별 반복 갱신보다 일괄 갱신을 우선한다.

## 문서 반영 원칙

- 기술 스택이 바뀌면 README, TODO-List, MasterPlan의 관련 표현도 함께 갱신한다.
- 계획 문서와 실제 구현 상태가 어긋나면 실제 구현을 기준으로 문서를 정리한다.