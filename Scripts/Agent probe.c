#define WIN32_LEAN_AND_MEAN
#include <windows.h>

static void message(const char *text, DWORD length) {
    DWORD written;
    WriteFile(GetStdHandle(STD_OUTPUT_HANDLE), text, length, &written, NULL);
}
#define MESSAGE(text) message(text, (DWORD)(sizeof(text) - 1))

void mainCRTStartup(void) {
    static WCHAR path[32768];
    static WCHAR command[32780];
    static STARTUPINFOW startup;
    static PROCESS_INFORMATION process;
    DWORD length, result, exit_code;
    unsigned int i;
    volatile WCHAR *destination = command;
    const volatile WCHAR *source = path;

    SetErrorMode(SEM_FAILCRITICALERRORS | SEM_NOGPFAULTERRORBOX | SEM_NOOPENFILEERRORBOX);
    length = GetEnvironmentVariableW(L"VOS_AGENT_PATH", path, 32768);
    if (length == 0 || length >= 32768) {
        MESSAGE("Agent probe: executable path is missing or too long.\r\n");
        ExitProcess(1);
    }
    command[0] = L'"';
    for (i = 0; i < length; ++i) destination[i + 1] = source[i];
    command[length + 1] = L'"';
    command[length + 2] = L' ';
    command[length + 3] = L'-';
    command[length + 4] = L'-';
    command[length + 5] = L'v';
    command[length + 6] = L'e';
    command[length + 7] = L'r';
    command[length + 8] = L's';
    command[length + 9] = L'i';
    command[length + 10] = L'o';
    command[length + 11] = L'n';
    command[length + 12] = L'\0';
    startup.cb = sizeof(startup);
    startup.dwFlags = STARTF_USESTDHANDLES;
    startup.hStdInput = GetStdHandle(STD_INPUT_HANDLE);
    startup.hStdOutput = GetStdHandle(STD_OUTPUT_HANDLE);
    startup.hStdError = GetStdHandle(STD_ERROR_HANDLE);
    if (!CreateProcessW(path, command, NULL, NULL, TRUE, 0, NULL, NULL, &startup, &process)) {
        MESSAGE("Agent probe: process creation failed.\r\n");
        ExitProcess(2);
    }
    result = WaitForSingleObject(process.hProcess, 20000);
    if (result != WAIT_OBJECT_0) {
        TerminateProcess(process.hProcess, 3);
        WaitForSingleObject(process.hProcess, 5000);
        MESSAGE("Agent probe: timed out or wait failed.\r\n");
        CloseHandle(process.hThread);
        CloseHandle(process.hProcess);
        ExitProcess(3);
    }
    if (!GetExitCodeProcess(process.hProcess, &exit_code)) exit_code = 4;
    CloseHandle(process.hThread);
    CloseHandle(process.hProcess);
    ExitProcess(exit_code);
}
