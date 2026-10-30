#define WIN32_LEAN_AND_MEAN
#include <windows.h>

static WCHAR path[32768];
static WCHAR command[32796];
static STARTUPINFOW startup;
static PROCESS_INFORMATION process;
static SECURITY_ATTRIBUTES security;
static unsigned char input[4096];
static unsigned char output[4096];

static void message(const char *text, DWORD length) {
    DWORD written;
    WriteFile(GetStdHandle(STD_OUTPUT_HANDLE), text, length, &written, NULL);
}
#define MESSAGE(text) message(text, (DWORD)(sizeof(text) - 1))

void mainCRTStartup(void) {
    HANDLE read_pipe, write_pipe, console;
    DWORD length, count, written, result, mode, exit_code;
    unsigned int i, out_count, state = 0;
    volatile WCHAR *destination = command;
    const volatile WCHAR *source = path;
    static const WCHAR suffix[] = L"\" login --device-auth";
    WCHAR check[2];

    SetErrorMode(SEM_FAILCRITICALERRORS | SEM_NOGPFAULTERRORBOX | SEM_NOOPENFILEERRORBOX);
    if (GetEnvironmentVariableW(L"VOS_CONSOLE_CHECK", check, 2) == 1 && check[0] == L'1') {
        console = GetStdHandle(STD_OUTPUT_HANDLE);
        if (!GetConsoleMode(console, &mode) || !SetConsoleMode(console, mode | ENABLE_VIRTUAL_TERMINAL_PROCESSING)) {
            MESSAGE("This console could not enable virtual-terminal output.\r\n");
            ExitProcess(1);
        }
        MESSAGE("Virtual-terminal output is enabled.\r\n");
        ExitProcess(0);
    }

    length = GetEnvironmentVariableW(L"VOS_AGENT_PATH", path, 32768);
    if (length == 0 || length >= 32768) {
        MESSAGE("Sign-in could not start: the executable path is missing or too long.\r\n");
        ExitProcess(1);
    }
    command[0] = L'"';
    for (i = 0; i < length; ++i) destination[i + 1] = source[i];
    for (i = 0; i < sizeof(suffix) / sizeof(suffix[0]); ++i) command[length + 1 + i] = suffix[i];

    security.nLength = sizeof(security);
    security.bInheritHandle = TRUE;
    if (!CreatePipe(&read_pipe, &write_pipe, &security, 0)) {
        MESSAGE("Sign-in could not start: output pipe creation failed.\r\n");
        ExitProcess(2);
    }
    if (!SetHandleInformation(read_pipe, HANDLE_FLAG_INHERIT, 0)) {
        CloseHandle(read_pipe);
        CloseHandle(write_pipe);
        MESSAGE("Sign-in could not start: pipe setup failed.\r\n");
        ExitProcess(2);
    }
    startup.cb = sizeof(startup);
    startup.dwFlags = STARTF_USESTDHANDLES;
    startup.hStdInput = GetStdHandle(STD_INPUT_HANDLE);
    startup.hStdOutput = write_pipe;
    startup.hStdError = write_pipe;
    if (!CreateProcessW(path, command, NULL, NULL, TRUE, 0, NULL, NULL, &startup, &process)) {
        CloseHandle(read_pipe);
        CloseHandle(write_pipe);
        MESSAGE("Sign-in could not start: process creation failed.\r\n");
        ExitProcess(3);
    }
    CloseHandle(write_pipe);
    while (ReadFile(read_pipe, input, sizeof(input), &count, NULL) && count != 0) {
        out_count = 0;
        for (i = 0; i < count; ++i) {
            unsigned char byte = input[i];
            if (state == 0) {
                if (byte == 27) state = 1;
                else output[out_count++] = byte;
            } else if (state == 1) {
                state = (byte == '[') ? 2 : 0;
            } else if (byte >= 0x40 && byte <= 0x7e) {
                state = 0;
            }
        }
        if (out_count && !WriteFile(GetStdHandle(STD_OUTPUT_HANDLE), output, out_count, &written, NULL)) {
            TerminateProcess(process.hProcess, 4);
            CloseHandle(read_pipe);
            CloseHandle(process.hThread);
            CloseHandle(process.hProcess);
            ExitProcess(4);
        }
    }
    CloseHandle(read_pipe);
    result = WaitForSingleObject(process.hProcess, INFINITE);
    if (result != WAIT_OBJECT_0 || !GetExitCodeProcess(process.hProcess, &exit_code)) exit_code = 5;
    CloseHandle(process.hThread);
    CloseHandle(process.hProcess);
    ExitProcess(exit_code);
}
