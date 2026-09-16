# CoInExpo

## 프로젝트 소개

생활화학제품을 사용할 때 인체에 노출되는 화학물질의 양과 위해도를 계산하는 Windows 프로그램입니다. 제품과 사용 조건을 입력하고, 노출 모델별 결과를 비교해 보고서로 정리합니다.

평가 담당자가 제품 성분, 물질 특성, 사용 시나리오를 순서대로 입력하면서 노출량과 위해도를 검토합니다. 제품 거동실험의 농도 변화도 함께 확인해 평가 보고서에 활용할 수 있습니다.

## 개발환경

| 구분 | 내용 |
|---|---|
| 운영체제 | Windows |
| 개발·빌드 | Visual Studio / MSBuild, .NET Framework 4.7.2 |
| 화면 구성 | DevExpress 20.2, GrapeCity/FarPoint Spread |
| 별도 준비 | SQLite 기준 데이터, CEM 계산 실행 파일, Excel 연동 환경 |

## 기술스택

| 구분 | 내용 |
|---|---|
| 화면·입력 | C# WinForms, GrapeCity Spread |
| 차트·보고서 | DevExpress XtraCharts, XtraReports |
| 데이터 | SQLite, Entity Framework |
| 계산 연동 | Python 기반 CEM 실행 파일, 표준출력으로 결과 수신 |

## 주요기능

- 제품의 용도·성분·함량과 화학물질의 특성·독성 정보를 관리합니다.
- CoInExpo, ConsExpo, CEM 모델로 사용 조건에 따른 노출량을 계산합니다.
- 거동실험에서 측정한 시간별 농도 변화를 차트로 확인합니다.
- 평가 결과를 보고서와 Excel 파일로 내보냅니다.

### 화면

노출 모델과 사용 조건 입력

![노출 모델과 사용 조건 입력](docs/exposure-detail.png)

시간에 따른 농도 변화 분석

![시간에 따른 농도 변화 분석](docs/evaluation.png)

생활화학제품 정보 관리

![생활화학제품 정보 관리](docs/product.png)

<details>
<summary>화면 더 보기</summary>

![노출평가 목록](docs/exposure-list.png)

![메인 화면](docs/main.png)

![화학물질 정보](docs/material.png)

</details>

## 아키텍처

제품·화학물질·노출평가·거동평가·보고서 화면이 평가 업무 순서에 맞춰 나뉩니다. 화면에서 입력한 자료는 SQLite에서 관리하고, CEM 계산은 별도 실행 파일에 인자를 전달해 결과를 받습니다. 계산과 입력 자료를 바탕으로 차트와 보고서를 작성합니다.

```mermaid
flowchart LR
    P["제품 · 화학물질 정보"] --> E["사용 시나리오 · 노출계수"]
    E --> C["노출 모델 계산"]
    C --> X["외부 CEM 실행 파일"]
    X --> C
    C --> R["위해도 · 보고서"]
    V["거동실험 자료"] --> R
    E <--> D[("SQLite")]
```

| 구분 | 내용 |
|---|---|
| `CoinExpo/2_Material` | 화학물질 정보 |
| `CoinExpo/4_Exposure` | 노출 시나리오와 계산 화면 |
| `CoinExpo/5_Evaluation` | 거동실험 차트 |
| `CoinExpo/6_Report` | 결과 보고서 |
| `CoinExpo/Function/PythonExeHelper.cs` | 외부 계산 프로세스 실행과 결과 수신 |

## 앞으로의 과제

코드와 보관 자료를 검토하며 정리한 개선 과제입니다.

- 모델별 대표 입력값과 기대 결과를 마련해 계수·계산식 변경의 영향을 확인합니다.
- 외부 계산 프로세스에 제한시간·오류 출력 처리를 추가해 응답이 없을 때 원인을 보여줍니다.
- 입력 조건과 계산 모델 버전을 보고서에 함께 남겨 평가 결과를 재현하기 쉽게 만듭니다.

저장소에 포함된 소스와 실행 준비 범위는 [소스 보관 안내](SOURCE-NOTES.md)에 정리했습니다.
