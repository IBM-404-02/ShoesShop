#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#include <io.h>

#include <chrono>
#include <cstdio>
#include <filesystem>
#include <iostream>

struct WindowSearch
{
    DWORD processId;
    HWND window = nullptr;
};

BOOL CALLBACK FindVisibleWindow(HWND window, LPARAM data)
{
    auto& search = *reinterpret_cast<WindowSearch*>(data);
    DWORD ownerProcess = 0;
    GetWindowThreadProcessId(window, &ownerProcess);
    if (ownerProcess != search.processId || !IsWindowVisible(window) ||
        GetWindow(window, GW_OWNER) != nullptr || GetWindowTextLengthW(window) == 0)
        return TRUE;

    search.window = window;
    return FALSE;
}

int Finish(int code)
{
    if (_isatty(_fileno(stdin)))
    {
        std::cout << "Press Enter to close the monitor.\n";
        std::cin.get();
    }
    return code;
}

int main()
{
    wchar_t filename[MAX_PATH];
    const DWORD length = GetModuleFileNameW(nullptr, filename, MAX_PATH);
    if (length == 0 || length >= MAX_PATH)
    {
        std::cerr << "Cannot find the monitor directory.\n";
        return Finish(1);
    }

    const auto directory = std::filesystem::path(filename).parent_path();
    const auto application = directory / L"ShoesShop.exe";
    STARTUPINFOW startup{};
    startup.cb = sizeof(startup);
    PROCESS_INFORMATION process{};

    using Clock = std::chrono::steady_clock;
    const auto start = Clock::now();
    if (!CreateProcessW(application.c_str(), nullptr, nullptr, nullptr, FALSE,
        0, nullptr, directory.c_str(), &startup, &process))
    {
        std::cerr << "Cannot launch ShoesShop.exe. Windows error: " << GetLastError() << '\n';
        return Finish(1);
    }
    CloseHandle(process.hThread);
    std::cout << "ShoesShop PID: " << process.dwProcessId << '\n';

    WindowSearch search{ process.dwProcessId };
    int result = 2;
    while (Clock::now() - start < std::chrono::seconds(15))
    {
        EnumWindows(FindVisibleWindow, reinterpret_cast<LPARAM>(&search));
        if (search.window != nullptr)
        {
            const auto elapsed = std::chrono::duration_cast<std::chrono::milliseconds>(Clock::now() - start);
            std::cout << "Login window appeared after " << elapsed.count() << " ms.\n";
            result = 0;
            break;
        }

        if (WaitForSingleObject(process.hProcess, 15) == WAIT_OBJECT_0)
        {
            std::cerr << "ShoesShop closed before its login window appeared.\n";
            result = 1;
            break;
        }
    }

    if (result == 2)
        std::cerr << "No ShoesShop window appeared within 15 seconds.\n";

    CloseHandle(process.hProcess);
    return Finish(result);
}
