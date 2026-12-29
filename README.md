# DHO SurveyShift

측량을 켰는데도 네비에 배가 뜨지 않아 직접 만든 **DHO Navigator 측량 좌표 보정 모듈**입니다. 테스트한 환경에서는 좌표 숫자가 예상 위치보다 오른쪽으로 1픽셀 밀려 있었습니다.

## 사용 방법

1. DHO Navigator에서 모듈을 설치하고 상주 판독기 실행을 허용합니다.
2. 게임을 창 모드로 실행하고 네비에서 측량 대상 창과 Desktop Duplication 캡처 방식을 선택합니다.
3. 바다에서 측량을 켠 뒤 게임 창을 앞으로 가져옵니다. 모듈의 가로 판독 위치는 **자동**, 화면 보정은 **켜짐**으로 둡니다.
4. 패널에서 보정 좌표와 네비 기본 좌표를 비교합니다. 민트색 마커는 모듈이 독립적으로 읽은 위치입니다.

Windows 10, DHO Navigator 2.2.3에서 기본 좌표 인식을 확인했습니다. 다른 창으로 전환하거나 측량 영역이 가려지면 기본 인식이 끊길 수 있습니다.

## 실행 파일 검토용 자료

- [reader.exe 전체 소스](Reader.cs)
- [1.0.2-fix 전체 소스와 빌드 안내](SurveyShift-1.0.2-fix-source.zip) — Reader.cs, BUILD.txt, 모듈 설정, 백그라운드 서비스와 패널 코드 포함
- 모듈 내부 경로는 `runtime/sidecars/reader/reader.exe`입니다.

판독기는 네비가 지정한 게임 창의 측량 숫자를 픽셀 패턴과 비교합니다. 자동 모드에서는 가로 −1, 0, +1, +2픽셀을 검사합니다. 인식한 좌표를 표준 입출력으로 네비에 전달하고, 측량 숫자와 항해 일수 위에 보정한 이미지를 작은 창으로 표시합니다. 게임 창 자체의 위치는 바꾸지 않습니다.

게임 메모리 읽기·변경, DLL 주입, 키보드·마우스 자동 조작, 외부 네트워크 통신은 사용하지 않습니다. 모듈 데이터 폴더의 survey-status.txt에 시각, 해상도, 보정값, 판독 및 표시 상태를 기록합니다. 화면 이미지와 실제 좌표값은 이 로그에 저장하지 않습니다.

## reader.exe 빌드

Windows x64에서 소스 폴더를 열고 명령 프롬프트에서 실행합니다.

~~~bat
%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /platform:x64 /r:System.Web.Extensions.dll /out:reader.exe Reader.cs
~~~

모듈 전체를 패키징하려면 소스 ZIP의 BUILD.txt를 참고하세요. 배포본 reader.exe의 SHA-256은 아래와 같습니다. 컴파일 시각과 빌드 식별자에 따라 재빌드 결과는 달라질 수 있습니다.

~~~text
b02ecc1da269b96e609eb25d415ccbac46e69ea0957cefefbb7632d640660a98
~~~
