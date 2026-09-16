# CoInExpo

생활화학제품을 사용할 때 인체에 노출되는 화학물질의 양과 위해도를 계산하는 Windows 프로그램입니다. 제품과 사용 조건을 입력하고, 노출 모델별 결과를 비교해 보고서로 정리합니다.

## 주요 기능

- 제품의 용도·성분·함량과 화학물질의 특성·독성 정보를 관리합니다.
- CoInExpo, ConsExpo, CEM 모델로 사용 조건에 따른 노출량을 계산합니다.
- 거동실험에서 측정한 시간별 농도 변화를 차트로 확인합니다.
- 평가 결과를 보고서와 Excel 파일로 내보냅니다.

## 화면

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

## 기술 스택

C# · WinForms · DevExpress · GrapeCity Spread · Python · SQLite
