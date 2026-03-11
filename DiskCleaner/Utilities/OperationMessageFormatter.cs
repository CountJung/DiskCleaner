using System.IO;

namespace DiskCleaner.Utilities;

public static class OperationMessageFormatter
{
    public static string FormatScanFailure(Exception exception)
    {
        var rootException = GetRootException(exception);

        return rootException switch
        {
            UnauthorizedAccessException => "일부 경로에 접근할 수 없습니다. 관리자 권한으로 실행 중인지 확인하거나 보호된 경로 설정을 다시 확인하세요.",
            PathTooLongException => "너무 긴 경로가 포함되어 스캔을 완료하지 못했습니다. 로그를 확인해 문제 경로를 정리한 뒤 다시 시도하세요.",
            IOException => "파일 시스템을 읽는 중 문제가 발생했습니다. 다른 프로그램이 파일을 점유 중일 수 있으니 잠시 후 다시 시도하세요.",
            _ => "스캔 중 예기치 않은 오류가 발생했습니다. 실행 폴더의 log 디렉터리에서 최신 로그를 확인하세요."
        };
    }

    public static string FormatCleanupFailure(Exception exception)
    {
        var rootException = GetRootException(exception);

        return rootException switch
        {
            UnauthorizedAccessException => "선택한 파일을 삭제할 권한이 부족합니다. 관리자 권한으로 다시 실행한 뒤 시도하세요.",
            PathTooLongException => "경로가 너무 길어 삭제를 완료하지 못했습니다. 문제 파일 경로를 확인한 뒤 다시 시도하세요.",
            IOException => "선택한 파일 중 일부가 사용 중이거나 잠겨 있어 삭제를 완료하지 못했습니다. 관련 프로그램을 닫고 다시 시도하세요.",
            _ => "정리 작업 중 예기치 않은 오류가 발생했습니다. 실행 폴더의 log 디렉터리에서 최신 로그를 확인하세요."
        };
    }

    private static Exception GetRootException(Exception exception)
    {
        var current = exception;
        while (current.InnerException is not null)
        {
            current = current.InnerException;
        }

        return current;
    }
}