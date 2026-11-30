@echo off
setlocal

rem Place this file next to the .sln. Requires the cstidy global tool.
rem Trailing "." avoids the "\"" quoting problem of a path ending with a backslash.
set "ROOT=%~dp0."

where cstidy >nul 2>&1
if errorlevel 1 (
    echo.
    echo cstidy was not found on PATH. Install it as global tool first, see the CSTidy README.
    echo.
    pause
    exit /b 1
)

:menu
cls
echo.
echo  CSTidy tools in %ROOT%
echo.
echo   Tidy
echo     [1] Preview changes (diff, writes nothing)
echo     [2] Tidy files
echo.
echo   Clean
echo     [3] Preview artifacts to delete (bin, obj, TestResults, ...)
echo     [4] Delete artifacts
echo.
echo   Repository
echo     [5] Hide dot files
echo     [6] Update git index
echo.
echo   Analysis
echo     [7] License check
echo     [8] NuGet compatibility check
echo     [9] NuGet compatibility check + CSV report
echo     [A] Call graph export for AI hand-over
echo.
echo   [Q] Quit
echo.
choice /c 123456789AQ /n /m "Select: "
goto :opt%errorlevel%

:opt1
cstidy "%ROOT%" --diff
goto :done

:opt2
cstidy "%ROOT%"
goto :done

:opt3
cstidy clean "%ROOT%" --dry-run
goto :done

:opt4
echo.
choice /c YN /n /m "Delete build and test artifacts now? [Y/N] "
if errorlevel 2 goto :menu
cstidy clean "%ROOT%"
goto :done

:opt5
cstidy hide "%ROOT%"
goto :done

:opt6
cstidy git "%ROOT%"
goto :done

:opt7
cstidy licenses "%ROOT%"
goto :done

:opt8
set "NUGET_ARGS="
goto :nuget

:opt9
set "NUGET_ARGS=--csv"
goto :nuget

:nuget
echo.
choice /c YN /n /m "Include prerelease versions? [Y/N] "
if errorlevel 2 goto :nugetrun
set "NUGET_ARGS=%NUGET_ARGS% --prerelease"
:nugetrun
cstidy nuget-compat "%ROOT%" %NUGET_ARGS%
goto :done

:opt10
echo.
set "CALLS_METHOD="
set "CALLS_DEPTH="
set /p "CALLS_METHOD=Method name (or Namespace.Method), empty to cancel: "
if not defined CALLS_METHOD goto :menu
set /p "CALLS_DEPTH=Max depth (empty = unlimited): "
if defined CALLS_DEPTH (
    cstidy calls "%ROOT%" "%CALLS_METHOD%" --depth %CALLS_DEPTH%
) else (
    cstidy calls "%ROOT%" "%CALLS_METHOD%"
)
goto :done

:opt11
endlocal
exit /b 0

:done
echo.
pause
goto :menu