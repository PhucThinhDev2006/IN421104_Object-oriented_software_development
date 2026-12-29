using System.ComponentModel.DataAnnotations;
using EduHub.API.Validation;

namespace EduHub.API.Contracts;

/// <summary>Request DTO tạo mới sự kiện (tự động trả 400 ValidationProblemDetails khi dữ liệu sai).</summary>
public class CreateEventRequest
{
    [Required(ErrorMessage = "Tên sự kiện không được để trống.")]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; init; }

    [Required]
    public Guid ClubId { get; init; }

    [StringLength(200)]
    public string? Location { get; init; }

    [FutureDate]
    public DateTime StartTime { get; init; }

    [Range(1, 10000, ErrorMessage = "Capacity phải lớn hơn 0.")]
    public int Capacity { get; init; }
}

/// <summary>Request DTO cập nhật sự kiện.</summary>
public class UpdateEventRequest
{
    [Required(ErrorMessage = "Tên sự kiện không được để trống.")]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; init; }

    [StringLength(200)]
    public string? Location { get; init; }

    [FutureDate]
    public DateTime StartTime { get; init; }

    [Range(1, 10000, ErrorMessage = "Capacity phải lớn hơn 0.")]
    public int Capacity { get; init; }
}

/// <summary>Request DTO tạo hoặc cập nhật câu lạc bộ.</summary>
public class SaveClubRequest
{
    [Required(ErrorMessage = "Tên câu lạc bộ không được để trống.")]
    [StringLength(150)]
    public string Name { get; init; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; init; }
}

/// <summary>Request DTO đăng ký tham dự sự kiện.</summary>
public class RegisterRequest
{
    [Required]
    public Guid MemberId { get; init; }
}
