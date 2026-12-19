using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace FastWall
{
    static class I18n
    {
        public static readonly string[] LangCodes = new string[]
        {
            "en", "zh-CN", "zh-TW", "ja", "ko", "es", "de", "fr", "ru"
        };

        public static readonly string[] LangNativeNames = new string[]
        {
            "English",
            "简体中文",
            "繁體中文",
            "日本語",
            "한국어",
            "Español",
            "Deutsch",
            "Français",
            "Русский"
        };

        private static readonly Dictionary<string, Dictionary<string, string>> Dicts = BuildDicts();

        private static Dictionary<string, Dictionary<string, string>> BuildDicts()
        {
            var all = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

            all["en"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Pause", "Pause Slideshow" },
                { "Resume", "Resume Slideshow" },
                { "Next", "Next Wallpaper" },
                { "IntervalMenu", "Switch Interval ({0})" },
                { "CustomSec", "Custom Seconds..." },
                { "CustomSecVal", "Custom Seconds... ({0})" },
                { "TransMenu", "Crossfade Speed ({0})" },
                { "TransFast", "Fast (0.7s)" },
                { "TransNormal", "Smooth (1.2s)" },
                { "TransSlow", "Slow (1.8s)" },
                { "TransUltra", "Ultra Slow (2.5s)" },
                { "ChangeFolder", "Change Wallpaper Folder..." },
                { "AppendFolder", "Add Wallpaper Folder..." },
                { "OpenConfig", "Open Config File" },
                { "Reload", "Reload & Rescan" },
                { "ResetProgress", "Reset Cycle Progress" },
                { "Locate", "Show Current Image" },
                { "PauseCovered", "Auto-Pause When Covered" },
                { "LangMenu", "Language / 语言" },
                { "LangAuto", "Auto (System)" },
                { "Exit", "Exit" },
                { "UnitSec", "s" },
                { "UnitMin", "m" },
                { "Init", "FastWall - Initializing" },
                { "NoFolder", "FastWall - No folder set" },
                { "Scanning", "FastWall - Scanning library..." },
                { "StPaused", "Paused" },
                { "StAutoPaused", "Auto-Paused" },
                { "StRunning", "Running" },
                { "DlgChangeFolder", "Select a new wallpaper root folder (replaces current)" },
                { "DlgAppendFolder", "Select a wallpaper folder to add to the slideshow" },
                { "DlgCustomTitle", "Custom Switch Interval" },
                { "DlgCustomPrompt", "Enter switch interval in seconds (1 - 86400):" },
                { "Ok", "OK" },
                { "Cancel", "Cancel" }
            };

            all["zh-CN"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Pause", "暂停轮播" },
                { "Resume", "继续轮播" },
                { "Next", "立即下一张" },
                { "IntervalMenu", "切换轮播间隔 ({0})" },
                { "CustomSec", "自定义秒数..." },
                { "CustomSecVal", "自定义秒数... ({0})" },
                { "TransMenu", "切换叠化速度 ({0})" },
                { "TransFast", "轻快 (0.7秒)" },
                { "TransNormal", "自然柔和 (1.2秒)" },
                { "TransSlow", "缓慢叠化 (1.8秒)" },
                { "TransUltra", "极慢溶图 (2.5秒)" },
                { "ChangeFolder", "更换壁纸目录..." },
                { "AppendFolder", "追加壁纸目录..." },
                { "OpenConfig", "打开配置文件" },
                { "Reload", "重载配置并重新扫描" },
                { "ResetProgress", "重置本轮已播进度" },
                { "Locate", "定位当前壁纸文件" },
                { "PauseCovered", "非桌面时自动暂停" },
                { "LangMenu", "语言 / Language" },
                { "LangAuto", "自动 (跟随系统)" },
                { "Exit", "退出" },
                { "UnitSec", "秒" },
                { "UnitMin", "分钟" },
                { "Init", "FastWall - 初始化中" },
                { "NoFolder", "FastWall - 未设置壁纸目录" },
                { "Scanning", "FastWall - 正在扫描图库..." },
                { "StPaused", "已暂停" },
                { "StAutoPaused", "非桌面暂停" },
                { "StRunning", "运行中" },
                { "DlgChangeFolder", "选择新的壁纸根目录（将替换原目录）" },
                { "DlgAppendFolder", "选择要追加到轮播列表的壁纸目录" },
                { "DlgCustomTitle", "自定义轮播间隔" },
                { "DlgCustomPrompt", "请输入切换间隔（秒，1 ~ 86400）：" },
                { "Ok", "确定" },
                { "Cancel", "取消" }
            };

            all["zh-TW"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Pause", "暫停輪播" },
                { "Resume", "繼續輪播" },
                { "Next", "立即下一張" },
                { "IntervalMenu", "切換輪播間隔 ({0})" },
                { "CustomSec", "自訂秒數..." },
                { "CustomSecVal", "自訂秒數... ({0})" },
                { "TransMenu", "切換疊化速度 ({0})" },
                { "TransFast", "輕快 (0.7秒)" },
                { "TransNormal", "自然柔和 (1.2秒)" },
                { "TransSlow", "緩慢疊化 (1.8秒)" },
                { "TransUltra", "極慢溶圖 (2.5秒)" },
                { "ChangeFolder", "更換桌布資料夾..." },
                { "AppendFolder", "新增桌布資料夾..." },
                { "OpenConfig", "開啟設定檔" },
                { "Reload", "重載設定並重新掃描" },
                { "ResetProgress", "重設本輪已播進度" },
                { "Locate", "開啟目前桌布位置" },
                { "PauseCovered", "非桌面時自動暫停" },
                { "LangMenu", "語言 / Language" },
                { "LangAuto", "自動 (跟隨系統)" },
                { "Exit", "結束" },
                { "UnitSec", "秒" },
                { "UnitMin", "分鐘" },
                { "Init", "FastWall - 初始化中" },
                { "NoFolder", "FastWall - 尚未設定桌布資料夾" },
                { "Scanning", "FastWall - 正在掃描圖庫..." },
                { "StPaused", "已暫停" },
                { "StAutoPaused", "非桌面暫停" },
                { "StRunning", "執行中" },
                { "DlgChangeFolder", "選擇新的桌布根目錄（將取代原目錄）" },
                { "DlgAppendFolder", "選擇要加入輪播清單的桌布資料夾" },
                { "DlgCustomTitle", "自訂輪播間隔" },
                { "DlgCustomPrompt", "請輸入切換間隔（秒，1 ~ 86400）：" },
                { "Ok", "確定" },
                { "Cancel", "取消" }
            };

            all["ja"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Pause", "スライドショーを一時停止" },
                { "Resume", "スライドショーを再開" },
                { "Next", "次の壁紙へ" },
                { "IntervalMenu", "切替間隔 ({0})" },
                { "CustomSec", "秒数を指定..." },
                { "CustomSecVal", "秒数を指定... ({0})" },
                { "TransMenu", "フェード速度 ({0})" },
                { "TransFast", "速い (0.7秒)" },
                { "TransNormal", "滑らか (1.2秒)" },
                { "TransSlow", "ゆっくり (1.8秒)" },
                { "TransUltra", "超スロー (2.5秒)" },
                { "ChangeFolder", "壁紙フォルダを変更..." },
                { "AppendFolder", "壁紙フォルダを追加..." },
                { "OpenConfig", "設定ファイルを開く" },
                { "Reload", "再読み込み・再スキャン" },
                { "ResetProgress", "再生履歴をリセット" },
                { "Locate", "現在の画像をフォルダで表示" },
                { "PauseCovered", "非表示時に自動一時停止" },
                { "LangMenu", "言語 / Language" },
                { "LangAuto", "自動 (システム)" },
                { "Exit", "終了" },
                { "UnitSec", "秒" },
                { "UnitMin", "分" },
                { "Init", "FastWall - 初期化中" },
                { "NoFolder", "FastWall - フォルダ未設定" },
                { "Scanning", "FastWall - スキャン中..." },
                { "StPaused", "一時停止" },
                { "StAutoPaused", "自動一時停止" },
                { "StRunning", "実行中" },
                { "DlgChangeFolder", "新しい壁紙フォルダを選択（現在の設定を置換）" },
                { "DlgAppendFolder", "スライドショーに追加するフォルダを選択" },
                { "DlgCustomTitle", "切替間隔のカスタマイズ" },
                { "DlgCustomPrompt", "切替間隔を秒で入力 (1 ～ 86400)：" },
                { "Ok", "OK" },
                { "Cancel", "キャンセル" }
            };

            all["ko"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Pause", "슬라이드쇼 일시정지" },
                { "Resume", "슬라이드쇼 다시 시작" },
                { "Next", "다음 배경화면" },
                { "IntervalMenu", "전환 간격 ({0})" },
                { "CustomSec", "사용자 지정 초..." },
                { "CustomSecVal", "사용자 지정 초... ({0})" },
                { "TransMenu", "페이드 속도 ({0})" },
                { "TransFast", "빠름 (0.7초)" },
                { "TransNormal", "부드러움 (1.2초)" },
                { "TransSlow", "느림 (1.8초)" },
                { "TransUltra", "매우 느림 (2.5초)" },
                { "ChangeFolder", "배경화면 폴더 변경..." },
                { "AppendFolder", "배경화면 폴더 추가..." },
                { "OpenConfig", "설정 파일 열기" },
                { "Reload", "다시 로드 및 스캔" },
                { "ResetProgress", "재생 진행률 초기화" },
                { "Locate", "현재 이미지 위치 열기" },
                { "PauseCovered", "화면 가려질 때 자동 일시정지" },
                { "LangMenu", "언어 / Language" },
                { "LangAuto", "자동 (시스템)" },
                { "Exit", "종료" },
                { "UnitSec", "초" },
                { "UnitMin", "분" },
                { "Init", "FastWall - 초기화 중" },
                { "NoFolder", "FastWall - 폴더 미설정" },
                { "Scanning", "FastWall - 스캔 중..." },
                { "StPaused", "일시정지" },
                { "StAutoPaused", "자동 일시정지" },
                { "StRunning", "실행 중" },
                { "DlgChangeFolder", "새 배경화면 폴더 선택 (기존 폴더 교체)" },
                { "DlgAppendFolder", "슬라이드쇼에 추가할 폴더 선택" },
                { "DlgCustomTitle", "전환 간격 사용자 지정" },
                { "DlgCustomPrompt", "전환 간격을 초 단위로 입력 (1 - 86400):" },
                { "Ok", "확인" },
                { "Cancel", "취소" }
            };

            all["es"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Pause", "Pausar presentación" },
                { "Resume", "Reanudar presentación" },
                { "Next", "Siguiente fondo" },
                { "IntervalMenu", "Intervalo ({0})" },
                { "CustomSec", "Segundos personalizados..." },
                { "CustomSecVal", "Personalizado... ({0})" },
                { "TransMenu", "Velocidad de fundido ({0})" },
                { "TransFast", "Rápido (0.7s)" },
                { "TransNormal", "Suave (1.2s)" },
                { "TransSlow", "Lento (1.8s)" },
                { "TransUltra", "Muy lento (2.5s)" },
                { "ChangeFolder", "Cambiar carpeta..." },
                { "AppendFolder", "Añadir carpeta..." },
                { "OpenConfig", "Abrir configuración" },
                { "Reload", "Recargar y escanear" },
                { "ResetProgress", "Reiniciar progreso" },
                { "Locate", "Mostrar imagen actual" },
                { "PauseCovered", "Pausar si el escritorio está cubierto" },
                { "LangMenu", "Idioma / Language" },
                { "LangAuto", "Automático (Sistema)" },
                { "Exit", "Salir" },
                { "UnitSec", "s" },
                { "UnitMin", "m" },
                { "Init", "FastWall - Iniciando" },
                { "NoFolder", "FastWall - Sin carpeta" },
                { "Scanning", "FastWall - Escaneando..." },
                { "StPaused", "Pausado" },
                { "StAutoPaused", "Auto-pausa" },
                { "StRunning", "Activo" },
                { "DlgChangeFolder", "Seleccione una nueva carpeta de fondos (reemplaza la actual)" },
                { "DlgAppendFolder", "Seleccione una carpeta para añadir a la presentación" },
                { "DlgCustomTitle", "Intervalo personalizado" },
                { "DlgCustomPrompt", "Ingrese el intervalo en segundos (1 - 86400):" },
                { "Ok", "Aceptar" },
                { "Cancel", "Cancelar" }
            };

            all["de"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Pause", "Diashow pausieren" },
                { "Resume", "Diashow fortsetzen" },
                { "Next", "Nächstes Bild" },
                { "IntervalMenu", "Wechselintervall ({0})" },
                { "CustomSec", "Eigene Sekunden..." },
                { "CustomSecVal", "Eigene... ({0})" },
                { "TransMenu", "Überblendung ({0})" },
                { "TransFast", "Schnell (0.7s)" },
                { "TransNormal", "Sanft (1.2s)" },
                { "TransSlow", "Langsam (1.8s)" },
                { "TransUltra", "Sehr langsam (2.5s)" },
                { "ChangeFolder", "Ordner wechseln..." },
                { "AppendFolder", "Ordner hinzufügen..." },
                { "OpenConfig", "Konfiguration öffnen" },
                { "Reload", "Neu laden & scannen" },
                { "ResetProgress", "Fortschritt zurücksetzen" },
                { "Locate", "Aktuelles Bild anzeigen" },
                { "PauseCovered", "Bei verdecktem Desktop pausieren" },
                { "LangMenu", "Sprache / Language" },
                { "LangAuto", "Auto (System)" },
                { "Exit", "Beenden" },
                { "UnitSec", "s" },
                { "UnitMin", "m" },
                { "Init", "FastWall - Startet..." },
                { "NoFolder", "FastWall - Kein Ordner" },
                { "Scanning", "FastWall - Scanne..." },
                { "StPaused", "Pausiert" },
                { "StAutoPaused", "Auto-Pause" },
                { "StRunning", "Aktiv" },
                { "DlgChangeFolder", "Neuen Hintergrundbild-Ordner wählen (ersetzt aktuellen)" },
                { "DlgAppendFolder", "Ordner zur Diashow hinzufügen" },
                { "DlgCustomTitle", "Eigenes Intervall" },
                { "DlgCustomPrompt", "Intervall in Sekunden eingeben (1 - 86400):" },
                { "Ok", "OK" },
                { "Cancel", "Abbrechen" }
            };

            all["fr"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Pause", "Mettre en pause" },
                { "Resume", "Reprendre le diaporama" },
                { "Next", "Image suivante" },
                { "IntervalMenu", "Intervalle ({0})" },
                { "CustomSec", "Secondes personnalisées..." },
                { "CustomSecVal", "Personnalisé... ({0})" },
                { "TransMenu", "Vitesse de fondu ({0})" },
                { "TransFast", "Rapide (0.7s)" },
                { "TransNormal", "Fluide (1.2s)" },
                { "TransSlow", "Lent (1.8s)" },
                { "TransUltra", "Très lent (2.5s)" },
                { "ChangeFolder", "Changer de dossier..." },
                { "AppendFolder", "Ajouter un dossier..." },
                { "OpenConfig", "Ouvrir la configuration" },
                { "Reload", "Recharger et analyser" },
                { "ResetProgress", "Réinitialiser la progression" },
                { "Locate", "Afficher l'image actuelle" },
                { "PauseCovered", "Pause si le bureau est masqué" },
                { "LangMenu", "Langue / Language" },
                { "LangAuto", "Auto (Système)" },
                { "Exit", "Quitter" },
                { "UnitSec", "s" },
                { "UnitMin", "m" },
                { "Init", "FastWall - Initialisation" },
                { "NoFolder", "FastWall - Aucun dossier" },
                { "Scanning", "FastWall - Analyse..." },
                { "StPaused", "En pause" },
                { "StAutoPaused", "Pause auto" },
                { "StRunning", "Actif" },
                { "DlgChangeFolder", "Sélectionnez un nouveau dossier (remplace l'actuel)" },
                { "DlgAppendFolder", "Sélectionnez un dossier à ajouter au diaporama" },
                { "DlgCustomTitle", "Intervalle personnalisé" },
                { "DlgCustomPrompt", "Entrez l'intervalle en secondes (1 - 86400) :" },
                { "Ok", "OK" },
                { "Cancel", "Annuler" }
            };

            all["ru"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Pause", "Пауза" },
                { "Resume", "Продолжить" },
                { "Next", "Следующие обои" },
                { "IntervalMenu", "Интервал ({0})" },
                { "CustomSec", "Свои секунды..." },
                { "CustomSecVal", "Свои секунды... ({0})" },
                { "TransMenu", "Скорость перехода ({0})" },
                { "TransFast", "Быстро (0.7с)" },
                { "TransNormal", "Плавно (1.2с)" },
                { "TransSlow", "Медленно (1.8с)" },
                { "TransUltra", "Очень медленно (2.5с)" },
                { "ChangeFolder", "Сменить папку..." },
                { "AppendFolder", "Добавить папку..." },
                { "OpenConfig", "Открыть конфиг" },
                { "Reload", "Пересканировать" },
                { "ResetProgress", "Сбросить прогресс цикла" },
                { "Locate", "Показать текущее фото" },
                { "PauseCovered", "Пауза при перекрытии стола" },
                { "LangMenu", "Язык / Language" },
                { "LangAuto", "Авто (Система)" },
                { "Exit", "Выход" },
                { "UnitSec", "с" },
                { "UnitMin", "м" },
                { "Init", "FastWall - Запуск" },
                { "NoFolder", "FastWall - Папка не выбрана" },
                { "Scanning", "FastWall - Сканирование..." },
                { "StPaused", "Пауза" },
                { "StAutoPaused", "Автопауза" },
                { "StRunning", "Активен" },
                { "DlgChangeFolder", "Выберите новую папку с обоями (заменит текущую)" },
                { "DlgAppendFolder", "Выберите папку для добавления в слайд-шоу" },
                { "DlgCustomTitle", "Свой интервал" },
                { "DlgCustomPrompt", "Введите интервал в секундах (1 - 86400):" },
                { "Ok", "ОК" },
                { "Cancel", "Отмена" }
            };

            return all;
        }

        public static string Resolve(string setting)
        {
            if (!string.IsNullOrEmpty(setting) && !string.Equals(setting, "auto", StringComparison.OrdinalIgnoreCase))
            {
                if (Dicts.ContainsKey(setting)) return NormalizeCode(setting);
            }

            string ui = CultureInfo.CurrentUICulture.Name;
            if (ui.StartsWith("zh-TW", StringComparison.OrdinalIgnoreCase)
                || ui.StartsWith("zh-HK", StringComparison.OrdinalIgnoreCase)
                || ui.StartsWith("zh-MO", StringComparison.OrdinalIgnoreCase)
                || ui.StartsWith("zh-Hant", StringComparison.OrdinalIgnoreCase))
            {
                return "zh-TW";
            }
            if (ui.StartsWith("zh", StringComparison.OrdinalIgnoreCase)) return "zh-CN";
            if (ui.StartsWith("ja", StringComparison.OrdinalIgnoreCase)) return "ja";
            if (ui.StartsWith("ko", StringComparison.OrdinalIgnoreCase)) return "ko";
            if (ui.StartsWith("es", StringComparison.OrdinalIgnoreCase)) return "es";
            if (ui.StartsWith("de", StringComparison.OrdinalIgnoreCase)) return "de";
            if (ui.StartsWith("fr", StringComparison.OrdinalIgnoreCase)) return "fr";
            if (ui.StartsWith("ru", StringComparison.OrdinalIgnoreCase)) return "ru";
            return "en";
        }

        private static string NormalizeCode(string code)
        {
            for (int i = 0; i < LangCodes.Length; i++)
            {
                if (string.Equals(LangCodes[i], code, StringComparison.OrdinalIgnoreCase)) return LangCodes[i];
            }
            return "en";
        }

        public static string T(string langCode, string key)
        {
            Dictionary<string, string> d;
            string val;
            if (Dicts.TryGetValue(langCode, out d) && d.TryGetValue(key, out val))
            {
                return val;
            }
            if (Dicts["en"].TryGetValue(key, out val))
            {
                return val;
            }
            return key;
        }
    }

    static class NativeMethods
    {
        public const int SRCCOPY = 0x00CC0020;
        public const byte AC_SRC_OVER = 0x00;
        public const int GWL_EXSTYLE = -20;
        public const int DWMWA_CLOAKED = 14;
        public const uint LWA_ALPHA = 0x00000002;

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, IntPtr lpszWindow);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam, uint fuFlags, uint uTimeout, out IntPtr lpdwResult);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        [DllImport("user32.dll")]
        public static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        public static extern bool GetLayeredWindowAttributes(IntPtr hwnd, out uint pcrKey, out byte pbAlpha, out uint pdwFlags);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
        private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "GetWindowLong")]
        private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);

        public static IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex)
        {
            if (IntPtr.Size == 8) return GetWindowLongPtr64(hWnd, nIndex);
            return new IntPtr(GetWindowLong32(hWnd, nIndex));
        }

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmFlush();

        [DllImport("user32.dll")]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateCompatibleDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        public static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);

        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("gdi32.dll")]
        public static extern bool BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, int dwRop);

        [DllImport("msimg32.dll")]
        public static extern bool AlphaBlend(IntPtr hdcDest, int nXOriginDest, int nYOriginDest, int nWidthDest, int nHeightDest, IntPtr hdcSrc, int nXOriginSrc, int nYOriginSrc, int nWidthSrc, int nHeightSrc, BLENDFUNCTION blendFunction);

        [DllImport("kernel32.dll")]
        public static extern bool SetProcessWorkingSetSize(IntPtr proc, IntPtr min, IntPtr max);

        [DllImport("shell32.dll")]
        public static extern int SHQueryUserNotificationState(out int pquns);
    }

    sealed class GdiSurface : IDisposable
    {
        public IntPtr Hdc { get; private set; }
        public IntPtr HBitmap { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        private IntPtr _oldObj;
        private bool _disposed;

        public GdiSurface(Bitmap bmp)
        {
            Width = bmp.Width;
            Height = bmp.Height;

            IntPtr screenDc = NativeMethods.GetDC(IntPtr.Zero);
            try
            {
                Hdc = NativeMethods.CreateCompatibleDC(screenDc);
                HBitmap = bmp.GetHbitmap();
                _oldObj = NativeMethods.SelectObject(Hdc, HBitmap);
            }
            finally
            {
                NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            if (Hdc != IntPtr.Zero)
            {
                if (_oldObj != IntPtr.Zero)
                {
                    NativeMethods.SelectObject(Hdc, _oldObj);
                    _oldObj = IntPtr.Zero;
                }
                NativeMethods.DeleteDC(Hdc);
                Hdc = IntPtr.Zero;
            }
            if (HBitmap != IntPtr.Zero)
            {
                NativeMethods.DeleteObject(HBitmap);
                HBitmap = IntPtr.Zero;
            }
        }
    }

    sealed class WallpaperCanvas : Form
    {
        private readonly object _renderLock = new object();
        private GdiSurface _backBuf;
        private IntPtr _workerW = IntPtr.Zero;
        private int _canvasW;
        private int _canvasH;

        public IntPtr CanvasHandle { get; private set; }
        public int CanvasWidth { get { return _canvasW; } }
        public int CanvasHeight { get { return _canvasH; } }

        public WallpaperCanvas()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.Black;
            SetStyle(ControlStyles.Opaque | ControlStyles.AllPaintingInWmPaint, true);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000080 | 0x08000000 | 0x00000020; // TOOLWINDOW | NOACTIVATE | TRANSPARENT
                return cp;
            }
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        public bool AttachToDesktop()
        {
            Rectangle vs = SystemInformation.VirtualScreen;
            _canvasW = vs.Width > 0 ? vs.Width : 1920;
            _canvasH = vs.Height > 0 ? vs.Height : 1080;

            _workerW = FindDesktopWorkerW();
            if (_workerW == IntPtr.Zero) return false;

            if (!IsHandleCreated) CreateHandle();
            CanvasHandle = Handle;

            Bounds = new Rectangle(0, 0, _canvasW, _canvasH);
            NativeMethods.SetParent(Handle, _workerW);
            NativeMethods.MoveWindow(Handle, 0, 0, _canvasW, _canvasH, true);
            Show();

            lock (_renderLock)
            {
                if (_backBuf != null) _backBuf.Dispose();
                using (Bitmap initBmp = new Bitmap(_canvasW, _canvasH, PixelFormat.Format32bppRgb))
                {
                    using (Graphics g = Graphics.FromImage(initBmp))
                    {
                        g.Clear(Color.Black);
                    }
                    _backBuf = new GdiSurface(initBmp);
                }
            }
            return true;
        }

        private static IntPtr FindDesktopWorkerW()
        {
            IntPtr progman = NativeMethods.FindWindow("Progman", null);
            if (progman == IntPtr.Zero) return IntPtr.Zero;

            IntPtr result = IntPtr.Zero;
            NativeMethods.SendMessageTimeout(progman, 0x052C, new IntPtr(0xD), new IntPtr(0x1), 0x0000, 1000, out result);
            NativeMethods.SendMessageTimeout(progman, 0x052C, IntPtr.Zero, IntPtr.Zero, 0x0000, 1000, out result);

            IntPtr workerw = IntPtr.Zero;
            NativeMethods.EnumWindows(delegate(IntPtr tophandle, IntPtr lparam)
            {
                IntPtr shellView = NativeMethods.FindWindowEx(tophandle, IntPtr.Zero, "SHELLDLL_DefView", IntPtr.Zero);
                if (shellView != IntPtr.Zero)
                {
                    workerw = NativeMethods.FindWindowEx(IntPtr.Zero, tophandle, "WorkerW", IntPtr.Zero);
                }
                return true;
            }, IntPtr.Zero);

            if (workerw == IntPtr.Zero)
            {
                workerw = NativeMethods.FindWindowEx(progman, IntPtr.Zero, "WorkerW", IntPtr.Zero);
            }
            return workerw;
        }

        public void RenderFrame(GdiSurface baseSurf, GdiSurface overlaySurf, byte overlayAlpha)
        {
            if (IsDisposed || CanvasHandle == IntPtr.Zero || !NativeMethods.IsWindow(CanvasHandle)) return;

            lock (_renderLock)
            {
                if (_backBuf == null) return;
                int w = _backBuf.Width;
                int h = _backBuf.Height;

                if (baseSurf != null)
                {
                    NativeMethods.BitBlt(_backBuf.Hdc, 0, 0, w, h, baseSurf.Hdc, 0, 0, NativeMethods.SRCCOPY);
                }

                if (overlaySurf != null && overlayAlpha > 0)
                {
                    if (overlayAlpha == 255)
                    {
                        NativeMethods.BitBlt(_backBuf.Hdc, 0, 0, w, h, overlaySurf.Hdc, 0, 0, NativeMethods.SRCCOPY);
                    }
                    else
                    {
                        NativeMethods.BLENDFUNCTION bf = new NativeMethods.BLENDFUNCTION();
                        bf.BlendOp = NativeMethods.AC_SRC_OVER;
                        bf.BlendFlags = 0;
                        bf.SourceConstantAlpha = overlayAlpha;
                        bf.AlphaFormat = 0;
                        NativeMethods.AlphaBlend(_backBuf.Hdc, 0, 0, w, h, overlaySurf.Hdc, 0, 0, w, h, bf);
                    }
                }

                IntPtr wndDc = NativeMethods.GetDC(CanvasHandle);
                if (wndDc != IntPtr.Zero)
                {
                    try
                    {
                        NativeMethods.BitBlt(wndDc, 0, 0, w, h, _backBuf.Hdc, 0, 0, NativeMethods.SRCCOPY);
                    }
                    finally
                    {
                        NativeMethods.ReleaseDC(CanvasHandle, wndDc);
                    }
                }
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            lock (_renderLock)
            {
                if (_backBuf == null) return;
                IntPtr hdc = e.Graphics.GetHdc();
                try
                {
                    NativeMethods.BitBlt(hdc, 0, 0, _backBuf.Width, _backBuf.Height, _backBuf.Hdc, 0, 0, NativeMethods.SRCCOPY);
                }
                finally
                {
                    e.Graphics.ReleaseHdc(hdc);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                lock (_renderLock)
                {
                    if (_backBuf != null)
                    {
                        _backBuf.Dispose();
                        _backBuf = null;
                    }
                }
            }
            base.Dispose(disposing);
        }
    }

    static class Program
    {
        private static Mutex _mutex;

        [STAThread]
        static void Main()
        {
            NativeMethods.SetProcessDPIAware();

            bool createdNew;
            _mutex = new Mutex(true, @"Local\FastWall_SingleInstance_Mutex", out createdNew);
            if (!createdNew)
            {
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FastWallContext());

            GC.KeepAlive(_mutex);
        }
    }

    class FastWallContext : ApplicationContext
    {
        private static readonly HashSet<string> SupportedExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".bmp"
        };

        private static readonly int[] IntervalPresetsMs = new int[]
        {
            2000, 3000, 5000, 10000, 30000, 60000, 300000
        };

        private static readonly int[] TransitionPresetsMs = new int[]
        {
            700, 1200, 1800, 2500
        };

        private static readonly string[] TransitionPresetKeys = new string[]
        {
            "TransFast", "TransNormal", "TransSlow", "TransUltra"
        };

        private static readonly Encoding Utf8NoBom = new UTF8Encoding(false);
        private static readonly uint SelfPid = (uint)Process.GetCurrentProcess().Id;

        private readonly string _configPath;
        private readonly string _historyPath;
        private readonly WallpaperCanvas _canvas;
        private readonly NotifyIcon _trayIcon;
        private readonly ContextMenuStrip _menu;

        private readonly ToolStripMenuItem _miPause;
        private readonly ToolStripMenuItem _miNext;
        private readonly ToolStripMenuItem _miIntervalRoot;
        private readonly List<ToolStripMenuItem> _intervalPresetItems = new List<ToolStripMenuItem>();
        private readonly ToolStripMenuItem _miCustomInterval;
        private readonly ToolStripMenuItem _miTransRoot;
        private readonly List<ToolStripMenuItem> _transPresetItems = new List<ToolStripMenuItem>();
        private readonly ToolStripMenuItem _miChangeFolder;
        private readonly ToolStripMenuItem _miAppendFolder;
        private readonly ToolStripMenuItem _miOpenConfig;
        private readonly ToolStripMenuItem _miReload;
        private readonly ToolStripMenuItem _miResetProgress;
        private readonly ToolStripMenuItem _miLocate;
        private readonly ToolStripMenuItem _miPauseWhenCovered;
        private readonly ToolStripMenuItem _miLangRoot;
        private readonly ToolStripMenuItem _miLangAuto;
        private readonly List<ToolStripMenuItem> _langItems = new List<ToolStripMenuItem>();
        private readonly ToolStripMenuItem _miExit;

        private readonly object _lockObj = new object();
        private readonly object _watcherLock = new object();
        private readonly object _historyLock = new object();
        private readonly AutoResetEvent _wakeEvent = new AutoResetEvent(false);
        private readonly Random _rng = new Random();
        private readonly List<FileSystemWatcher> _watchers = new List<FileSystemWatcher>();
        private readonly System.Threading.Timer _tooltipTimer;
        private readonly System.Threading.Timer _rescanTimer;

        private List<string> _folders = new List<string>();
        private List<string> _unplayed = new List<string>();
        private HashSet<string> _knownFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private int _index = 0;
        private int _intervalMs = 3000;
        private int _transitionMs = 1200;
        private string _scaleMode = "Smart";
        private bool _pauseWhenCovered = true;
        private string _languageSetting = "auto";
        private string _activeLang = "en";
        private bool _paused = false;
        private bool _autoPaused = false;
        private bool _forceNext = false;
        private bool _resetWaitTimer = false;
        private volatile bool _running = true;
        private int _scanVersion = 0;
        private string _currentPath = string.Empty;

        public FastWallContext()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _configPath = Path.Combine(baseDir, "config.ini");
            _historyPath = Path.Combine(baseDir, "played_history.log");
            _activeLang = I18n.Resolve("auto");

            _tooltipTimer = new System.Threading.Timer(OnTooltipTimerCallback, null, Timeout.Infinite, Timeout.Infinite);
            _rescanTimer = new System.Threading.Timer(OnRescanTimerCallback, null, Timeout.Infinite, Timeout.Infinite);

            _canvas = new WallpaperCanvas();
            _canvas.AttachToDesktop();

            _menu = new ContextMenuStrip();

            _miPause = new ToolStripMenuItem("", null, OnTogglePause);
            _miNext = new ToolStripMenuItem("", null, OnNextClick);

            _miIntervalRoot = new ToolStripMenuItem("");
            for (int i = 0; i < IntervalPresetsMs.Length; i++)
            {
                int presetMs = IntervalPresetsMs[i];
                ToolStripMenuItem presetItem = new ToolStripMenuItem("", null, delegate
                {
                    SetIntervalMs(presetMs);
                });
                presetItem.Tag = presetMs;
                _intervalPresetItems.Add(presetItem);
                _miIntervalRoot.DropDownItems.Add(presetItem);
            }
            _miIntervalRoot.DropDownItems.Add(new ToolStripSeparator());
            _miCustomInterval = new ToolStripMenuItem("", null, OnCustomIntervalClick);
            _miIntervalRoot.DropDownItems.Add(_miCustomInterval);

            _miTransRoot = new ToolStripMenuItem("");
            for (int i = 0; i < TransitionPresetsMs.Length; i++)
            {
                int transMs = TransitionPresetsMs[i];
                ToolStripMenuItem tItem = new ToolStripMenuItem("", null, delegate
                {
                    SetTransitionMs(transMs);
                });
                tItem.Tag = transMs;
                _transPresetItems.Add(tItem);
                _miTransRoot.DropDownItems.Add(tItem);
            }

            _miChangeFolder = new ToolStripMenuItem("", null, OnChangeFolder);
            _miAppendFolder = new ToolStripMenuItem("", null, OnAppendFolder);
            _miOpenConfig = new ToolStripMenuItem("", null, OnOpenConfig);
            _miReload = new ToolStripMenuItem("", null, OnReloadClick);
            _miResetProgress = new ToolStripMenuItem("", null, OnResetProgress);
            _miLocate = new ToolStripMenuItem("", null, OnLocateCurrent);
            _miPauseWhenCovered = new ToolStripMenuItem("", null, OnTogglePauseWhenCovered);
            _miPauseWhenCovered.CheckOnClick = false;

            _miLangRoot = new ToolStripMenuItem("");
            _miLangAuto = new ToolStripMenuItem("", null, delegate { SetLanguageSetting("auto"); });
            _miLangAuto.Tag = "auto";
            _miLangRoot.DropDownItems.Add(_miLangAuto);
            _miLangRoot.DropDownItems.Add(new ToolStripSeparator());
            for (int i = 0; i < I18n.LangCodes.Length; i++)
            {
                string codeCopy = I18n.LangCodes[i];
                ToolStripMenuItem lItem = new ToolStripMenuItem(I18n.LangNativeNames[i], null, delegate
                {
                    SetLanguageSetting(codeCopy);
                });
                lItem.Tag = codeCopy;
                _langItems.Add(lItem);
                _miLangRoot.DropDownItems.Add(lItem);
            }

            _miExit = new ToolStripMenuItem("", null, OnExitClick);

            _menu.Items.Add(_miPause);
            _menu.Items.Add(_miNext);
            _menu.Items.Add(_miIntervalRoot);
            _menu.Items.Add(_miTransRoot);
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add(_miChangeFolder);
            _menu.Items.Add(_miAppendFolder);
            _menu.Items.Add(_miOpenConfig);
            _menu.Items.Add(_miReload);
            _menu.Items.Add(_miResetProgress);
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add(_miLocate);
            _menu.Items.Add(_miPauseWhenCovered);
            _menu.Items.Add(_miLangRoot);
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add(_miExit);

            _trayIcon = new NotifyIcon();
            try
            {
                Icon appIco = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                _trayIcon.Icon = appIco != null ? appIco : SystemIcons.Application;
            }
            catch
            {
                _trayIcon.Icon = SystemIcons.Application;
            }
            _trayIcon.ContextMenuStrip = _menu;
            _trayIcon.Text = T("Init");
            _trayIcon.Visible = true;
            _trayIcon.DoubleClick += OnNextClick;

            LoadConfig();

            Thread worker = new Thread(WorkerLoop);
            worker.IsBackground = true;
            worker.Start();

            bool hasValidFolder = false;
            lock (_lockObj)
            {
                for (int i = 0; i < _folders.Count; i++)
                {
                    if (Directory.Exists(_folders[i]))
                    {
                        hasValidFolder = true;
                        break;
                    }
                }
            }

            if (hasValidFolder)
            {
                StartScanAsync(true);
            }
            else
            {
                UpdateTrayText(T("NoFolder"));
                _canvas.BeginInvoke(new Action(delegate { PromptFolderSelection(false); }));
            }
        }

        private string GetActiveLang()
        {
            lock (_lockObj) { return _activeLang; }
        }

        private string T(string key)
        {
            return I18n.T(GetActiveLang(), key);
        }

        private string FormatIntervalText(int ms)
        {
            string lang = GetActiveLang();
            if (ms % 60000 == 0) return (ms / 60000).ToString() + I18n.T(lang, "UnitMin");
            if (ms % 1000 == 0) return (ms / 1000).ToString() + I18n.T(lang, "UnitSec");
            return (ms / 1000.0).ToString("0.#", CultureInfo.InvariantCulture) + I18n.T(lang, "UnitSec");
        }

        private void ApplyLanguageToUi()
        {
            bool paused;
            string langSetting;
            lock (_lockObj)
            {
                paused = _paused;
                langSetting = _languageSetting;
            }

            _miPause.Text = paused ? T("Resume") : T("Pause");
            _miNext.Text = T("Next");
            _miChangeFolder.Text = T("ChangeFolder");
            _miAppendFolder.Text = T("AppendFolder");
            _miOpenConfig.Text = T("OpenConfig");
            _miReload.Text = T("Reload");
            _miResetProgress.Text = T("ResetProgress");
            _miLocate.Text = T("Locate");
            _miPauseWhenCovered.Text = T("PauseCovered");
            _miLangRoot.Text = T("LangMenu");
            _miLangAuto.Text = T("LangAuto");
            _miExit.Text = T("Exit");

            bool isAuto = string.Equals(langSetting, "auto", StringComparison.OrdinalIgnoreCase);
            _miLangAuto.Checked = isAuto;
            for (int i = 0; i < _langItems.Count; i++)
            {
                string code = (string)_langItems[i].Tag;
                _langItems[i].Checked = !isAuto && string.Equals(langSetting, code, StringComparison.OrdinalIgnoreCase);
            }

            UpdateIntervalMenuState();
            UpdateTransitionMenuState();
            RefreshStatusTooltip();
        }

        private void SetLanguageSetting(string langSetting)
        {
            string resolved = I18n.Resolve(langSetting);
            lock (_lockObj)
            {
                _languageSetting = string.IsNullOrEmpty(langSetting) ? "auto" : langSetting;
                _activeLang = resolved;
            }
            ApplyLanguageToUi();
            SaveConfig();
        }

        private static bool IsSupportedExt(string ext)
        {
            return !string.IsNullOrEmpty(ext) && SupportedExts.Contains(ext);
        }

        private void UpdateIntervalMenuState()
        {
            int curMs;
            lock (_lockObj) { curMs = _intervalMs; }

            string label = FormatIntervalText(curMs);
            _miIntervalRoot.Text = string.Format(T("IntervalMenu"), label);

            bool matchedPreset = false;
            for (int i = 0; i < _intervalPresetItems.Count; i++)
            {
                ToolStripMenuItem item = _intervalPresetItems[i];
                int presetMs = (int)item.Tag;
                item.Text = FormatIntervalText(presetMs);
                bool isMatch = (presetMs == curMs);
                item.Checked = isMatch;
                if (isMatch) matchedPreset = true;
            }

            _miCustomInterval.Checked = !matchedPreset;
            _miCustomInterval.Text = matchedPreset ? T("CustomSec") : string.Format(T("CustomSecVal"), label);
        }

        private void UpdateTransitionMenuState()
        {
            int curMs;
            lock (_lockObj) { curMs = _transitionMs; }

            _miTransRoot.Text = string.Format(T("TransMenu"), FormatIntervalText(curMs));
            for (int i = 0; i < _transPresetItems.Count; i++)
            {
                ToolStripMenuItem item = _transPresetItems[i];
                int presetMs = (int)item.Tag;
                item.Text = T(TransitionPresetKeys[i]);
                item.Checked = (presetMs == curMs);
            }
        }

        private void SetIntervalMs(int ms)
        {
            if (ms < 800) ms = 800;
            lock (_lockObj)
            {
                _intervalMs = ms;
                _resetWaitTimer = true;
            }
            UpdateIntervalMenuState();
            SaveConfig();
            _wakeEvent.Set();
        }

        private void SetTransitionMs(int ms)
        {
            if (ms < 300) ms = 300;
            if (ms > 3500) ms = 3500;
            lock (_lockObj)
            {
                _transitionMs = ms;
            }
            UpdateTransitionMenuState();
            SaveConfig();
        }

        private void OnCustomIntervalClick(object sender, EventArgs e)
        {
            int curMs;
            lock (_lockObj) { curMs = _intervalMs; }
            int curSec = (int)Math.Round(curMs / 1000.0);
            if (curSec < 1) curSec = 1;
            if (curSec > 86400) curSec = 86400;

            using (Form dlg = new Form())
            {
                dlg.Text = T("DlgCustomTitle");
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.ShowInTaskbar = false;
                dlg.TopMost = true;
                dlg.StartPosition = FormStartPosition.CenterScreen;
                dlg.ClientSize = new Size(300, 118);

                Label lbl = new Label();
                lbl.Text = T("DlgCustomPrompt");
                lbl.Location = new Point(16, 16);
                lbl.AutoSize = true;

                NumericUpDown num = new NumericUpDown();
                num.Minimum = 1;
                num.Maximum = 86400;
                num.DecimalPlaces = 0;
                num.Value = curSec;
                num.Location = new Point(16, 42);
                num.Width = 266;

                Button btnOk = new Button();
                btnOk.Text = T("Ok");
                btnOk.DialogResult = DialogResult.OK;
                btnOk.Location = new Point(122, 78);
                btnOk.Width = 76;

                Button btnCancel = new Button();
                btnCancel.Text = T("Cancel");
                btnCancel.DialogResult = DialogResult.Cancel;
                btnCancel.Location = new Point(206, 78);
                btnCancel.Width = 76;

                dlg.Controls.Add(lbl);
                dlg.Controls.Add(num);
                dlg.Controls.Add(btnOk);
                dlg.Controls.Add(btnCancel);
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    SetIntervalMs((int)num.Value * 1000);
                }
            }
        }

        private void AppendPlayedHistory(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            lock (_historyLock)
            {
                try
                {
                    File.AppendAllText(_historyPath, path + Environment.NewLine, Utf8NoBom);
                }
                catch { }
            }
        }

        private void ClearPlayedHistory()
        {
            lock (_historyLock)
            {
                try
                {
                    File.WriteAllText(_historyPath, string.Empty, Utf8NoBom);
                }
                catch { }
            }
        }

        private HashSet<string> LoadPlayedHistory()
        {
            HashSet<string> played = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            lock (_historyLock)
            {
                try
                {
                    if (File.Exists(_historyPath))
                    {
                        foreach (string line in File.ReadLines(_historyPath, Encoding.UTF8))
                        {
                            string trimmed = line.Trim();
                            if (trimmed.Length > 0) played.Add(trimmed);
                        }
                    }
                }
                catch { }
            }
            return played;
        }

        private void LoadConfig()
        {
            List<string> loadedFolders = new List<string>();
            int interval = 3000;
            int transition = 1200;
            string scaleMode = "Smart";
            bool pauseCovered = true;
            string langSetting = "auto";

            if (!File.Exists(_configPath))
            {
                SaveConfigInternal(loadedFolders, interval, transition, scaleMode, pauseCovered, langSetting);
            }
            else
            {
                try
                {
                    string[] lines = File.ReadAllLines(_configPath, Encoding.UTF8);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string line = lines[i].Trim();
                        if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                        int eq = line.IndexOf('=');
                        if (eq <= 0) continue;

                        string key = line.Substring(0, eq).Trim();
                        string val = line.Substring(eq + 1).Trim();

                        if (string.Equals(key, "Folders", StringComparison.OrdinalIgnoreCase))
                        {
                            string[] parts = val.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                            for (int j = 0; j < parts.Length; j++)
                            {
                                string p = parts[j].Trim().Trim('"');
                                if (p.Length > 0) loadedFolders.Add(p);
                            }
                        }
                        else if (string.Equals(key, "IntervalMs", StringComparison.OrdinalIgnoreCase))
                        {
                            int parsed;
                            if (int.TryParse(val, out parsed))
                            {
                                if (parsed < 800) parsed = 800;
                                interval = parsed;
                            }
                        }
                        else if (string.Equals(key, "TransitionMs", StringComparison.OrdinalIgnoreCase))
                        {
                            int parsed;
                            if (int.TryParse(val, out parsed))
                            {
                                if (parsed < 300) parsed = 300;
                                if (parsed > 3500) parsed = 3500;
                                transition = parsed;
                            }
                        }
                        else if (string.Equals(key, "ScaleMode", StringComparison.OrdinalIgnoreCase))
                        {
                            if (string.Equals(val, "Fill", StringComparison.OrdinalIgnoreCase)) scaleMode = "Fill";
                            else if (string.Equals(val, "Fit", StringComparison.OrdinalIgnoreCase)) scaleMode = "Fit";
                            else scaleMode = "Smart";
                        }
                        else if (string.Equals(key, "PauseOnFullscreen", StringComparison.OrdinalIgnoreCase)
                              || string.Equals(key, "PauseWhenCovered", StringComparison.OrdinalIgnoreCase))
                        {
                            pauseCovered = (val == "1" || string.Equals(val, "true", StringComparison.OrdinalIgnoreCase));
                        }
                        else if (string.Equals(key, "Language", StringComparison.OrdinalIgnoreCase))
                        {
                            if (val.Length > 0) langSetting = val;
                        }
                    }
                }
                catch { }
            }

            string resolvedLang = I18n.Resolve(langSetting);
            lock (_lockObj)
            {
                _folders = loadedFolders;
                _intervalMs = interval;
                _transitionMs = transition;
                _scaleMode = scaleMode;
                _pauseWhenCovered = pauseCovered;
                _languageSetting = langSetting;
                _activeLang = resolvedLang;
            }

            _miPauseWhenCovered.Checked = pauseCovered;
            ApplyLanguageToUi();
        }

        private void SaveConfig()
        {
            List<string> foldersCopy;
            int interval;
            int transition;
            string scaleMode;
            bool pauseCovered;
            string langSetting;
            lock (_lockObj)
            {
                foldersCopy = new List<string>(_folders);
                interval = _intervalMs;
                transition = _transitionMs;
                scaleMode = _scaleMode;
                pauseCovered = _pauseWhenCovered;
                langSetting = _languageSetting;
            }
            SaveConfigInternal(foldersCopy, interval, transition, scaleMode, pauseCovered, langSetting);
        }

        private void SaveConfigInternal(List<string> folders, int intervalMs, int transitionMs, string scaleMode, bool pauseWhenCovered, string langSetting)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("# FastWall Configuration (separate multiple folders with ;)");
                sb.AppendLine("Folders=" + string.Join(";", folders.ToArray()));
                sb.AppendLine("IntervalMs=" + intervalMs.ToString());
                sb.AppendLine("TransitionMs=" + transitionMs.ToString());
                sb.AppendLine("ScaleMode=" + scaleMode);
                sb.AppendLine("PauseOnFullscreen=" + (pauseWhenCovered ? "1" : "0"));
                sb.AppendLine("Language=" + (string.IsNullOrEmpty(langSetting) ? "auto" : langSetting));
                File.WriteAllText(_configPath, sb.ToString(), new UTF8Encoding(true));
            }
            catch { }
        }

        private void SetupWatchers(List<string> targetFolders)
        {
            lock (_watcherLock)
            {
                DisposeWatchersLocked();
                if (!_running) return;

                HashSet<string> unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < targetFolders.Count; i++)
                {
                    string folder = targetFolders[i];
                    if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder)) continue;
                    if (!unique.Add(folder)) continue;

                    try
                    {
                        FileSystemWatcher fsw = new FileSystemWatcher(folder);
                        fsw.IncludeSubdirectories = true;
                        fsw.NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName;
                        fsw.InternalBufferSize = 65536;
                        fsw.Created += OnWatcherCreated;
                        fsw.Renamed += OnWatcherRenamed;
                        fsw.Deleted += OnWatcherDeleted;
                        fsw.Error += OnWatcherError;
                        fsw.EnableRaisingEvents = true;
                        _watchers.Add(fsw);
                    }
                    catch { }
                }
            }
        }

        private void DisposeWatchers()
        {
            lock (_watcherLock)
            {
                DisposeWatchersLocked();
            }
        }

        private void DisposeWatchersLocked()
        {
            for (int i = 0; i < _watchers.Count; i++)
            {
                try
                {
                    _watchers[i].EnableRaisingEvents = false;
                    _watchers[i].Dispose();
                }
                catch { }
            }
            _watchers.Clear();
        }

        private void OnWatcherCreated(object sender, FileSystemEventArgs e)
        {
            if (!_running) return;
            HandleNewPath(e.FullPath);
        }

        private void OnWatcherRenamed(object sender, RenamedEventArgs e)
        {
            if (!_running) return;
            if (!string.IsNullOrEmpty(e.OldFullPath))
            {
                lock (_lockObj)
                {
                    _knownFiles.Remove(e.OldFullPath);
                }
            }
            HandleNewPath(e.FullPath);
        }

        private void OnWatcherDeleted(object sender, FileSystemEventArgs e)
        {
            if (!_running || string.IsNullOrEmpty(e.FullPath)) return;
            bool removed;
            lock (_lockObj)
            {
                removed = _knownFiles.Remove(e.FullPath);
            }
            if (removed)
            {
                ScheduleTooltipRefresh();
            }
        }

        private void OnWatcherError(object sender, ErrorEventArgs e)
        {
            if (!_running) return;
            ScheduleFallbackRescan();
        }

        private void HandleNewPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return;

            bool anyAdded = false;
            if (Directory.Exists(path))
            {
                Stack<string> dirs = new Stack<string>();
                dirs.Push(path);
                while (dirs.Count > 0)
                {
                    if (!_running) return;
                    string d = dirs.Pop();
                    try
                    {
                        foreach (string f in Directory.EnumerateFiles(d))
                        {
                            if (AddFileToPool(f)) anyAdded = true;
                        }
                    }
                    catch { }
                    try
                    {
                        foreach (string sub in Directory.EnumerateDirectories(d))
                        {
                            dirs.Push(sub);
                        }
                    }
                    catch { }
                }
            }
            else
            {
                anyAdded = AddFileToPool(path);
            }

            if (anyAdded)
            {
                ScheduleTooltipRefresh();
            }
        }

        private bool AddFileToPool(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            string ext = Path.GetExtension(path);
            if (!IsSupportedExt(ext)) return false;

            bool added = false;
            bool wasEmpty = false;
            lock (_lockObj)
            {
                if (_knownFiles.Add(path))
                {
                    wasEmpty = (_knownFiles.Count == 1);
                    if (_unplayed == null) _unplayed = new List<string>();
                    int start = _index;
                    if (start < 0 || start > _unplayed.Count) start = _unplayed.Count;
                    int swapPos = _rng.Next(start, _unplayed.Count + 1);
                    if (swapPos == _unplayed.Count)
                    {
                        _unplayed.Add(path);
                    }
                    else
                    {
                        _unplayed.Add(_unplayed[swapPos]);
                        _unplayed[swapPos] = path;
                    }
                    added = true;
                }
            }

            if (wasEmpty && added)
            {
                ThreadPool.QueueUserWorkItem(delegate
                {
                    Thread.Sleep(300);
                    if (_running) TriggerNext();
                });
            }
            return added;
        }

        private void ScheduleTooltipRefresh()
        {
            if (!_running) return;
            try { _tooltipTimer.Change(500, Timeout.Infinite); } catch { }
        }

        private void OnTooltipTimerCallback(object state)
        {
            if (!_running) return;
            RefreshStatusTooltip();
        }

        private void ScheduleFallbackRescan()
        {
            if (!_running) return;
            try { _rescanTimer.Change(2000, Timeout.Infinite); } catch { }
        }

        private void OnRescanTimerCallback(object state)
        {
            if (!_running) return;
            StartScanAsync(false);
        }

        private void StartScanAsync(bool switchImmediately)
        {
            int version = Interlocked.Increment(ref _scanVersion);
            List<string> targetFolders;
            lock (_lockObj)
            {
                targetFolders = new List<string>(_folders);
            }

            UpdateTrayText(T("Scanning"));

            ThreadPool.QueueUserWorkItem(delegate
            {
                HashSet<string> playedSet = LoadPlayedHistory();
                HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                List<string> unplayed = new List<string>();
                Stack<string> dirs = new Stack<string>();

                for (int i = 0; i < targetFolders.Count; i++)
                {
                    if (Directory.Exists(targetFolders[i]))
                    {
                        dirs.Push(targetFolders[i]);
                    }
                }

                while (dirs.Count > 0)
                {
                    if (version != _scanVersion || !_running) return;
                    string currentDir = dirs.Pop();

                    try
                    {
                        foreach (string file in Directory.EnumerateFiles(currentDir))
                        {
                            string ext = Path.GetExtension(file);
                            if (IsSupportedExt(ext) && seen.Add(file))
                            {
                                if (!playedSet.Contains(file))
                                {
                                    unplayed.Add(file);
                                }
                            }
                        }
                    }
                    catch { }

                    try
                    {
                        foreach (string subDir in Directory.EnumerateDirectories(currentDir))
                        {
                            dirs.Push(subDir);
                        }
                    }
                    catch { }
                }

                playedSet.Clear();
                playedSet = null;

                if (version != _scanVersion || !_running) return;

                if (seen.Count > 0 && unplayed.Count == 0)
                {
                    ClearPlayedHistory();
                    unplayed = new List<string>(seen);
                }

                ShuffleList(unplayed);

                string lastCur;
                lock (_lockObj) { lastCur = _currentPath; }
                AvoidImmediateRepeat(unplayed, lastCur);

                lock (_lockObj)
                {
                    _knownFiles = seen;
                    _unplayed = unplayed;
                    _index = 0;
                }

                SetupWatchers(targetFolders);
                TrimMemory();
                RefreshStatusTooltip();

                if (switchImmediately && seen.Count > 0)
                {
                    TriggerNext();
                }
            });
        }

        private static void ShuffleList(List<string> list)
        {
            Random localRng = new Random(Guid.NewGuid().GetHashCode());
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = localRng.Next(i + 1);
                string tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }

        private static void AvoidImmediateRepeat(List<string> list, string lastPath)
        {
            if (list == null || list.Count <= 1 || string.IsNullOrEmpty(lastPath)) return;
            if (string.Equals(list[0], lastPath, StringComparison.OrdinalIgnoreCase))
            {
                Random localRng = new Random(Guid.NewGuid().GetHashCode());
                int swapIdx = localRng.Next(1, list.Count);
                string tmp = list[0];
                list[0] = list[swapIdx];
                list[swapIdx] = tmp;
            }
        }

        private void WorkerLoop()
        {
            GdiSurface currentSurf = null;
            int cycleCount = 0;

            try
            {
                while (_running)
                {
                    int waitMs;
                    int transMs;
                    string scaleMode;
                    bool wasAutoPaused;
                    lock (_lockObj)
                    {
                        waitMs = _intervalMs;
                        transMs = _transitionMs;
                        scaleMode = _scaleMode;
                        wasAutoPaused = _autoPaused;
                    }

                    int effectiveTransMs = Math.Min(transMs, Math.Max(300, (int)(waitMs * 0.72)));
                    int sleepMs = wasAutoPaused ? 1000 : (waitMs - effectiveTransMs);
                    if (sleepMs < 250) sleepMs = 250;

                    _wakeEvent.WaitOne(sleepMs);
                    if (!_running) break;

                    bool forceNext;
                    bool resetWait;
                    bool isPaused;
                    bool pauseCovered;
                    lock (_lockObj)
                    {
                        forceNext = _forceNext;
                        _forceNext = false;
                        resetWait = _resetWaitTimer;
                        _resetWaitTimer = false;
                        isPaused = _paused;
                        pauseCovered = _pauseWhenCovered;
                        waitMs = _intervalMs;
                        transMs = _transitionMs;
                        scaleMode = _scaleMode;
                    }

                    if (resetWait && !forceNext) continue;

                    if (!forceNext)
                    {
                        if (isPaused) continue;

                        bool covered = pauseCovered && IsDesktopCovered();
                        bool stateChanged = false;
                        lock (_lockObj)
                        {
                            if (_autoPaused != covered)
                            {
                                _autoPaused = covered;
                                stateChanged = true;
                            }
                        }
                        if (stateChanged) RefreshStatusTooltip();
                        if (covered) continue;
                    }

                    effectiveTransMs = Math.Min(transMs, Math.Max(300, (int)(waitMs * 0.72)));

                    string nextPath = null;
                    Bitmap nextBmp = null;
                    for (int attempt = 0; attempt < 15 && _running; attempt++)
                    {
                        nextPath = GetNextExistingImage();
                        if (nextPath == null) break;
                        nextBmp = RenderWallpaperBitmap(nextPath, _canvas.CanvasWidth, _canvas.CanvasHeight, scaleMode);
                        if (nextBmp != null) break;
                    }

                    if (nextBmp == null || !_running)
                    {
                        if (nextBmp != null) nextBmp.Dispose();
                        continue;
                    }

                    GdiSurface nextSurf = null;
                    try
                    {
                        nextSurf = new GdiSurface(nextBmp);
                        nextBmp.Dispose();
                        nextBmp = null;

                        if (currentSurf == null)
                        {
                            using (Bitmap blackBmp = new Bitmap(_canvas.CanvasWidth, _canvas.CanvasHeight, PixelFormat.Format32bppRgb))
                            using (GdiSurface blackSurf = new GdiSurface(blackBmp))
                            {
                                AnimateCrossfade(blackSurf, nextSurf, Math.Min(effectiveTransMs, 700));
                            }
                        }
                        else
                        {
                            AnimateCrossfade(currentSurf, nextSurf, effectiveTransMs);
                        }

                        if (currentSurf != null) currentSurf.Dispose();
                        currentSurf = nextSurf;
                        nextSurf = null;

                        lock (_lockObj) { _currentPath = nextPath; }
                        AppendPlayedHistory(nextPath);
                        RefreshStatusTooltip();
                    }
                    finally
                    {
                        if (nextBmp != null) nextBmp.Dispose();
                        if (nextSurf != null) nextSurf.Dispose();
                    }

                    cycleCount++;
                    if (cycleCount % 12 == 0)
                    {
                        TrimMemory();
                    }
                }
            }
            finally
            {
                if (currentSurf != null) currentSurf.Dispose();
            }
        }

        private void AnimateCrossfade(GdiSurface fromSurf, GdiSurface toSurf, int durationMs)
        {
            Stopwatch sw = Stopwatch.StartNew();
            int lastAlpha = -1;
            double lastRenderMs = -100.0;

            while (_running)
            {
                double now = sw.Elapsed.TotalMilliseconds;
                double p = now / durationMs;
                if (p >= 1.0) break;

                if (now - lastRenderMs >= 10.0 || lastAlpha < 0)
                {
                    double e = CosineEase(p);
                    byte alpha = (byte)Math.Round(e * 255.0);
                    if (alpha != lastAlpha)
                    {
                        _canvas.RenderFrame(fromSurf, toSurf, alpha);
                        lastAlpha = alpha;
                        lastRenderMs = now;
                    }
                }

                bool flushed = false;
                try
                {
                    if (NativeMethods.DwmFlush() == 0)
                    {
                        flushed = true;
                    }
                }
                catch { }

                if (!flushed)
                {
                    Thread.Sleep(15);
                }
            }

            if (_running) _canvas.RenderFrame(toSurf, null, 0);
        }

        private static double CosineEase(double t)
        {
            if (t <= 0.0) return 0.0;
            if (t >= 1.0) return 1.0;
            return 0.5 - 0.5 * Math.Cos(Math.PI * t);
        }

        private static Bitmap RenderWallpaperBitmap(string path, int canvasW, int canvasH, string scaleMode)
        {
            try
            {
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Image raw = Image.FromStream(fs, false, false))
                {
                    ApplyExifOrientation(raw);

                    Bitmap output = new Bitmap(canvasW, canvasH, PixelFormat.Format32bppRgb);
                    using (Graphics g = Graphics.FromImage(output))
                    {
                        g.Clear(Color.Black);
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.SmoothingMode = SmoothingMode.HighQuality;

                        Rectangle vs = SystemInformation.VirtualScreen;
                        Screen[] screens = Screen.AllScreens;
                        for (int i = 0; i < screens.Length; i++)
                        {
                            Rectangle b = screens[i].Bounds;
                            Rectangle dst = new Rectangle(b.X - vs.Left, b.Y - vs.Top, b.Width, b.Height);
                            DrawImageToRect(g, raw, dst, scaleMode);
                        }
                    }
                    return output;
                }
            }
            catch
            {
                return null;
            }
        }

        private static void DrawImageToRect(Graphics g, Image src, Rectangle dst, string scaleMode)
        {
            double srcRatio = (double)src.Width / src.Height;
            double dstRatio = (double)dst.Width / dst.Height;
            double ratioDiff = srcRatio / dstRatio;

            bool useFill = string.Equals(scaleMode, "Fill", StringComparison.OrdinalIgnoreCase)
                || (string.Equals(scaleMode, "Smart", StringComparison.OrdinalIgnoreCase) && ratioDiff >= 0.72 && ratioDiff <= 1.40);

            using (ImageAttributes ia = new ImageAttributes())
            {
                ia.SetWrapMode(WrapMode.TileFlipXY);

                if (useFill)
                {
                    Rectangle srcCrop = GetCoverCropRect(src.Width, src.Height, dst.Width, dst.Height);
                    g.DrawImage(src, dst, srcCrop.X, srcCrop.Y, srcCrop.Width, srcCrop.Height, GraphicsUnit.Pixel, ia);
                }
                else
                {
                    int bw = Math.Max(96, dst.Width / 8);
                    int bh = Math.Max(54, dst.Height / 8);
                    using (Bitmap tiny = new Bitmap(bw, bh, PixelFormat.Format32bppRgb))
                    {
                        using (Graphics tg = Graphics.FromImage(tiny))
                        {
                            tg.InterpolationMode = InterpolationMode.HighQualityBilinear;
                            tg.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            Rectangle bgCrop = GetCoverCropRect(src.Width, src.Height, dst.Width, dst.Height);
                            tg.DrawImage(src, new Rectangle(0, 0, bw, bh), bgCrop.X, bgCrop.Y, bgCrop.Width, bgCrop.Height, GraphicsUnit.Pixel, ia);
                        }
                        ApplyFastBoxBlur(tiny, 4, 2);
                        g.DrawImage(tiny, dst, 0, 0, bw, bh, GraphicsUnit.Pixel, ia);
                    }

                    using (SolidBrush dim = new SolidBrush(Color.FromArgb(48, 0, 0, 0)))
                    {
                        g.FillRectangle(dim, dst);
                    }

                    double scale = Math.Min((double)dst.Width / src.Width, (double)dst.Height / src.Height);
                    int drawW = (int)Math.Round(src.Width * scale);
                    int drawH = (int)Math.Round(src.Height * scale);
                    int drawX = dst.X + (dst.Width - drawW) / 2;
                    int drawY = dst.Y + (dst.Height - drawH) / 2;
                    g.DrawImage(src, new Rectangle(drawX, drawY, drawW, drawH), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel, ia);
                }
            }
        }

        private static Rectangle GetCoverCropRect(int srcW, int srcH, int dstW, int dstH)
        {
            double srcRatio = (double)srcW / srcH;
            double dstRatio = (double)dstW / dstH;
            if (srcRatio > dstRatio)
            {
                int cropW = (int)Math.Round(srcH * dstRatio);
                int x = (srcW - cropW) / 2;
                return new Rectangle(x, 0, cropW, srcH);
            }
            else
            {
                int cropH = (int)Math.Round(srcW / dstRatio);
                int y = (srcH - cropH) / 2;
                return new Rectangle(0, y, srcW, cropH);
            }
        }

        private static void ApplyFastBoxBlur(Bitmap bmp, int radius, int passes)
        {
            int w = bmp.Width;
            int h = bmp.Height;
            if (w < 2 || h < 2 || radius < 1) return;

            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppRgb);
            try
            {
                int stride = data.Stride;
                if (stride <= 0) return;

                byte[] src = new byte[stride * h];
                byte[] dst = new byte[stride * h];
                Marshal.Copy(data.Scan0, src, 0, src.Length);

                int div = radius * 2 + 1;

                for (int pass = 0; pass < passes; pass++)
                {
                    for (int y = 0; y < h; y++)
                    {
                        int row = y * stride;
                        int sumB = 0, sumG = 0, sumR = 0;
                        for (int k = -radius; k <= radius; k++)
                        {
                            int cx = k < 0 ? 0 : (k >= w ? w - 1 : k);
                            int idx = row + cx * 4;
                            sumB += src[idx];
                            sumG += src[idx + 1];
                            sumR += src[idx + 2];
                        }
                        for (int x = 0; x < w; x++)
                        {
                            int outIdx = row + x * 4;
                            dst[outIdx] = (byte)(sumB / div);
                            dst[outIdx + 1] = (byte)(sumG / div);
                            dst[outIdx + 2] = (byte)(sumR / div);
                            dst[outIdx + 3] = 255;

                            int addX = x + radius + 1;
                            if (addX >= w) addX = w - 1;
                            int remX = x - radius;
                            if (remX < 0) remX = 0;

                            int addIdx = row + addX * 4;
                            int remIdx = row + remX * 4;
                            sumB += src[addIdx] - src[remIdx];
                            sumG += src[addIdx + 1] - src[remIdx + 1];
                            sumR += src[addIdx + 2] - src[remIdx + 2];
                        }
                    }

                    for (int x = 0; x < w; x++)
                    {
                        int col = x * 4;
                        int sumB = 0, sumG = 0, sumR = 0;
                        for (int k = -radius; k <= radius; k++)
                        {
                            int cy = k < 0 ? 0 : (k >= h ? h - 1 : k);
                            int idx = cy * stride + col;
                            sumB += dst[idx];
                            sumG += dst[idx + 1];
                            sumR += dst[idx + 2];
                        }
                        for (int y = 0; y < h; y++)
                        {
                            int outIdx = y * stride + col;
                            src[outIdx] = (byte)(sumB / div);
                            src[outIdx + 1] = (byte)(sumG / div);
                            src[outIdx + 2] = (byte)(sumR / div);
                            src[outIdx + 3] = 255;

                            int addY = y + radius + 1;
                            if (addY >= h) addY = h - 1;
                            int remY = y - radius;
                            if (remY < 0) remY = 0;

                            int addIdx = addY * stride + col;
                            int remIdx = remY * stride + col;
                            sumB += dst[addIdx] - dst[remIdx];
                            sumG += dst[addIdx + 1] - dst[remIdx + 1];
                            sumR += dst[addIdx + 2] - dst[remIdx + 2];
                        }
                    }
                }

                Marshal.Copy(src, 0, data.Scan0, src.Length);
            }
            finally
            {
                bmp.UnlockBits(data);
            }
        }

        private static void ApplyExifOrientation(Image img)
        {
            try
            {
                int[] ids = img.PropertyIdList;
                bool hasOrient = false;
                for (int i = 0; i < ids.Length; i++)
                {
                    if (ids[i] == 0x0112) { hasOrient = true; break; }
                }
                if (!hasOrient) return;

                PropertyItem prop = img.GetPropertyItem(0x0112);
                if (prop == null || prop.Value == null || prop.Value.Length < 2) return;
                ushort val = BitConverter.ToUInt16(prop.Value, 0);
                if (val == 3) img.RotateFlip(RotateFlipType.Rotate180FlipNone);
                else if (val == 6) img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                else if (val == 8) img.RotateFlip(RotateFlipType.Rotate270FlipNone);
            }
            catch { }
        }

        private string GetNextExistingImage()
        {
            for (int attempt = 0; attempt < 30; attempt++)
            {
                string candidate = null;
                bool needClearHistory = false;

                lock (_lockObj)
                {
                    if (_knownFiles == null || _knownFiles.Count == 0) return null;

                    if (_unplayed == null || _index >= _unplayed.Count)
                    {
                        _unplayed = new List<string>(_knownFiles);
                        for (int i = _unplayed.Count - 1; i > 0; i--)
                        {
                            int j = _rng.Next(i + 1);
                            string tmp = _unplayed[i];
                            _unplayed[i] = _unplayed[j];
                            _unplayed[j] = tmp;
                        }
                        if (_unplayed.Count > 1 && !string.IsNullOrEmpty(_currentPath) && string.Equals(_unplayed[0], _currentPath, StringComparison.OrdinalIgnoreCase))
                        {
                            int swapIdx = _rng.Next(1, _unplayed.Count);
                            string tmp = _unplayed[0];
                            _unplayed[0] = _unplayed[swapIdx];
                            _unplayed[swapIdx] = tmp;
                        }
                        _index = 0;
                        needClearHistory = true;
                    }

                    if (_unplayed.Count == 0) return null;
                    candidate = _unplayed[_index];
                    _index++;
                }

                if (needClearHistory)
                {
                    ClearPlayedHistory();
                }

                if (candidate != null && File.Exists(candidate))
                {
                    try
                    {
                        if (new FileInfo(candidate).Length > 0) return candidate;
                    }
                    catch { }
                }
                else if (candidate != null)
                {
                    lock (_lockObj) { _knownFiles.Remove(candidate); }
                }
            }
            return null;
        }

        private static bool IsDesktopCovered()
        {
            try
            {
                int state;
                if (NativeMethods.SHQueryUserNotificationState(out state) == 0)
                {
                    if (state == 1 || state == 2 || state == 3 || state == 4) return true;
                }
            }
            catch { }

            try
            {
                Screen[] screens = Screen.AllScreens;
                if (screens == null || screens.Length == 0) return false;

                bool[] covered = new bool[screens.Length];
                int coveredCount = 0;

                NativeMethods.EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
                {
                    if (!NativeMethods.IsWindowVisible(hWnd)) return true;

                    if (NativeMethods.FindWindowEx(hWnd, IntPtr.Zero, "SHELLDLL_DefView", IntPtr.Zero) != IntPtr.Zero)
                    {
                        return false;
                    }

                    if (NativeMethods.IsIconic(hWnd)) return true;

                    uint pid;
                    NativeMethods.GetWindowThreadProcessId(hWnd, out pid);
                    if (pid == SelfPid) return true;

                    int cloaked = 0;
                    try
                    {
                        if (NativeMethods.DwmGetWindowAttribute(hWnd, NativeMethods.DWMWA_CLOAKED, out cloaked, 4) == 0 && cloaked != 0)
                        {
                            return true;
                        }
                    }
                    catch { }

                    long exStyle = NativeMethods.GetWindowLongPtr(hWnd, NativeMethods.GWL_EXSTYLE).ToInt64();
                    if ((exStyle & (0x00000080L | 0x00000020L | 0x08000000L)) != 0) return true;

                    if ((exStyle & 0x00080000L) != 0)
                    {
                        uint crKey;
                        byte alpha;
                        uint flags;
                        if (NativeMethods.GetLayeredWindowAttributes(hWnd, out crKey, out alpha, out flags))
                        {
                            if ((flags & NativeMethods.LWA_ALPHA) != 0 && alpha < 200) return true;
                        }
                    }

                    StringBuilder cls = new StringBuilder(64);
                    NativeMethods.GetClassName(hWnd, cls, cls.Capacity);
                    string className = cls.ToString();
                    if (className == "Progman"
                        || className == "WorkerW"
                        || className == "Shell_TrayWnd"
                        || className == "Shell_SecondaryTrayWnd"
                        || className == "Windows.UI.Core.CoreWindow")
                    {
                        return true;
                    }

                    NativeMethods.RECT r;
                    if (!NativeMethods.GetWindowRect(hWnd, out r)) return true;
                    if (r.Right <= r.Left || r.Bottom <= r.Top) return true;

                    for (int i = 0; i < screens.Length; i++)
                    {
                        if (covered[i]) continue;
                        Rectangle wa = screens[i].WorkingArea;
                        int il = Math.Max(r.Left, wa.Left);
                        int it = Math.Max(r.Top, wa.Top);
                        int ir = Math.Min(r.Right, wa.Right);
                        int ib = Math.Min(r.Bottom, wa.Bottom);
                        if (ir > il && ib > it)
                        {
                            long interArea = (long)(ir - il) * (long)(ib - it);
                            long workArea = (long)wa.Width * (long)wa.Height;
                            if (workArea > 0 && interArea * 100 >= workArea * 85)
                            {
                                covered[i] = true;
                                coveredCount++;
                            }
                        }
                    }

                    return coveredCount < screens.Length;
                }, IntPtr.Zero);

                return coveredCount >= screens.Length;
            }
            catch
            {
                return false;
            }
        }

        private static void TrimMemory()
        {
            try
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                NativeMethods.SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, (IntPtr)(-1), (IntPtr)(-1));
            }
            catch { }
        }

        private void TriggerNext()
        {
            lock (_lockObj) { _forceNext = true; }
            _wakeEvent.Set();
        }

        private void RefreshStatusTooltip()
        {
            int total;
            int remaining;
            bool paused;
            bool autoPaused;
            lock (_lockObj)
            {
                total = _knownFiles != null ? _knownFiles.Count : 0;
                remaining = (_unplayed != null && _unplayed.Count > _index) ? (_unplayed.Count - _index) : 0;
                paused = _paused;
                autoPaused = _autoPaused;
            }
            int played = total - remaining;
            if (played < 0) played = 0;
            if (played > total) played = total;
            string status = paused ? T("StPaused") : (autoPaused ? T("StAutoPaused") : T("StRunning"));
            UpdateTrayText(string.Format("FastWall - {0}/{1} [{2}]", played, total, status));
        }

        private void UpdateTrayText(string text)
        {
            if (text.Length > 63) text = text.Substring(0, 63);
            if (_canvas.InvokeRequired)
            {
                try
                {
                    _canvas.BeginInvoke(new Action(delegate
                    {
                        if (_running && _trayIcon != null) _trayIcon.Text = text;
                    }));
                }
                catch { }
            }
            else
            {
                if (_running && _trayIcon != null) _trayIcon.Text = text;
            }
        }

        private void PromptFolderSelection(bool append)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = append ? T("DlgAppendFolder") : T("DlgChangeFolder");
                dlg.ShowNewFolderButton = false;

                lock (_lockObj)
                {
                    if (_folders.Count > 0 && Directory.Exists(_folders[0]))
                    {
                        dlg.SelectedPath = _folders[0];
                    }
                }

                if (dlg.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(dlg.SelectedPath))
                {
                    string selected = dlg.SelectedPath;
                    lock (_lockObj)
                    {
                        if (!append)
                        {
                            _folders.Clear();
                            _folders.Add(selected);
                        }
                        else
                        {
                            bool exists = false;
                            for (int i = 0; i < _folders.Count; i++)
                            {
                                if (string.Equals(_folders[i], selected, StringComparison.OrdinalIgnoreCase))
                                {
                                    exists = true;
                                    break;
                                }
                            }
                            if (!exists) _folders.Add(selected);
                        }
                    }

                    SaveConfig();
                    StartScanAsync(true);
                }
            }
        }

        private void OnTogglePause(object sender, EventArgs e)
        {
            bool nowPaused;
            lock (_lockObj)
            {
                _paused = !_paused;
                nowPaused = _paused;
            }
            _miPause.Text = nowPaused ? T("Resume") : T("Pause");
            RefreshStatusTooltip();
            if (!nowPaused) _wakeEvent.Set();
        }

        private void OnNextClick(object sender, EventArgs e)
        {
            TriggerNext();
        }

        private void OnChangeFolder(object sender, EventArgs e)
        {
            PromptFolderSelection(false);
        }

        private void OnAppendFolder(object sender, EventArgs e)
        {
            PromptFolderSelection(true);
        }

        private void OnOpenConfig(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(_configPath)) SaveConfig();
                Process.Start("notepad.exe", "\"" + _configPath + "\"");
            }
            catch { }
        }

        private void OnReloadClick(object sender, EventArgs e)
        {
            LoadConfig();
            StartScanAsync(true);
        }

        private void OnResetProgress(object sender, EventArgs e)
        {
            ClearPlayedHistory();
            StartScanAsync(true);
        }

        private void OnLocateCurrent(object sender, EventArgs e)
        {
            string cur;
            lock (_lockObj) { cur = _currentPath; }
            if (!string.IsNullOrEmpty(cur) && File.Exists(cur))
            {
                try
                {
                    Process.Start("explorer.exe", "/select,\"" + cur + "\"");
                }
                catch { }
            }
        }

        private void OnTogglePauseWhenCovered(object sender, EventArgs e)
        {
            bool newState;
            lock (_lockObj)
            {
                _pauseWhenCovered = !_pauseWhenCovered;
                newState = _pauseWhenCovered;
                if (!newState) _autoPaused = false;
            }
            _miPauseWhenCovered.Checked = newState;
            SaveConfig();
            RefreshStatusTooltip();
            if (!newState) _wakeEvent.Set();
        }

        private void OnExitClick(object sender, EventArgs e)
        {
            _running = false;
            DisposeWatchers();
            try { _tooltipTimer.Dispose(); } catch { }
            try { _rescanTimer.Dispose(); } catch { }
            _wakeEvent.Set();
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _menu.Dispose();
            _canvas.Close();
            _canvas.Dispose();
            Application.Exit();
        }
    }
}