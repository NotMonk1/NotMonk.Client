@echo off

cls
title NotMonk Client Installer ~ Getting Directory
color 0e

set "steamPath1=C:/Program Files (x86)/Steam/steamapps/common/Gorilla Tag"
set "steamPath2=C:/Program Files/Meta Horizon/Software/Software/another-axiom-gorilla-tag"

if exist "%steamPath1%" (
    set "gamePath=%steamPath1%"
) else if exist "%steamPath2%" (
    set "gamePath=%steamPath2%"
) else (
    color 0c
    echo Gorilla Tag directory not found.
    pause
    exit /b
)

if not defined gamePath (
    for %%D in (E F G H I J K L M N O P Q R S T U V W X Y Z) do (
        if exist "%%D:/SteamLibrary/steamapps/common/Gorilla Tag" (
            set "gamePath=%%D:/SteamLibrary/steamapps/common/Gorilla Tag"
            goto afterDriveSearch
        )
        if exist "%%D:/Steam/steamapps/common/Gorilla Tag" (
            set "gamePath=%%D:/Steam/steamapps/common/Gorilla Tag"
            goto afterDriveSearch
        )
    )
    color 0c
    echo Gorilla Tag directory not found on any drive.
    pause
    exit /b
)

:afterDriveSearch
color 0e
cls
title NotMonk Client Installer ~ [***-------] Downloading BepInEx
curl -L "https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.4/BepInEx_win_x64_5.4.23.4.zip" -o BepInExTEMP.zip
if errorlevel 1 (
    color 0c
    echo Failed to download BepInEx. Check your internet connection.
    echo Error code: %errorlevel%
    pause
    exit /b
)


cls
title NotMonk Client Installer ~ [****------] Extracting BepInEx
powershell -command "Expand-Archive -Path 'BepInExTEMP.zip' -DestinationPath '%gamePath%' -Force"
if errorlevel 1 (
    color 0c
    echo Failed to extract BepInEx.
    echo Error code: %errorlevel%
    pause
    exit /b
)


cls
title NotMonk Client Installer ~ [*****-----] Creating directories
mkdir "%gamePath%/BepInEx/config" 2>nul
mkdir "%gamePath%/BepInEx/plugins" 2>nul

cls
title Not
echo BepInEx Installed!


del "BepInExTEMP.zip" 2>nul

if not exist "%gamePath%\BepInEx\config" mkdir "%gamePath%\BepInEx\config"
if not exist "%gamePath%\BepInEx\plugins" mkdir "%gamePath%\BepInEx\plugins"

color 0e
cls
title NotMonk Client Installer ~ [*********-] Downloading Menu
curl -L "https://github.com/NotMonk1/NotMonk.Client/releases/latest/download/NotMonk.Client.dll" -o "%gamePath%\BepInEx\plugins\NotMonk.Client.dll"
if errorlevel 1 (
    color 0c
    echo Failed to download menu. Check your internet connection.
    echo Error code: %errorlevel%
    pause
    exit /b
)

cls
title NotMonk Client Installer ~ [**********] FINISHED!
echo NotMonk Client is now installed!
echo you may now close this window.
exit