@ECHO OFF
ECHO CyberMart.



set dllpath=C:\Users\razaaahm\Desktop\project_qa\CyberMart\bin\Debug\CyberMart.dll
set trxerpath=C:\Users\razaaahm\Desktop\project_qa\CyberMart\bin\Debug\
set TestSummary=C:\Users\razaaahm\Desktop\project_qa\CyberMart\TestSummary


FOR /f %%a IN ('WMIC OS GET LocalDateTime ^| FIND "."') DO SET DTS=%%a
SET filename=%testcategory%_%DTS:~0,4%%DTS:~4,2%%DTS:~6,2%%DTS:~8,2%%DTS:~10,2%%DTS:~12,2%
echo %filename%
call "C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\Tools\VsDevCmd.bat"


VSTest.Console.exe  %dllpath% /Logger:"trx;LogFileName=%TestSummary%\%filename%.trx"

cd %trxerpath%

TrxToHTML.exe %TestSummary%\
PAUSE