namespace EduHub.Ch02.Logging;

/// <summary>Trừu tượng hóa việc ghi log của ứng dụng.</summary>
public interface IAppLogger
{
    /// <summary>Ghi một dòng log thông tin.</summary>
    void Info(string message);
}
